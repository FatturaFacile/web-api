<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\ProposalStatus;

/**
 * A change proposal of a supplier on a purchase order: per line a different quantity, unit price and/or delivery date.
 * Nothing changes on the order until the buyer approves it.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $purchase_order_id
 * @property ProposalStatus $status
 * @property string|null $open_slot
 * @property string|null $header_note
 * @property string|null $requested_by_user_id
 * @property Carbon|null $submitted_at
 * @property string $original_total_net
 * @property string $proposed_total_net
 * @property string|null $decided_by
 * @property Carbon|null $decided_at
 * @property string|null $decision_reason
 * @property Carbon|null $withdrawn_at
 * @property string|null $confirmation_id
 * @property Supplier|null $supplier
 * @property PurchaseOrder|null $purchaseOrder
 */
final class OrderChangeProposal extends BaseEnterpriseModel
{
    public const string OpenSlot = 'open';

    protected $table = 'sp_order_change_proposals';

    protected function casts(): array
    {
        return [
            'status' => ProposalStatus::class,
            'submitted_at' => 'datetime',
            'decided_at' => 'datetime',
            'withdrawn_at' => 'datetime',
            'original_total_net' => 'decimal:2',
            'proposed_total_net' => 'decimal:2',
        ];
    }

    /**
     * @return HasMany<OrderChangeProposalLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(OrderChangeProposalLine::class, 'proposal_id')->orderBy('line_number');
    }

    /**
     * @return BelongsTo<PurchaseOrder, $this>
     */
    public function purchaseOrder(): BelongsTo
    {
        return $this->belongsTo(PurchaseOrder::class, 'purchase_order_id');
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }
}
