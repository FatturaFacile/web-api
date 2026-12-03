<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AssetManagement\Models\FixedAsset;

/**
 * Plant profile of a fixed asset: criticality, operational status, position in the plant tree, running hours and cycles, spare parts and technical specifications.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $asset_id
 * @property string $criticality
 * @property string $operational_status
 * @property string $node_type
 * @property string|null $manufacturer
 * @property string|null $model
 * @property string $operating_hours
 * @property int $cycle_count
 * @property string $hours_meter_code
 * @property array<int, array<string, mixed>>|null $spare_parts
 * @property array<string, mixed>|null $technical_specs
 */
final class PlantAssetProfile extends BaseEnterpriseModel
{
    public const array Criticalities = ['low', 'medium', 'high', 'critical'];

    public const array OperationalStatuses = ['operational', 'degraded', 'under_maintenance', 'breakdown', 'decommissioned'];

    public const array NodeTypes = ['site', 'line', 'machine', 'sub_assembly'];

    public const string CyclesMeterCode = 'cycles';

    protected $table = 'qmc_plant_asset_profiles';

    protected function casts(): array
    {
        return [
            'operating_hours' => 'decimal:2',
            'cycle_count' => 'integer',
            'spare_parts' => 'array',
            'technical_specs' => 'array',
        ];
    }

    /**
     * @return BelongsTo<FixedAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(FixedAsset::class, 'asset_id');
    }
}
