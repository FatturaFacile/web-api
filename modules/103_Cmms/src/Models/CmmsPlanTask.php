<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Cmms\Domain\Enums\TaskType;

/**
 * Step of the checklist of a maintenance plan.
 *
 * @property TaskType $task_type
 * @property int $sequence
 * @property float|null $min_value
 * @property float|null $max_value
 * @property bool $is_required
 */
final class CmmsPlanTask extends BaseEnterpriseModel
{
    protected $table = 'cmms_plan_tasks';

    protected function casts(): array
    {
        return [
            'task_type' => TaskType::class,
            'sequence' => 'integer',
            'min_value' => 'float',
            'max_value' => 'float',
            'is_required' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<CmmsMaintenancePlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(CmmsMaintenancePlan::class, 'plan_id');
    }
}
