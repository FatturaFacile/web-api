<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use App\Models\User;
use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Domain\Enums\ContractCategory;
use Modules\Contracts\Domain\Enums\CounterpartyType;
use Modules\Contracts\Domain\Enums\GoverningLaw;
use Modules\Contracts\Domain\Enums\IndexationRule;
use Modules\Contracts\Domain\Enums\RenewalType;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Documents\Models\DmsDocument;

/**
 * Aggregate root of Mod 098 Contract Lifecycle Management (CLM).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $legal_entity_id
 * @property string $contract_number
 * @property string $title
 * @property string|null $description
 * @property CounterpartyType $counterparty_type
 * @property string|null $counterparty_id
 * @property string|null $counterparty_name
 * @property ContractCategory $category
 * @property CarbonImmutable $effective_date
 * @property CarbonImmutable|null $initial_end_date
 * @property RenewalType $renewal_type
 * @property int|null $renewal_term_months
 * @property int $termination_notice_days
 * @property CarbonImmutable|null $last_valid_cancellation_date
 * @property string $total_contract_value
 * @property string $consumed_contract_value
 * @property string $currency
 * @property IndexationRule $indexation_rule
 * @property string|null $indexation_percentage
 * @property Carbon|null $last_indexed_at
 * @property CarbonImmutable|null $next_indexation_date
 * @property ContractAgreementStatus $status
 * @property bool $requires_double_signature_art_1341
 * @property GoverningLaw $governing_law
 * @property string|null $owner_user_id
 * @property string|null $dms_document_id
 * @property string|null $signature_envelope_id
 * @property Carbon|null $primary_signed_at
 * @property Carbon|null $double_signature_art_1341_signed_at
 * @property CarbonImmutable|null $notice_sent_date
 * @property string|null $notice_method
 * @property string|null $notice_protocol_reference
 * @property string|null $notice_attachment_id
 * @property bool $notice_is_late
 * @property int $current_version_number
 * @property array<string, mixed>|null $metadata
 */
final class ContractAgreement extends BaseEnterpriseModel
{
    protected $table = 'clm_contract_agreements';

    protected function casts(): array
    {
        return [
            'counterparty_type' => CounterpartyType::class,
            'category' => ContractCategory::class,
            'effective_date' => 'immutable_date',
            'initial_end_date' => 'immutable_date',
            'renewal_type' => RenewalType::class,
            'renewal_term_months' => 'integer',
            'termination_notice_days' => 'integer',
            'last_valid_cancellation_date' => 'immutable_date',
            'total_contract_value' => 'decimal:4',
            'consumed_contract_value' => 'decimal:4',
            'indexation_rule' => IndexationRule::class,
            'indexation_percentage' => 'decimal:4',
            'last_indexed_at' => 'datetime',
            'next_indexation_date' => 'immutable_date',
            'status' => ContractAgreementStatus::class,
            'requires_double_signature_art_1341' => 'boolean',
            'governing_law' => GoverningLaw::class,
            'primary_signed_at' => 'datetime',
            'double_signature_art_1341_signed_at' => 'datetime',
            'notice_sent_date' => 'immutable_date',
            'notice_is_late' => 'boolean',
            'current_version_number' => 'integer',
            'metadata' => 'array',
        ];
    }

    /**
     * @return HasMany<ContractAgreementClause, $this>
     */
    public function clauses(): HasMany
    {
        return $this->hasMany(ContractAgreementClause::class, 'contract_id')->orderBy('sort_order');
    }

    /**
     * @return HasMany<ClmContractObligation, $this>
     */
    public function obligations(): HasMany
    {
        return $this->hasMany(ClmContractObligation::class, 'contract_id')->orderBy('due_date');
    }

    /**
     * @return HasMany<ContractVersion, $this>
     */
    public function versions(): HasMany
    {
        return $this->hasMany(ContractVersion::class, 'contract_id')->orderByDesc('version_number');
    }

    /**
     * @return HasMany<ContractLinkedRecord, $this>
     */
    public function linkedRecords(): HasMany
    {
        return $this->hasMany(ContractLinkedRecord::class, 'contract_id')->orderBy('module_code');
    }

    /**
     * @return HasMany<ContractDeadlineEscalation, $this>
     */
    public function escalations(): HasMany
    {
        return $this->hasMany(ContractDeadlineEscalation::class, 'contract_id')->orderByDesc('notified_at');
    }

    /**
     * @return HasMany<ContractESignatureWorkflow, $this>
     */
    public function signatureWorkflows(): HasMany
    {
        return $this->hasMany(ContractESignatureWorkflow::class, 'contract_id')->orderByDesc('created_at');
    }

    /**
     * @return HasOne<ContractESignatureWorkflow, $this>
     */
    public function latestSignatureWorkflow(): HasOne
    {
        return $this->hasOne(ContractESignatureWorkflow::class, 'contract_id')->latestOfMany();
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function owner(): BelongsTo
    {
        return $this->belongsTo(User::class, 'owner_user_id');
    }

    /**
     * @return BelongsTo<DmsDocument, $this>
     */
    public function dmsDocument(): BelongsTo
    {
        return $this->belongsTo(DmsDocument::class, 'dms_document_id');
    }

    public function recalculateLastValidCancellationDate(): ?CarbonImmutable
    {
        $calculated = CancellationDeadlineCalculator::calculate(
            $this->initial_end_date,
            (int) $this->termination_notice_days,
            $this->renewal_type,
        );

        $this->last_valid_cancellation_date = $calculated;

        return $calculated;
    }

    public function hasOnerousClausesArt1341(): bool
    {
        return $this->clauses()->where('is_onerous_art_1341', true)->exists();
    }

    public function remainingValue(): string
    {
        $remaining = max(0.0, (float) $this->total_contract_value - (float) $this->consumed_contract_value);

        return number_format($remaining, 4, '.', '');
    }

    public function burnDownPercentage(): float
    {
        $total = (float) $this->total_contract_value;
        if ($total <= 0.0) {
            return 0.0;
        }

        return round(min(100.0, ((float) $this->consumed_contract_value / $total) * 100.0), 2);
    }
}
