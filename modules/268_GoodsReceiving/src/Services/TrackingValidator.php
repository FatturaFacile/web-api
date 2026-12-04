<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Modules\GoodsReceiving\Exceptions\GoodsReceivingException;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Procurement\Support\Decimal;

/**
 * Technical warehouse characteristics of a received line (Mod 053 / Mod 054): the lot of a lot-tracked item, one unit serial number per unit of a
 * serial-tracked item, the expiration date of an item with a shelf life, and a quantity that reconciles with the accepted quantity of the line.
 */
final class TrackingValidator
{
    /**
     * @return array{lot_required: bool, serial_required: bool, expiry_required: bool}
     */
    public static function requirements(?StockItem $item): array
    {
        return [
            'lot_required' => $item !== null && $item->tracking_type === 'lot',
            'serial_required' => $item !== null && $item->tracking_type === 'serial',
            'expiry_required' => $item !== null && $item->shelf_life_days !== null,
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $entries
     * @param  string  $netQuantity  received minus rejected
     *
     * @throws GoodsReceivingException
     */
    public function validate(?StockItem $item, array $entries, string $netQuantity, int $lineNumber): void
    {
        if ($item === null) {
            return;
        }

        $context = ['line' => $lineNumber];
        $requirements = self::requirements($item);

        if (! Decimal::isPositive($netQuantity)) {
            if ($entries !== []) {
                throw GoodsReceivingException::because('tracking_quantity_mismatch', $context);
            }

            return;
        }

        if ($entries === []) {
            foreach (['serial_required' => 'serial_required', 'lot_required' => 'lot_required', 'expiry_required' => 'expiry_required'] as $flag => $code) {
                if ($requirements[$flag]) {
                    throw GoodsReceivingException::because($code, $context);
                }
            }

            return;
        }

        $total = '0';
        $serials = [];

        foreach ($entries as $entry) {
            $quantity = Decimal::of($entry['quantity'] ?? '0', 4);
            $serial = trim((string) ($entry['serial_number'] ?? ''));
            $lot = trim((string) ($entry['lot_number'] ?? ''));

            if ($requirements['serial_required']) {
                if ($serial === '') {
                    throw GoodsReceivingException::because('serial_required', $context);
                }

                if (Decimal::cmp($quantity, '1', 4) !== 0) {
                    throw GoodsReceivingException::because('serial_quantity_must_be_one', $context + ['serial' => $serial]);
                }

                if (isset($serials[$serial])) {
                    throw GoodsReceivingException::because('serial_duplicate', $context + ['serial' => $serial]);
                }

                $serials[$serial] = true;
            }

            if ($requirements['lot_required'] && $lot === '') {
                throw GoodsReceivingException::because('lot_required', $context);
            }

            if ($requirements['expiry_required'] && trim((string) ($entry['expiration_date'] ?? '')) === '') {
                throw GoodsReceivingException::because('expiry_required', $context);
            }

            $total = Decimal::add($total, $quantity, 4);
        }

        if (Decimal::cmp($total, $netQuantity, 4) !== 0) {
            throw GoodsReceivingException::because('tracking_quantity_mismatch', $context + ['expected' => Decimal::of($netQuantity, 4), 'actual' => $total]);
        }

        if ($serials !== []) {
            $known = StockSerialNumber::query()->where('stock_item_id', $item->id)->whereIn('serial_number', array_keys($serials))->value('serial_number');

            if ($known !== null) {
                throw GoodsReceivingException::because('serial_duplicate', $context + ['serial' => (string) $known]);
            }
        }
    }
}
