<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRuleType;

/**
 * Configured split rule of a party of the surgical team.
 *
 * @property FeeRole $role
 * @property string|null $tariff_code
 * @property FeeRuleType $rule_type
 * @property string $rule_value
 * @property bool $deduct_room_rental
 * @property bool $deduct_materials
 * @property bool $is_active
 */
final class FeeSplitRule extends BaseEnterpriseModel
{
    protected $table = 'fee_split_rules';

    protected function casts(): array
    {
        return [
            'role' => FeeRole::class,
            'rule_type' => FeeRuleType::class,
            'rule_value' => 'decimal:2',
            'deduct_room_rental' => 'boolean',
            'deduct_materials' => 'boolean',
            'is_active' => 'boolean',
        ];
    }
}
