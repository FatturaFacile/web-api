<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Services\LoadUnitMetrics;
use Modules\Wms\Enterprise\Services\LoadUnitService;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Services\ScanDecoder;
use Modules\Wms\Scanning\Services\ScanResolver;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * Packing and shipping: scan the parcel or pallet (its SSCC / LPN), scan the items into it, weigh it and seal it. A new
 * parcel gets its SSCC (AI 00) from the load unit allocator. The weighed gross weight is compared with the weight the system
 * expects from the content and recorded on the unit when it is sealed.
 */
final class PackingWorkflow extends AbstractWorkflow
{
    /** Share of the expected gross weight a scale reading may differ by before it warns. */
    private const string WEIGHT_TOLERANCE = '0.05';

    public function __construct(
        ScanDecoder $decoder,
        ScanResolver $resolver,
        private readonly LoadUnitService $loadUnits,
        private readonly LoadUnitMetrics $metrics,
    ) {
        parent::__construct($decoder, $resolver);
    }

    public function verify(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        return $this->verified(function () use ($payload, $scan, $resolution): ScanOutcome {
            $unit = $this->unit($payload, $resolution, $scan);

            return match ((string) ($payload['step'] ?? 'container')) {
                'item' => $this->verifyItem($payload, $unit, $scan, $resolution),
                'weight' => $this->verifyWeight($payload, $unit),
                default => new ScanOutcome(ScanFeedback::success('container_ok', 'item', ['sscc' => (string) $unit->sscc]), ['load_unit' => $this->payload($unit)]),
            };
        });
    }

