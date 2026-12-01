<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum GoverningLaw: string
{
    case CH_OR = 'CH_OR';
    case IT_CC = 'IT_CC';
    case OTHER = 'OTHER';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.GOVERNING_LAW.'.$this->value;
    }

    public function signatureJurisdiction(): string
    {
        return match ($this) {
            self::CH_OR => 'ZertES',
            self::IT_CC, self::OTHER => 'eIDAS',
        };
    }
}
