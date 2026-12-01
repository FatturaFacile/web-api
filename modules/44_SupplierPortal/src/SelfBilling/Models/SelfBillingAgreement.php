<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\SelfBilling\Enums\AgreementStatus;
use Modules\SupplierPortal\SelfBilling\Enums\Frequency;
use Modules\SupplierPortal\SelfBilling\Enums\FiscalRegime;
use Modules\SupplierPortal\SelfBilling\Enums\SourceType;

/**
 * The prior formal agreement under which the company issues invoices (or credit documents) on behalf of a contracted
 * supplier. It holds the fiscal procedure, the numbering series of the documents, the evidence that the supplier
 * accepted the procedure and the approval trail.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $agreement_number
 * @property string $status
 * @property string $fiscal_regime
 * @property string|null $document_type
 * @property string $source_type
 * @property string $frequency
 * @property Carbon $effective_from
 * @property Carbon|null $effective_to
 * @property string $series_prefix
 * @property int $series_next_number
 * @property int|null $series_year
 * @property bool $series_yearly_reset
 * @property int $series_padding
 * @property string $currency
 * @property string|null $document_language
 * @property string|null $supplier_fiscal_regime
 * @property string|null $default_vat_rate
 * @property string|null $default_vat_nature
 * @property string|null $vat_legal_reference
 * @property int $payment_terms_days
 * @property string|null $payment_terms_code
 * @property Carbon|null $acceptance_signed_on
 * @property string|null $acceptance_reference
 * @property string|null $acceptance_document_path
 * @property string|null $acceptance_source
 * @property Carbon|null $accepted_at
 * @property string|null $accepted_ip
 * @property string|null $accepted_user_agent
 * @property string|null $accepted_portal_access_id
 * @property string|null $accepted_by_label
 * @property string|null $created_by
 * @property string|null $submitted_by
 * @property Carbon|null $submitted_at
 * @property string|null $decided_by
 * @property Carbon|null $decided_at
 * @property string|null $status_reason
 * @property Carbon|null $last_period_to
 * @property Carbon|null $next_run_on
 * @property Carbon|null $last_run_at
 * @property string|null $notes
 * @property Supplier|null $supplier
 */
final class SelfBillingAgreement extends BaseEnterpriseModel
{
    protected $table = 'sp_self_billing_agreements';

    protected function casts(): array
    {
        return [
            'effective_from' => 'date',
            'effective_to' => 'date',
            'acceptance_signed_on' => 'date',
            'accepted_at' => 'datetime',
            'submitted_at' => 'datetime',
            'decided_at' => 'datetime',
            'last_period_to' => 'date',
            'next_run_on' => 'date',
            'last_run_at' => 'datetime',
            'series_yearly_reset' => 'boolean',
            'series_next_number' => 'integer',
            'series_year' => 'integer',
            'series_padding' => 'integer',
            'payment_terms_days' => 'integer',
            'default_vat_rate' => 'decimal:2',
        ];
    }

    public function statusEnum(): AgreementStatus
    {
        return AgreementStatus::from($this->status);
    }

    public function regimeEnum(): FiscalRegime
    {
        return FiscalRegime::from($this->fiscal_regime);
    }

    public function sourceTypeEnum(): SourceType
    {
        return SourceType::from($this->source_type);
    }

    public function frequencyEnum(): Frequency
    {
        return Frequency::from($this->frequency);
    }

    public function isAccepted(): bool
    {
        return $this->acceptance_signed_on !== null || $this->accepted_at !== null;
    }

    /**
     * Whether the agreement can bill on $date: active and inside its validity.
     */
    public function isBillableOn(\DateTimeInterface $date): bool
    {
        $day = $date->format('Y-m-d');

        return $this->status === AgreementStatus::Active->value
            && $day >= $this->effective_from->toDateString()
            && ($this->effective_to === null || $day <= $this->effective_to->toDateString());
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }

    /**
     * @return HasMany<SelfBillingRun, $this>
     */
    public function runs(): HasMany
    {
        return $this->hasMany(SelfBillingRun::class, 'agreement_id');
    }
}
