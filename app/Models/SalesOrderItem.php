<?php

declare(strict_types=1);

namespace App\Models;

use Enterprise\MultiTenant\Concerns\StampsTenantFromParent;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class SalesOrderItem extends Model
{
    use HasFactory, HasUuids, StampsTenantFromParent;

    protected $fillable = [
        'sales_order_id',
        'product_id',
        'description',
        'quantity',
        'unit_price',
        'tax_rate',
        'discount_percentage',
        'line_total',
        'quantity_delivered',
        'pa_cig',
        'pa_cup',
        'nso_order_line_id',
    ];

    protected function casts(): array
    {
        return [
            'discount_percentage' => 'decimal:2',
            'line_total' => 'decimal:2',
            'quantity' => 'decimal:4',
            'quantity_delivered' => 'decimal:4',
            'quantity_reserved' => 'decimal:4',
            'quantity_invoiced' => 'decimal:4',
            'cost_price' => 'decimal:4',
            'tax_rate' => 'decimal:2',
            'unit_price' => 'decimal:4',
        ];
    }

    /**
     * @return BelongsTo<SalesOrder, $this>
     */
    public function salesOrder(): BelongsTo
    {
        return $this->belongsTo(SalesOrder::class);
    }
}
