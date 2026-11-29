<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Export;

use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\Placement;

/**
 * 2D vector layout (ASCII DXF, AutoCAD 2000 entities): one layer each for the stock boundary, the parts, the guillotine / contour cut lines, the
 * defect zones, the reusable remnants and the scrap. Patterns are stacked vertically with a gap, every one titled with a text entity.
 */
final class DxfLayoutExporter implements CuttingExporter
{
    private const array LAYERS = ['STOCK_BOUNDARY' => 7, 'PARTS' => 3, 'CUT_LINES' => 1, 'DEFECT_ZONES' => 2, 'REUSABLE_REMNANTS' => 3, 'SCRAP' => 1, 'LABELS' => 5];

    private const float GAP = 200.0;

    public function extension(): string
    {
        return 'dxf';
    }

    public function contentType(): string
    {
        return 'application/dxf';
    }

    public function render(array $data): string
    {
        $out = ['0', 'SECTION', '2', 'HEADER', '9', '$ACADVER', '1', 'AC1015', '9', '$INSUNITS', '70', '4', '0', 'ENDSEC'];
        array_push($out, '0', 'SECTION', '2', 'TABLES', '0', 'TABLE', '2', 'LAYER', '70', (string) count(self::LAYERS));

        foreach (self::LAYERS as $name => $color) {
            array_push($out, '0', 'LAYER', '2', $name, '70', '0', '62', (string) $color, '6', 'CONTINUOUS');
        }

        array_push($out, '0', 'ENDTAB', '0', 'ENDSEC', '0', 'SECTION', '2', 'ENTITIES');
        $offset = 0.0;

        foreach ($data['patterns'] as $entry) {
            /** @var Pattern $pattern */
            $pattern = $entry['pattern'];
            $width = max($pattern->stock_width_mm, 1.0);
            array_push($out, ...$this->pattern($data['job']->job_code, $pattern, $entry['placements']->all(), $entry['stock_label'], $offset, $width));
            $offset += $width + self::GAP;
        }

        array_push($out, '0', 'ENDSEC', '0', 'EOF');

        return implode("\r\n", $out)."\r\n";
    }

    /**
     * @param  list<Placement>  $placements
     * @return list<string>
     */
    private function pattern(string $code, Pattern $pattern, array $placements, string $stock, float $dy, float $width): array
    {
        $out = $this->polyline('STOCK_BOUNDARY', $this->box(0.0, 0.0, $pattern->stock_length_mm, $width), $dy);
        array_push($out, ...$this->text('LABELS', 0.0, $dy + $width + 20.0, sprintf('%s  #%d  %s  %.1f%%', $code, $pattern->sequence, $stock, $pattern->yield_percent)));

        foreach ($placements as $placement) {
            $outline = $placement->outline_json ?: $this->box($placement->x_mm, $placement->y_mm, $placement->width_mm, $placement->height_mm);
            array_push($out, ...$this->polyline('PARTS', $outline, $dy));
            array_push($out, ...$this->text('LABELS', $placement->x_mm + 5.0, $placement->y_mm + 5.0, (string) ($placement->piece_index + 1), 12.0));
        }

        foreach ($pattern->cut_sequence ?? [] as $cut) {
            $orientation = $cut['orientation'] ?? '';

            if ($orientation === 'H') {
                array_push($out, ...$this->line('CUT_LINES', (float) $cut['from'], (float) $cut['position'], (float) $cut['to'], (float) $cut['position'], $dy));
            } elseif ($orientation === 'V') {
                $from = (float) ($cut['from'] ?? 0.0);
                $to = (float) ($cut['to'] ?? 0.0);
                array_push($out, ...$this->line('CUT_LINES', (float) $cut['position'], $from, (float) $cut['position'], $to > $from ? $to : $width, $dy));
            } elseif ($orientation === 'C' && ! empty($cut['points'])) {
                array_push($out, ...$this->polyline('CUT_LINES', $cut['points'], $dy));
            }
        }

        foreach ($pattern->defect_zones ?? [] as $z) {
            array_push($out, ...$this->polyline('DEFECT_ZONES', $this->box((float) $z['x'], (float) $z['y'], (float) $z['width'], (float) $z['height']), $dy));
        }

        foreach ($pattern->leftover_zones ?? [] as $z) {
            $h = (float) $z['width'] > 0 ? (float) $z['width'] : $width;
            array_push($out, ...$this->polyline($z['reusable'] ? 'REUSABLE_REMNANTS' : 'SCRAP', $this->box((float) $z['x'], (float) $z['y'], (float) $z['length'], $h), $dy));
        }

        return $out;
    }

    /**
     * @return list<array{0: float, 1: float}>
     */
    private function box(float $x, float $y, float $w, float $h): array
    {
        return [[$x, $y], [$x + $w, $y], [$x + $w, $y + $h], [$x, $y + $h]];
    }

    /**
     * @param  list<array{0: float|int, 1: float|int}>  $points
     * @return list<string>
     */
    private function polyline(string $layer, array $points, float $dy): array
    {
        $out = ['0', 'LWPOLYLINE', '8', $layer, '90', (string) count($points), '70', '1'];

        foreach ($points as $p) {
            array_push($out, '10', $this->n((float) $p[0]), '20', $this->n((float) $p[1] + $dy));
        }

        return $out;
    }

    /**
     * @return list<string>
     */
    private function line(string $layer, float $x1, float $y1, float $x2, float $y2, float $dy): array
    {
        return ['0', 'LINE', '8', $layer, '10', $this->n($x1), '20', $this->n($y1 + $dy), '11', $this->n($x2), '21', $this->n($y2 + $dy)];
    }

    /**
     * @return list<string>
     */
    private function text(string $layer, float $x, float $y, string $text, float $height = 25.0): array
    {
        return ['0', 'TEXT', '8', $layer, '10', $this->n($x), '20', $this->n($y), '40', $this->n($height), '1', $text];
    }

    private function n(float $value): string
    {
        return number_format($value, 3, '.', '');
    }
}
