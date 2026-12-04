<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Modules\Inventory\Support\Quantity;
use Modules\Wms\Models\WmsCartonType;

/**
 * The packaging types a packer can choose: the carton-type master of the company, completed by the default catalogue of
 * config/wms_picking.php for the codes the company has not defined itself. A type of the master wins over the default of the
 * same code; the entries of the default catalogue marked `cartonizable => false` (pallets) are never proposed by the cartonization.
 *
 * @phpstan-type PackagingType array{code: string, name: string, length_cm: string, width_cm: string, height_cm: string, tare_kg: float, max_weight_kg: string|null, unit_cost: string|null, source: string, cartonizable: bool}
 */
final class PackagingCatalog
{
    /**
     * Active packaging types by code.
     *
     * @return array<string, PackagingType>
     */
    public function all(string $tenantId, bool $cartonizableOnly = false): array
    {
        $types = [];

        foreach ((array) config('wms_picking.packaging') as $code => $type) {
            $types[(string) $code] = $this->fromConfig((string) $code, (array) $type);
        }

        foreach (WmsCartonType::query()->where('tenant_id', $tenantId)->where('is_active', true)->orderBy('code')->get() as $carton) {
            $types[(string) $carton->code] = $this->fromRecord($carton);
        }

        if ($cartonizableOnly) {
            $types = array_filter($types, static fn (array $type): bool => $type['cartonizable']);
        }

        ksort($types);

        return $types;
    }

    /**
     * One type by code, including a master type that was deactivated since it was used.
     *
     * @return PackagingType|null
     */
    public function find(string $tenantId, string $code): ?array
    {
        $record = WmsCartonType::query()->where('tenant_id', $tenantId)->where('code', $code)->first();

        if ($record !== null) {
            return $this->fromRecord($record);
        }

        $default = config('wms_picking.packaging.'.$code);

        return is_array($default) ? $this->fromConfig($code, $default) : null;
    }

    /**
     * @return list<string>
     */
    public function codes(string $tenantId): array
    {
        return array_keys($this->all($tenantId));
    }

    /**
     * @param  array<string, mixed>  $type
     * @return PackagingType
     */
    private function fromConfig(string $code, array $type): array
    {
        return [
            'code' => $code,
            'name' => (string) ($type['name'] ?? $code),
            'length_cm' => Quantity::of((string) ($type['length_cm'] ?? 0), 2),
            'width_cm' => Quantity::of((string) ($type['width_cm'] ?? 0), 2),
            'height_cm' => Quantity::of((string) ($type['height_cm'] ?? 0), 2),
            'tare_kg' => (float) ($type['tare_kg'] ?? 0),
            'max_weight_kg' => isset($type['max_weight_kg']) ? Quantity::of((string) $type['max_weight_kg'], 3) : null,
            'unit_cost' => null,
            'source' => 'default',
            'cartonizable' => ($type['cartonizable'] ?? true) !== false,
        ];
    }

    /**
     * @return PackagingType
     */
    private function fromRecord(WmsCartonType $carton): array
    {
        return [
            'code' => (string) $carton->code,
            'name' => (string) $carton->name,
            'length_cm' => (string) $carton->length_cm,
            'width_cm' => (string) $carton->width_cm,
            'height_cm' => (string) $carton->height_cm,
            'tare_kg' => (float) $carton->tare_weight_kg,
            'max_weight_kg' => $carton->max_weight_kg !== null ? (string) $carton->max_weight_kg : null,
            'unit_cost' => $carton->unit_cost !== null ? (string) $carton->unit_cost : null,
            'source' => 'master',
            'cartonizable' => true,
        ];
    }
}
