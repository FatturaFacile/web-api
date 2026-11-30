<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Invoice issued for a contract and billing period.
 *
 * @property string $vigilance_contract_id
 * @property Carbon $period_start
 * @property Carbon $period_end
 * @property string $invoice_id
 * @property bool $recurring_fee_billed
 * @property int $extra_callouts_count
 * @property string $recurring_net
 * @property string $extra_net
 * @property string $total_net
 * @property string $currency
 * @property string|null $created_by
 */
final class ContractInvoice extends BaseEnterpriseModel
{
    protected $table = 'psv_contract_invoices';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'recurring_fee_billed' => 'boolean',
            'extra_callouts_count' => 'integer',
            'recurring_net' => 'decimal:2',
            'extra_net' => 'decimal:2',
            'total_net' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<VigilanceContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(VigilanceContract::class, 'vigilance_contract_id');
    }
}
