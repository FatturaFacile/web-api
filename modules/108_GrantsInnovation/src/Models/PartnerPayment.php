<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Cash contribution paid to an academic research partner (ETH, EPFL, SUPSI, ZHAW ...).
 *
 * @property string $project_id
 * @property string|null $milestone_id
 * @property string $partner_code
 * @property string|null $invoice_ref
 * @property string $amount
 * @property CarbonInterface|null $paid_at
 */
final class PartnerPayment extends BaseEnterpriseModel
{
    protected $table = 'grants_partner_payments';

    protected function casts(): array
    {
        return [
            'amount' => 'decimal:2',
            'paid_at' => 'date',
        ];
    }

    /** @return BelongsTo<InnovationProject, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(InnovationProject::class, 'project_id');
    }
}
