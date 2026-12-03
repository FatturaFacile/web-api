<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Cmms\Domain\Enums\TimeUnit;
use Modules\Cmms\Domain\Enums\TriggerType;
use Modules\Cmms\Domain\Enums\WorkOrderPriority;

/**
 * Preventive plan of an asset: calendar, usage or hybrid (whichever comes first) trigger with checklist, parts and safety instructions.
 *
 * @property TriggerType $trigger_type
 * @property TimeUnit|null $time_unit
 * @property WorkOrderPriority $priority
 * @property int|null $time_interval
 * @property float|null $usage_interval
 * @property int $advance_notice_days
 * @property int $tolerance_days
 * @property int $estimated_duration_minutes
 * @property array<int|string, mixed>|null $required_skills
 * @property bool $is_active
 * @property CarbonInterface|null $next_due_date
 * @property float|null $next_due_reading
 * @property CarbonInterface|null $anchor_date
 * @property float|null $anchor_reading
 * @property CarbonInterface|null $last_generated_at
 * @property CarbonInterface|null $last_completed_at
 * @property float|null $last_completed_reading
 */
final class CmmsMaintenancePlan extends BaseEnterpriseModel
{
    protected $table = 'cmms_maintenance_plans';

    protected function casts(): array
    {
        return [
            'trigger_type' => TriggerType::class,
            'time_unit' => TimeUnit::class,
            'priority' => WorkOrderPriority::class,
            'time_interval' => 'integer',
            'usage_interval' => 'float',
            'advance_notice_days' => 'integer',
            'tolerance_days' => 'integer',
            'estimated_duration_minutes' => 'integer',
            'required_skills' => 'array',
            'is_active' => 'boolean',
            'next_due_date' => 'date',
            'next_due_reading' => 'float',
            'anchor_date' => 'date',
            'anchor_reading' => 'float',
            'last_generated_at' => 'datetime',
            'last_completed_at' => 'datetime',
            'last_completed_reading' => 'float',
        ];
    }

    /**
     * @return BelongsTo<CmmsAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(CmmsAsset::class, 'asset_id');
    }

    /**
     * @return HasMany<CmmsPlanTask, $this>
     */
    public function tasks(): HasMany
    {
        return $this->hasMany(CmmsPlanTask::class, 'plan_id')->orderBy('sequence');
    }

    /**
     * @return HasMany<CmmsPlanPart, $this>
     */
    public function parts(): HasMany
    {
        return $this->hasMany(CmmsPlanPart::class, 'plan_id');
    }

    /**
     * @return HasMany<CmmsWorkOrder, $this>
     */
    public function workOrders(): HasMany
    {
        return $this->hasMany(CmmsWorkOrder::class, 'plan_id');
    }
}
