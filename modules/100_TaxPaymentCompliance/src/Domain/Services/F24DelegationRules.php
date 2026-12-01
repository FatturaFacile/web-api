<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Services;

use Modules\TaxPaymentCompliance\Domain\Enums\F24ModelType;
use Modules\TaxPaymentCompliance\Domain\Enums\F24Section;
use Modules\TaxPaymentCompliance\Domain\Enums\TransmissionChannel;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;

/**
 * Invariants of the Italian F24 aggregate: section subtotals, the net balance, the transmission channel forced by horizontal offsets and the validation of every
 * line against the catalogue of the codici tributo (mandatory rateazione / mese, anno, codice ente, matricola) and against Art. 37 DL 223/2006.
 *
 * A line is `['section', 'tax_code', 'entity_code', 'installment', 'reference_number', 'year', 'debit', 'credit']`; a catalogue entry is
 * `['section', 'requires_rateazione', 'requires_mese', 'requires_anno', 'requires_codice_ente', 'requires_matricola', 'allowed_debit', 'allowed_credit']`.
 */
final class F24DelegationRules
{
    /** Overdue tax roll debt (ruoli scaduti) above which offsets are blocked, in cents (Art. 31 DL 78/2010, Art. 37 DL 223/2006). */
    public const int OVERDUE_ROLLS_THRESHOLD_CENTS = 150000;

    /**
     * @param  list<array<string, mixed>>  $lines
     * @return array<string, array{debit: int, credit: int}> section => cents
     */
    public function subtotals(array $lines): array
    {
        $subtotals = [];

        foreach ($lines as $line) {
            $section = (string) $line['section'];
            $subtotals[$section] ??= ['debit' => 0, 'credit' => 0];
            $subtotals[$section]['debit'] += Cents::from($line['debit'] ?? 0);
            $subtotals[$section]['credit'] += Cents::from($line['credit'] ?? 0);
        }

        return $subtotals;
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @return array{debit: int, credit: int, net: int}
     */
    public function totals(array $lines): array
    {
        $debit = 0;
        $credit = 0;

        foreach ($this->subtotals($lines) as $subtotal) {
            $debit += $subtotal['debit'];
            $credit += $subtotal['credit'];
        }

        return ['debit' => $debit, 'credit' => $credit, 'net' => $debit - $credit];
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    public function mustUseEntratel(array $lines): bool
    {
        return $this->totals($lines)['credit'] > 0;
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    public function resolveChannel(array $lines, ?TransmissionChannel $requested): TransmissionChannel
    {
        return $this->mustUseEntratel($lines) ? TransmissionChannel::AdeF24Entratel : ($requested ?? TransmissionChannel::CbiHomeBanking);
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @param  array<string, array<string, mixed>>  $catalog  tax code => catalogue entry
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    public function validate(F24ModelType $model, array $lines, array $catalog, TransmissionChannel $channel, int $overdueRollsCents = 0): array
    {
        $issues = [];

        if ($lines === []) {
            return [['path' => 'lines', 'code' => 'F24_NO_LINES', 'params' => []]];
        }

        $allowed = array_map(static fn (F24Section $section): string => $section->value, $model->allowedSections());

        foreach ($lines as $index => $line) {
            $issues = [...$issues, ...$this->validateLine($index, $line, $catalog[(string) ($line['tax_code'] ?? '')] ?? null, $allowed)];
        }

        $totals = $this->totals($lines);

        if ($totals['credit'] > 0 && ! $model->allowsOffsets()) {
            $issues[] = ['path' => 'lines', 'code' => 'F24_MODEL_NO_OFFSETS', 'params' => ['model' => $model->value]];
        }

        if ($totals['net'] < 0) {
            $issues[] = ['path' => 'lines', 'code' => 'F24_NEGATIVE_BALANCE', 'params' => ['net' => Cents::format($totals['net'])]];
        }

        if ($totals['credit'] > 0 && $channel !== TransmissionChannel::AdeF24Entratel) {
            $issues[] = ['path' => 'transmission_channel', 'code' => 'F24_OFFSET_REQUIRES_ENTRATEL', 'params' => []];
        }

        if ($totals['credit'] > 0 && $overdueRollsCents > self::OVERDUE_ROLLS_THRESHOLD_CENTS) {
            $issues[] = ['path' => 'lines', 'code' => 'F24_OFFSET_BLOCKED_OVERDUE_ROLLS', 'params' => ['overdue' => Cents::format($overdueRollsCents)]];
        }

        return $issues;
    }

    /**
     * @param  array<string, mixed>  $line
     * @param  array<string, mixed>|null  $entry
     * @param  list<string>  $allowedSections
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    private function validateLine(int $index, array $line, ?array $entry, array $allowedSections): array
    {
        $path = 'lines.'.$index;
        $code = (string) ($line['tax_code'] ?? '');
        $debit = Cents::from($line['debit'] ?? 0);
        $credit = Cents::from($line['credit'] ?? 0);
        $issues = [];

        if ($entry === null) {
            return [['path' => $path.'.tax_code', 'code' => 'F24_UNKNOWN_TAX_CODE', 'params' => ['code' => $code]]];
        }

        if (! in_array((string) $line['section'], $allowedSections, true)) {
            $issues[] = ['path' => $path.'.section', 'code' => 'F24_SECTION_NOT_ALLOWED', 'params' => ['section' => (string) $line['section']]];
        }

        if ((string) $entry['section'] !== (string) $line['section']) {
            $issues[] = ['path' => $path.'.section', 'code' => 'F24_CODE_WRONG_SECTION', 'params' => ['code' => $code, 'section' => (string) $entry['section']]];
        }

        if ($debit <= 0 && $credit <= 0) {
            $issues[] = ['path' => $path.'.debit', 'code' => 'F24_LINE_EMPTY', 'params' => ['code' => $code]];
        }

        if ($debit > 0 && $credit > 0) {
            $issues[] = ['path' => $path.'.credit', 'code' => 'F24_LINE_DEBIT_AND_CREDIT', 'params' => ['code' => $code]];
        }

        if ($debit > 0 && ! (bool) $entry['allowed_debit']) {
            $issues[] = ['path' => $path.'.debit', 'code' => 'F24_DEBIT_NOT_ALLOWED', 'params' => ['code' => $code]];
        }

        if ($credit > 0 && ! (bool) $entry['allowed_credit']) {
            $issues[] = ['path' => $path.'.credit', 'code' => 'F24_CREDIT_NOT_ALLOWED', 'params' => ['code' => $code]];
        }

        $required = [
            'requires_rateazione' => 'installment',
            'requires_mese' => 'installment',
            'requires_anno' => 'year',
            'requires_codice_ente' => 'entity_code',
            'requires_matricola' => 'reference_number',
        ];

        foreach ($required as $flag => $field) {
            if ((bool) ($entry[$flag] ?? false) && trim((string) ($line[$field] ?? '')) === '') {
                $issues[] = ['path' => $path.'.'.$field, 'code' => 'F24_FIELD_REQUIRED', 'params' => ['code' => $code, 'field' => $field]];
            }
        }

        $year = (string) ($line['year'] ?? '');

        if ($year !== '' && preg_match('/^\d{4}$/', $year) !== 1) {
            $issues[] = ['path' => $path.'.year', 'code' => 'F24_YEAR_FORMAT', 'params' => ['code' => $code]];
        }

        return $issues;
    }
}
