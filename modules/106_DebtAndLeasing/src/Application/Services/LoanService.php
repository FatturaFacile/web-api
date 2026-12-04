<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use DateTimeImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\LoanStatus;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Support\Defaults;

/**
 * Loans and mortgages: CRUD with the derived fields, the legal rules of the jurisdiction and the schedule generation.
 */
final readonly class LoanService
{
    /** Terms that shape the schedule: frozen once an installment is posted. */
    private const array FINANCIAL_TERMS = [
        'loan_type', 'mortgage_rank', 'principal_amount', 'disbursement_date', 'first_installment_date', 'duration_months', 'installment_frequency',
        'interest_type', 'base_rate_percent', 'spread_bps', 'floor_rate_percent', 'cap_rate_percent', 'saron_lookback_days', 'saron_observation_shift',
        'amortization_method', 'amortization_mode', 'amortizing_amount', 'amortization_months', 'day_count_convention', 'ancillary_fees_per_installment',
        'upfront_costs', 'currency',
    ];

    public function __construct(
        private LoanScheduleService $schedules,
        private FinancialActuarialEngine $engine,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, FinancialLoanOrMortgage>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return FinancialLoanOrMortgage::query()
            ->with('bank:id,company_name,first_name,last_name')
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(isset($filters['loan_type']), static fn ($query) => $query->where('loan_type', (string) $filters['loan_type']))
            ->when(isset($filters['bank_partner_id']), static fn ($query) => $query->where('bank_partner_id', (string) $filters['bank_partner_id']))
            ->when(isset($filters['search']), static fn ($query) => $query->where(static function ($inner) use ($filters): void {
                $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                $inner->whereRaw('LOWER(code) LIKE ?', [$needle])->orWhereRaw('LOWER(COALESCE(contract_number, \'\')) LIKE ?', [$needle]);
            }))
            ->orderByDesc('disbursement_date')
            ->paginate($perPage);
    }

    public function find(string $id): FinancialLoanOrMortgage
    {
        return FinancialLoanOrMortgage::query()->with('bank:id,company_name,first_name,last_name')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): FinancialLoanOrMortgage
    {
        $data = Defaults::withoutNulls($data, ['base_rate_percent', 'spread_bps', 'saron_lookback_days', 'saron_observation_shift', 'ancillary_fees_per_installment', 'upfront_costs', 'early_settlement_penalty_percent', 'mortgage_rank', 'amortization_mode']);

        return DB::transaction(function () use ($data, $userId): FinancialLoanOrMortgage {
            $loan = new FinancialLoanOrMortgage;
            $loan->fill($this->derive($data + ['status' => LoanStatus::DRAFT->value, 'created_by' => $userId]));
            $loan->residual_principal = (string) $loan->principal_amount;
            $loan->save();

            return $this->schedules->generate($loan->refresh(), $userId)->load('bank:id,company_name,first_name,last_name');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): FinancialLoanOrMortgage
    {
        $data = Defaults::withoutNulls($data, ['base_rate_percent', 'spread_bps', 'saron_lookback_days', 'saron_observation_shift', 'ancillary_fees_per_installment', 'upfront_costs', 'early_settlement_penalty_percent', 'mortgage_rank', 'amortization_mode']);
        $loan = FinancialLoanOrMortgage::query()->lockForUpdate()->findOrFail($id);
        if (in_array($loan->status, [LoanStatus::EARLY_SETTLED, LoanStatus::CLOSED], true)) {
            throw DebtLeasingException::because('loan_closed');
        }
        $touchesTerms = array_intersect(array_keys($data), self::FINANCIAL_TERMS) !== [];
        if ($touchesTerms && $this->hasLockedRows($loan)) {
            throw DebtLeasingException::because('loan_terms_locked');
        }

        return DB::transaction(function () use ($loan, $data, $userId): FinancialLoanOrMortgage {
            $merged = $this->derive($data + $this->currentTerms($loan));
            $loan->fill($merged);
            $loan->updated_by = $userId;
            if (! $this->hasLockedRows($loan)) {
                $loan->residual_principal = (string) $loan->principal_amount;
            }
            $loan->save();

            return $this->schedules->generate($loan->refresh(), $userId)->load('bank:id,company_name,first_name,last_name');
        });
    }

    /**
     * Draft to active: the plan must exist and satisfy the rules of the jurisdiction.
     */
    public function activate(string $id, ?string $userId): FinancialLoanOrMortgage
    {
        $loan = FinancialLoanOrMortgage::query()->lockForUpdate()->findOrFail($id);
        if ($loan->status !== LoanStatus::DRAFT) {
            throw DebtLeasingException::because('loan_not_draft');
        }
        $this->schedules->assertValid($loan);
        if ($loan->schedule_generated_at === null || ! $loan->installments()->exists()) {
            throw DebtLeasingException::because('schedule_missing');
        }
        $loan->status = LoanStatus::ACTIVE;
        $loan->updated_by = $userId;
        $loan->save();

        return $this->find((string) $loan->id);
    }

    public function delete(string $id): void
    {
        $loan = FinancialLoanOrMortgage::query()->findOrFail($id);
        if ($loan->status !== LoanStatus::DRAFT) {
            throw DebtLeasingException::because('loan_not_draft');
        }
        DB::transaction(function () use ($loan): void {
            AmortizationInstallment::query()->where('owner_type', ScheduleOwnerType::LOAN->value)->where('owner_id', $loan->id)->forceDelete();
            $loan->delete();
        });
    }

    private function hasLockedRows(FinancialLoanOrMortgage $loan): bool
    {
        return $loan->installments()->whereIn('payment_status', ['posted_to_ledger', 'paid'])->exists();
    }

    /**
     * @return array<string, mixed>
     */
    private function currentTerms(FinancialLoanOrMortgage $loan): array
    {
        $terms = [];
        foreach (self::FINANCIAL_TERMS as $field) {
            $value = $loan->getAttribute($field);
            $terms[$field] = $value instanceof \BackedEnum ? $value->value : ($value instanceof \DateTimeInterface ? $value->format('Y-m-d') : $value);
        }

        return $terms;
    }

    /**
     * Jurisdiction and maturity date follow from the terms.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function derive(array $data): array
    {
        $type = LoanType::from((string) $data['loan_type']);
        $frequency = InstallmentFrequency::from((string) $data['installment_frequency']);
        $months = $frequency->monthsPerPeriod();
        $installments = max(1, intdiv((int) $data['duration_months'], $months));
        $anchor = new DateTimeImmutable((string) $data['first_installment_date']);

        $data['jurisdiction'] = $type->jurisdiction()->value;
        $data['maturity_date'] = $this->engine->addMonthsClamped($anchor, ($installments - 1) * $months)->format('Y-m-d');

        return $data;
    }
}
