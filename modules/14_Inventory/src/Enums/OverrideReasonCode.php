<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

enum OverrideReasonCode: string
{
    case CustomerAgreement = 'customer_agreement';
    case DamagedPackaging = 'damaged_packaging';
    case Accessibility = 'accessibility';
    case SampleRequest = 'sample_request';
    case ManagerException = 'manager_exception';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
