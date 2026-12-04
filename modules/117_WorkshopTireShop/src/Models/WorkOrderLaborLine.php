<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Labour line of a work order: labour guide (tempario) code, description, hours, hourly rate and VAT.
 *
 * @property string $work_order_id
 * @property string|null $labor_guide_code
 * @property string $description
 * @property string $hours
 * @property string $hourly_rate
 * @property string $vat_rate
 * @property string|null $technician_user_id
 * @property int $position
 */
final class WorkOrderLaborLine extends BaseEnterpriseModel
{
    protected $table = 'wts_work_order_labor_lines';

    protected function casts(): array
    {
        return [
            'hours' => 'decimal:2',
            'hourly_rate' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'position' => 'integer',
        ];
    }

    /** @return BelongsTo<WorkOrder, $this> */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(WorkOrder::class, 'work_order_id');
    }
}
