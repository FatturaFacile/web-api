<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Line of a distributor bill: sku, quantity and unit cost for one customer.
 *
 * @property string $quantity
 * @property string $unit_cost
 * @property string $total_cost
 */
final class MspDistributorInvoiceLine extends BaseEnterpriseModel
{
    protected $table = 'msp_distributor_invoice_lines';

    protected function casts(): array
    {
        return [
            'quantity' => 'decimal:2',
            'unit_cost' => 'decimal:4',
            'total_cost' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<MspDistributorInvoice, $this>
     */
    public function invoice(): BelongsTo
    {
        return $this->belongsTo(MspDistributorInvoice::class, 'distributor_invoice_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }
}
