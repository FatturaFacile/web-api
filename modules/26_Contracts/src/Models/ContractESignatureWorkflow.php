<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Contracts\Domain\Enums\GoverningLaw;

/**
 * Electronic signature workflow state for a CLM ContractAgreement (Mod 036 + Art. 1341-1342 c.c. Double Signature).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $contract_id
 * @property string|null $contract_version_id
 * @property string|null $envelope_id
 * @property GoverningLaw $governing_law
 * @property string $jurisdiction
 * @property bool $requires_double_signature_art_1341
 * @property list<string>|null $onerous_clause_ids
 * @property list<array{id: string, code: string, title: string}>|null $onerous_clause_summary
 * @property string $status
 * @property string $signer_name
 * @property string $signer_email
 * @property Carbon|null $primary_signature_signed_at
 * @property string|null $primary_signature_hash
 * @property Carbon|null $double_signature_signed_at
 * @property string|null $double_signature_hash
 * @property string|null $double_signature_acknowledgment_text
 * @property Carbon|null $sent_at
 * @property Carbon|null $completed_at
 */
final class ContractESignatureWorkflow extends BaseEnterpriseModel
{
    protected $table = 'clm_contract_signatures';

    protected function casts(): array
    {
        return [
            'governing_law' => GoverningLaw::class,
            'requires_double_signature_art_1341' => 'boolean',
            'onerous_clause_ids' => 'array',
            'onerous_clause_summary' => 'array',
            'primary_signature_signed_at' => 'datetime',
            'double_signature_signed_at' => 'datetime',
            'sent_at' => 'datetime',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<ContractAgreement, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(ContractAgreement::class, 'contract_id');
    }

    /**
     * @return BelongsTo<ContractVersion, $this>
     */
    public function version(): BelongsTo
    {
        return $this->belongsTo(ContractVersion::class, 'contract_version_id');
    }
}
