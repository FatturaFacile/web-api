<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Models\CampaignRun;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * The counters of the vertical's home page.
 */
final readonly class TireShopDashboard
{
    public function __construct(private Clock $clock)
    {
    }

    /**
     * @return array<string, mixed>
     */
    public function summary(): array
    {
        $today = $this->clock->today();
        $open = array_map(static fn (WorkOrderStatus $status): string => $status->value, array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => $status->isEditable()));
        $lastRun = CampaignRun::query()->orderByDesc('started_at')->first();

        return [
            'vehicles' => Vehicle::query()->count(),
            'inspections_due_30_days' => Vehicle::query()->whereDate('next_inspection_due_date', '>=', $today->toDateString())->whereDate('next_inspection_due_date', '<=', $today->addDays(30)->toDateString())->count(),
            'inspections_overdue' => Vehicle::query()->whereDate('next_inspection_due_date', '<', $today->toDateString())->count(),
            'deposits_in_warehouse' => TireDeposit::query()->whereIn('status', DepositStatus::occupyingValues())->count(),
            'picking_queue' => TireDeposit::query()->whereIn('status', [DepositStatus::PICKING_REQUESTED->value, DepositStatus::PREPARED_FOR_BAY->value])->count(),
            'open_work_orders' => WorkOrder::query()->whereIn('status', $open)->count(),
            'appointments_today' => WorkOrder::query()->whereIn('status', WorkOrderStatus::holdingValues())->whereDate('scheduled_start', $today->toDateString())->count(),
            'to_invoice' => WorkOrder::query()->where('status', WorkOrderStatus::COMPLETED->value)->count(),
            'last_campaign_run' => $lastRun === null ? null : [
                'id' => (string) $lastRun->id, 'run_date' => $lastRun->run_date->toDateString(), 'dispatched' => $lastRun->dispatched_count, 'failed' => $lastRun->failed_count,
            ],
        ];
    }
}
