<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Contracts\Domain\Enums\ClauseCategory;

/**
 * Contract-level clause instance cloned from a template or custom-authored.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $contract_id
 * @property string|null $clause_template_id
 * @property string $clause_code
 * @property ClauseCategory $category
 * @property string $title
 * @property string $body
 * @property bool $is_onerous_art_1341
 * @property bool $is_custom_override
 * @property int $clause_version
 * @property int $sort_order
 * @property Carbon|null $art_1341_acknowledged_at
 * @property string|null $art_1341_acknowledged_by
 */
final class ContractAgreementClause extends BaseEnterpriseModel
{
    protected $table = 'clm_contract_agreement_clauses';

    protected function casts(): array
    {
        return [
            'category' => ClauseCategory::class,
            'is_onerous_art_1341' => 'boolean',
            'is_custom_override' => 'boolean',
            'clause_version' => 'integer',
            'sort_order' => 'integer',
            'art_1341_acknowledged_at' => 'datetime',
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
     * @return BelongsTo<ContractClauseTemplate, $this>
     */
    public function template(): BelongsTo
    {
        return $this->belongsTo(ContractClauseTemplate::class, 'clause_template_id');
    }
}
