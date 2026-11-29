<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Services;

use Illuminate\Support\Collection;
use Modules\ElectronicsRepair\Domain\ValueObjects\ImeiNumber;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\TacModel;

/**
 * Reads an IMEI / serial number: Luhn check, TAC lookup (brand and model) and the spare part quality tiers available for that model with
 * the live drawer stock and the prices.
 */
final class ImeiLookupService
{
    /**
     * @return array{value: string, is_imei: bool, valid: bool, tac: string|null, brand: string|null, model: string|null, device_type: string|null, tiers: list<array<string, mixed>>}
     */
    public function lookup(string $raw): array
    {
        $imei = ImeiNumber::from($raw);
        $tac = $imei->luhnValid ? $this->tacModel((string) $imei->tac()) : null;

        return [
            'value' => $imei->value,
            'is_imei' => $imei->isImei,
            'valid' => $imei->isAcceptable(),
            'tac' => $imei->tac(),
            'brand' => $tac?->brand,
            'model' => $tac?->model,
            'device_type' => $tac?->device_type->value,
            'tiers' => $tac === null ? [] : $this->tiersFor($tac->model),
        ];
    }

    /**
     * Quality tiers of a model: one entry per part with its tier, stock, bin and prices, cheapest first inside a tier.
     *
     * @return list<array<string, mixed>>
     */
    public function tiersFor(string $deviceModel): array
    {
        /** @var Collection<int, PartVariant> $variants */
        $variants = PartVariant::query()->where('device_model', $deviceModel)->where('is_active', true)->orderBy('quality_tier')->orderBy('retail_price')->get();

        return $variants->map(static fn (PartVariant $variant): array => [
            'variant_id' => $variant->id,
            'sku' => $variant->sku,
            'barcode' => $variant->barcode,
            'part_name' => $variant->part_name,
            'quality_tier' => $variant->quality_tier->value,
            'drawer_bin' => $variant->drawer_bin,
            'stock_quantity' => $variant->stock_quantity,
            'retail_price' => $variant->retail_price,
            'b2b_price' => $variant->b2b_price,
            'supplier_warranty_months' => $variant->supplier_warranty_months,
        ])->values()->all();
    }

    /** A code of the shop wins over the shared catalogue. */
    private function tacModel(string $tac): ?TacModel
    {
        $matches = TacModel::query()->where('tac', $tac)->get();

        return $matches->first(static fn (TacModel $row): bool => $row->tenant_id !== null) ?? $matches->first();
    }
}
