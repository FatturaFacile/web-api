<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\CorporateInsurance\Domain\Enums\ClaimCostType;

/**
 * A line of the cost ledger of a claim: internal repair order, supplier repair invoice, appraisal fee or an indemnity receipt.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property Carbon|null $created_at
 * @property Carbon|null $updated_at
 * @property Carbon|null $deleted_at
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 * @property string $claim_id
 * @property ClaimCostType $cost_type
 * @property string $description
 * @property Carbon $cost_date
 * @property string $amount
 * @property string|null $supplier_id
 * @property string|null $cost_center_id
 * @property string|null $document_reference
 * @property string|null $journal_entry_id
 */
final class ClaimCost extends BaseEnterpriseModel
{
    protected $table = 'corporate_claim_costs';

    protected function casts(): array
    {
        return [
            'cost_type' => ClaimCostType::class,
            'cost_date' => 'date',
            'amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<CorporateClaim, $this> */
    public function claim(): BelongsTo
    {
        return $this->belongsTo(CorporateClaim::class, 'claim_id');
    }
}
