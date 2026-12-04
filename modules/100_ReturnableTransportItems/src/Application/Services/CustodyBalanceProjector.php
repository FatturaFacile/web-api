<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use Carbon\CarbonInterface;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\MovementType;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageMath;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;

/**
 * Keeps the real-time custody balance of a counterparty and a container type: the quantity out, the serialized units out, the quantity beyond its free days and
 * the demurrage accrued but not billed yet. It is recomputed from the open movements (never incremented), so it cannot drift from the ledger.
 */
final class CustodyBalanceProjector
{
    public function __construct(private readonly DemurrageMath $math) {}

    public function refresh(CounterpartyType $counterpartyType, string $counterpartyId, string $typeId, ?CarbonInterface $asOf = null): RtiCustodyBalance
    {
        $asOf ??= now();
        $open = RtiCustodyMovement::query()
            ->where('counterparty_type', $counterpartyType->value)
            ->where('counterparty_id', $counterpartyId)
            ->where('rti_container_type_id', $typeId)
            ->where('is_fully_closed', false)
            ->where('remaining_open_quantity', '>', 0)
            ->whereIn('movement_type', self::openingTypes())
            ->get();

        $quantity = 0.0;
        $units = 0;
        $overdue = 0.0;
        $accrued = 0.0;
        $lastMovement = null;

        foreach ($open as $movement) {
            $quantity += $movement->remaining_open_quantity;
            $units += $movement->rti_serialized_unit_id !== null ? 1 : 0;
            $held = $this->math->daysHeld($movement->movement_date, $asOf);
            $exempt = $movement->free_days_applied + $movement->grace_days_applied;

            if ($held > $exempt) {
                $overdue += $movement->remaining_open_quantity;
            }

            $accrued += $this->math->amount($movement->remaining_open_quantity, $this->math->billableDays($held, $movement->free_days_applied, $movement->grace_days_applied, $movement->demurrage_billed_days), $movement->daily_demurrage_rate_applied);
            $lastMovement = $lastMovement === null || $movement->movement_date->gt($lastMovement) ? $movement->movement_date : $lastMovement;
        }

        $allocations = RtiMovementAllocation::query()->whereNull('billing_id')->where('rti_container_type_id', $typeId)
            ->whereIn('outbound_movement_id', RtiCustodyMovement::query()->where('counterparty_type', $counterpartyType->value)->where('counterparty_id', $counterpartyId)->select('id'))
            ->with('outbound')
            ->get();

        foreach ($allocations as $allocation) {
            $outbound = $allocation->outbound;
            $accrued += $this->math->amount($allocation->quantity, $this->math->billableDays($allocation->days_held, $outbound->free_days_applied, $outbound->grace_days_applied, $allocation->already_billed_days), $outbound->daily_demurrage_rate_applied);
        }

        $balance = RtiCustodyBalance::query()->firstOrNew([
            'counterparty_type' => $counterpartyType->value,
            'counterparty_id' => $counterpartyId,
            'rti_container_type_id' => $typeId,
        ]);
        $balance->fill([
            'quantity_in_custody' => round($quantity, 3),
            'serialized_units_count' => $units,
            'overdue_quantity' => round($overdue, 3),
            'accrued_unbilled_demurrage' => round($accrued, 2),
            'last_movement_at' => $lastMovement ?? $balance->last_movement_at,
        ])->save();

        return $balance;
    }

    /**
     * The movement types that open a custody (goods that left the house and have to come back).
     *
     * @return list<string>
     */
    public static function openingTypes(): array
    {
        return [MovementType::OutboundToCustomer->value, MovementType::OutboundToSupplier->value, MovementType::PoolAdjustment->value];
    }
}
