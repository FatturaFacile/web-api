<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;

/**
 * Ledger account a tenant chose for a posting role.
 *
 * @property HedgingAccountRole $role
 * @property string $account_id
 */
final class AccountMapping extends BaseEnterpriseModel
{
    protected $table = 'fxh_account_mappings';

    protected function casts(): array
    {
        return [
            'role' => HedgingAccountRole::class,
        ];
    }
}
