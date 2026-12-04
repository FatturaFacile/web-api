<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Modules\WorkshopTireShop\Application\Queries\PlannerQuery;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Application\Services\TireReadinessService;
use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Models\BayProfile;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * The planner: every bay of the workshop module with its vertical profile (type, capacity, colour) and the work orders booked on it in the date range,
 * plus the work orders that have no bay yet.
 */
final readonly class PlannerHandler
{
    public function __construct(private WorkshopBayGateway $bays, private CompanyContext $company, private TireReadinessService $readiness)
    {
    }

    /**
     * @return array{from: string, to: string, bays: list<array<string, mixed>>, unscheduled: list<array<string, mixed>>}
     */
    public function handle(PlannerQuery $query): array
    {
        $profiles = BayProfile::query()->get()->keyBy('bay_id');
        $orders = WorkOrder::query()->with(['vehicle', 'customer'])
            ->whereNotNull('bay_id')
            ->whereNotIn('status', [WorkOrderStatus::CANCELLED->value, WorkOrderStatus::DRAFT->value])
            ->where('scheduled_start', '<', $query->to)
            ->where('scheduled_end', '>', $query->from)
            ->orderBy('scheduled_start')
            ->get()
            ->groupBy('bay_id');

        $bays = [];

        foreach ($this->bays->bays() as $bay) {
            $profile = $profiles->get($bay['id']);
            $type = $profile?->bay_type ?? BayType::MECHANIC;

            if ($query->bayType !== null && $type->value !== $query->bayType) {
                continue;
            }

            $bays[] = $bay + [
                'bay_type' => $type->value, 'capacity' => (int) ($profile?->capacity ?? 1), 'color' => $profile?->color, 'sort_order' => (int) ($profile?->sort_order ?? 0),
                'bookings' => ($orders->get($bay['id']) ?? collect())->map(fn (WorkOrder $order): array => $this->booking($order))->values()->all(),
            ];
        }

        usort($bays, static fn (array $a, array $b): int => [$a['sort_order'], $a['code']] <=> [$b['sort_order'], $b['code']]);

        $unscheduled = WorkOrder::query()->with(['vehicle', 'customer'])->whereNull('bay_id')
            ->whereIn('status', [WorkOrderStatus::DRAFT->value, WorkOrderStatus::BOOKED->value])->orderBy('created_at')->get()
            ->map(fn (WorkOrder $order): array => $this->booking($order))->all();

        return ['from' => $query->from->toIso8601String(), 'to' => $query->to->toIso8601String(), 'bays' => $bays, 'unscheduled' => $unscheduled];
    }

    /**
     * @return array<string, mixed>
     */
    private function booking(WorkOrder $order): array
    {
        return [
            'id' => (string) $order->id, 'order_number' => $order->order_number, 'status' => $order->status->value, 'service_kind' => $order->service_kind->value,
            'scheduled_start' => $order->scheduled_start?->toIso8601String(), 'scheduled_end' => $order->scheduled_end?->toIso8601String(),
            'license_plate' => (string) $order->vehicle?->license_plate, 'vehicle_label' => trim(($order->vehicle?->make ?? '').' '.($order->vehicle?->model ?? '')),
            'customer_name' => $this->company->customerName($order->customer), 'courtesy_car_vehicle_id' => $order->courtesy_car_vehicle_id,
            'tire_readiness' => $order->service_kind === BayType::TIRE_CHANGE ? $this->readiness->describe($this->readiness->depositFor($order)) : null,
        ];
    }
}
