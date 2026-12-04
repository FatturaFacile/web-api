<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\SupplierMaster\Domain\ValueObjects\PartitaIva;
use Throwable;

/**
 * Validates an EU VAT number through the VIES service of the European Commission (validity, registered name and
 * address). For an Italian number the formal checksum is checked first and is the fallback when VIES is down, which is
 * frequent (`status` = unavailable). Answers are cached.
 */
final readonly class ViesLookupService
{
    /**
     * @return array{status: string, formal_valid: ?bool, valid: ?bool, name: ?string, address: ?string, country_code: string, vat_number: string, checked_at: ?string, source: string}
     */
    public function lookup(string $countryCode, string $vatNumber): array
    {
        $country = strtoupper(trim($countryCode));
        $number = strtoupper((string) preg_replace('/[\s.\-]/', '', $vatNumber));

        if (str_starts_with($number, $country)) {
            $number = substr($number, strlen($country));
        }

        $formal = null;

        if ($country === 'IT') {
            $formal = PartitaIva::isValid($number);

            if (! $formal) {
                return $this->result('invalid_format', false, false, $country, $number, null, null);
            }
        }

        if (preg_match('/^[A-Z]{2}$/', $country) !== 1 || $number === '') {
            return $this->result('invalid_format', false, false, $country, $number, null, null);
        }

        $key = 'supplier_master:vies:'.sha1($country.$number);
        $cached = Cache::get($key);

        if (is_array($cached)) {
            return $cached;
        }

        try {
            $response = Http::baseUrl((string) config('supplier_master.lookups.vies.base_url'))
                ->acceptJson()
                ->timeout((int) config('supplier_master.lookups.timeout_seconds', 8))
                ->get("/ms/{$country}/vat/{$number}")
                ->throw()
                ->json();
        } catch (Throwable $exception) {
            report($exception);

            return $this->result('unavailable', $formal, null, $country, $number, null, null);
        }

        if (! is_array($response) || ! array_key_exists('isValid', $response) || filled($response['userError'] ?? null) && ! in_array($response['userError'], ['VALID', 'INVALID'], true)) {
            return $this->result('unavailable', $formal, null, $country, $number, null, null);
        }

        $valid = (bool) $response['isValid'];
        $name = $this->clean($response['name'] ?? null);
        $address = $this->clean($response['address'] ?? null);

        $result = $this->result($valid ? 'ok' : 'invalid', $formal, $valid, $country, $number, $name, $address);
        Cache::put($key, $result, now()->addMinutes((int) config('supplier_master.lookups.cache_minutes', 1440)));

        return $result;
    }

    /**
     * VIES answers "---" for the data a member state does not disclose.
     */
    private function clean(mixed $value): ?string
    {
        $text = is_string($value) ? trim($value) : '';

        return $text === '' || $text === '---' ? null : $text;
    }

    /**
     * @return array{status: string, formal_valid: ?bool, valid: ?bool, name: ?string, address: ?string, country_code: string, vat_number: string, checked_at: ?string, source: string}
     */
    private function result(string $status, ?bool $formal, ?bool $valid, string $country, string $number, ?string $name, ?string $address): array
    {
        return [
            'status' => $status,
            'formal_valid' => $formal,
            'valid' => $valid,
            'name' => $name,
            'address' => $address,
            'country_code' => $country,
            'vat_number' => $number,
            'checked_at' => $valid === null ? null : now()->toIso8601String(),
            'source' => 'vies',
        ];
    }
}
