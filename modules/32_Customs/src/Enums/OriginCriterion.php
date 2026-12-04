<?php

declare(strict_types=1);

namespace Modules\Customs\Enums;

/**
 * Origin criterion of a line (box 8 of the EUR.1): P wholly obtained, W obtained with processing (the tariff heading of the
 * product is stated), Q obtained with a percentage rule, Y obtained with a maximum share of non-originating materials (the share
 * of the ex-works price is stated), X cumulation (EUR-MED).
 */
enum OriginCriterion: string
{
    case WhollyObtained = 'P';
    case Processed = 'W';
    case Percentage = 'Q';
    case MaxNonOriginating = 'Y';
    case Cumulation = 'X';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
