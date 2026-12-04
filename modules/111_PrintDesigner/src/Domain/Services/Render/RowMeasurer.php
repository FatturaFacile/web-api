<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Render;

/**
 * Estimates the height of a table row from the text of its cells: the pagination needs the heights before the PDF engine lays the text out.
 */
final class RowMeasurer
{
    /** Millimetres of a typographic point. */
    private const float PT_MM = 0.3528;

    /** Average width of a glyph as a fraction of the font size. */
    private const float GLYPH_WIDTH = 0.52;

    /**
     * @param  list<string>  $cells  the formatted text of each cell
     * @param  list<float>  $widths  the width of each column in millimetres
     */
    public static function height(array $cells, array $widths, float $fontPt, float $lineHeight, float $minimum): float
    {
        $lines = 1;

        foreach ($cells as $index => $text) {
            $width = max(1.0, ($widths[$index] ?? 20.0) - 2.0);
            $perLine = max(1, (int) floor($width / ($fontPt * self::PT_MM * self::GLYPH_WIDTH)));
            $lines = max($lines, self::lineCount($text, $perLine));
        }

        return round(max($minimum, $lines * $fontPt * self::PT_MM * $lineHeight + 1.0), 2);
    }

    private static function lineCount(string $text, int $perLine): int
    {
        $count = 0;

        foreach (explode("\n", $text) as $paragraph) {
            $count += max(1, (int) ceil(mb_strlen($paragraph) / $perLine));
        }

        return $count;
    }
}
