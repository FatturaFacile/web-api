<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use DateTimeImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\LeasingStatus;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Services\LeaseFinancialMethodCalculator;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\DebtAndLeasing\Support\Defaults;

/**
 * Lease contracts: CRUD, end date and contract days derived from the terms, implicit rate (TIR) and schedule.
 */
final readonly class LeasingService
{
    private const array FINANCIAL_TERMS = [
        'asset_value', 'initial_down_payment_maxicanone', 'monthly_installments_count', 'periodic_installment_amount', 'final_redemption_buyout_amount',
        'installment_frequency', 'start_date', 'useful_life_months', 'accounting_method', 'currency',
    ];

    public function __construct(
        private LeasingScheduleService $schedules,
        private FinancialActuarialEngine $engine,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, LeasingContractSchedule>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return LeasingContractSchedule::query()
            ->with('lessor:id,company_name,first_name,last_name')
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(isset($filters['accounting_method']), static fn ($query) => $query->where('accounting_method', (string) $filters['accounting_method']))
            ->orderByDesc('start_date')
            ->paginate($perPage);
    }

    public function find(string $id): LeasingContractSchedule
    {
        return LeasingContractSchedule::query()->with('lessor:id,company_name,first_name,last_name')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): LeasingContractSchedule
    {
        $data = Defaults::withoutNulls($data, ['initial_down_payment_maxicanone', 'final_redemption_buyout_amount', 'installment_frequency']);

        return DB::transaction(function () use ($data, $userId): LeasingContractSchedule {
            $lease = new LeasingContractSchedule;
            $lease->fill($this->derive($data + ['status' => LeasingStatus::ACTIVE->value, 'created_by' => $userId]));
            $lease->save();

            return $this->schedules->generate($lease->refresh(), $userId)->load('lessor:id,company_name,first_name,last_name');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): LeasingContractSchedule
    {
        $data = Defaults::withoutNulls($data, ['initial_down_payment_maxicanone', 'final_redemption_buyout_amount', 'installment_frequency']);
        $lease = LeasingContractSchedule::query()->lockForUpdate()->findOrFail($id);
        $touchesTerms = array_intersect(array_keys($data), self::FINANCIAL_TERMS) !== [];
        if ($touchesTerms && $this->schedules->hasPostedRows($lease)) {
            throw DebtLeasingException::because('schedule_locked');
        }

        return DB::transaction(function () use ($lease, $data, $userId): LeasingContractSchedule {
            $lease->fill($this->derive($data + $this->currentTerms($lease)));
            $lease->updated_by = $userId;
            $lease->save();
            if (! $this->schedules->hasPostedRows($lease)) {
                $lease = $this->schedules->generate($lease->refresh(), $userId);
            }

            return $this->find((string) $lease->id);
        });
    }

    /**
     * Exercise of the purchase option or termination.
     */
    public function close(string $id, LeasingStatus $status, ?string $userId): LeasingContractSchedule
    {
        if ($status === LeasingStatus::ACTIVE) {
            throw DebtLeasingException::because('invalid_lease_status');
        }
        $lease = LeasingContractSchedule::query()->findOrFail($id);
        $lease->status = $status;
        $lease->updated_by = $userId;
        $lease->save();

        return $this->find((string) $lease->id);
    }

    public function delete(string $id): void
    {
        $lease = LeasingContractSchedule::query()->findOrFail($id);
        if ($this->schedules->hasPostedRows($lease)) {
            throw DebtLeasingException::because('schedule_locked');
        }
        DB::transaction(function () use ($lease): void {
            AmortizationInstallment::query()->where('owner_type', ScheduleOwnerType::LEASING->value)->where('owner_id', $lease->id)->forceDelete();
            $lease->delete();
        });
    }

    /**
     * @return array<string, mixed>
     */
    private function currentTerms(LeasingContractSchedule $lease): array
    {
        $terms = [];
        foreach (self::FINANCIAL_TERMS as $field) {
            $value = $lease->getAttribute($field);
            $terms[$field] = $value instanceof \BackedEnum ? $value->value : ($value instanceof \DateTimeInterface ? $value->format('Y-m-d') : $value);
        }

        return $terms;
    }

    /**
     * End date (last installment) and total contract days (both ends included) follow from the terms.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function derive(array $data): array
    {
        $frequency = InstallmentFrequency::from((string) $data['installment_frequency']);
        $start = new DateTimeImmutable((string) $data['start_date']);
        $end = $this->engine->addMonthsClamped($start, (int) $data['monthly_installments_count'] * $frequency->monthsPerPeriod())->modify('-1 day');
        $calculator = new LeaseFinancialMethodCalculator($this->engine);

        $data['end_date'] = $end->format('Y-m-d');
        $data['total_contract_days'] = $calculator->totalContractDays($start, $end);

        return $data;
    }
}
