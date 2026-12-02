<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Cmms\Domain\Enums\TaskType;

/**
 * Checklist step of a work order with its execution result.
 *
 * @property TaskType $task_type
 * @property int $sequence
 * @property float|null $min_value
 * @property float|null $max_value
 * @property bool $is_required
 * @property bool|null $result_boolean
 * @property float|null $result_value
 * @property bool|null $is_ok
 * @property CarbonInterface|null $completed_at
 */
final class CmmsWorkOrderTask extends BaseEnterpriseModel
{
    protected $table = 'cmms_work_order_tasks';

    protected function casts(): array
    {
        return [
            'task_type' => TaskType::class,
            'sequence' => 'integer',
            'min_value' => 'float',
            'max_value' => 'float',
            'is_required' => 'boolean',
            'result_boolean' => 'boolean',
            'result_value' => 'float',
            'is_ok' => 'boolean',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<CmmsWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(CmmsWorkOrder::class, 'work_order_id');
    }
}
