<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum ContractCategory: string
{
    case SalesMsa = 'SalesMsa';
    case SaaSSubscription = 'SaaSSubscription';
    case SupplierFramework = 'SupplierFramework';
    case FacilityLease = 'FacilityLease';
    case Insurance = 'Insurance';
    case Maintenance = 'Maintenance';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.CATEGORY.'.$this->value;
    }
}
