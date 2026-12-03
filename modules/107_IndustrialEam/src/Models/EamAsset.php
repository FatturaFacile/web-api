<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\CriticalityClass;
use Modules\IndustrialEam\Domain\Enums\HierarchyLevel;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;

/**
 * A piece of the functional hierarchy plant > department > line > machine > sub-assembly, with the running hours and stroke counters, the latest IoT
 * metrics and the reliability KPIs refreshed at every closed breakdown.
 *
 * @property string|null $parent_asset_id
 * @property HierarchyLevel $hierarchy_level
 * @property string|null $work_center_id
 * @property string|null $fixed_asset_id
 * @property string $asset_code
 * @property string $asset_tag_qr
 * @property string $name
 * @property string|null $manufacturer
 * @property string|null $model
 * @property string|null $serial_number
 * @property CarbonInterface|null $commissioning_date
 * @property AssetStatus $status
 * @property CriticalityClass $criticality_class
 * @property Jurisdiction $jurisdiction
 * @property string|null $equipment_class
 * @property float $running_hours_counter
 * @property int $cycles_stroke_counter
 * @property array<string, float|int>|null $iot_metrics_json
 * @property CarbonInterface|null $last_counter_at
 * @property float|null $mtbf_hours
 * @property float|null $mttr_minutes
 * @property float|null $availability_percentage
 * @property float $replacement_value
 * @property float|null $annual_cost_ratio_percentage
 * @property TaxCreditProgram $tax_credit_program
 * @property string|null $sworn_appraisal_reference
 * @property CarbonInterface|null $sworn_appraisal_date
 * @property string|null $responsible_user_id
 */
final class EamAsset extends BaseEnterpriseModel
{
    protected $table = 'ieam_plant_assets';

    protected function casts(): array
    {
        return [
            'hierarchy_level' => HierarchyLevel::class,
            'status' => AssetStatus::class,
            'criticality_class' => CriticalityClass::class,
            'jurisdiction' => Jurisdiction::class,
            'tax_credit_program' => TaxCreditProgram::class,
            'commissioning_date' => 'date',
            'sworn_appraisal_date' => 'date',
            'running_hours_counter' => 'float',
            'cycles_stroke_counter' => 'integer',
            'iot_metrics_json' => 'array',
            'last_counter_at' => 'datetime',
            'mtbf_hours' => 'float',
            'mttr_minutes' => 'float',
            'availability_percentage' => 'float',
            'replacement_value' => 'float',
            'annual_cost_ratio_percentage' => 'float',
        ];
    }

    /**
     * @return BelongsTo<EamAsset, $this>
     */
    public function parent(): BelongsTo
    {
        return $this->belongsTo(self::class, 'parent_asset_id');
    }

    /**
     * @return HasMany<EamAsset, $this>
     */
    public function children(): HasMany
    {
        return $this->hasMany(self::class, 'parent_asset_id');
    }

    /**
     * @return HasMany<EamPreventivePlan, $this>
     */
    public function plans(): HasMany
    {
        return $this->hasMany(EamPreventivePlan::class, 'asset_id');
    }

    /**
     * @return HasMany<EamWorkOrder, $this>
     */
    public function workOrders(): HasMany
    {
        return $this->hasMany(EamWorkOrder::class, 'asset_id');
    }

    /**
     * @return HasMany<EamCriticalSpare, $this>
     */
    public function criticalSpares(): HasMany
    {
        return $this->hasMany(EamCriticalSpare::class, 'asset_id');
    }
}
