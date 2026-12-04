<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Contracts\Domain\Enums\LinkedModuleCode;

/**
 * Cross-module association linking a CLM ContractAgreement to Mod 039, Mod 049, Mod 015, or Mod 022 records.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $contract_id
 * @property LinkedModuleCode $module_code
 * @property string $linked_entity_type
 * @property string $linked_entity_id
 * @property string|null $external_reference
 * @property string $committed_amount
 * @property string $consumed_amount
 * @property string $currency
 * @property bool $sync_indexation
 * @property Carbon|null $last_synced_at
 * @property array<string, mixed>|null $metadata
 */
final class ContractLinkedRecord extends BaseEnterpriseModel
{
    protected $table = 'clm_contract_linked_records';

    protected function casts(): array
    {
        return [
            'module_code' => LinkedModuleCode::class,
            'committed_amount' => 'decimal:4',
            'consumed_amount' => 'decimal:4',
            'sync_indexation' => 'boolean',
            'last_synced_at' => 'datetime',
            'metadata' => 'array',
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
