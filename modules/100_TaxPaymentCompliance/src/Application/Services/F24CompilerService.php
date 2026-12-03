<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Models\VatSettlement;
use Modules\GeneralLedger\Models\WithholdingSettlement;
use Modules\GeneralLedger\Services\VatFilingExportService;
use Modules\GeneralLedger\Services\WithholdingSettlementService;
use Modules\ItalianPayroll\Infrastructure\Models\ItalianPayrollPeriod;
use Modules\ItalianPayroll\Infrastructure\Models\PayrollAccountingImport;
use Modules\TaxPaymentCompliance\Domain\Enums\F24ModelType;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Services\F24DelegationRules;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\F24TaxLine;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use Modules\TaxPaymentCompliance\Models\TaxCredit;
use Modules\WithholdingRecipients\Models\RecipientSettlement;

/**
 * Compiles the periodic F24 from the ERP: VAT settlements (6001-6012, 6031-6034, 6099), the withholdings on suppliers, professionals and agents (1038, 1040,
 * Gestione Separata C10) and the payroll (IRPEF 1001, addizionali 3802 / 3848, INPS DM10). A source that already sits in an F24 is never taken twice.
 * Available credits are applied as horizontal offsets unless the Art. 37 DL 223/2006 block (overdue tax rolls) forbids them. The giroconto is posted with
 * the delegation.
 */
