<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * Assessment of the plafond of the company as a habitual exporter.
 *
 * @property array<string, mixed> $resource
 */
final class HabitualExporterPlafondResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'mode' => $this->resource['mode'],
            'as_of' => $this->resource['as_of'],
            'reference_period' => $this->resource['reference_period'],
            'usage_period' => $this->resource['usage_period'],
            'export_turnover' => $this->resource['export_turnover'],
            'plafond' => $this->resource['plafond'],
            'used' => $this->resource['used'],
            'residual' => $this->resource['residual'],
            'usage_percentage' => $this->resource['usage_percentage'],
            'status' => $this->resource['status'],
            'exceeded' => $this->resource['exceeded'],
            'excess' => $this->resource['excess'],
            'regularization_deadline' => $this->resource['regularization_deadline'],
            'period_key' => $this->resource['period_key'],
        ];
    }
}
