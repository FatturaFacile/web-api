<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Illuminate\Database\Eloquent\Collection;
use Modules\WorkshopTireShop\Application\Queries\VehicleOverviewQuery;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Application\Services\VehicleService;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Domain\Strategies\RegulatoryStrategyResolver;
use Modules\WorkshopTireShop\Models\ServiceHistoryEntry;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Vehicle 360: the vehicle with its inspection countdown and rule indicator, the active deposits, the open work orders and the latest service book entries.
 */
final readonly class VehicleOverviewHandler
{
    /** Days left at or below which the inspection is "critical" and "warning" (the smallest and the largest reminder window). */
    private const int CriticalDays = 15;

    private const int WarningDays = 60;

    public function __construct(
        private VehicleService $vehicles,
        private RegulatoryStrategyResolver $resolver,
        private CompanyContext $company,
        private Clock $clock,
    ) {
    }

    /**
     * @return array{vehicle: Vehicle, inspection: array<string, mixed>, active_deposits: Collection<int, TireDeposit>, open_work_orders: Collection<int, WorkOrder>, service_history: Collection<int, ServiceHistoryEntry>}
     */
    public function handle(VehicleOverviewQuery $query): array
    {
        $vehicle = $this->vehicles->find($query->vehicleId);

        return [
            'vehicle' => $vehicle,
            'inspection' => $this->inspection($vehicle),
            'active_deposits' => TireDeposit::query()->where('vehicle_id', $vehicle->id)->whereIn('status', DepositStatus::occupyingValues())->orderByDesc('checked_in_at')->get(),
            'open_work_orders' => WorkOrder::query()->where('vehicle_id', $vehicle->id)
                ->whereNotIn('status', [WorkOrderStatus::INVOICED->value, WorkOrderStatus::CANCELLED->value])->orderBy('scheduled_start')->get(),
            'service_history' => ServiceHistoryEntry::query()->where('vehicle_id', $vehicle->id)->orderByDesc('entry_date')->orderByDesc('created_at')->limit($query->historyLimit)->get(),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function inspection(Vehicle $vehicle): array
    {
        $strategy = $this->resolver->forInspection($vehicle->country_code->value, $this->company->country());
        $due = $this->vehicles->inspectionDue($vehicle);
        $days = $due === null ? null : (int) $this->clock->today()->diffInDays($due, false);
        $rule = (array) config('workshop_tire_shop.inspection.'.$vehicle->country_code->value.'.'.$vehicle->vehicle_class->value, []);

        return [
            'due_date' => $due?->toDateString(),
            'days_left' => $days,
            'status' => match (true) {
                $days === null => 'unknown',
                $days < 0 => 'overdue',
                $days <= self::CriticalDays => 'critical',
                $days <= self::WarningDays => 'warning',
                default => 'ok',
            },
            'country_code' => $vehicle->country_code->value,
            'rule_code' => $strategy->inspectionRuleCode($vehicle->vehicle_class),
            'rule_label_key' => $strategy->inspectionRuleLabelKey($vehicle->vehicle_class),
            'first_years' => $rule['first_years'] ?? null,
            'then_years' => $rule['then_years'] ?? [],
        ];
    }
}
