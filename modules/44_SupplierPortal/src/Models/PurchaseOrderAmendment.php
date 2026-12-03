<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\PurchaseOrder;

/**
 * A counter-proposal of a supplier on a purchase order (quantity, price or delivery date, per line or for the whole
 * order). The order stays as it is until the buyer approves it; the approval records the supplier confirmation with the
 * proposed values.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $purchase_order_id
 * @property string $status
 * @property string $reason
 * @property string|null $supplier_note
 * @property Carbon|null $proposed_delivery_date
 * @property string|null $price_adjustment_note
 * @property Carbon $requested_at
 * @property string|null $decided_by
 * @property Carbon|null $decided_at
 * @property string|null $decision_note
 * @property string|null $confirmation_id
 */
final class PurchaseOrderAmendment extends BaseEnterpriseModel
{
    public const string Pending = 'pending';

    public const string Approved = 'approved';

    public const string Rejected = 'rejected';

    public const string Withdrawn = 'withdrawn';

    public const array Statuses = [self::Pending, self::Approved, self::Rejected, self::Withdrawn];

    public const array Reasons = ['delivery_date', 'quantity', 'price', 'availability', 'other'];

    protected $table = 'sp_po_amendments';

    protected function casts(): array
    {
        return ['proposed_delivery_date' => 'date', 'requested_at' => 'datetime', 'decided_at' => 'datetime'];
    }

    /**
     * @return HasMany<PurchaseOrderAmendmentLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(PurchaseOrderAmendmentLine::class, 'amendment_id');
    }

    /**
     * @return BelongsTo<PurchaseOrder, $this>
     */
    public function purchaseOrder(): BelongsTo
    {
        return $this->belongsTo(PurchaseOrder::class, 'purchase_order_id');
    }
}
