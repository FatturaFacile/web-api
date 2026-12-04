<?php

declare(strict_types=1);

namespace Modules\Procurement\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Goods received not invoiced of one purchase order line at the end of a GR/IR closing period.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $run_id
 * @property string $purchase_order_id
 * @property string $purchase_order_line_id
 * @property string|null $supplier_id
 * @property string|null $currency
 * @property string $exchange_rate
 * @property string $ordered_quantity
 * @property string $received_quantity
 * @property string $returned_quantity
 * @property string $invoiced_quantity
 * @property string $open_quantity
 * @property string $over_invoiced_quantity
 * @property string $unit_price
 * @property string $amount
 * @property string $amount_base
 */
final class GrIrClosingLine extends BaseEnterpriseModel
{
    protected $table = 'grir_closing_lines';

    /**
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return [
            'exchange_rate' => 'decimal:6',
            'ordered_quantity' => 'decimal:4',
            'received_quantity' => 'decimal:4',
            'returned_quantity' => 'decimal:4',
            'invoiced_quantity' => 'decimal:4',
            'open_quantity' => 'decimal:4',
            'over_invoiced_quantity' => 'decimal:4',
            'unit_price' => 'decimal:6',
            'amount' => 'decimal:2',
            'amount_base' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<GrIrClosingRun, $this>
     */
    public function run(): BelongsTo
    {
        return $this->belongsTo(GrIrClosingRun::class, 'run_id');
    }
}
