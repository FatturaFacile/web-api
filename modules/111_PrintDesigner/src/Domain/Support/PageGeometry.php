<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Support;

use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;

/**
 * Printable sheet of a template, in millimetres.
 */
final readonly class PageGeometry
{
    public function __construct(
        public PageSize $size,
        public Orientation $orientation,
        public float $width,
        public float $height,
    ) {}

    public static function of(PageSize $size, Orientation $orientation, ?float $customWidth = null, ?float $customHeight = null): self
    {
        $dimensions = $size->dimensionsMm($orientation, $customWidth, $customHeight);

        return new self($size, $orientation, $dimensions['width'], $dimensions['height']);
    }

    /** Whether the sheet is a portrait A4: the only sheet the Swiss payment part is defined for. */
    public function isPortraitA4(): bool
    {
        return $this->size === PageSize::A4 && $this->orientation === Orientation::PORTRAIT;
    }

    /** Pixels per millimetre at the print resolution (dots per inch). */
    public static function dotsPerMm(int $dpi): float
    {
        return $dpi / 25.4;
    }
}
