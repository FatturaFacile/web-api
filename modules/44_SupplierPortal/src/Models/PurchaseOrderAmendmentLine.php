<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * @property string $id
 * @property string $amendment_id
 * @property string $purchase_order_line_id
 * @property string|null $proposed_quantity
 * @property string|null $proposed_unit_price
 * @property Carbon|null $proposed_delivery_date
 * @property string|null $note
 */
final class PurchaseOrderAmendmentLine extends BaseEnterpriseModel
{
    protected $table = 'sp_po_amendment_lines';

    protected function casts(): array
    {
        return ['proposed_delivery_date' => 'date'];
    }

    /**
     * @return BelongsTo<PurchaseOrderAmendment, $this>
     */
    public function amendment(): BelongsTo
    {
        return $this->belongsTo(PurchaseOrderAmendment::class, 'amendment_id');
    }
}