    public function commit(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        return match ((string) ($payload['action'] ?? 'pack')) {
            'open' => $this->open($payload),
            'seal' => $this->seal($payload),
            default => $this->pack($payload),
        };
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function open(array $payload): ScanOutcome
    {
        $bin = $this->bin((string) ($payload['bin_code'] ?? ''));
        $type = (string) ($payload['container_type'] ?? ContainerType::Carton->value);

        if (ContainerType::tryFrom($type) === null) {
            throw ScanRuleViolation::because('container_invalid');
        }

        $unit = $this->loadUnits->create($this->tenantId(), [
            'warehouse_id' => (string) $bin->rack?->aisle?->zone?->warehouse_id,
            'bin_id' => (string) $bin->id,
            'container_type' => $type,
        ]);

        return new ScanOutcome(ScanFeedback::success('container_opened', 'item', ['sscc' => (string) $unit->sscc]), ['load_unit' => $this->payload($unit)]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function pack(array $payload): ScanOutcome
    {
        [$scan, $resolution] = $this->read((string) ($payload['scan'] ?? ''));
        $unit = $this->unit($payload, [], null);
        $warnings = $this->assertPackable($unit, $scan, $resolution, $payload);
        $quantity = Quantity::of($this->quantity($payload, $scan));
        $unit = $this->loadUnits->pack($unit, (string) $resolution['item']['id'], $resolution['lot']['id'] ?? null, $quantity);

        return $this->passed('packed', $warnings, 'item', ['quantity' => $quantity, 'sku' => (string) $resolution['item']['sku']], ['load_unit' => $this->payload($unit)]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function seal(array $payload): ScanOutcome
    {
        $unit = $this->unit($payload, [], null);
        $warning = $this->weightWarning($unit, $payload['gross_weight_kg'] ?? null);

        if (isset($payload['gross_weight_kg']) && is_numeric($payload['gross_weight_kg'])) {
            $line = 'Gross weight '.Quantity::of((string) $payload['gross_weight_kg'], 3).' kg';
            $unit->update(['notes' => trim(((string) $unit->notes)."\n".$line)]);
        }

        $unit = $this->loadUnits->seal($unit, isset($payload['seal_number']) ? (string) $payload['seal_number'] : null);

        return $this->passed('sealed', $warning === null ? [] : [$warning], null, ['sscc' => (string) $unit->sscc], ['load_unit' => $this->payload($unit), 'ready_for_dispatch' => true]);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     */
    private function verifyItem(array $payload, WmsLoadUnit $unit, DecodedScan $scan, array $resolution): ScanOutcome
    {
        $warnings = $this->assertPackable($unit, $scan, $resolution, $payload);

        return $this->passed('item_ok', $warnings, 'item', ['sku' => (string) $resolution['item']['sku']], ['quantity' => $this->quantity($payload, $scan), 'expiry' => $resolution['expiry']]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function verifyWeight(array $payload, WmsLoadUnit $unit): ScanOutcome
    {
        $expected = $this->metrics->rollup($unit)['gross_weight_kg'];
        $warning = $this->weightWarning($unit, $payload['gross_weight_kg'] ?? null);
        $data = ['expected_gross_weight_kg' => $expected, 'gross_weight_kg' => $payload['gross_weight_kg'] ?? null];

        return $warning === null
            ? new ScanOutcome(ScanFeedback::success('weight_ok', 'seal', ['weight' => (string) ($payload['gross_weight_kg'] ?? $expected)], $data), $data)
            : new ScanOutcome(ScanFeedback::warning($warning, 'seal', ['expected' => $expected, 'weight' => (string) $payload['gross_weight_kg']], $data), $data);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     * @return list<string>
     *
     * @throws ScanRuleViolation
     */
    private function assertPackable(WmsLoadUnit $unit, DecodedScan $scan, array $resolution, array $payload): array
    {
        if (! in_array($unit->status, LoadUnitStatus::editable(), true)) {
            throw ScanRuleViolation::because('container_closed', ['sscc' => (string) $unit->sscc]);
        }

        $warnings = $this->assertItemUsable($resolution);
        $quantity = Quantity::of($this->quantity($payload, $scan));
        $onHand = (string) StockQuant::query()
            ->where('warehouse_bin_id', $unit->bin_id)
            ->where('stock_item_id', $resolution['item']['id'])
            ->when(($resolution['lot']['id'] ?? null) !== null, static fn ($query) => $query->where('lot_id', $resolution['lot']['id']))
            ->sum('quantity_on_hand');

        if (Quantity::compare($onHand, $quantity) < 0) {
            throw ScanRuleViolation::because('not_enough_stock', ['available' => Quantity::of($onHand), 'quantity' => $quantity]);
        }

        return $warnings;
    }

    /**
     * Compares a scale reading with the weight the content of the unit should have.
     */
    private function weightWarning(WmsLoadUnit $unit, mixed $reading): ?string
    {
        if (! is_numeric($reading)) {
            return null;
        }

        $expected = $this->metrics->rollup($unit)['gross_weight_kg'];

        if (! Quantity::isPositive($expected)) {
            return null;
        }

        $difference = Quantity::abs(Quantity::sub((string) $reading, $expected));

        return Quantity::compare($difference, Quantity::mul($expected, self::WEIGHT_TOLERANCE)) > 0 ? 'weight_mismatch' : null;
    }

    /**
     * The parcel of the step: the unit the scan names (container step), or the one the screen carries (`load_unit_id`).
     *
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     *
     * @throws ScanRuleViolation
     */
    private function unit(array $payload, array $resolution, ?DecodedScan $scan): WmsLoadUnit
    {
        $id = $payload['load_unit_id'] ?? null;

        if ($id === null && (string) ($payload['step'] ?? 'container') === 'container' && ($resolution['load_unit']['id'] ?? null) !== null) {
            $id = $resolution['load_unit']['id'];
        }

        $unit = $id !== null ? WmsLoadUnit::query()->find((string) $id) : null;

        if ($unit === null) {
            throw ScanRuleViolation::because('unknown_load_unit', ['code' => $scan->normalized ?? '']);
        }

        return $unit;
    }

    /**
     * @return array<string, mixed>
     */
    private function payload(WmsLoadUnit $unit): array
    {
        return ['id' => (string) $unit->id, 'lpn' => $unit->lpn, 'sscc' => $unit->sscc, 'status' => $unit->status, 'bin_id' => $unit->bin_id, 'rollup' => $this->metrics->rollup($unit)];
    }
}
