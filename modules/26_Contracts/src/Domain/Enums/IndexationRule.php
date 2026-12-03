<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum IndexationRule: string
{
    case None = 'None';
    case CH_LIK = 'CH_LIK';
    case IT_ISTAT_FOI = 'IT_ISTAT_FOI';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.INDEXATION_RULE.'.$this->value;
    }
}
