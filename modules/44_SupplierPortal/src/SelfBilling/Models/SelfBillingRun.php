<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\SelfBilling\Enums\RunStatus;

/**
 * A billing run: the sources of one agreement billed together in one document, with its number, totals by VAT rate and
 * stored artefacts. Amounts are exact decimal strings.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $agreement_id
 * @property string $supplier_id
 * @property string $status
 * @property string $trigger
 * @property string $fiscal_regime
 * @property string|null $document_type
 * @property string $source_type
 * @property Carbon $period_from
 * @property Carbon $period_to
 * @property string $currency
 * @property string|null $document_language
 * @property string|null $document_number
 * @property Carbon|null $document_date
 * @property int|null $sequence_year
 * @property int|null $sequence_number
 * @property int $line_count
 * @property string $total_net
 * @property string $total_tax
 * @property string $total_gross
 * @property list<array{rate: string, nature: string|null, legal_reference: string|null, taxable: string, tax: string}>|null $vat_breakdown
 * @property array<string, mixed>|null $structured_document
 * @property string|null $payment_reference
 * @property Carbon|null $payment_due_date
 * @property string|null $storage_disk
 * @property string|null $xml_path
 * @property string|null $pdf_path
 * @property string|null $json_path
 * @property string|null $xml_sha256
 * @property string|null $pdf_sha256
 * @property int $generation_count
 * @property string|null $sdi_file_name
 * @property string|null $sdi_progressive
 * @property string|null $sdi_identifier
 * @property string|null $sdi_status
 * @property Carbon|null $sdi_sent_at
 * @property Carbon|null $sdi_outcome_at
 * @property string|null $sdi_error
 * @property string|null $created_by
 * @property Carbon|null $generated_at
 * @property string|null $generated_by
 * @property Carbon|null $issued_at
 * @property string|null $issued_by
 * @property Carbon|null $cancelled_at
 * @property string|null $cancelled_by
 * @property string|null $cancel_reason
 * @property SelfBillingAgreement|null $agreement
 * @property Supplier|null $supplier
 */
final class SelfBillingRun extends BaseEnterpriseModel
{
    /** SDI states of an issued Italian document. */
    public const string SdiSent = 'SENT';

    public const string SdiUndelivered = 'UNDELIVERED';

    public const string SdiDelivered = 'DELIVERED';

    public const string SdiAccepted = 'ACCEPTED';

    public const string SdiRejected = 'REJECTED';

    public const string SdiFailed = 'FAILED';

    /** SDI states after which the document exists for the tax authority and cannot be cancelled here. */
    public const array SdiLockedStates = [self::SdiSent, self::SdiUndelivered, self::SdiDelivered, self::SdiAccepted];

    protected $table = 'sp_self_billing_runs';

    protected function casts(): array
    {
        return [
            'period_from' => 'date',
            'period_to' => 'date',
            'document_date' => 'date',
            'payment_due_date' => 'date',
            'generated_at' => 'datetime',
            'issued_at' => 'datetime',
            'cancelled_at' => 'datetime',
            'sdi_sent_at' => 'datetime',
            'sdi_outcome_at' => 'datetime',
            'vat_breakdown' => 'array',
            'structured_document' => 'array',
            'line_count' => 'integer',
            'total_net' => 'decimal:2',
            'total_tax' => 'decimal:2',
            'total_gross' => 'decimal:2',
            'sequence_year' => 'integer',
            'sequence_number' => 'integer',
            'generation_count' => 'integer',
        ];
    }

    public function statusEnum(): RunStatus
    {
        return RunStatus::from($this->status);
    }

    /**
     * @return BelongsTo<SelfBillingAgreement, $this>
     */
    public function agreement(): BelongsTo
    {
        return $this->belongsTo(SelfBillingAgreement::class, 'agreement_id');
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }

    /**
     * @return HasMany<SelfBillingRunLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(SelfBillingRunLine::class, 'run_id')->orderBy('line_number');
    }
}