final readonly class F24CompilerService
{
    public const array SOURCES = ['vat', 'withholding', 'recipients', 'payroll'];

    public function __construct(
        private F24DelegationService $f24,
        private F24DelegationRules $rules,
        private TaxReferenceRepository $reference,
        private TaxCreditService $credits,
        private TaxpayerProfileService $profiles,
        private TaxLedgerPoster $poster,
        private VatFilingExportService $vatExport,
        private WithholdingSettlementService $withholdings,
    ) {}

    /**
     * @param  array{year: int, period_type: string, period: int, sources: list<string>, payment_due_date?: string|null, apply_credits?: bool, model_type?: string, bank_account_id?: string|null}  $request
     * @return array{f24: ItalianF24TaxDelegation, warnings: list<string>}
     */
    public function compile(array $request, ?string $userId, ?string $locale): array
    {
        $months = $this->months($request['period_type'], $request['period']);
        $year = $request['year'];
        $sources = array_values(array_intersect($request['sources'], self::SOURCES));
        $profile = $this->profiles->current();
        $lines = [];

        foreach ($sources as $source) {
            $lines = [...$lines, ...match ($source) {
                'vat' => $this->vatLines($year, $months),
                'withholding' => $this->withholdingLines($year, $months),
                'recipients' => $this->recipientLines($year, $months),
                default => $this->payrollLines($year, $months, $profile->inps_office_code, $profile->inps_matricola),
            }];
        }

        if ($lines === []) {
            throw TaxPaymentRuleViolation::because('NOTHING_TO_COMPILE');
        }

        $dueDate = $request['payment_due_date'] ?? CarbonImmutable::create($year, max($months), 1)->addMonthNoOverflow()->day(16)->toDateString();
        $model = F24ModelType::from($request['model_type'] ?? F24ModelType::Ordinario->value);
        $warnings = [];

        if (($request['apply_credits'] ?? false) && $model->allowsOffsets()) {
            if (Cents::from($profile->overdue_tax_rolls_amount) > F24DelegationRules::OVERDUE_ROLLS_THRESHOLD_CENTS) {
                $warnings[] = 'F24_OFFSET_BLOCKED_OVERDUE_ROLLS';
            } else {
                $lines = [...$lines, ...$this->offsetLines($lines)];
            }
        }

        return DB::transaction(function () use ($request, $userId, $locale, $lines, $dueDate, $model, $sources, $warnings, $year): array {
            $f24 = $this->f24->create([
                'model_type' => $model->value,
                'payment_due_date' => $dueDate,
                'bank_account_id' => $request['bank_account_id'] ?? null,
                'lines' => $lines,
            ], $userId, ['year' => $year, 'period_type' => $request['period_type'], 'period' => $request['period'], 'sources' => $sources]);

            $entry = $this->poster->postAccrual($f24, $this->reference->catalog(), $locale);
            $f24->update(['accounting_journal_entry_id' => $entry->id]);

            return ['f24' => $f24->refresh()->load('lines'), 'warnings' => $warnings];
        });
    }

    /**
     * @return list<int>
     */
    private function months(string $periodType, int $period): array
    {
        return $periodType === 'quarter' ? range(($period - 1) * 3 + 1, ($period - 1) * 3 + 3) : [$period];
    }

    /**
     * @param  list<int>  $months
     * @return list<array<string, mixed>>
     */
    private function vatLines(int $year, array $months): array
    {
        $used = $this->usedSources('vat');
        $from = CarbonImmutable::create($year, min($months), 1)->toDateString();
        $to = CarbonImmutable::create($year, max($months), 1)->endOfMonth()->toDateString();
        $lines = [];

        $settlements = VatSettlement::query()->where('country', 'IT')->where('status', VatSettlement::STATUS_POSTED)->where('is_paid', false)
            ->whereDate('period_to', '>=', $from)->whereDate('period_to', '<=', $to)->get();

        foreach ($settlements as $settlement) {
            if (in_array((string) $settlement->id, $used, true)) {
                continue;
            }

            $data = $this->vatExport->f24($settlement);
            $this->registerVatCredit($settlement);

            if ($data['payment_due'] && $data['tax_code'] !== null) {
                $lines[] = ['section' => 'erario', 'tax_code' => $data['tax_code'], 'installment' => sprintf('%02d', $settlement->period_to->month), 'reference_year' => (string) $data['reference_year'], 'debit_amount' => $data['amount'], 'credit_amount' => '0.00', 'source' => 'vat', 'source_id' => (string) $settlement->id];
            }
        }

        return $lines;
    }

    /** An annual VAT credit (December / fourth quarter settlement in credit) becomes an offsettable tax credit. */
    private function registerVatCredit(VatSettlement $settlement): void
    {
        $credit = Cents::from($settlement->net_vat_credit ?? 0);
        $isYearEnd = $settlement->period_to->month === 12;

        if ($credit <= 0 || ! $isYearEnd || TaxCredit::query()->where('source', 'vat')->where('source_id', $settlement->id)->exists()) {
            return;
        }

        $this->credits->create([
            'tax_code' => '6099', 'credit_type' => 'vat_annual', 'credit_year' => (int) $settlement->period_to->year, 'description' => (string) $settlement->settlement_period,
            'original_amount' => Cents::format($credit), 'source' => 'vat', 'source_id' => (string) $settlement->id,
        ], null);
    }

    /**
     * @param  list<int>  $months
     * @return list<array<string, mixed>>
     */
    private function withholdingLines(int $year, array $months): array
    {
        $used = $this->usedSources('withholding');
        $lines = [];

        $settlements = WithholdingSettlement::query()->with('lines')->where('year', $year)->whereIn('month', $months)->where('status', 'calculated')->get();

        foreach ($settlements as $settlement) {
            if (in_array((string) $settlement->id, $used, true)) {
                continue;
            }

            foreach ($this->withholdings->f24($settlement)['lines'] as $row) {
                $lines[] = ['section' => 'erario', 'tax_code' => $row['tax_code'], 'installment' => $row['reference_month'], 'reference_year' => (string) $row['reference_year'], 'debit_amount' => $row['amount'], 'credit_amount' => '0.00', 'source' => 'withholding', 'source_id' => (string) $settlement->id];
            }
        }

        return $lines;
    }

    /**
     * @param  list<int>  $months
     * @return list<array<string, mixed>>
     */
    private function recipientLines(int $year, array $months): array
    {
        $used = $this->usedSources('recipients');
        $lines = [];

        $settlements = RecipientSettlement::query()->where('tax_year', $year)->get()
            ->filter(static fn (RecipientSettlement $settlement): bool => in_array((int) $settlement->payment_date->month, $months, true));

        foreach ($settlements as $settlement) {
            if (in_array((string) $settlement->id, $used, true)) {
                continue;
            }

            foreach ((array) $settlement->f24_lines as $row) {
                $lines[] = [
                    'section' => (string) ($row['section'] ?? 'erario'),
                    'tax_code' => (string) $row['tax_code'],
                    'installment' => $row['reference_month'] ?? null,
                    'reference_year' => (string) ($row['reference_year'] ?? $year),
                    'debit_amount' => Cents::format(Cents::from($row['amount'] ?? 0)),
                    'credit_amount' => '0.00',
                    'source' => 'recipients',
                    'source_id' => (string) $settlement->id,
                ];
            }
        }

        return $lines;
    }

    /**
     * @param  list<int>  $months
     * @return list<array<string, mixed>>
     */
    private function payrollLines(int $year, array $months, ?string $inpsOffice, ?string $inpsMatricola): array
    {
        $used = $this->usedSources('payroll');
        $lines = [];

        $periods = ItalianPayrollPeriod::query()->where('year', $year)->whereIn('month', $months)->whereNull('paid_at')->get();

        foreach ($periods as $period) {
            $import = PayrollAccountingImport::query()->where('payroll_period_id', $period->id)->first();

            if ($import === null || in_array((string) $period->id, $used, true)) {
                continue;
            }

            $month = sprintf('%02d', $period->month);
            $addizionali = Cents::from($import->regional_municipal_addizionali);
            $regional = intdiv($addizionali + 1, 2);
            $base = ['installment' => $month, 'reference_year' => (string) $year, 'credit_amount' => '0.00', 'source' => 'payroll', 'source_id' => (string) $period->id];
            $candidates = [
                ['section' => 'erario', 'tax_code' => '1001', 'cents' => Cents::from($import->irpef_withholding)],
                ['section' => 'regioni', 'tax_code' => '3802', 'cents' => $regional],
                ['section' => 'imu_local', 'tax_code' => '3848', 'cents' => $addizionali - $regional],
                ['section' => 'inps', 'tax_code' => 'DM10', 'cents' => Cents::from($import->inps_employee_withholding) + Cents::from($import->inps_employer_contribution), 'entity_code' => $inpsOffice, 'reference_number' => $inpsMatricola],
            ];

            foreach ($candidates as $candidate) {
                if ($candidate['cents'] > 0) {
                    $lines[] = ['section' => $candidate['section'], 'tax_code' => $candidate['tax_code'], 'entity_code' => $candidate['entity_code'] ?? null, 'reference_number' => $candidate['reference_number'] ?? null, 'debit_amount' => Cents::format($candidate['cents'])] + $base;
                }
            }
        }

        return $lines;
    }

    /**
     * Credit rows that offset the debit of the compiled lines, oldest credit first.
     *
     * @param  list<array<string, mixed>>  $lines
     * @return list<array<string, mixed>>
     */
    private function offsetLines(array $lines): array
    {
        $catalog = $this->reference->catalog();
        $remaining = $this->rules->totals(array_map(static fn (array $line): array => ['section' => $line['section'], 'debit' => $line['debit_amount'], 'credit' => 0], $lines))['debit'];
        $offsets = [];

        foreach ($this->credits->drawer()['credits'] as $credit) {
            $entry = $catalog[(string) $credit->tax_code] ?? null;
            $residual = Cents::from($credit->residual());

            if ($remaining <= 0) {
                break;
            }

            if ($entry === null || ! (bool) $entry['allowed_credit'] || $residual <= 0) {
                continue;
            }

            $use = min($residual, $remaining);
            $remaining -= $use;
            $offsets[] = ['section' => (string) $entry['section'], 'tax_code' => (string) $credit->tax_code, 'installment' => null, 'reference_year' => (string) $credit->credit_year, 'debit_amount' => '0.00', 'credit_amount' => Cents::format($use), 'source' => 'credit', 'source_id' => (string) $credit->id, 'tax_credit_id' => (string) $credit->id];
        }

        return $offsets;
    }

    /**
     * @return list<string> ids of the sources already used by an F24 line
     */
    private function usedSources(string $source): array
    {
        return F24TaxLine::query()->where('source', $source)->whereNotNull('source_id')->pluck('source_id')->map(static fn (mixed $id): string => (string) $id)->unique()->values()->all();
    }
}
