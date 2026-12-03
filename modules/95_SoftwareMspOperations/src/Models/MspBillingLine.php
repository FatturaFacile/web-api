<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\BillingLineKind;
use Modules\SoftwareMspOperations\Domain\Enums\BillingLineStatus;

/**
 * Line staged for the customer invoice: recurring seat fee, pro-rata adjustment, SLA credit or hours pack. The source key makes the staging idempotent.
 *
 * @property BillingLineKind $kind
 * @property BillingLineStatus $status
 * @property string $quantity
 * @property string $unit_price
 * @property string $tax_rate
 * @property string $net_amount
 * @property Carbon|null $period_start
 * @property Carbon|null $period_end
 * @property Carbon|null $invoiced_at
 */
final class MspBillingLine extends BaseEnterpriseModel
{
    protected $table = 'msp_billing_lines';

    protected function casts(): array
    {
        return [
            'kind' => BillingLineKind::class,
            'status' => BillingLineStatus::class,
            'quantity' => 'decimal:4',
            'unit_price' => 'decimal:4',
            'tax_rate' => 'decimal:2',
            'net_amount' => 'decimal:2',
            'period_start' => 'date',
            'period_end' => 'date',
            'invoiced_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }
}
