<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Services\Privacy\PersonalDataAnonymizer;
use App\Services\Privacy\PersonalDataEntry;
use App\Services\Privacy\PersonalDataRegistry;
use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Throwable;

/**
 * Deterministic anonymisation of the personal data of a cloned tenant (Mod 096 integration). It walks the personal data registry that already drives the
 * erasure and retention workflows: every personal column of every registered table is replaced, row by row, with a value derived from the id of the row, so
 * the same clone always masks the same way, two rows never share a pseudonym (unique indexes keep holding), and the rows, their relations and their amounts
 * stay in place: the financial totals of the sandbox equal those of the source. Replacements keep the shape of the data (valid IBAN check digits, AHV/AVS
 * and Codice Fiscale patterns, e-mail on a reserved .invalid domain), so validations and reports of the sandbox still work.
 */
final class PiiMasker
{
    private const array FIRST_NAMES = ['Anna', 'Luca', 'Giulia', 'Marco', 'Sara', 'Paolo', 'Elena', 'Matteo', 'Chiara', 'Andrea', 'Laura', 'Davide', 'Martina', 'Simone', 'Silvia', 'Fabio'];

    private const array LAST_NAMES = ['Rossi', 'Bianchi', 'Ferrari', 'Colombo', 'Ricci', 'Marino', 'Greco', 'Bruno', 'Gallo', 'Conti', 'De Luca', 'Mancini', 'Costa', 'Giordano', 'Rizzo', 'Lombardi'];

    public function __construct(private readonly PersonalDataRegistry $registry, private readonly PersonalDataAnonymizer $anonymizer) {}

    /**
     * Masks the personal data of the tenant.
     *
     * @return array{tables: int, rows: int, columns: int, skipped_columns: list<string>}
     */
    public function mask(string $tenantId, string $salt): array
    {
        $summary = ['tables' => 0, 'rows' => 0, 'columns' => 0, 'skipped_columns' => []];

        foreach ($this->registry->entries() as $entry) {
            if (! Schema::hasTable($entry->table)) {
                continue;
            }

            $scope = $this->scopeOf($entry, $tenantId);

            if ($scope === null) {
                continue;
            }

            try {
                $result = $this->anonymizer->anonymize(
                    $entry,
                    $scope,
                    null,
                    fn (string $column, string $rowId, array $meta): string => $this->neutralize($column, $rowId, $meta, $salt),
                );
            } catch (Throwable) {
                continue;
            }

            if ($result['rows'] > 0) {
                $summary['tables']++;
                $summary['rows'] += $result['rows'];
                $summary['columns'] += count($result['columns']);
            }

            foreach ($result['skipped_columns'] as $column) {
                $summary['skipped_columns'][] = $entry->table.'.'.$column;
            }
        }

        return $summary;
    }

    /**
     * The value that replaces a personal column in one row. Deterministic: the same (salt, row, column) always gives the same value.
     *
     * @param  array{type: string, nullable: bool, length: int|null}  $meta
     */
    public function neutralize(string $column, string $rowId, array $meta, string $salt): string
    {
        $hash = hash('sha256', $salt.'|'.$rowId.'|'.$column);
        $number = hexdec(substr($hash, 0, 12));
        $name = strtolower($column);
        $type = strtolower($meta['type']);
        $length = $meta['length'];

        $value = match (true) {
            str_contains($type, 'date') || str_contains($type, 'time') => '1980-01-01',
            str_contains($name, 'email') => 'masked.'.substr($hash, 0, 12).'@'.config('sandbox_demo.persona_email_domain', 'sandbox.invalid'),
            str_contains($name, 'iban') => $this->iban($number, $length),
            (bool) preg_match('/(^|_)(ahv|avs|social_security|ssn)/', $name) => $this->ahv($number),
            (bool) preg_match('/(fiscal_code|codice_fiscale|tax_code|tax_id|(^|_)cf$|tax_number)/', $name) => $this->fiscalCode($hash),
            (bool) preg_match('/(phone|mobile|tel|fax|cell)/', $name) => '+41 91 '.str_pad((string) ($number % 10_000_000), 7, '0', STR_PAD_LEFT),
            (bool) preg_match('/(first_name|given_name|nome$)/', $name) => self::FIRST_NAMES[$number % count(self::FIRST_NAMES)],
            (bool) preg_match('/(last_name|family_name|surname|cognome)/', $name) => self::LAST_NAMES[intdiv($number, 17) % count(self::LAST_NAMES)],
            (bool) preg_match('/(street|address|indirizzo|via$|line1|line_1|line2|line_2)/', $name) => 'Via Anonima '.(($number % 98) + 1),
            (bool) preg_match('/(^|_)(name|full_name|display_name|contact_name|holder|beneficiary)$/', $name) => self::FIRST_NAMES[$number % count(self::FIRST_NAMES)].' '.self::LAST_NAMES[intdiv($number, 17) % count(self::LAST_NAMES)],
            default => 'MASKED-'.strtoupper(substr($hash, 0, 10)),
        };

        return $length !== null && $length > 0 ? mb_substr($value, 0, $length) : $value;
    }

