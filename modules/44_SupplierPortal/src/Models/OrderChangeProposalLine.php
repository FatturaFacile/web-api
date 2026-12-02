<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * One line of a change proposal: the order line as it was when the supplier proposed (original_*), and what the supplier
 * proposes (proposed_*; null means unchanged), with the variances computed in exact decimals.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $proposal_id
 * @property string $purchase_order_line_id
 * @property int $line_number
 * @property string|null $description
 * @property string|null $uom
 * @property string $original_quantity
 * @property string $original_unit_price
 * @property Carbon|null $original_delivery_date
 * @property string|null $proposed_quantity
 * @property string|null $proposed_unit_price
 * @property Carbon|null $proposed_delivery_date
 * @property string|null $quantity_variance_percent
 * @property string|null $price_variance_percent
 * @property int|null $delivery_variance_days
 * @property string|null $note
 */
final class OrderChangeProposalLine extends BaseEnterpriseModel
{
    protected $table = 'sp_order_change_proposal_lines';

    protected function casts(): array
    {
        return [
            'line_number' => 'integer',
            'original_quantity' => 'decimal:4',
            'original_unit_price' => 'decimal:4',
            'original_delivery_date' => 'date',
            'proposed_quantity' => 'decimal:4',
            'proposed_unit_price' => 'decimal:4',
            'proposed_delivery_date' => 'date',
            'quantity_variance_percent' => 'decimal:4',
            'price_variance_percent' => 'decimal:4',
            'delivery_variance_days' => 'integer',
        ];
    }

    /**
     * Whether the supplier proposes anything different on this line.
     */
    public function hasChange(): bool
    {
        return $this->proposed_quantity !== null || $this->proposed_unit_price !== null || $this->proposed_delivery_date !== null;
    }

    /**
     * @return BelongsTo<OrderChangeProposal, $this>
     */
    public function proposal(): BelongsTo
    {
        return $this->belongsTo(OrderChangeProposal::class, 'proposal_id');
    }
}
