<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Models;

use App\Models\Product;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;

/**
 * Goods of one delivery (one product, one batch or serial number) held by the partner. The statutory deadline starts at the delivery date; every
 * consumption, return and invoice at the expiry reduces the open quantity.
 *
 * @property string $agreement_id
 * @property string|null $source_delivery_note_ddt_id
 * @property string|null $source_ddt_number
 * @property CarbonInterface|null $source_ddt_date
 * @property CarbonInterface $delivery_date
 * @property CarbonInterface $statutory_1year_deadline_date
 * @property string $product_id
 * @property string|null $batch_or_serial_number
 * @property float $initial_delivered_qty
 * @property float $consumed_invoiced_qty
 * @property float $returned_to_main_stock_qty
 * @property float $remaining_open_qty_at_partner
 * @property float $agreed_unit_price_at_delivery
 * @property string $currency
 * @property string|null $vat_rate_id
 * @property float $tax_rate
 * @property LotStatus $status
 * @property CarbonInterface|null $notified_30d_at
 * @property CarbonInterface|null $notified_7d_at
 * @property CarbonInterface|null $closed_at
 */
final class ConsignmentStockLotPosition extends BaseEnterpriseModel
{
    protected $table = 'consignment_stock_lot_positions';

    protected function casts(): array
    {
        return [
            'source_ddt_date' => 'date',
            'delivery_date' => 'date',
            'statutory_1year_deadline_date' => 'date',
            'initial_delivered_qty' => 'float',
            'consumed_invoiced_qty' => 'float',
            'returned_to_main_stock_qty' => 'float',
            'remaining_open_qty_at_partner' => 'float',
            'agreed_unit_price_at_delivery' => 'float',
            'tax_rate' => 'float',
            'status' => LotStatus::class,
            'notified_30d_at' => 'datetime',
            'notified_7d_at' => 'datetime',
            'closed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<ConsignmentAndApprovalStockAgreement, $this>
     */
    public function agreement(): BelongsTo
    {
        return $this->belongsTo(ConsignmentAndApprovalStockAgreement::class, 'agreement_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }
}
