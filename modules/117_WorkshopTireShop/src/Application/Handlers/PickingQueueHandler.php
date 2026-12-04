<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Modules\WorkshopTireShop\Application\Queries\PickingQueueQuery;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * The picking queue: sets whose picking is requested or prepared, with the appointment they are for, sorted by appointment time (sets without an
 * appointment last, in the order the picking was requested).
 */
final readonly class PickingQueueHandler
{
    public function __construct(private WorkshopBayGateway $bays, private CompanyContext $company, private Clock $clock)
    {
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function handle(PickingQueueQuery $query): array
    {
        $statuses = $query->status !== null
            ? [$query->status]
            : [DepositStatus::PICKING_REQUESTED->value, DepositStatus::PREPARED_FOR_BAY->value];

        $deposits = TireDeposit::query()->with(['vehicle', 'customer'])->whereIn('status', $statuses)->get();
        $bayCodes = [];

        foreach ($this->bays->bays() as $bay) {
            $bayCodes[$bay['id']] = $bay['code'];
        }

        $rows = [];

        foreach ($deposits as $deposit) {
            $order = WorkOrder::query()
                ->where(static fn ($inner) => $inner->where('linked_tire_deposit_id', $deposit->id)->orWhere('id', $deposit->picking_work_order_id))
                ->whereIn('status', ['booked', 'checked_in', 'in_progress'])
                ->orderBy('scheduled_start')
                ->first();

            $appointment = $order?->scheduled_start ?? $deposit->picking_due_at;

            $rows[] = [
                'deposit_id' => (string) $deposit->id, 'deposit_code' => $deposit->deposit_code, 'status' => $deposit->status->value, 'season_type' => $deposit->season_type->value,
                'tire_size' => $deposit->tire_size, 'bin' => $deposit->bin_barcode, 'license_plate' => (string) $deposit->vehicle?->license_plate,
                'customer_name' => $this->company->customerName($deposit->customer), 'picking_requested_at' => $deposit->picking_requested_at?->toIso8601String(),
                'prepared_at' => $deposit->prepared_at?->toIso8601String(),
                'appointment_at' => $appointment?->toIso8601String(),
                'minutes_until_appointment' => $appointment === null ? null : (int) $this->clock->now()->diffInMinutes($appointment, false),
                'work_order' => $order === null ? null : [
                    'id' => (string) $order->id, 'order_number' => $order->order_number, 'status' => $order->status->value, 'bay_id' => $order->bay_id,
                    'bay_code' => $order->bay_id !== null ? ($bayCodes[$order->bay_id] ?? null) : null,
                ],
            ];
        }

        usort($rows, static fn (array $a, array $b): int => [$a['appointment_at'] === null ? 1 : 0, (string) $a['appointment_at'], (string) $a['picking_requested_at']]
            <=> [$b['appointment_at'] === null ? 1 : 0, (string) $b['appointment_at'], (string) $b['picking_requested_at']]);

        return $rows;
    }
}
