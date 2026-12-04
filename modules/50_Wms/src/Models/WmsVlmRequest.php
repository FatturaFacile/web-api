<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\StockItem;

/**
 * A request sent to a vertical lift module: bring a tray to the bay to pick from it, put goods away or count it. A pick request
 * made from a pick task keeps the task and the line it serves.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $vlm_device_id
 * @property string $correlation_id
 * @property string $request_type
 * @property string $status
 * @property string $tray_code
 * @property int $bay
 * @property string|null $position_code
 * @property string|null $stock_item_id
 * @property string|null $lot_id
 * @property string|null $quantity
 * @property string|null $quantity_confirmed
 * @property string|null $picking_task_id
 * @property string|null $picking_task_line_id
 * @property string|null $external_reference
 * @property array<string, mixed>|null $payload
 * @property array<string, mixed>|null $response
 * @property int $attempts
 * @property string|null $error_message
 * @property string|null $requested_by
 * @property Carbon|null $dispatched_at
 * @property Carbon|null $completed_at
 */
final class WmsVlmRequest extends BaseEnterpriseModel
{
    protected $table = 'wms_vlm_requests';

    protected function casts(): array
    {
        return [
            'bay' => 'integer',
            'quantity' => 'decimal:4',
            'quantity_confirmed' => 'decimal:4',
            'payload' => 'array',
            'response' => 'array',
            'attempts' => 'integer',
            'dispatched_at' => 'datetime',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<WmsVlmDevice, $this>
     */
    public function device(): BelongsTo
    {
        return $this->belongsTo(WmsVlmDevice::class, 'vlm_device_id');
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function stockItem(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<PickingTask, $this>
     */
    public function pickingTask(): BelongsTo
    {
        return $this->belongsTo(PickingTask::class, 'picking_task_id');
    }
}
