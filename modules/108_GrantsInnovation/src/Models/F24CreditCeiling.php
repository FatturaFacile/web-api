<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\GrantsInnovation\Domain\Enums\QuotaStatus;

/**
 * Annual F24 compensation quota of a tax credit, locked until the unlock conditions are met.
 *
 * @property string $project_id
 * @property string|null $dossier_id
 * @property string $tax_code
 * @property int $installment_year
 * @property int $installment_number
 * @property int $total_installments
 * @property string $allocated_quota_amount
 * @property string $utilized_amount
 * @property string $available_balance
 * @property bool $unlock_condition_met
 * @property QuotaStatus $status
 */
final class F24CreditCeiling extends BaseEnterpriseModel
{
    protected $table = 'grants_f24_credit_ceilings';

    protected function casts(): array
    {
        return [
            'status' => QuotaStatus::class,
            'allocated_quota_amount' => 'decimal:2',
            'utilized_amount' => 'decimal:2',
            'available_balance' => 'decimal:2',
            'unlock_condition_met' => 'boolean',
        ];
    }

    /** @return BelongsTo<Transition50Dossier, $this> */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(Transition50Dossier::class, 'dossier_id');
    }

    /** @return BelongsTo<InnovationProject, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(InnovationProject::class, 'project_id');
    }
}
