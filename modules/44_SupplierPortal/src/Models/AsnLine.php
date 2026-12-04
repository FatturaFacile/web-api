<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A line of a shipping notice against a purchase order line, with the supplier lot and its dates. `quantity_received`
 * follows the goods receipts of the warehouse.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $asn_id
 * @property int $line_number
 * @property string $purchase_order_line_id
 * @property string|null $stock_item_id
 * @property string|null $item_sku
 * @property string|null $description
 * @property string|null $uom
 * @property string $quantity_shipped
 * @property string $quantity_received
 * @property string|null $supplier_lot_number
 * @property Carbon|null $production_date
 * @property Carbon|null $lot_expiry_date
 * @property string|null $notes
 */
final class AsnLine extends BaseEnterpriseModel
{
    protected $table = 'sp_asn_lines';

    protected function casts(): array
    {
        return [
            'line_number' => 'integer',
            'quantity_shipped' => 'decimal:4',
            'quantity_received' => 'decimal:4',
            'production_date' => 'date',
            'lot_expiry_date' => 'date',
        ];
    }

    /**
     * @return BelongsTo<Asn, $this>
     */
    public function asn(): BelongsTo
    {
        return $this->belongsTo(Asn::class, 'asn_id');
    }
}
