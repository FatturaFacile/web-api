<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Models;

use App\Models\Product;
use Database\Factories\RmaAuthorizationLineFactory;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\RmaEngine\Domain\Enums\FinancialResolution;
use Modules\RmaEngine\Domain\Enums\InspectionDisposition;
use Modules\RmaEngine\Domain\Enums\ReturnReasonCode;

/**
 * One product line of a return, tied to the line of the original sale. Quantities: requested by the customer, approved by customer service,
 * received by the warehouse.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $rma_id
 * @property string|null $original_order_line_id
 * @property string|null $original_invoice_line_id
 * @property string|null $original_pos_line_id
 * @property string $product_id
 * @property string|null $description
 * @property string|null $supplier_id
 * @property string|null $lot_or_serial_id
 * @property string|null $lot_number
 * @property string|null $serial_number
 * @property string $requested_qty
 * @property string $received_qty
 * @property string $approved_qty
 * @property string $unit_price
 * @property string|null $tax_rate_id
 * @property string $tax_rate
 * @property ReturnReasonCode $return_reason_code
 * @property InspectionDisposition|null $inspection_disposition
 * @property FinancialResolution|null $financial_resolution
 * @property string $restocking_fee_percent
 * @property string $restocking_fee_amount
 * @property string $net_refund_amount
 * @property string|null $replacement_product_id
 * @property string|null $disposition_warehouse_id
 * @property string|null $inspection_notes
 * @property list<array<string, mixed>>|null $photo_attachments
 * @property Carbon|null $settled_at
 */
final class RmaAuthorizationLine extends BaseEnterpriseModel
{
    protected $table = 'rma_authorization_lines';

    protected function casts(): array
    {
        return [
            'requested_qty' => 'decimal:4',
            'received_qty' => 'decimal:4',
            'approved_qty' => 'decimal:4',
            'unit_price' => 'decimal:4',
            'tax_rate' => 'decimal:2',
            'return_reason_code' => ReturnReasonCode::class,
            'inspection_disposition' => InspectionDisposition::class,
            'financial_resolution' => FinancialResolution::class,
            'restocking_fee_percent' => 'decimal:2',
            'restocking_fee_amount' => 'decimal:2',
            'net_refund_amount' => 'decimal:2',
            'photo_attachments' => 'array',
            'settled_at' => 'datetime',
        ];
    }

    protected static function newFactory(): Factory
    {
        return RmaAuthorizationLineFactory::new();
    }

    /**
     * @return BelongsTo<RmaAuthorization, $this>
     */
    public function rma(): BelongsTo
    {
        return $this->belongsTo(RmaAuthorization::class, 'rma_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }
}
