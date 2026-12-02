<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use Illuminate\Support\Facades\DB;
use Modules\Inventory\Contracts\InventoryCountServiceInterface;
use Modules\Inventory\Models\InventoryCountLine;
use Modules\Inventory\Models\InventoryCountSession;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Services\ScanDecoder;
use Modules\Wms\Scanning\Services\ScanResolver;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * Rapid cycle count. Scans of items (barcode, GS1, RFID EPC) each add one unit - or the count the GS1 code carries - to the
 * count line of the bin being counted; scanning a bin barcode switches to that bin; a typed quantity replaces the count of the
 * line. A tag read twice counts once. Blind sessions never show the system quantity.
 */
final class InventoryCountWorkflow extends AbstractWorkflow
{
    public function __construct(
        ScanDecoder $decoder,
        ScanResolver $resolver,
        private readonly InventoryCountServiceInterface $counts,
    ) {
        parent::__construct($decoder, $resolver);
    }

    public function verify(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        return $this->verified(function () use ($payload, $resolution): ScanOutcome {
            $session = $this->session((string) ($payload['session_id'] ?? ''));

            if ($resolution['bin'] !== null && $resolution['item'] === null) {
                return new ScanOutcome(ScanFeedback::success('count_bin_ok', 'item', ['code' => (string) $resolution['bin']['code']]), ['bin' => $resolution['bin']]);
            }

            $warnings = $this->assertItemUsable($resolution);
            $line = $this->existingLine($session, $payload, $resolution);

            return $this->passed('count_item_ok', $warnings, 'item', ['sku' => (string) $resolution['item']['sku']], [
                'item' => $resolution['item'],
                'line' => $line !== null ? $this->linePayload($line, $this->isBlind($session, $payload)) : null,
            ]);
        });
    }

    /**
     * One counted scan (or a typed quantity for the item of the scan).
     */
    public function commit(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        $scans = [['scan' => (string) ($payload['scan'] ?? ''), 'quantity' => $payload['quantity'] ?? null]];

        return $this->burst([...$payload, 'scans' => $scans, 'mode' => isset($payload['quantity']) ? 'set' : 'add'], $userId, $deviceUid);
    }

    /**
     * Applies a burst of scans to a session. `mode` is "add" (each scan increments) or "set" (the quantity of the scan replaces the count).
     *
     * @param  array<string, mixed>  $payload  session_id, bin_code, scans[{scan, quantity?}], mode, blind, client_event_uuid
     */
    public function burst(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        $session = $this->session((string) ($payload['session_id'] ?? ''));
        $blind = $this->isBlind($session, $payload);
        $set = (string) ($payload['mode'] ?? 'add') === 'set';
        $bin = isset($payload['bin_code']) && $payload['bin_code'] !== '' ? $this->bin((string) $payload['bin_code']) : null;

        /** @var array<string, array{bin: WarehouseBin, item_id: string, lot_id: ?string, quantity: string}> $deltas */
        $deltas = [];
        $seen = [];
        $unknown = [];
        $duplicates = 0;

        foreach ((array) ($payload['scans'] ?? []) as $entry) {
            $raw = (string) (is_array($entry) ? ($entry['scan'] ?? '') : $entry);
            [$decoded, $resolution] = $this->read($raw, (string) $session->warehouse_id);

            if ($resolution['bin'] !== null && $resolution['item'] === null) {
                $bin = $this->bin((string) $resolution['bin']['code']);

                continue;
            }

            if ($resolution['item'] === null || $bin === null) {
                $unknown[] = $raw;

                continue;
            }

            if ($resolution['expiry']['status'] === 'expired') {
                $unknown[] = $raw;

                continue;
            }

            // A tag (EPC) or serial read again counts once.
            $identity = $decoded->epc['uri'] ?? ($resolution['item']['tracking_type'] === 'serial' ? ($decoded->attribute('serial') ?? $resolution['serial']['serial_number'] ?? null) : null);

            if ($identity !== null) {
                if (isset($seen[(string) $identity])) {
                    $duplicates++;

                    continue;
                }

                $seen[(string) $identity] = true;
            }

            $quantity = $this->quantity(is_array($entry) ? $entry : [], $decoded);
            $key = $bin->id.'|'.$resolution['item']['id'].'|'.($resolution['lot']['id'] ?? '');
            $current = $deltas[$key]['quantity'] ?? '0';
            $deltas[$key] = ['bin' => $bin, 'item_id' => (string) $resolution['item']['id'], 'lot_id' => $resolution['lot']['id'] ?? null, 'quantity' => $set ? $quantity : Quantity::add($current, $quantity)];
        }

        if ($deltas === [] && $unknown !== []) {
            throw new ScanRuleViolation(ScanFeedback::error('nothing_counted', null, ['count' => count($unknown)], ['unresolved' => $unknown]));
        }

        $lines = DB::transaction(function () use ($session, $deltas, $set, $userId, $deviceUid, $payload): array {
            $touched = [];
            $index = 0;

            foreach ($deltas as $delta) {
                $line = $this->line($session, $delta['bin'], $delta['item_id'], $delta['lot_id']);
                $counted = $set ? $delta['quantity'] : Quantity::add((string) ($line->counted_quantity ?? '0'), $delta['quantity']);
                $line = $this->counts->recordCount((string) $line->id, $counted, $userId, (string) $session->id, isset($payload['client_event_uuid']) ? $payload['client_event_uuid'].'#'.$index++ : null, null, $deviceUid);
                $touched[] = $line;
            }

            return $touched;
        });

        $units = '0';

        foreach ($deltas as $delta) {
            $units = Quantity::add($units, $delta['quantity']);
        }

        $data = [
            'session_id' => (string) $session->id,
            'blind' => $blind,
            'lines' => array_map(fn (InventoryCountLine $line): array => $this->linePayload($line->loadMissing(['item', 'bin']), $blind), $lines),
            'scans' => count((array) ($payload['scans'] ?? [])),
            'counted_units' => Quantity::of($units),
            'duplicates' => $duplicates,
            'unresolved' => $unknown,
            'current_bin' => $bin !== null ? ['id' => (string) $bin->id, 'code' => $bin->code] : null,
        ];

        if ($unknown !== []) {
            return new ScanOutcome(ScanFeedback::warning('count_partial', 'item', ['count' => count($unknown)], ['unresolved' => $unknown]), $data);
        }

        return new ScanOutcome(ScanFeedback::success('counted', 'item', ['units' => $data['counted_units']], ['duplicates' => $duplicates]), $data);
    }

