<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Handlers;

use Modules\CuttingOptimizer\Application\Services\RemnantBarcodeGenerator;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;

/**
 * Commercial stock profiles / sheets and the WMS reusable remnant lots (create, change, defect zone mapping, scrap, delete).
 */
final class StockHandler
{
    use DropsNulls;

    private const array NULLABLE = ['alloy', 'finish', 'color', 'sku', 'location', 'warehouse_id', 'product_id', 'stock_profile_id', 'available_quantity'];

    public function __construct(private readonly RemnantBarcodeGenerator $barcodes) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function createProfile(array $data): StockProfile
    {
        $data = $this->dropNulls($data, self::NULLABLE);

        if (StockProfile::query()->where('code', $data['code'])->exists()) {
            throw CuttingException::because('profile_code_in_use');
        }

        return StockProfile::query()->create($data)->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateProfile(string $id, array $data): StockProfile
    {
        $profile = StockProfile::query()->find($id) ?? throw CuttingException::because('profile_not_found', [], 404);
        unset($data['code']);
        $profile->update($this->dropNulls($data, self::NULLABLE));

        return $profile->refresh();
    }

    public function deleteProfile(string $id): void
    {
        (StockProfile::query()->find($id) ?? throw CuttingException::because('profile_not_found', [], 404))->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createRemnant(array $data): RemnantLot
    {
        $data = $this->dropNulls($data, self::NULLABLE);
        $data['barcode'] = ($data['barcode'] ?? null) ?: $this->barcodes->next();

        if (RemnantLot::withTrashed()->where('barcode', $data['barcode'])->exists()) {
            throw CuttingException::because('barcode_in_use');
        }

        $data['status'] = RemnantStatus::AVAILABLE->value;
        $data['defect_zones'] ??= [];

        return RemnantLot::query()->create($data)->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateRemnant(string $id, array $data): RemnantLot
    {
        $lot = $this->editable($id);
        unset($data['barcode']);

        if (($data['status'] ?? null) === RemnantStatus::RESERVED->value || ($data['status'] ?? null) === RemnantStatus::CONSUMED->value) {
            throw CuttingException::because('status_managed_by_jobs');
        }

        $lot->update($this->dropNulls($data, self::NULLABLE));

        return $lot->refresh();
    }

    /**
     * @param  list<array{x: float, y: float, width: float, height: float, type?: string}>  $zones
     */
    public function mapDefects(string $id, array $zones): RemnantLot
    {
        $lot = $this->editable($id);

        foreach ($zones as $zone) {
            if ($lot->length_mm + 0.001 < $zone['x'] + $zone['width'] || max($lot->width_mm, 0.001) + 0.001 < $zone['y'] + $zone['height']) {
                throw CuttingException::because('defect_outside_remnant');
            }
        }

        $lot->update(['defect_zones' => $zones]);

        return $lot->refresh();
    }

    public function deleteRemnant(string $id): void
    {
        $this->editable($id)->delete();
    }

    private function editable(string $id): RemnantLot
    {
        $lot = RemnantLot::query()->find($id) ?? throw CuttingException::because('remnant_not_found', [], 404);

        if (in_array($lot->status, [RemnantStatus::RESERVED, RemnantStatus::CONSUMED], true)) {
            throw CuttingException::because('remnant_locked', ['status' => $lot->status->value]);
        }

        return $lot;
    }
}
