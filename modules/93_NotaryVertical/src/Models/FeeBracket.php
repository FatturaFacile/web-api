<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Bracket of the repertory fee schedule (rows without tenant are the global reference schedule).
 *
 * @property string $jurisdiction
 * @property string $from_value
 * @property string|null $to_value
 * @property string $fixed_fee
 * @property string $percent
 */
final class FeeBracket extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'notary_fee_brackets';

    protected function casts(): array
    {
        return ['from_value' => 'decimal:2', 'to_value' => 'decimal:2', 'fixed_fee' => 'decimal:2', 'percent' => 'decimal:4'];
    }
}
