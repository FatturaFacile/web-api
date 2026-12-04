<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Exceptions\QrBillParseException;
use App\Services\SwissQrBill\SwissQrBillParserService;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Services\LedgerReportService;
use Modules\SwissVat\Models\SwissVatReturn;
use Modules\TaxPaymentCompliance\Domain\Enums\InstallmentStatus;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissAuthorityLevel;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissVatMethod;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Services\SwissTaxInterestCalculator;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\SwissAuthorityRule;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallment;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallmentSchedule;

/**
 * Installment plans of the Swiss taxes: Federal Direct Tax (IFD), cantonal and municipal tax, ESTV VAT (effective quarterly or net tax rate semi-annual) and
 * Verrechnungssteuer 35%. The estimated final liability of the profit taxes comes from the year-to-date profit and capital of the general ledger (annualised
 * while the year is running); the advances paid are compared with it, and the remunerative and default interest is computed on every installment.
 */
final readonly class SwissTaxScheduleService
{
    public function __construct(
        private TaxReferenceRepository $reference,
        private SwissTaxInterestCalculator $interest,
        private LedgerReportService $ledger,
        private SwissQrBillParserService $qrParser,
        private TaxpayerProfileService $profiles,
        private TenantContext $tenantContext,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  tax_year, authority_level, canton_code
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return SwissTaxInstallmentSchedule::query()->with('installments')
            ->when(isset($filters['tax_year']), static fn ($query) => $query->where('tax_year', $filters['tax_year']))
            ->when(isset($filters['authority_level']), static fn ($query) => $query->where('authority_level', $filters['authority_level']))
            ->when(isset($filters['canton_code']), static fn ($query) => $query->where('canton_code', $filters['canton_code']))
            ->orderByDesc('tax_year')->orderBy('authority_level')->paginate($perPage);
    }

    public function find(string $id): SwissTaxInstallmentSchedule
    {
        return SwissTaxInstallmentSchedule::query()->with('installments')->find($id) ?? throw TaxPaymentRuleViolation::because('SCHEDULE_NOT_FOUND', [], 404);
    }

    /**
     * Builds or updates the schedule of an authority level and tax year.
     *
     * @param  array{tax_year: int, authority_level: string, canton_code?: string|null, vat_method?: string|null, ytd_profit?: string|null, ytd_capital?: string|null, estimated_amount?: string|null, as_of?: string|null}  $input
     */
    public function sync(array $input, ?string $userId): SwissTaxInstallmentSchedule
    {
        $profile = $this->profiles->current();
        $level = SwissAuthorityLevel::from($input['authority_level']);
        $year = $input['tax_year'];
        $canton = strtoupper((string) ($input['canton_code'] ?? $profile->canton_code ?? ''));
        $method = $level === SwissAuthorityLevel::EstvMwSt ? SwissVatMethod::from((string) ($input['vat_method'] ?? $profile->swiss_vat_method)) : SwissVatMethod::NotApplicable;

        if ($canton === '') {
            throw TaxPaymentRuleViolation::because('PROFILE_MISSING');
        }

        $rule = $this->reference->swissRule($level->value, $canton, $method->value, $year);
        $asOf = CarbonImmutable::parse($input['as_of'] ?? CarbonImmutable::today()->toDateString());
        [$profit, $capital] = $this->figures($level, $input, $year, $asOf);
        $estimate = $this->estimate($level, $rule, $profit, $capital, $year, $asOf, $input, $method);

        return DB::transaction(function () use ($userId, $level, $year, $canton, $method, $rule, $asOf, $profit, $capital, $estimate): SwissTaxInstallmentSchedule {
            $schedule = SwissTaxInstallmentSchedule::query()->where(['tax_year' => $year, 'canton_code' => $canton, 'authority_level' => $level->value, 'vat_method' => $method->value])->first()
                ?? new SwissTaxInstallmentSchedule(['tenant_id' => (string) $this->tenantContext->getTenantId(), 'tax_year' => $year, 'canton_code' => $canton, 'authority_level' => $level, 'vat_method' => $method, 'created_by' => $userId]);

            $schedule->fill([
                'ytd_profit' => Cents::format($profit), 'ytd_capital' => Cents::format($capital),
                'estimated_final_tax_liability' => Cents::format($estimate),
                'compensatory_interest_rate' => $rule->remunerative_rate, 'default_interest_rate' => $rule->default_rate,
                'synced_on' => $asOf->toDateString(),
            ])->save();

            $this->syncInstallments($schedule, $rule, $level, $method, $year, $estimate);

            return $this->recompute($schedule->refresh(), $rule, $asOf);
        });
    }

    /**
     * @param  array{installment_id: string, paid_amount: string, payment_date: string, qr_payload?: string|null}  $input
     */
    public function recordPayment(string $scheduleId, array $input): SwissTaxInstallmentSchedule
    {
        $schedule = $this->find($scheduleId);
        $installment = $schedule->installments->firstWhere('id', $input['installment_id']) ?? throw TaxPaymentRuleViolation::because('INSTALLMENT_NOT_FOUND', [], 404);
        $paid = Cents::from($input['paid_amount']);

        if ($paid <= 0) {
            throw TaxPaymentRuleViolation::because('INSTALLMENT_PAYMENT_INVALID');
        }

        return DB::transaction(function () use ($schedule, $installment, $paid, $input): SwissTaxInstallmentSchedule {
            if (! empty($input['qr_payload'])) {
                $this->attach($installment, (string) $input['qr_payload']);
            }

            $total = Cents::from($installment->paid_amount) + $paid;
            $billed = Cents::from($installment->billed_amount);
            $installment->update(['paid_amount' => Cents::format($total), 'payment_date' => $input['payment_date'], 'status' => $this->status($installment, $billed, $total, $input['payment_date'])]);

            return $this->recompute($schedule->refresh(), $this->ruleOf($schedule), CarbonImmutable::today());
        });
    }

    /**
     * Reads the QR-bill payload of a tax authority invoice and links it to the installment (the billed amount follows the QR amount).
     */
    public function attachQrBill(string $scheduleId, string $installmentId, string $payload): SwissTaxInstallment
    {
        $schedule = $this->find($scheduleId);
        $installment = $schedule->installments->firstWhere('id', $installmentId) ?? throw TaxPaymentRuleViolation::because('INSTALLMENT_NOT_FOUND', [], 404);

        DB::transaction(function () use ($installment, $schedule, $payload): void {
            $this->attach($installment, $payload);
            $this->recompute($schedule->refresh(), $this->ruleOf($schedule), CarbonImmutable::today());
        });

        return $installment->refresh();
    }

    private function attach(SwissTaxInstallment $installment, string $payload): void
    {
        try {
            $bill = $this->qrParser->parsePayload($payload);
        } catch (QrBillParseException $e) {
            throw TaxPaymentRuleViolation::because('QRBILL_INVALID', ['reason' => $e->getMessage()]);
        }

        if (! $bill->valid) {
            throw TaxPaymentRuleViolation::because('QRBILL_INVALID', ['reason' => implode(', ', $bill->errors)]);
        }

        $update = ['qr_bill_payload' => $payload, 'qr_bill_reference' => $bill->reference, 'qr_bill_data' => $bill->toArray()];

        if ($bill->amount !== null && $bill->amount > 0) {
            $update['billed_amount'] = Cents::format(Cents::from($bill->amount));
            $update['status'] = $installment->status === InstallmentStatus::Planned ? InstallmentStatus::Billed : $installment->status;
        }

        $installment->update($update);
    }

    /**
     * @return array{0: int, 1: int} profit and capital in cents
     */
    private function figures(SwissAuthorityLevel $level, array $input, int $year, CarbonImmutable $asOf): array
    {
        if (! $level->isProfitBased()) {
            return [0, 0];
        }

        if (isset($input['ytd_profit'])) {
            return [Cents::from($input['ytd_profit']), Cents::from($input['ytd_capital'] ?? 0)];
        }

        $end = $asOf->year === $year ? $asOf : CarbonImmutable::create($year, 12, 31);
        $statement = $this->ledger->incomeStatement((string) $this->tenantContext->getTenantId(), CarbonImmutable::create($year, 1, 1), $end);

        return [Cents::from($statement['totals']['net_income'] ?? 0), Cents::from($input['ytd_capital'] ?? 0)];
    }

    private function estimate(SwissAuthorityLevel $level, SwissAuthorityRule $rule, int $profit, int $capital, int $year, CarbonImmutable $asOf, array $input, SwissVatMethod $method): int
    {
        if ($level === SwissAuthorityLevel::EstvMwSt) {
            return $this->vatReturns($year)->sum(static fn (SwissVatReturn $return): int => max(0, Cents::from($return->box_500_payable_amount) - Cents::from($return->box_510_credit_amount)));
        }

        if ($level === SwissAuthorityLevel::WithholdingTax) {
            return Cents::from($input['estimated_amount'] ?? 0);
        }

        $projected = $asOf->year === $year && ! isset($input['ytd_profit']) ? (int) round($profit * 365 / max(1, $asOf->dayOfYear)) : $profit;

        return max(0, (int) round(max(0, $projected) * $rule->profit_tax_rate / 100 + $capital * $rule->capital_tax_permille / 1000));
    }

    /**
     * @return Collection<int, SwissVatReturn>
     */
    private function vatReturns(int $year)
    {
        return SwissVatReturn::query()->where('fiscal_year', $year)->orderBy('period_number')->get();
    }

    private function syncInstallments(SwissTaxInstallmentSchedule $schedule, SwissAuthorityRule $rule, SwissAuthorityLevel $level, SwissVatMethod $method, int $year, int $estimate): void
    {
        $dueDates = array_map(fn (string $spec): string => $this->dueDate($spec, $year), (array) $rule->due_dates);
        $existing = $schedule->installments()->get()->keyBy('installment_number');
        $settled = $existing->filter(static fn (SwissTaxInstallment $item): bool => $item->status !== InstallmentStatus::Planned)->sum(static fn (SwissTaxInstallment $item): int => Cents::from($item->billed_amount));
        $planned = count(array_filter(array_keys($dueDates), static fn (int $index): bool => (data_get($existing->get($index + 1), 'status') ?? InstallmentStatus::Planned) === InstallmentStatus::Planned));
        $remaining = max(0, $estimate - $settled);
        $share = $planned > 0 ? intdiv($remaining, $planned) : 0;
        $left = $planned > 0 ? $remaining - $share * ($planned - 1) : 0;
        $returns = $level === SwissAuthorityLevel::EstvMwSt ? $this->vatReturns($year)->keyBy('period_number') : collect();

        foreach ($dueDates as $index => $due) {
            $number = $index + 1;
            $item = $existing->get($number);

            if ($item !== null && $item->status !== InstallmentStatus::Planned) {
                $item->update(['due_date' => $due]);

                continue;
            }

            $billed = $level === SwissAuthorityLevel::EstvMwSt
                ? max(0, Cents::from(data_get($returns->get($number), 'box_500_payable_amount') ?? 0) - Cents::from(data_get($returns->get($number), 'box_510_credit_amount') ?? 0))
                : (--$planned === 0 ? $left : $share);

            if ($item === null) {
                SwissTaxInstallment::create(['tenant_id' => $schedule->tenant_id, 'schedule_id' => $schedule->id, 'installment_number' => $number, 'due_date' => $due, 'billed_amount' => Cents::format($billed), 'status' => InstallmentStatus::Planned]);
            } else {
                $item->update(['due_date' => $due, 'billed_amount' => Cents::format($billed)]);
            }
        }
    }

    /** "+1:03-31" = 31 March of the year after the tax year. */
    private function dueDate(string $spec, int $year): string
    {
        [$offset, $monthDay] = explode(':', $spec);
        [$month, $day] = array_map('intval', explode('-', $monthDay));
        $first = CarbonImmutable::create($year + (int) $offset, $month, 1);

        return $first->day(min($day, $first->daysInMonth))->toDateString();
    }

    private function status(SwissTaxInstallment $installment, int $billed, int $paid, string $paymentDate): InstallmentStatus
    {
        if ($paid >= $billed && $billed > 0) {
            return InstallmentStatus::Paid;
        }

        if ($paid > 0) {
            return InstallmentStatus::PartiallyPaid;
        }

        return CarbonImmutable::parse($installment->due_date)->isPast() ? InstallmentStatus::Overdue : $installment->status;
    }

    private function ruleOf(SwissTaxInstallmentSchedule $schedule): SwissAuthorityRule
    {
        return $this->reference->swissRule($schedule->authority_level->value, (string) $schedule->canton_code, $schedule->vat_method->value, (int) $schedule->tax_year);
    }

    /** Paid advances, balance against the estimate and the interest of every installment as of the given day. */
    private function recompute(SwissTaxInstallmentSchedule $schedule, SwissAuthorityRule $rule, CarbonImmutable $asOf): SwissTaxInstallmentSchedule
    {
        $schedule->load('installments');

        foreach ($schedule->installments as $installment) {
            if ($installment->status === InstallmentStatus::Planned || $installment->status === InstallmentStatus::Billed) {
                $billed = Cents::from($installment->billed_amount);

                if ($billed > 0 && CarbonImmutable::parse($installment->due_date)->lessThan($asOf->startOfDay()) && Cents::from($installment->paid_amount) < $billed) {
                    $installment->update(['status' => InstallmentStatus::Overdue]);
                }
            }
        }

        $rows = $schedule->installments->map(static fn (SwissTaxInstallment $item): array => [
            'due_date' => CarbonImmutable::parse($item->due_date)->toDateString(), 'billed' => Cents::from($item->billed_amount), 'paid' => Cents::from($item->paid_amount),
            'payment_date' => $item->payment_date === null ? null : CarbonImmutable::parse($item->payment_date)->toDateString(),
        ])->values()->all();

        $interest = $this->interest->calculate($rows, $asOf, (float) $rule->remunerative_rate, (float) $rule->default_rate, (int) $rule->day_basis, (int) $rule->grace_days);
        $paid = array_sum(array_column($rows, 'paid'));

        $schedule->update([
            'paid_advances_total' => Cents::format($paid),
            'estimated_balance_delta' => Cents::format(Cents::from($schedule->estimated_final_tax_liability) - $paid),
            'remunerative_interest' => Cents::format($interest['remunerative']),
            'default_interest' => Cents::format($interest['default']),
            'calculated_interest_delta' => Cents::format($interest['remunerative'] - $interest['default']),
        ]);

        return $schedule->refresh()->load('installments');
    }
}
