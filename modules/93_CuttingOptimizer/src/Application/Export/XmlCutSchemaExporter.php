<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Export;

use DOMDocument;
use DOMElement;

/**
 * Structured machine / ERP cut schema: job parameters, stock, pieces, cut program and remnants of every pattern.
 */
final class XmlCutSchemaExporter implements CuttingExporter
{
    public function extension(): string
    {
        return 'xml';
    }

    public function contentType(): string
    {
        return 'application/xml; charset=UTF-8';
    }

    public function render(array $data): string
    {
        $job = $data['job'];
        $doc = new DOMDocument('1.0', 'UTF-8');
        $doc->formatOutput = true;
        $root = $doc->createElement('CuttingJob');
        $root->setAttribute('code', $job->job_code);
        $root->setAttribute('type', $job->optimization_type->value);
        $root->setAttribute('status', $job->status->value);
        $root->setAttribute('material', $job->material);
        $doc->appendChild($root);

        $parameters = $doc->createElement('Parameters');

        foreach ($job->solverParameters() as $key => $value) {
            $parameters->setAttribute($key, is_bool($value) ? ($value ? 'true' : 'false') : (string) $value);
        }

        $root->appendChild($parameters);
        $metrics = $doc->createElement('Metrics');

        foreach (['total_stock_used', 'existing_remnants_used', 'yield_percent', 'scrap_percent', 'reusable_remnant_percent', 'estimated_material_cost'] as $key) {
            $metrics->setAttribute($key, (string) $job->{$key});
        }

        $root->appendChild($metrics);

        foreach ($data['patterns'] as $entry) {
            $pattern = $entry['pattern'];
            $node = $doc->createElement('Pattern');
            $node->setAttribute('sequence', (string) $pattern->sequence);
            $node->setAttribute('yield', (string) $pattern->yield_percent);
            $node->setAttribute('scrap', (string) $pattern->scrap_percent);
            $this->attributes($doc, $node, 'Stock', [
                'source' => $pattern->stock_source, 'ref' => $entry['stock_label'], 'length_mm' => $pattern->stock_length_mm,
                'width_mm' => $pattern->stock_width_mm, 'thickness_mm' => $pattern->stock_thickness_mm,
            ]);

            foreach ($entry['placements'] as $placement) {
                $this->attributes($doc, $node, 'Piece', [
                    'index' => $placement->piece_index + 1, 'label' => $placement->demandItem?->label, 'length_mm' => $placement->length_mm, 'width_mm' => $placement->width_mm,
                    'x_mm' => $placement->x_mm, 'y_mm' => $placement->y_mm, 'rotation_deg' => $placement->rotation_deg, 'left_angle_deg' => $placement->left_angle_deg,
                    'right_angle_deg' => $placement->right_angle_deg, 'step' => $placement->step_sequence, 'stage' => $placement->guillotine_stage,
                    'assembly' => $placement->demandItem?->assembly_position, 'customer' => $placement->demandItem?->customer_reference,
                ]);
            }

            foreach ($pattern->cut_sequence ?? [] as $cut) {
                $this->attributes($doc, $node, 'Cut', array_intersect_key($cut, array_flip(['sequence', 'stage', 'orientation', 'position', 'from', 'to'])));
            }

            foreach ($pattern->leftover_zones ?? [] as $zone) {
                $this->attributes($doc, $node, $zone['reusable'] ? 'ReusableRemnant' : 'Scrap', [
                    'x_mm' => $zone['x'], 'y_mm' => $zone['y'], 'length_mm' => $zone['length'], 'width_mm' => $zone['width'],
                ]);
            }

            foreach ($pattern->created_remnant_specs ?? [] as $spec) {
                $this->attributes($doc, $node, 'NewRemnantLot', [
                    'barcode' => $spec['barcode'] ?? '', 'length_mm' => $spec['length_mm'], 'width_mm' => $spec['width_mm'] ?? 0, 'unit_cost' => $spec['unit_cost'] ?? 0,
                ]);
            }

            $root->appendChild($node);
        }

        return (string) $doc->saveXML();
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    private function attributes(DOMDocument $doc, DOMElement $parent, string $name, array $attributes): void
    {
        $node = $doc->createElement($name);

        foreach ($attributes as $key => $value) {
            $node->setAttribute($key, (string) $value);
        }

        $parent->appendChild($node);
    }
}
