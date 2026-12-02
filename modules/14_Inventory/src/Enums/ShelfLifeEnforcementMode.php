<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

/**
 * What happens when a pick breaks a rule: `hard_block` refuses it unless a manager overrides, `warn_with_override`
 * asks the operator to confirm with a manager's authorization. Both leave an audit record when overridden.
 */
enum ShelfLifeEnforcementMode: string
{
    case HardBlock = 'hard_block';
    case WarnWithOverride = 'warn_with_override';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
