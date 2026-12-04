<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Render;

/**
 * Vertical budget of a line-items table, in millimetres from the top of the sheet.
 */
final readonly class PaginationSpec
{
    /**
     * @param  float  $firstTop  where the table starts on the first page
     * @param  float  $continuationTop  where it starts on the following pages (below the repeated header region)
     * @param  float  $bodyBottom  lowest y a row of a page that is not the last may reach (above the repeated footer)
     * @param  float  $lastLimit  lowest y the content of the last page may reach (105 mm above the sheet bottom when a Swiss QR-bill is on the page)
     * @param  float  $headerHeight  height of the table header row
     * @param  bool  $repeatHeader  whether the header row repeats on every page
     * @param  float  $carryHeight  height of the carry-forward row (0 disables carry-forward)
     * @param  float  $trailingHeight  height of the blocks that follow the table (totals, notes)
     */
    public function __construct(
        public float $firstTop,
        public float $continuationTop,
        public float $bodyBottom,
        public float $lastLimit,
        public float $headerHeight,
        public bool $repeatHeader,
        public float $carryHeight,
        public float $trailingHeight,
    ) {}
}
