<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Models;

use App\Models\Contact;
use Database\Factories\RmaAuthorizationFactory;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;
use Modules\RmaEngine\Domain\Enums\ReturnChannel;
use Modules\RmaEngine\Domain\Enums\RmaStatus;

/**
 * Aggregate root of a return: the customer, the original sale (order, invoice or POS receipt), the lines, the carrier data and the lifecycle
 * timestamps. Every status change goes through RmaStateMachine so the history stays complete.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $legal_entity_id
 * @property string $rma_number
 * @property string $customer_id
 * @property string|null $original_sales_order_id
 * @property string|null $original_sales_invoice_id
 * @property string|null $original_pos_order_id
 * @property ReturnChannel $return_channel
 * @property RmaStatus $status
 * @property FiscalCountry $fiscal_country
 * @property string $currency
 * @property string|null $warehouse_id
 * @property string|null $carrier_code
 * @property string|null $tracking_number
 * @property string|null $return_label_url
 * @property string|null $rma_barcode
 * @property Carbon|null $requested_at
 * @property Carbon|null $approved_at
 * @property Carbon|null $in_transit_at
 * @property Carbon|null $received_at
 * @property Carbon|null $inspected_at
 * @property Carbon|null $settled_at
 * @property Carbon|null $rejected_at
 * @property string|null $notes
 * @property string|null $rejection_reason
 * @property bool $window_overridden
 * @property string $total_refund_amount
 * @property array<string, mixed>|null $settlement_summary
 * @property Collection<int, RmaAuthorizationLine> $lines
 */
final class RmaAuthorization extends BaseEnterpriseModel
{
    protected $table = 'rma_authorizations';

    protected function casts(): array
    {
        return [
            'return_channel' => ReturnChannel::class,
            'status' => RmaStatus::class,
            'fiscal_country' => FiscalCountry::class,
            'requested_at' => 'datetime',
            'approved_at' => 'datetime',
            'in_transit_at' => 'datetime',
            'received_at' => 'datetime',
            'inspected_at' => 'datetime',
            'settled_at' => 'datetime',
            'rejected_at' => 'datetime',
            'window_overridden' => 'boolean',
            'total_refund_amount' => 'decimal:2',
            'settlement_summary' => 'array',
        ];
    }

    protected static function newFactory(): Factory
    {
        return RmaAuthorizationFactory::new();
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return HasMany<RmaAuthorizationLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(RmaAuthorizationLine::class, 'rma_id');
    }

    /**
     * @return HasMany<RmaStatusHistoryEntry, $this>
     */
    public function history(): HasMany
    {
        return $this->hasMany(RmaStatusHistoryEntry::class, 'rma_id')->orderBy('created_at');
    }

    /**
     * @return HasMany<RmaInspectionLog, $this>
     */
    public function inspectionLogs(): HasMany
    {
        return $this->hasMany(RmaInspectionLog::class, 'rma_id')->orderBy('created_at');
    }

    /**
     * @return HasMany<RmaLinkedDocument, $this>
     */
    public function documents(): HasMany
    {
        return $this->hasMany(RmaLinkedDocument::class, 'rma_id')->orderBy('created_at');
    }
}
