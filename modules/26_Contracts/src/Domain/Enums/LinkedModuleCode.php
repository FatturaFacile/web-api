<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum LinkedModuleCode: string
{
    case MOD_039_SUBSCRIPTION = 'MOD_039_SUBSCRIPTION';
    case MOD_049_BLANKET_PO = 'MOD_049_BLANKET_PO';
    case MOD_015_VENDOR_BILL = 'MOD_015_VENDOR_BILL';
    case MOD_022_ACCRUAL = 'MOD_022_ACCRUAL';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.LINKED_MODULE.'.$this->value;
    }
}
