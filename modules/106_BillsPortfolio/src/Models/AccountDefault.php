<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * The ledger account of a portfolio posting role. Rows without a tenant are the seeded defaults (read-only); a company row of the same role overrides
 * them.
 *
 * @property string $role
 * @property string $account_code
 * @property string $account_name
 * @property string $account_type
 * @property string $normal_balance
 * @property bool $is_active
 */
final class AccountDefault extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'portfolio_account_defaults';

    protected function casts(): array
    {
        return ['is_active' => 'boolean'];
    }
}
