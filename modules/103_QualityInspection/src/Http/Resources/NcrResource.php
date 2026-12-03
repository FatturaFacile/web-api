<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\QualityInspection\Models\QiEightD;
use Modules\QualityInspection\Models\QiNcr;

/**
 * A non-conformance report with quarantine state, disposition, generated ERP documents and the COPQ breakdown.
 *
 * @mixin QiNcr
 */
final class NcrResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'number' => $this->number,
            'title' => $this->title,
            'description' => $this->description,
            'source_type' => $this->source_type,
            'severity' => $this->severity,
            'status' => $this->status,
            'disposition' => $this->disposition,
            'disposition_notes' => $this->disposition_notes,
            'dispositioned_at' => $this->dispositioned_at?->toIso8601String(),
            'inspection_id' => $this->inspection_id,
            'product_id' => $this->product_id,
            'lot_id' => $this->lot_id,
            'lot_code' => $this->lot_code,
            'serial_number' => $this->serial_number,
            'supplier_id' => $this->supplier_id,
            'customer_id' => $this->customer_id,
            'quantity' => (float) $this->quantity,
            'unit' => $this->unit,
            'origin_location_id' => $this->origin_location_id,
            'quarantine_location_id' => $this->quarantine_location_id,
            'is_quarantined' => $this->is_quarantined,
            'concession_granted' => $this->concession_granted,
            'currency' => $this->currency,
            'unit_cost' => (float) $this->unit_cost,
            'copq' => [
                'scrap_cost' => (float) $this->scrap_cost,
                'rework_labor_cost' => (float) $this->rework_labor_cost,
                'rework_material_cost' => (float) $this->rework_material_cost,
                'admin_cost' => (float) $this->admin_cost,
                'return_cost' => (float) $this->return_cost,
                'total' => (float) $this->total_copq,
            ],
            'documents' => [
                'rework_order_id' => $this->rework_order_id,
                'scrap_writeoff_id' => $this->scrap_writeoff_id,
                'supplier_return_id' => $this->supplier_return_id,
            ],
            'eight_d' => $this->whenLoaded('investigations', fn (): array => $this->investigations->map(static fn (QiEightD $investigation): array => [
                'id' => $investigation->id,
                'number' => $investigation->number,
                'status' => $investigation->status,
                'current_discipline' => $investigation->current_discipline,
            ])->all()),
            'opened_at' => $this->opened_at?->toIso8601String(),
            'closed_at' => $this->closed_at?->toIso8601String(),
        ];
    }
}
