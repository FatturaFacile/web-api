<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Application\Commands\ManageCryoTankSemenInventoryCommand;
use Modules\EquineVertical\Domain\Enums\CryoAction;
use Modules\EquineVertical\Domain\Enums\ShipmentStatus;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Models\CryoStraw;
use Modules\EquineVertical\Models\SemenShipment;

/**
 * Cryo tank inventory (tank, canister, goblet colour, stallion batch) and the semen shipments. Invariant: reserved straws never exceed the available ones.
 */
final class CryoHandler
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @throws EquineException straw_not_found, location_required, invalid_quantity, insufficient_straws, quantity_below_reserved
     */
    public function manage(ManageCryoTankSemenInventoryCommand $command): CryoStraw
    {
        $action = CryoAction::from($command->action);

        return DB::transaction(function () use ($command, $action): CryoStraw {
            if ($action === CryoAction::ADD) {
                return $this->add($command);
            }

            $straw = $this->lock($command->strawId);

            match ($action) {
                CryoAction::ADJUST => $this->adjust($straw, $command->quantity),
                CryoAction::RESERVE => $this->reserve($straw, $command->quantity),
                CryoAction::RELEASE => $this->release($straw, $command->quantity),
                CryoAction::CONSUME => $this->consume($straw, $command->quantity),
            };

            return $straw->refresh();
        });
    }

    /**
     * Dispatches straws to a recipient (cooled semen included): the straws leave the tank.
     *
     * @param  array{straw_id: string, quantity: int, recipient_name: string, carrier?: string|null, tracking_code?: string|null, dispatched_at?: string|null, cooled?: bool}  $data
     *
     * @throws EquineException straw_not_found, invalid_quantity, insufficient_straws
     */
    public function ship(array $data): SemenShipment
    {
        return DB::transaction(function () use ($data): SemenShipment {
            $straw = $this->lock($data['straw_id']);
            $this->consume($straw, (int) $data['quantity']);

            return SemenShipment::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'straw_id' => (string) $straw->id,
                'quantity' => (int) $data['quantity'],
                'recipient_name' => $data['recipient_name'],
                'carrier' => $data['carrier'] ?? null,
                'tracking_code' => $data['tracking_code'] ?? null,
                'cooled' => (bool) ($data['cooled'] ?? false),
                'status' => ShipmentStatus::DISPATCHED->value,
                'dispatched_at' => $data['dispatched_at'] ?? now(),
            ])->refresh();
        });
    }

    /**
     * @throws EquineException shipment_not_found
     */
    public function updateShipmentStatus(string $shipmentId, ShipmentStatus $status): SemenShipment
    {
        $shipment = SemenShipment::query()->find($shipmentId) ?? throw EquineException::because('shipment_not_found', [], 404);
        $shipment->update(['status' => $status->value]);

        return $shipment->refresh();
    }

    private function add(ManageCryoTankSemenInventoryCommand $command): CryoStraw
    {
        $location = $command->location;

        foreach (['tank_code', 'canister_number', 'goblet_color_code', 'stallion_name', 'batch_code'] as $field) {
            if (empty($location[$field])) {
                throw EquineException::because('location_required', ['field' => $field]);
            }
        }

        if ($command->quantity <= 0) {
            throw EquineException::because('invalid_quantity');
        }

        $existing = CryoStraw::query()
            ->where('tank_code', $location['tank_code'])->where('canister_number', $location['canister_number'])->where('goblet_color_code', $location['goblet_color_code'])
            ->where('stallion_name', $location['stallion_name'])->where('batch_code', $location['batch_code'])
            ->lockForUpdate()->first();

        if ($existing !== null) {
            $existing->update(['straws_available' => $existing->straws_available + $command->quantity]);

            return $existing->refresh();
        }

        return CryoStraw::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'tank_code' => $location['tank_code'],
            'canister_number' => (string) $location['canister_number'],
            'goblet_color_code' => $location['goblet_color_code'],
            'stallion_name' => $location['stallion_name'],
            'stallion_ueln' => $location['stallion_ueln'] ?? null,
            'batch_code' => $location['batch_code'],
            'straws_available' => $command->quantity,
            'straws_reserved' => 0,
        ])->refresh();
    }

    private function lock(?string $strawId): CryoStraw
    {
        return $strawId === null
            ? throw EquineException::because('straw_not_found', [], 404)
            : (CryoStraw::query()->whereKey($strawId)->lockForUpdate()->first() ?? throw EquineException::because('straw_not_found', [], 404));
    }

    private function adjust(CryoStraw $straw, int $quantity): void
    {
        if ($quantity < 0) {
            throw EquineException::because('invalid_quantity');
        }

        if ($quantity < $straw->straws_reserved) {
            throw EquineException::because('quantity_below_reserved', ['reserved' => $straw->straws_reserved]);
        }

        $straw->update(['straws_available' => $quantity]);
    }

    private function reserve(CryoStraw $straw, int $quantity): void
    {
        if ($quantity <= 0) {
            throw EquineException::because('invalid_quantity');
        }

        if ($quantity > $straw->straws_available - $straw->straws_reserved) {
            throw EquineException::because('insufficient_straws', ['free' => $straw->straws_available - $straw->straws_reserved]);
        }

        $straw->update(['straws_reserved' => $straw->straws_reserved + $quantity]);
    }

    private function release(CryoStraw $straw, int $quantity): void
    {
        if ($quantity <= 0 || $quantity > $straw->straws_reserved) {
            throw EquineException::because('invalid_quantity');
        }

        $straw->update(['straws_reserved' => $straw->straws_reserved - $quantity]);
    }

    private function consume(CryoStraw $straw, int $quantity): void
    {
        if ($quantity <= 0) {
            throw EquineException::because('invalid_quantity');
        }

        if ($quantity > $straw->straws_available) {
            throw EquineException::because('insufficient_straws', ['free' => $straw->straws_available]);
        }

        // Free straws go first; only the rest comes out of the reservation, so reserved never exceeds available.
        $fromReserved = max(0, $quantity - ($straw->straws_available - $straw->straws_reserved));

        $straw->update([
            'straws_available' => $straw->straws_available - $quantity,
            'straws_reserved' => $straw->straws_reserved - $fromReserved,
        ]);
    }

    /**
     * Takes one straw out of the tank for an insemination.
     *
     * @throws EquineException straw_not_found, insufficient_straws
     */
    public function useForInsemination(string $strawId): CryoStraw
    {
        $straw = $this->lock($strawId);
        $this->consume($straw, 1);

        return $straw->refresh();
    }
}
