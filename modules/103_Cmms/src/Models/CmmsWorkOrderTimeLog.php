<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Labour time booked on a work order (timer or manual entry).
 *
 * @property CarbonInterface $started_at
 * @property CarbonInterface|null $ended_at
 * @property int $minutes
 */
final class CmmsWorkOrderTimeLog extends BaseEnterpriseModel
{
    protected $table = 'cmms_work_order_time_logs';

    protected function casts(): array
    {
        return [
            'started_at' => 'datetime',
            'ended_at' => 'datetime',
            'minutes' => 'integer',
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
