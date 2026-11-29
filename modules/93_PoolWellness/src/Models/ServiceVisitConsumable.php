<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\PoolWellness\Domain\Enums\BillingStatus;
use Modules\PoolWellness\Domain\Enums\ChemicalCode;
use Modules\PoolWellness\Domain\Enums\InvoiceChannel;

/**
 * Chemical or spare part used in a visit: deducted from the technician's van stock and, when outside the contract, staged for periodic invoicing.
 *
 * @property string $visit_id
 * @property string|null $product_id
 * @property ChemicalCode|null $chemical_code
 * @property string $description
 * @property string $quantity
 * @property string $unit
 * @property string $unit_price
 * @property string $total_net
 * @property bool $from_van_stock
 * @property BillingStatus $billing_status
 * @property InvoiceChannel|null $invoice_channel
 * @property string $vat_rate
 */
final class ServiceVisitConsumable extends BaseEnterpriseModel
{
    protected $table = 'pool_service_visit_consumables';

    protected function casts(): array
    {
        return [
            'chemical_code' => ChemicalCode::class,
            'billing_status' => BillingStatus::class,
            'invoice_channel' => InvoiceChannel::class,
            'quantity' => 'decimal:3',
            'unit_price' => 'decimal:4',
            'total_net' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'from_van_stock' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<ServiceVisit, $this>
     */
    public function visit(): BelongsTo
    {
        return $this->belongsTo(ServiceVisit::class, 'visit_id');
    }
}
