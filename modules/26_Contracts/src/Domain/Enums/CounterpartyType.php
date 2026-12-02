<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum CounterpartyType: string
{
    case Customer = 'Customer';
    case Vendor = 'Vendor';
    case Landlord = 'Landlord';
    case Insurer = 'Insurer';
    case Partner = 'Partner';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.COUNTERPARTY_TYPE.'.$this->value;
    }
}
