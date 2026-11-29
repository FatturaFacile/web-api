<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One compartment of a picking cart: its barcode is scanned to drop a picked item into the order that owns it.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $picking_cart_id
 * @property int $slot_number
 * @property string $slot_code
 * @property string $barcode
 * @property string|null $current_wave_order_id
 */
final class PickingCartSlot extends BaseEnterpriseModel
{
    protected $table = 'picking_cart_slots';

    protected function casts(): array
    {
        return ['slot_number' => 'integer'];
    }

    /**
     * @return BelongsTo<PickingCart, $this>
     */
    public function cart(): BelongsTo
    {
        return $this->belongsTo(PickingCart::class, 'picking_cart_id');
    }
}
