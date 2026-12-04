<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Enums;

use Modules\PrintDesigner\Domain\Enums\Concerns\HasValues;

/**
 * Sheet formats of the designer. The size is in millimetres, portrait.
 */
enum PageSize: string
{
    use HasValues;

    case A4 = 'a4';
    case A5 = 'a5';
    case THERMAL_80MM = 'thermal_80mm';
    case CUSTOM_LABEL = 'custom_label';

    /** Default length of a thermal roll ticket when the template sets none. */
    public const float THERMAL_DEFAULT_HEIGHT_MM = 297.0;

    /**
     * @return array{width: float, height: float}
     */
    public function dimensionsMm(Orientation $orientation, ?float $customWidth = null, ?float $customHeight = null): array
    {
        [$width, $height] = match ($this) {
            self::A4 => [210.0, 297.0],
            self::A5 => [148.0, 210.0],
            self::THERMAL_80MM => [80.0, $customHeight ?? self::THERMAL_DEFAULT_HEIGHT_MM],
            self::CUSTOM_LABEL => [$customWidth ?? 100.0, $customHeight ?? 150.0],
        };

        return $orientation === Orientation::LANDSCAPE
            ? ['width' => $height, 'height' => $width]
            : ['width' => $width, 'height' => $height];
    }
}
