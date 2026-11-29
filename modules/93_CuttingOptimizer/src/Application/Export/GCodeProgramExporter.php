<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Export;

/**
 * ISO G-code cutting program (metric, absolute): rapid moves G00, cutting moves G01, tool on M03 and off M05. Coordinates are the cut lines of the
 * pattern; the machine applies the kerf compensation. Linear and guillotine cuts run in the numbered order, true-shape contours are closed paths.
 */
final class GCodeProgramExporter implements CuttingExporter
{
    private const int FEED = 1500;

    public function extension(): string
    {
        return 'nc';
    }

    public function contentType(): string
    {
        return 'text/plain; charset=UTF-8';
    }

    public function render(array $data): string
    {
        $job = $data['job'];
        $lines = ['%', sprintf('(JOB %s TYPE %s MATERIAL %s KERF %.3f)', $job->job_code, $job->optimization_type->value, $job->material, $job->blade_kerf_mm), 'G21', 'G90', 'G17'];

        foreach ($data['patterns'] as $entry) {
            $pattern = $entry['pattern'];
            $lines[] = sprintf('(PATTERN %d STOCK %s %.1fx%.1fx%.1f)', $pattern->sequence, $entry['stock_label'], $pattern->stock_length_mm, $pattern->stock_width_mm, $pattern->stock_thickness_mm);

            foreach ($pattern->cut_sequence ?? [] as $cut) {
                $lines[] = sprintf('(CUT %d STAGE %d)', $cut['sequence'], $cut['stage'] ?? 1);
                array_push($lines, ...$this->cut($cut, $pattern->stock_width_mm));
            }

            $lines[] = 'G00 X0.000 Y0.000';
        }

        array_push($lines, 'M30', '%');

        return implode("\n", $lines)."\n";
    }

    /**
     * @param  array<string, mixed>  $cut
     * @return list<string>
     */
    private function cut(array $cut, float $width): array
    {
        $orientation = $cut['orientation'] ?? 'V';

        if ($orientation === 'C' && ! empty($cut['points'])) {
            $points = $cut['points'];
            $lines = [sprintf('G00 X%s Y%s', $this->n($points[0][0]), $this->n($points[0][1])), 'M03'];

            foreach ([...array_slice($points, 1), $points[0]] as $p) {
                $lines[] = sprintf('G01 X%s Y%s F%d', $this->n($p[0]), $this->n($p[1]), self::FEED);
            }

            $lines[] = 'M05';

            return $lines;
        }

        if ($orientation === 'H') {
            return [
                sprintf('G00 X%s Y%s', $this->n($cut['from']), $this->n($cut['position'])), 'M03',
                sprintf('G01 X%s F%d', $this->n($cut['to']), self::FEED), 'M05',
            ];
        }

        $to = ($cut['to'] ?? 0) > ($cut['from'] ?? 0) ? $cut['to'] : $width;

        return [
            sprintf('G00 X%s Y%s', $this->n($cut['position']), $this->n($cut['from'] ?? 0)), 'M03',
            sprintf('G01 Y%s F%d', $this->n($to), self::FEED), 'M05',
        ];
    }

    private function n(float|int|string $value): string
    {
        return number_format((float) $value, 3, '.', '');
    }
}
