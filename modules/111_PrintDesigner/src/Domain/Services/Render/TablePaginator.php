<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Render;

/**
 * Splits the rows of a table over the pages of a document.
 *
 * Every page that is not the last ends with a "carried forward" row and every page after the first starts with a "brought forward" row (when carry
 * forward is on); the header row repeats when asked. The last page must hold the remaining rows and the trailing blocks above `lastLimit`: when a
 * Swiss QR-bill is on the sheet that limit is 105 mm above the bottom, so a table that ends inside the payment area forces a clean page break and the
 * totals and the 210 x 105 mm payment part land together on a new last page.
 */
final class TablePaginator
{
    private const float EPSILON = 0.001;

    private const int MAX_PAGES = 500;

    /**
     * @param  list<float>  $rowHeights
     * @return list<array{rows: list<int>, brought_forward: bool, carried_forward: bool, is_last: bool, table_top: float, rows_top: float, rows_bottom: float, trailing_top: float|null, overflow: bool}>
     */
    public function paginate(array $rowHeights, PaginationSpec $spec): array
    {
        $pages = [];
        $index = 0;
        $count = count($rowHeights);
        $page = 1;

        while ($page <= self::MAX_PAGES) {
            $top = $page === 1 ? $spec->firstTop : $spec->continuationTop;
            $header = $page === 1 || $spec->repeatHeader ? $spec->headerHeight : 0.0;
            $broughtForward = $page > 1 && $spec->carryHeight > 0.0;
            $rowsTop = $top + $header + ($broughtForward ? $spec->carryHeight : 0.0);
            $remaining = array_slice($rowHeights, $index);
            $sum = array_sum($remaining);

            if ($sum + $spec->trailingHeight <= $spec->lastLimit - $rowsTop + self::EPSILON) {
                $pages[] = $this->page($index < $count ? range($index, $count - 1) : [], $rowsTop, $sum, true, $broughtForward, $spec, $top, false);
                break;
            }

            if ($remaining === []) {
                // The trailing blocks do not fit even on an empty page: place them anyway, flagged.
                $pages[] = $this->page([], $rowsTop, 0.0, true, $broughtForward, $spec, $top, true);
                break;
            }

            $room = $spec->bodyBottom - $rowsTop - $spec->carryHeight;
            $taken = [];
            $used = 0.0;

            foreach ($remaining as $offset => $height) {
                if ($taken !== [] && $used + $height > $room + self::EPSILON) {
                    break;
                }

                $taken[] = $index + $offset;
                $used += $height;
            }

            $pages[] = $this->page($taken, $rowsTop, $used, false, $broughtForward, $spec, $top, false);
            $index += count($taken);
            $page++;
        }

        return $pages;
    }

    /**
     * @param  list<int>  $rows
     * @return array{rows: list<int>, brought_forward: bool, carried_forward: bool, is_last: bool, table_top: float, rows_top: float, rows_bottom: float, trailing_top: float|null, overflow: bool}
     */
    private function page(array $rows, float $rowsTop, float $used, bool $last, bool $broughtForward, PaginationSpec $spec, float $tableTop, bool $overflow): array
    {
        return [
            'rows' => $rows,
            'brought_forward' => $broughtForward,
            'carried_forward' => ! $last && $spec->carryHeight > 0.0,
            'is_last' => $last,
            'table_top' => $tableTop,
            'rows_top' => $rowsTop,
            'rows_bottom' => $rowsTop + $used,
            'trailing_top' => $last ? $rowsTop + $used : null,
            'overflow' => $overflow,
        ];
    }
}
