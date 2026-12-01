<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use Carbon\CarbonImmutable;
use Modules\GeneralLedger\Models\VatSettlement;
use Modules\GeneralLedger\Models\WithholdingSettlement;
use Modules\GeneralLedger\Services\WithholdingSettlementService;
use Modules\Payroll\Calculation\Dec;
use Modules\Payroll\Calculation\Italian\ItalianWageCodes;
use Modules\Payroll\Exceptions\PayrollException;
use Modules\Payroll\Exports\ItalianPayrollPeriodData;
use Modules\Treasury\Models\F24DelegationLine;

/**
 * Proposes the lines of an F24 from what the accounting modules owe for a period: the VAT settlement (periodic or annual),
 * the withholding taxes of the supplier invoices paid in the month and the payroll taxes and contributions. Every line
 * keeps a reference to its source, so paying the F24 closes that deadline. Lines the sources cannot know (the institution
 * codes of the regional and municipal surtax, IRES, IRAP, IMU) are left to the user.
 */
final readonly class F24PrefillService
{
    public const string SOURCE_VAT = 'vat_settlement';

    public const string SOURCE_WITHHOLDING = 'withholding_settlement';

    public const string SOURCE_PAYROLL = 'payroll_period';

    private const array QUARTER_CODES = [1 => '6031', 2 => '6032', 3 => '6033', 4 => '6034'];

    public function __construct(
        private WithholdingSettlementService $withholdings,
    ) {}

    /**
     * @return array{year: int, month: int, due_date: string, lines: list<array<string, mixed>>, total: string}
     */
    public function forMonth(int $year, int $month): array
    {
        $lines = [...$this->vatLines($year, $month), ...$this->withholdingLines($year, $month), ...$this->payrollLines($year, $month)];
        $total = '0.00';

        foreach ($lines as $line) {
            $total = bcadd($total, (string) $line['debit_amount'], 2);
        }

        return [
            'year' => $year,
            'month' => $month,
            'due_date' => CarbonImmutable::create($year, $month, 1)->addMonthNoOverflow()->day(16)->toDateString(),
            'lines' => $lines,
            'total' => $total,
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function vatLines(int $year, int $month): array
    {
        $lines = [];
        $settlements = VatSettlement::query()
            ->where(fn ($query) => $query->whereNull('country')->orWhere('country', 'IT'))
            ->where('is_paid', false)
            ->where('year', $year)
            ->whereIn('status', [VatSettlement::STATUS_POSTED, VatSettlement::STATUS_CALCULATED])
            ->where('below_minimum_payment', false)
            ->get();

        foreach ($settlements as $settlement) {
            $payable = bcadd((string) $settlement->payable_amount, '0', 2);

            if (bccomp($payable, '0', 2) !== 1 || ! $this->fallsIn($settlement, $year, $month)) {
                continue;
            }

            $period = (int) $settlement->getAttribute('period');
            $code = match ($settlement->period_type) {
                'monthly' => '60'.str_pad((string) $period, 2, '0', STR_PAD_LEFT),
                'quarterly' => self::QUARTER_CODES[$period] ?? '6034',
                default => '6099',
            };
            $lines[] = $this->line(F24DelegationLine::SECTION_ERARIO, $code, $payable, [
                'installment' => '00'.str_pad((string) $period, 2, '0', STR_PAD_LEFT),
                'reference_year' => (string) $settlement->getAttribute('year'),
                'source_type' => self::SOURCE_VAT,
                'source_id' => (string) $settlement->id,
                'description' => 'vat_settlement',
            ]);
        }

        return $lines;
    }

    private function fallsIn(VatSettlement $settlement, int $year, int $month): bool
    {
        // The F24 of the month pays the settlement of the previous month (or of the quarter that ended in it).
        $to = $settlement->getAttribute('period_to');
        $paymentMonth = $to === null ? CarbonImmutable::create($year, $month, 1) : CarbonImmutable::parse($to)->addMonthNoOverflow();

        return (int) $paymentMonth->format('Y') === $year && (int) $paymentMonth->format('n') === $month;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function withholdingLines(int $year, int $month): array
    {
        $reference = CarbonImmutable::create($year, $month, 1)->subMonthNoOverflow();
        $settlement = WithholdingSettlement::query()
            ->where('year', (int) $reference->format('Y'))
            ->where('month', (int) $reference->format('n'))
            ->where('status', WithholdingSettlement::STATUS_CALCULATED)
            ->first();

        if ($settlement === null) {
            return [];
        }

        $lines = [];

        foreach ($this->withholdings->f24($settlement)['lines'] as $row) {
            $lines[] = $this->line(F24DelegationLine::SECTION_ERARIO, (string) $row['tax_code'], (string) $row['amount'], [
                'installment' => '00'.str_pad((string) (int) $row['reference_month'], 2, '0', STR_PAD_LEFT),
                'reference_year' => (string) $row['reference_year'],
                'source_type' => self::SOURCE_WITHHOLDING,
                'source_id' => (string) $settlement->id,
                'description' => 'withholding_settlement',
            ]);
        }

        return $lines;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function payrollLines(int $year, int $month): array
    {
        $reference = CarbonImmutable::create($year, $month, 1)->subMonthNoOverflow();
        $payrollYear = (int) $reference->format('Y');
        $payrollMonth = (int) $reference->format('n');

        try {
            $data = ItalianPayrollPeriodData::load($payrollYear, $payrollMonth);
        } catch (PayrollException) {
            return [];
        }

        $installment = '00'.str_pad((string) $payrollMonth, 2, '0', STR_PAD_LEFT);
        $source = ['source_type' => self::SOURCE_PAYROLL, 'source_id' => null];
        $lines = [];
        $irpef = Dec::round($data->deducted(ItalianWageCodes::Irpef));

        if (bccomp($irpef, '0', 2) === 1) {
            $lines[] = $this->line(F24DelegationLine::SECTION_ERARIO, '1001', $irpef, ['installment' => $installment, 'reference_year' => (string) $payrollYear, 'description' => 'payroll_irpef'] + $source);
        }

        $regional = Dec::round($data->deducted(ItalianWageCodes::RegionalSurcharge));

        if (bccomp($regional, '0', 2) === 1) {
            $lines[] = $this->line(F24DelegationLine::SECTION_REGIONI, '3802', $regional, ['installment' => $installment, 'reference_year' => (string) ($payrollYear - 1), 'description' => 'payroll_regional_surtax'] + $source);
        }

        $municipal = Dec::round($data->deducted(ItalianWageCodes::MunicipalSurcharge));

        if (bccomp($municipal, '0', 2) === 1) {
            $lines[] = $this->line(F24DelegationLine::SECTION_IMU, '3848', $municipal, ['installment' => $installment, 'reference_year' => (string) ($payrollYear - 1), 'description' => 'payroll_municipal_surtax'] + $source);
        }

        $inps = Dec::round(Dec::add($data->deducted(ItalianWageCodes::InpsEmployee), $data->added(ItalianWageCodes::InpsEmployer)));

        if (bccomp($inps, '0', 2) === 1) {
            $lines[] = $this->line(F24DelegationLine::SECTION_INPS, 'DM10', $inps, [
                'institution_code' => (string) data_get($data->settings, 'inps_office_code', ''),
                'reference_number' => (string) data_get($data->settings, 'inps_company_number', ''),
                'reference_period' => sprintf('%02d%d', $payrollMonth, $payrollYear),
                'reference_period_to' => sprintf('%02d%d', $payrollMonth, $payrollYear),
                'description' => 'payroll_inps',
            ] + $source);
        }

        return $lines;
    }

    /**
     * @param  array<string, mixed>  $extra
     * @return array<string, mixed>
     */
    private function line(string $section, string $code, string $debit, array $extra): array
    {
        return $extra + [
            'section' => $section,
            'tax_code' => $code,
            'institution_code' => null,
            'reference_number' => null,
            'installment' => null,
            'reference_period' => null,
            'reference_period_to' => null,
            'reference_year' => null,
            'debit_amount' => bcadd($debit, '0', 2),
            'credit_amount' => '0.00',
            'line_kind' => F24DelegationLine::KIND_TAX,
            'source_type' => null,
            'source_id' => null,
        ];
    }
}
