<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;

/**
 * Default mapping template (reference data): the statement line and a suggested account code for a posting role, per jurisdiction.
 *
 * @property string $jurisdiction
 * @property HedgingAccountRole $role
 * @property string $statement_reference
 * @property string $suggested_code
 * @property string $label_key
 */
final class AccountTemplate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'fxh_account_templates';

    protected function casts(): array
    {
        return [
            'role' => HedgingAccountRole::class,
        ];
    }
}