    /**
     * IBAN with valid mod-97 check digits: Swiss (21 characters) or, when the column is long enough for it, Italian (27).
     */
    public function iban(int $number, ?int $length = null): string
    {
        if ($length !== null && $length >= 27) {
            $bban = 'X'.str_pad((string) (($number % 90000) + 10000), 5, '0', STR_PAD_LEFT).'00000'.str_pad((string) ($number % 1_000_000_000_000), 12, '0', STR_PAD_LEFT);

            return 'IT'.$this->checkDigits('IT', $bban).$bban;
        }

        $bban = '00762'.str_pad((string) ($number % 1_000_000_000_000), 12, '0', STR_PAD_LEFT);

        return 'CH'.$this->checkDigits('CH', $bban).$bban;
    }

    public function checkDigits(string $country, string $bban): string
    {
        $rearranged = $bban.$country.'00';
        $numeric = '';

        foreach (str_split($rearranged) as $character) {
            $numeric .= ctype_alpha($character) ? (string) (ord(strtoupper($character)) - 55) : $character;
        }

        $remainder = 0;

        foreach (str_split($numeric) as $digit) {
            $remainder = ($remainder * 10 + (int) $digit) % 97;
        }

        return str_pad((string) (98 - $remainder), 2, '0', STR_PAD_LEFT);
    }

    /**
     * Swiss AHV/AVS number (756.XXXX.XXXX.XC): 13 digits with the EAN-13 check digit.
     */
    public function ahv(int $number): string
    {
        $digits = '756'.str_pad((string) ($number % 1_000_000_000), 9, '0', STR_PAD_LEFT);
        $sum = 0;

        foreach (str_split($digits) as $index => $digit) {
            $sum += (int) $digit * ($index % 2 === 0 ? 1 : 3);
        }

        $digits .= (string) ((10 - $sum % 10) % 10);

        return substr($digits, 0, 3).'.'.substr($digits, 3, 4).'.'.substr($digits, 7, 4).'.'.substr($digits, 11, 2);
    }

    /**
     * Sixteen character pattern of a Codice Fiscale (six letters, two digits, a letter, two digits, a letter, three digits, a letter); the check letter is not computed.
     */
    public function fiscalCode(string $hash): string
    {
        $letters = static fn (int $offset, int $count): string => implode('', array_map(static fn (string $c): string => chr(65 + hexdec($c) % 26), str_split(substr($hash, $offset, $count))));
        $digits = static fn (int $offset, int $count): string => implode('', array_map(static fn (string $c): string => (string) (hexdec($c) % 10), str_split(substr($hash, $offset, $count))));

        return $letters(0, 6).$digits(6, 2).$letters(8, 1).$digits(9, 2).$letters(11, 1).$digits(12, 3).$letters(15, 1);
    }

    /**
     * @return (callable(Builder): mixed)|null null for a table that cannot be reached from the tenant
     */
    private function scopeOf(PersonalDataEntry $entry, string $tenantId): ?callable
    {
        if ($entry->hasTenantColumn) {
            return static fn (Builder $query): Builder => $query->where('tenant_id', $tenantId);
        }

        if ($entry->tenantParent !== null) {
            $parent = $entry->tenantParent;

            return static fn (Builder $query): Builder => $query->whereIn(
                $parent['column'],
                DB::table($parent['table'])->where('tenant_id', $tenantId)->select($parent['parentColumn']),
            );
        }

        return null;
    }
}
