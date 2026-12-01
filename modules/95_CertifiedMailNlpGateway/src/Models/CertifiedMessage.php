<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Direction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;

/**
 * An inbound or outbound certified legal message with its preserved envelope, signature verdict, NLP reading, ERP links and workflow state.
 *
 * @property string $certified_mail_account_id
 * @property string $message_id
 * @property string|null $pec_message_id
 * @property string|null $thread_id
 * @property Direction $direction
 * @property ProviderType $provider_type
 * @property string|null $subject
 * @property string|null $from_address
 * @property array<int, string>|null $to_addresses
 * @property CarbonInterface|null $sent_at
 * @property CarbonInterface|null $received_at
 * @property array<string, string>|null $headers
 * @property string|null $body_text
 * @property int|null $imap_uid
 * @property string|null $eml_path
 * @property string|null $eml_sha256
 * @property string|null $postacert_path
 * @property string|null $postacert_sha256
 * @property string|null $daticert_path
 * @property string|null $daticert_sha256
 * @property array<string, mixed>|null $daticert
 * @property string|null $signature_path
 * @property string|null $signature_sha256
 * @property SignatureStatus $signature_status
 * @property array<string, mixed>|null $signature_details
 * @property string|null $language
 * @property ActCategory $act_category
 * @property string $confidence
 * @property string|null $issuing_authority
 * @property string|null $tax_id
 * @property string|null $case_reference
 * @property string|null $amount
 * @property string|null $currency
 * @property string|null $summary
 * @property array<string, mixed>|null $analysis
 * @property string|null $customer_id
 * @property string|null $supplier_id
 * @property string|null $employee_id
 * @property string|null $legal_case_id
 * @property string|null $project_id
 * @property string|null $link_method
 * @property TriageStatus $triage_status
 * @property string|null $assigned_user_id
 * @property string|null $assigned_role
 * @property CarbonInterface|null $taken_charge_at
 * @property string|null $acknowledged_by
 * @property CarbonInterface|null $acknowledged_at
 * @property int $escalation_level
 * @property CarbonInterface|null $escalated_at
 * @property array<int, string>|null $escalated_to_user_ids
 * @property UrgencyLevel|null $urgency_level
 * @property CarbonInterface|null $next_due_at
 * @property string|null $receipt_status
 * @property PreservationState $preservation_state
 * @property string|null $preservation_batch_id
 * @property CarbonInterface|null $preserved_at
 * @property string|null $preservation_hash
 */
final class CertifiedMessage extends BaseEnterpriseModel
{
    protected $table = 'certified_messages';

    protected function casts(): array
    {
        return [
            'direction' => Direction::class,
            'provider_type' => ProviderType::class,
            'signature_status' => SignatureStatus::class,
            'act_category' => ActCategory::class,
            'triage_status' => TriageStatus::class,
            'urgency_level' => UrgencyLevel::class,
            'preservation_state' => PreservationState::class,
            'to_addresses' => 'array',
            'headers' => 'array',
            'daticert' => 'array',
            'signature_details' => 'array',
            'analysis' => 'array',
            'escalated_to_user_ids' => 'array',
            'amount' => 'decimal:2',
            'confidence' => 'decimal:3',
            'escalation_level' => 'integer',
            'imap_uid' => 'integer',
            'sent_at' => 'datetime',
            'received_at' => 'datetime',
            'taken_charge_at' => 'datetime',
            'acknowledged_at' => 'datetime',
            'escalated_at' => 'datetime',
            'next_due_at' => 'datetime',
            'preserved_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<CertifiedMailAccount, $this> */
    public function account(): BelongsTo
    {
        return $this->belongsTo(CertifiedMailAccount::class, 'certified_mail_account_id');
    }

    /** @return HasMany<CertifiedMessageAttachment, $this> */
    public function attachments(): HasMany
    {
        return $this->hasMany(CertifiedMessageAttachment::class, 'certified_message_id');
    }

    /** @return HasMany<CertifiedReceipt, $this> */
    public function receipts(): HasMany
    {
        return $this->hasMany(CertifiedReceipt::class, 'certified_message_id')->orderBy('issued_at');
    }

    /** @return HasMany<ExtractedLegalDeadline, $this> */
    public function deadlines(): HasMany
    {
        return $this->hasMany(ExtractedLegalDeadline::class, 'certified_message_id')->orderBy('due_at');
    }

    public function isAcknowledged(): bool
    {
        return $this->acknowledged_at !== null;
    }
}
