<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Application\Commands\RequestTirePickingCommand;
use Modules\WorkshopTireShop\Application\Handlers\RequestTirePickingHandler;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Online booking readiness: when a tire change is booked for a vehicle that has a set in the hotel, the picking of the set is requested for the
 * appointment, so the set is on the bay when the customer arrives. The readiness block tells the customer and the planner where the set stands.
 */
final readonly class TireReadinessService
{
    public function __construct(private RequestTirePickingHandler $picking)
    {
    }

    /**
     * The set of the work order: the linked one, otherwise the latest set of the vehicle that is still in the warehouse.
     */
    public function depositFor(WorkOrder $order): ?TireDeposit
    {
        if ($order->linked_tire_deposit_id !== null) {
            return TireDeposit::query()->find($order->linked_tire_deposit_id);
        }

        return $this->activeDepositOf($order->vehicle_id);
    }

    public function activeDepositOf(string $vehicleId): ?TireDeposit
    {
        return TireDeposit::query()
            ->where('vehicle_id', $vehicleId)
            ->whereIn('status', DepositStatus::occupyingValues())
            ->orderByDesc('checked_in_at')
            ->first();
    }

    /**
     * Links the set to the work order and requests its picking for the appointment when it is still on the rack.
     *
     * @return array<string, mixed> the readiness block
     */
    public function ensurePicking(WorkOrder $order): array
    {
        $deposit = $this->depositFor($order);

        if ($deposit === null) {
            return $this->describe(null);
        }

        if ($order->linked_tire_deposit_id === null) {
            $order->linked_tire_deposit_id = (string) $deposit->id;
            $order->save();
        }

        $triggered = false;

        if ($deposit->status === DepositStatus::CHECKED_IN) {
            $deposit = $this->picking->handle(new RequestTirePickingCommand(
                (string) $deposit->id,
                (string) $order->id,
                $order->scheduled_start !== null ? CarbonImmutable::instance($order->scheduled_start) : null,
            ));
            $triggered = true;
        }

        return $this->describe($deposit, $triggered);
    }

    /**
     * @return array<string, mixed>
     */
    public function describe(?TireDeposit $deposit, bool $pickingTriggered = false): array
    {
        if ($deposit === null) {
            return [
                'has_deposit' => false, 'deposit_id' => null, 'deposit_code' => null, 'season_type' => null, 'status' => null, 'ready' => false,
                'picking_requested' => false, 'picking_triggered' => false, 'bin' => null, 'picking_due_at' => null,
            ];
        }

        return [
            'has_deposit' => true,
            'deposit_id' => (string) $deposit->id,
            'deposit_code' => $deposit->deposit_code,
            'season_type' => $deposit->season_type->value,
            'status' => $deposit->status->value,
            'ready' => $deposit->status === DepositStatus::PREPARED_FOR_BAY,
            'picking_requested' => in_array($deposit->status, [DepositStatus::PICKING_REQUESTED, DepositStatus::PREPARED_FOR_BAY], true),
            'picking_triggered' => $pickingTriggered,
            'bin' => $deposit->bin_barcode,
            'picking_due_at' => $deposit->picking_due_at?->toIso8601String(),
        ];
    }
}