    /**
     * Variance summary of the session: what is counted, what differs and its value. The system quantity is left out of a
     * blind session until a supervisor asks for it (`reveal`).
     *
     * @return array<string, mixed>
     */
    public function summary(InventoryCountSession $session, bool $reveal): array
    {
        $lines = $session->lines()->with(['item', 'bin'])->orderBy('id')->get();
        $counted = $lines->filter(static fn (InventoryCountLine $line): bool => $line->counted_quantity !== null);
        $differing = $counted->filter(static fn (InventoryCountLine $line): bool => ! Quantity::isZero((string) $line->discrepancy_quantity));
        $hide = (bool) $session->is_blind && ! $reveal;

        return [
            'session_id' => (string) $session->id,
            'session_number' => $session->session_number,
            'status' => $session->status,
            'blind' => (bool) $session->is_blind,
            'lines_total' => $lines->count(),
            'lines_counted' => $counted->count(),
            'lines_with_variance' => $differing->count(),
            'variance_value' => Quantity::of((string) $differing->sum(static fn (InventoryCountLine $line): float => (float) $line->discrepancy_valuation)),
            'recount_required' => $lines->where('recount_required', true)->count(),
            'lines' => $lines->map(fn (InventoryCountLine $line): array => $this->linePayload($line, $hide))->values()->all(),
        ];
    }

    /**
     * @throws ScanRuleViolation
     */
    private function session(string $id): InventoryCountSession
    {
        $session = InventoryCountSession::query()->find($id);

        if ($session === null) {
            throw ScanRuleViolation::because('unknown_session');
        }

        if ($session->status !== 'in_progress') {
            throw ScanRuleViolation::because('session_closed', ['status' => (string) $session->status]);
        }

        if ($session->isLockedByWorkflow()) {
            throw ScanRuleViolation::because('session_locked');
        }

        return $session;
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function isBlind(InventoryCountSession $session, array $payload): bool
    {
        return (bool) $session->is_blind || ! empty($payload['blind']);
    }

    /**
     * The count line of the bin, item and lot, created (with a zero system quantity) when the goods were not expected there.
     */
    private function line(InventoryCountSession $session, WarehouseBin $bin, string $itemId, ?string $lotId): InventoryCountLine
    {
        $line = InventoryCountLine::query()
            ->where('inventory_count_session_id', $session->id)
            ->where('warehouse_bin_id', $bin->id)
            ->where('stock_item_id', $itemId)
            ->when($lotId !== null, static fn ($query) => $query->where('lot_id', $lotId), static fn ($query) => $query->whereNull('lot_id'))
            ->first();

        return $line ?? InventoryCountLine::create([
            'tenant_id' => $session->tenant_id,
            'inventory_count_session_id' => $session->id,
            'warehouse_bin_id' => $bin->id,
            'stock_item_id' => $itemId,
            'lot_id' => $lotId,
            'system_quantity' => 0,
        ]);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     */
    private function existingLine(InventoryCountSession $session, array $payload, array $resolution): ?InventoryCountLine
    {
        if (empty($payload['bin_code'])) {
            return null;
        }

        $bin = $this->bin((string) $payload['bin_code']);

        return InventoryCountLine::query()
            ->with(['item', 'bin'])
            ->where('inventory_count_session_id', $session->id)
            ->where('warehouse_bin_id', $bin->id)
            ->where('stock_item_id', $resolution['item']['id'])
            ->first();
    }

    /**
     * @return array<string, mixed>
     */
    private function linePayload(InventoryCountLine $line, bool $hideSystem): array
    {
        return [
            'line_id' => (string) $line->id,
            'bin_id' => (string) $line->warehouse_bin_id,
            'bin_code' => $line->bin?->code,
            'stock_item_id' => (string) $line->stock_item_id,
            'sku' => $line->item?->sku,
            'lot_id' => $line->lot_id,
            'counted_quantity' => $line->counted_quantity !== null ? Quantity::of((string) $line->counted_quantity) : null,
            'system_quantity' => $hideSystem ? null : Quantity::of((string) $line->system_quantity),
            'discrepancy_quantity' => $hideSystem || $line->counted_quantity === null ? null : Quantity::of((string) $line->discrepancy_quantity),
            'recount_required' => (bool) $line->recount_required,
        ];
    }
}
