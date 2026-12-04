<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\Inspection;

/**
 * @mixin Inspection
 */
final class InspectionResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $results = $this->relationLoaded('results') ? $this->results : null;

        return [
            'id' => $this->id,
            'number' => $this->number,
            'plan_id' => $this->plan_id,
            'plan_code' => $this->relationLoaded('plan') ? $this->plan?->code : null,
            'plan_name' => $this->relationLoaded('plan') ? $this->plan?->name : null,
            'plan_revision' => $this->plan_revision,
            'type' => $this->type,
            'status' => $this->status,
            'computed_status' => $this->computed_status,
            'lot_number' => $this->lot_number,
            'serial_number' => $this->serial_number,
            'reference_type' => $this->reference_type,
            'reference_id' => $this->reference_id,
            'reference_label' => $this->reference_label,
            'inspector_id' => $this->inspector_id,
            'instrument_id' => $this->instrument_id,
            'inspected_at' => $this->stamp($this->inspected_at),
            'quantity_inspected' => $this->dec($this->quantity_inspected),
            'quantity_rejected' => $this->dec($this->quantity_rejected),
            'disposition_notes' => $this->disposition_notes,
            'overridden_by' => $this->overridden_by,
            'auto_ncr' => $this->auto_ncr,
            'ncr_id' => $this->ncr_id,
            'completed_at' => $this->stamp($this->completed_at),
            'completed_by' => $this->completed_by,
            'created_at' => $this->stamp($this->created_at),
            'summary' => $this->when($results !== null, fn (): array => [
                'total' => $results->count(),
                'recorded' => $results->whereNotNull('outcome')->count(),
                'failed' => $results->where('outcome', 'fail')->count(),
                'near_limit' => $results->where('outcome', 'warning_near_limit')->count(),
            ]),
            'results' => $this->when($results !== null, fn () => InspectionResultResource::collection($results)),
        ];
    }
}
