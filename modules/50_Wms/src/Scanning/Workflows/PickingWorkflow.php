<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Services\WarehouseTerminalService;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Picking\Enums\ShortReason;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Services\ScanDecoder;
use Modules\Wms\Scanning\Services\ScanResolver;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * Guided picking, two scans per stop: the source bin first (a wrong bin is refused at once), then the item, whose SKU, lot,
 * expiry and serial are checked against the line (FEFO breaches warn). A line closed with less than asked needs a reason.
 */
final class PickingWorkflow extends AbstractWorkflow
{
    public function __construct(
        ScanDecoder $decoder,
        ScanResolver $resolver,
        private readonly WarehouseTerminalService $terminal,
    ) {
        parent::__construct($decoder, $resolver);
    }

    public function verify(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        return $this->verified(function () use ($payload, $scan, $resolution): ScanOutcome {
            $line = $this->line($payload);

            if ((string) ($payload['step'] ?? 'bin') === 'bin') {
                $this->assertBin($line, $scan, $resolution);

                return new ScanOutcome(ScanFeedback::success('bin_verified', 'item', ['code' => (string) $line->bin?->code]), ['bin_verified' => true]);
            }

            return $this->verifyItem($payload, $line, $scan, $resolution);
        });
    }

    public function commit(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        $line = $this->line($payload);
        [$scan, $resolution] = $this->read((string) ($payload['scan'] ?? ''));
        [$binScan, $binResolution] = $this->read((string) ($payload['bin_code'] ?? ''));
        $this->assertBin($line, $binScan, $binResolution);
        $warnings = $this->assertItem($line, $scan, $resolution);

        $quantity = Quantity::of((string) ($payload['quantity'] ?? $this->quantity($payload, $scan)));
        $toPick = Quantity::of((string) $line->quantity_to_pick);

        if (! Quantity::isPositive($quantity) && empty($payload['short_reason'])) {
            throw ScanRuleViolation::because('quantity_invalid');
        }

        if (Quantity::compare($quantity, $toPick) > 0) {
            throw ScanRuleViolation::because('over_pick', ['quantity' => $quantity, 'remaining' => $toPick]);
        }

        $reason = $payload['short_reason'] ?? null;

        if (Quantity::compare($quantity, $toPick) < 0 && ($reason === null || ! in_array($reason, ShortReason::values(), true))) {
            throw ScanRuleViolation::because('short_reason_required', ['quantity' => $quantity, 'remaining' => $toPick]);
        }

        $result = $this->terminal->pick($this->tenantId(), $userId, array_filter([
            'device_id' => $deviceUid,
            'client_scan_id' => (string) ($payload['client_event_uuid'] ?? $line->id),
            'pick_line_id' => (string) $line->id,
            'item_code' => (string) $line->item?->sku,
            'bin_code' => (string) $line->bin?->barcode,
            'quantity' => $quantity,
            'lot_number' => $resolution['lot']['lot_number'] ?? null,
            'destination_bin_code' => $payload['destination_bin_code'] ?? null,
        ], static fn (mixed $value): bool => $value !== null));

        $short = Quantity::compare($quantity, $toPick) < 0;
        $outcome = $this->passed($short ? 'pick_short' : 'pick_done', $warnings, 'next_line', ['quantity' => $quantity], [
            'pick_line_id' => (string) $line->id,
            'status' => $result['status'] ?? null,
            'quantity_picked' => $result['quantity_picked'] ?? $quantity,
            'short_reason' => $short ? $reason : null,
        ]);

        return $short && $outcome->feedback->signal->value === 'success'
            ? new ScanOutcome(ScanFeedback::warning('pick_short', 'next_line', ['quantity' => $quantity], $outcome->data), $outcome->data)
            : $outcome;
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     */
    private function verifyItem(array $payload, StockPickLine $line, DecodedScan $scan, array $resolution): ScanOutcome
    {
        $warnings = $this->assertItem($line, $scan, $resolution);
        $quantity = Quantity::of($this->quantity($payload, $scan));
        $scanned = Quantity::of((string) ($payload['scanned_quantity'] ?? '0'));
        $toPick = Quantity::of((string) $line->quantity_to_pick);
        $total = Quantity::add($scanned, $quantity);

        if (Quantity::compare($total, $toPick) > 0) {
            throw ScanRuleViolation::because('over_pick', ['quantity' => $total, 'remaining' => $toPick]);
        }

        $complete = Quantity::compare($total, $toPick) === 0;

        return $this->passed($complete ? 'line_complete' : 'item_verified', $warnings, $complete ? 'confirm' : 'item', ['scanned' => $total, 'total' => $toPick], [
            'item_verified' => true,
            'scanned_quantity' => $total,
            'quantity_to_pick' => $toPick,
            'remaining' => Quantity::of(Quantity::sub($toPick, $total)),
            'lot' => $resolution['lot'],
            'expiry' => $resolution['expiry'],
        ]);
    }

    /**
     * @param  array<string, mixed>  $payload
     *
     * @throws ScanRuleViolation
     */
    private function line(array $payload): StockPickLine
    {
        $line = StockPickLine::query()->with(['bin', 'item', 'lot'])->find((string) ($payload['pick_line_id'] ?? ''));

        if ($line === null) {
            throw ScanRuleViolation::because('unknown_pick_line');
        }

        if ($line->status !== 'pending') {
            throw ScanRuleViolation::because('line_closed');
        }

        return $line;
    }

    /**
     * @param  array<string, mixed>  $resolution
     *
     * @throws ScanRuleViolation
     */
    private function assertBin(StockPickLine $line, DecodedScan $scan, array $resolution): void
    {
        $bin = $resolution['bin'] ?? null;

        if ($bin === null || (string) $bin['id'] !== (string) $line->warehouse_bin_id) {
            throw ScanRuleViolation::because('wrong_bin', ['code' => (string) ($bin['code'] ?? $scan->normalized)], ['expected_bin' => ['id' => (string) $line->warehouse_bin_id, 'code' => $line->bin?->code]], 'bin');
        }
    }

    /**
     * Item, lot, expiry, serial and FEFO checks of an item scan against the pick line. Returns the warnings.
     *
     * @param  array<string, mixed>  $resolution
     * @return list<string>
     *
     * @throws ScanRuleViolation
     */
    private function assertItem(StockPickLine $line, DecodedScan $scan, array $resolution): array
    {
        $warnings = $this->assertItemUsable($resolution);

        if ((string) $resolution['item']['id'] !== (string) $line->stock_item_id) {
            throw ScanRuleViolation::because('wrong_item', ['sku' => (string) $line->item?->sku], ['expected_sku' => $line->item?->sku], 'item');
        }

        $lot = $resolution['lot'];

        if ($line->lot_id !== null) {
            if ($lot === null) {
                throw ScanRuleViolation::because('lot_required', ['sku' => (string) $line->item?->sku], [], 'item');
            }

            if ((string) ($lot['id'] ?? '') !== (string) $line->lot_id) {
                throw ScanRuleViolation::because('wrong_lot', ['lot' => (string) $line->lot?->lot_number], ['expected_lot' => $line->lot?->lot_number], 'item');
            }
        } elseif ($lot !== null && ($lot['exists'] ?? false) && $this->violatesFefo($line, (string) $lot['id'])) {
            $warnings[] = 'fefo_violation';
        }

        if ($resolution['item']['tracking_type'] === 'serial') {
            $serial = $resolution['serial'];

            if ($serial === null || $serial['status'] !== 'in_stock' || (string) $serial['warehouse_bin_id'] !== (string) $line->warehouse_bin_id) {
                throw ScanRuleViolation::because('serial_unavailable', ['serial' => (string) ($serial['serial_number'] ?? $scan->attribute('serial') ?? $scan->normalized)], [], 'item');
            }
        }

        return array_values(array_unique($warnings));
    }

    /**
     * Whether a lot with an earlier expiry still holds stock in the bin of the line.
     */
    private function violatesFefo(StockPickLine $line, string $scannedLotId): bool
    {
        $scanned = StockLot::query()->find($scannedLotId);

        if ($scanned?->expiration_date === null) {
            return false;
        }

        $earlierLots = StockQuant::query()
            ->where('warehouse_bin_id', $line->warehouse_bin_id)
            ->where('stock_item_id', $line->stock_item_id)
            ->where('quantity_on_hand', '>', 0)
            ->whereNotNull('lot_id')
            ->where('lot_id', '!=', $scannedLotId)
            ->pluck('lot_id');

        return StockLot::query()->whereIn('id', $earlierLots)->whereDate('expiration_date', '<', $scanned->expiration_date->toDateString())->exists();
    }
}
