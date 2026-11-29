<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Services;

/**
 * Renders the trend charts of the patient report as standalone SVG (no external assets, so the PDF engine can embed it as an image).
 */
final class TrendChartSvg
{
    private const int MARGIN_LEFT = 46;

    private const int MARGIN_RIGHT = 14;

    private const int MARGIN_TOP = 26;

    private const int MARGIN_BOTTOM = 34;

    /**
     * @param  list<string>  $labels  one label per point (dates)
     * @param  list<array{name: string, color: string, values: list<float|null>}>  $series  the values of a series align with the labels; null leaves a gap
     */
    public function line(string $title, array $labels, array $series, int $width = 520, int $height = 220): string
    {
        $plotWidth = $width - self::MARGIN_LEFT - self::MARGIN_RIGHT;
        $plotHeight = $height - self::MARGIN_TOP - self::MARGIN_BOTTOM;
        $all = [];

        foreach ($series as $line) {
            foreach ($line['values'] as $value) {
                if ($value !== null) {
                    $all[] = $value;
                }
            }
        }

        $svg = '<svg xmlns="http://www.w3.org/2000/svg" width="'.$width.'" height="'.$height.'" viewBox="0 0 '.$width.' '.$height.'">';
        $svg .= '<rect width="'.$width.'" height="'.$height.'" fill="#ffffff"/>';
        $svg .= '<text x="'.self::MARGIN_LEFT.'" y="16" font-family="DejaVu Sans, sans-serif" font-size="11" font-weight="bold" fill="#1f2937">'.$this->escape($title).'</text>';

        if ($all === [] || $labels === []) {
            return $svg.'</svg>';
        }

        $min = min($all);
        $max = max($all);
        $padding = $max === $min ? max(1.0, abs($max) * 0.1) : ($max - $min) * 0.1;
        $min -= $padding;
        $max += $padding;
        $count = count($labels);
        $x = static fn (int $index): float => self::MARGIN_LEFT + ($count === 1 ? $plotWidth / 2 : $plotWidth * $index / ($count - 1));
        $y = static fn (float $value): float => self::MARGIN_TOP + $plotHeight * (1 - ($value - $min) / ($max - $min));

        for ($tick = 0; $tick <= 4; $tick++) {
            $value = $min + ($max - $min) * $tick / 4;
            $position = $y($value);
            $svg .= '<line x1="'.self::MARGIN_LEFT.'" y1="'.round($position, 1).'" x2="'.($width - self::MARGIN_RIGHT).'" y2="'.round($position, 1).'" stroke="#e5e7eb" stroke-width="1"/>';
            $svg .= '<text x="'.(self::MARGIN_LEFT - 6).'" y="'.round($position + 3, 1).'" text-anchor="end" font-family="DejaVu Sans, sans-serif" font-size="8" fill="#6b7280">'.number_format($value, 1).'</text>';
        }

        foreach ($labels as $index => $label) {
            if ($count <= 8 || $index % (int) ceil($count / 8) === 0 || $index === $count - 1) {
                $svg .= '<text x="'.round($x($index), 1).'" y="'.($height - self::MARGIN_BOTTOM + 14).'" text-anchor="middle" font-family="DejaVu Sans, sans-serif" font-size="8" fill="#6b7280">'.$this->escape($label).'</text>';
            }
        }

        $legendX = self::MARGIN_LEFT;

        foreach ($series as $line) {
            $points = [];

            foreach ($line['values'] as $index => $value) {
                if ($value === null) {
                    continue;
                }

                $points[] = round($x($index), 1).','.round($y($value), 1);
                $svg .= '<circle cx="'.round($x($index), 1).'" cy="'.round($y($value), 1).'" r="2.5" fill="'.$this->escape($line['color']).'"/>';
            }

            if (count($points) > 1) {
                $svg .= '<polyline points="'.implode(' ', $points).'" fill="none" stroke="'.$this->escape($line['color']).'" stroke-width="1.6"/>';
            }

            $svg .= '<rect x="'.$legendX.'" y="'.($height - 12).'" width="8" height="8" fill="'.$this->escape($line['color']).'"/>';
            $svg .= '<text x="'.($legendX + 12).'" y="'.($height - 5).'" font-family="DejaVu Sans, sans-serif" font-size="8" fill="#374151">'.$this->escape($line['name']).'</text>';
            $legendX += 24 + (int) (mb_strlen($line['name']) * 4.6);
        }

        return $svg.'</svg>';
    }

    private function escape(string $text): string
    {
        return htmlspecialchars($text, ENT_QUOTES | ENT_XML1, 'UTF-8');
    }
}
