<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\ProposalStatus;

/**
 * Renewal proposal of a prepaid-hours contract: the quote opened when the balance fell under the threshold.
 *
 * @property ProposalStatus $status
 * @property string $pack_hours
 * @property string $unit_price
 * @property string $net_amount
 * @property string $balance_at_trigger
 * @property Carbon|null $notified_at
 */
final class MspRenewalProposal extends BaseEnterpriseModel
{
    protected $table = 'msp_renewal_proposals';

    protected function casts(): array
    {
        return [
            'status' => ProposalStatus::class,
            'pack_hours' => 'decimal:2',
            'unit_price' => 'decimal:2',
            'net_amount' => 'decimal:2',
            'balance_at_trigger' => 'decimal:4',
            'notified_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<MspContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(MspContract::class, 'msp_contract_id');
    }
}
