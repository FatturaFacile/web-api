<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum RenewalType: string
{
    case FixedTerm = 'FixedTerm';
    case AutoRenewEvergreen = 'AutoRenewEvergreen';
    case Perpetual = 'Perpetual';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.RENEWAL_TYPE.'.$this->value;
    }
}
