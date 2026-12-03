<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * The five compliance pillars of a subsidised asset.
 */
enum Pillar: string
{
    case Order = 'order';
    case Invoices = 'invoices';
    case Delivery = 'delivery';
    case Appraisal = 'appraisal';
    case F24Oic16 = 'f24_oic16';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
