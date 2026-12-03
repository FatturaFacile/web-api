<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IndustrialEam\Domain\Enums\TriggerType;

/**
 * Preventive maintenance plan of an asset, triggered by calendar days, running hours, production strokes or an IoT threshold.
 *
 * @property string $asset_id
 * @property string $plan_code
 * @property string $title
 * @property string|null $description
 * @property TriggerType $trigger_type
 * @property int|null $calendar_interval_days
 * @property float|null $hours_interval
 * @property int|null $strokes_interval
 * @property string|null $iot_metric_key
 * @property float|null $iot_threshold_value
 * @property CarbonInterface|null $last_triggered_at
 * @property float|null $last_triggered_hours
 * @property int|null $last_triggered_strokes
 * @property CarbonInterface|null $next_due_date
 * @property float|null $next_due_hours
 * @property int|null $next_due_strokes
 * @property list<array{step: int, description: string, mandatory: bool}>|null $checklist_tasks_json
 * @property list<array{warehouse_item_id: string, quantity: float}>|null $required_spare_parts_kit_json
 * @property int $estimated_downtime_minutes
 * @property bool $requires_loto
 * @property array{template_code?: string|null, steps?: list<array{step: int, text: string}>, notes?: string|null}|null $safety_lockout_procedure_loto
 * @property bool $is_active
 */
final class EamPreventivePlan extends BaseEnterpriseModel
{
    protected $table = 'ieam_preventive_plans';

    protected function casts(): array
    {
        return [
            'trigger_type' => TriggerType::class,
            'calendar_interval_days' => 'integer',
            'hours_interval' => 'float',
            'strokes_interval' => 'integer',
            'iot_threshold_value' => 'float',
            'last_triggered_at' => 'datetime',
            'last_triggered_hours' => 'float',
            'last_triggered_strokes' => 'integer',
            'next_due_date' => 'date',
            'next_due_hours' => 'float',
            'next_due_strokes' => 'integer',
            'checklist_tasks_json' => 'array',
            'required_spare_parts_kit_json' => 'array',
            'estimated_downtime_minutes' => 'integer',
            'requires_loto' => 'boolean',
            'safety_lockout_procedure_loto' => 'array',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<EamAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(EamAsset::class, 'asset_id');
    }

    /**
     * @return HasMany<EamWorkOrder, $this>
     */
    public function workOrders(): HasMany
    {
        return $this->hasMany(EamWorkOrder::class, 'plan_id');
    }
}
