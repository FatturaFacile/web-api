<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Export;

/**
 * Cut list for saws and panel saws: one row per piece with the stock, the position and the cut step.
 */
final class CsvCutListExporter implements CuttingExporter
{
    private const array HEADER = [
        'job_code', 'pattern', 'stock_source', 'stock', 'stock_length_mm', 'stock_width_mm', 'thickness_mm', 'step', 'stage', 'piece', 'label', 'length_mm', 'width_mm',
        'left_angle_deg', 'right_angle_deg', 'x_mm', 'y_mm', 'rotation_deg', 'assembly_position', 'customer', 'reference',
    ];

    public function extension(): string
    {
        return 'csv';
    }

    public function contentType(): string
    {
        return 'text/csv; charset=UTF-8';
    }

    public function render(array $data): string
    {
        $handle = fopen('php://temp', 'r+');
        fputcsv($handle, self::HEADER, ',', '"', '');

        foreach ($data['patterns'] as $entry) {
            $pattern = $entry['pattern'];

            foreach ($entry['placements'] as $placement) {
                $item = $placement->demandItem;
                fputcsv($handle, [
                    $data['job']->job_code, $pattern->sequence, $pattern->stock_source, $entry['stock_label'], $pattern->stock_length_mm, $pattern->stock_width_mm,
                    $pattern->stock_thickness_mm, $placement->step_sequence, $placement->guillotine_stage, $placement->piece_index + 1, $item?->label,
                    $placement->length_mm, $placement->width_mm, $placement->left_angle_deg, $placement->right_angle_deg, $placement->x_mm, $placement->y_mm,
                    $placement->rotation_deg, $item?->assembly_position, $item?->customer_reference, $item?->source_reference,
                ], ',', '"', '');
            }
        }

        rewind($handle);

        return (string) stream_get_contents($handle);
    }
}
