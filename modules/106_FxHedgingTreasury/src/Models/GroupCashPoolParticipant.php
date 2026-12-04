<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Subsidiary taking part in a cash pool with its bank account and the intercompany current account.
 *
 * @property string $pool_id
 * @property string $subsidiary_company_id
 * @property string $subsidiary_bank_account_id
 * @property string|null $intercompany_current_account_id
 * @property string $jurisdiction
 * @property string|null $target_floor
 * @property string|null $target_ceiling
 * @property bool $is_active
 */
final class GroupCashPoolParticipant extends BaseEnterpriseModel
{
    protected $table = 'fxh_cash_pool_participants';

    protected function casts(): array
    {
        return [
            'target_floor' => 'decimal:2',
            'target_ceiling' => 'decimal:2',
            'is_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<GroupCashPoolStructure, $this> */
    public function pool(): BelongsTo
    {
        return $this->belongsTo(GroupCashPoolStructure::class, 'pool_id');
    }
}
