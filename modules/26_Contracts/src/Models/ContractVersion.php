<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Immutable version snapshot of a CLM ContractAgreement (Mod 007 DMS-integrated).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $contract_id
 * @property int $version_number
 * @property string $change_summary
 * @property array<string, mixed>|null $diff_payload
 * @property array<string, mixed>|null $snapshot_payload
 * @property string|null $document_file_id
 * @property string $content_hash
 */
final class ContractVersion extends BaseEnterpriseModel
{
    protected $table = 'clm_contract_versions';

    protected function casts(): array
    {
        return [
            'version_number' => 'integer',
            'diff_payload' => 'array',
            'snapshot_payload' => 'array',
        ];
    }

    /**
     * @return BelongsTo<ContractAgreement, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(ContractAgreement::class, 'contract_id');
    }
}
