<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Facades\DB;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Models\PickingCartSlot;
use Modules\Wms\Picking\Enums\CartStatus;

/**
 * Picking carts and their compartments: every cart gets one scannable slot per compartment, with codes and barcodes
 * derived from the cart's own (CART-01-03, barcode PREFIX-03).
 */
final class PickingCartService
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $tenantId, array $data): PickingCart
    {
        return DB::transaction(function () use ($tenantId, $data): PickingCart {
            $cart = PickingCart::create([
                ...$data,
                'tenant_id' => $tenantId,
                'barcode' => $data['barcode'] ?? $data['code'],
                'status' => $data['status'] ?? CartStatus::Available->value,
            ]);
            $this->syncSlots($cart);

            return $cart->refresh()->load('slots');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(PickingCart $cart, array $data): PickingCart
    {
        return DB::transaction(function () use ($cart, $data): PickingCart {
            $locked = PickingCart::query()->whereKey($cart->id)->lockForUpdate()->firstOrFail();
            $changesSlots = (isset($data['slot_count']) && (int) $data['slot_count'] !== $locked->slot_count) || isset($data['code']) || isset($data['barcode']);

            if (($changesSlots || (isset($data['status']) && $data['status'] === CartStatus::Maintenance->value)) && $locked->status === CartStatus::InUse->value) {
                throw new BusinessRuleException(__('wms_picking.errors.cart_in_use'));
            }

            if (isset($data['status']) && $data['status'] === CartStatus::InUse->value && $locked->status !== CartStatus::InUse->value) {
                throw new BusinessRuleException(__('wms_picking.errors.cart_status_managed'));
            }

            $locked->update($data);

            if ($changesSlots) {
                $this->syncSlots($locked->refresh());
            }

            return $locked->refresh()->load('slots');
        });
    }

    public function delete(PickingCart $cart): void
    {
        DB::transaction(function () use ($cart): void {
            $locked = PickingCart::query()->whereKey($cart->id)->lockForUpdate()->firstOrFail();

            if ($locked->status === CartStatus::InUse->value) {
                throw new BusinessRuleException(__('wms_picking.errors.cart_in_use'));
            }

            PickingCartSlot::query()->where('picking_cart_id', $locked->id)->forceDelete();
            $locked->delete();
        });
    }

    /**
     * Brings the compartments in line with the slot count, code and barcode of the cart.
     */
    private function syncSlots(PickingCart $cart): void
    {
        $existing = PickingCartSlot::query()->where('picking_cart_id', $cart->id)->get()->keyBy('slot_number');

        foreach ($existing as $number => $slot) {
            if ($number > $cart->slot_count) {
                $slot->forceDelete();
            }
        }

        for ($number = 1; $number <= $cart->slot_count; $number++) {
            $suffix = str_pad((string) $number, 2, '0', STR_PAD_LEFT);
            $values = ['slot_code' => $cart->code.'-'.$suffix, 'barcode' => $cart->barcode.'-'.$suffix];
            $slot = $existing->get($number);

            $slot === null
                ? PickingCartSlot::create(['tenant_id' => $cart->tenant_id, 'picking_cart_id' => $cart->id, 'slot_number' => $number] + $values)
                : $slot->update($values);
        }
    }
}
