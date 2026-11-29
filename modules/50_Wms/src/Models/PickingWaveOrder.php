<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use App\Models\SalesOrder;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A sales order inside a picking wave, with the tote or cart compartment its goods are collected in.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $picking_wave_id
 * @property string $sales_order_id
 * @property int $sequence_no
 * @property string|null $tote_barcode
 * @property string|null $cart_slot_code
 * @property string|null $picking_cart_slot_id
 * @property string $status
 */
final class PickingWaveOrder extends BaseEnterpriseModel
{
    protected $table = 'picking_wave_orders';

    protected function casts(): array
    {
        return ['sequence_no' => 'integer'];
    }

    /**
     * @return BelongsTo<PickingWave, $this>
     */
    public function wave(): BelongsTo
    {
        return $this->belongsTo(PickingWave::class, 'picking_wave_id');
    }

    /**
     * @return BelongsTo<SalesOrder, $this>
     */
    public function salesOrder(): BelongsTo
    {
        return $this->belongsTo(SalesOrder::class, 'sales_order_id');
    }

    /**
     * @return BelongsTo<PickingCartSlot, $this>
     */
    public function slot(): BelongsTo
    {
        return $this->belongsTo(PickingCartSlot::class, 'picking_cart_slot_id');
    }
}
