<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Kind of component of the parametric bill of materials.
 */
enum BomComponentType: string
{
    case ACETATE_SHEET = 'ACETATE_SHEET';
    case METAL_PART = 'METAL_PART';
    case HINGE = 'HINGE';
    case CORE_WIRE = 'CORE_WIRE';
    case NOSE_PAD = 'NOSE_PAD';
    case GALVANIC_FINISH = 'GALVANIC_FINISH';
    case LENS = 'LENS';
    case CASE = 'CASE';
    case CLOTH = 'CLOTH';
    case PACKAGING = 'PACKAGING';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function isSheet(): bool
    {
        return $this === self::ACETATE_SHEET;
    }
}
