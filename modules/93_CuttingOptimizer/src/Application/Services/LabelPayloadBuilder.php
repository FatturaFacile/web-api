<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Services;

use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\Placement;

/**
 * Payload of the thermal piece label (job code, customer, assembly position, dimensions, angles) with the Code128 / QR value the shop floor scans.
 */
final class LabelPayloadBuilder
{
    /**
     * @return array<string, mixed>
     */
    public function forPlacement(OptimizationJob $job, Pattern $pattern, Placement $placement): array
    {
        $item = $placement->demandItem;
        $barcode = sprintf('CF-%s-P%d-%d', $job->job_code, $pattern->sequence, $placement->piece_index + 1);

        return [
            'placement_id' => $placement->id,
            'job_code' => $job->job_code,
            'pattern_sequence' => $pattern->sequence,
            'step_sequence' => $placement->step_sequence,
            'piece_index' => $placement->piece_index + 1,
            'label' => $item?->label,
            'customer' => $item?->customer_reference,
            'reference' => $item?->source_reference,
            'assembly_position' => $item?->assembly_position,
            'length_mm' => $placement->length_mm,
            'width_mm' => $placement->width_mm,
            'thickness_mm' => $pattern->stock_thickness_mm,
            'left_angle_deg' => $placement->left_angle_deg,
            'right_angle_deg' => $placement->right_angle_deg,
            'rotation_deg' => $placement->rotation_deg,
            'barcode' => ['type' => 'code128', 'value' => $barcode],
            'qr' => ['type' => 'qrcode', 'value' => $barcode.'|'.($item->assembly_position ?? '').'|'.$placement->length_mm.'x'.$placement->width_mm],
        ];
    }

    /**
     * @param  array<string, mixed>  $spec  created_remnant_specs entry
     * @return array<string, mixed>
     */
    public function forRemnant(OptimizationJob $job, Pattern $pattern, array $spec): array
    {
        return [
            'job_code' => $job->job_code,
            'pattern_sequence' => $pattern->sequence,
            'kind' => $spec['kind'] ?? null,
            'length_mm' => $spec['length_mm'] ?? 0,
            'width_mm' => $spec['width_mm'] ?? 0,
            'thickness_mm' => $spec['thickness_mm'] ?? 0,
            'unit_cost' => $spec['unit_cost'] ?? 0,
            'location' => $spec['location'] ?? null,
            'barcode' => ['type' => 'code128', 'value' => (string) ($spec['barcode'] ?? '')],
            'qr' => ['type' => 'qrcode', 'value' => (string) ($spec['barcode'] ?? '')],
        ];
    }
}
