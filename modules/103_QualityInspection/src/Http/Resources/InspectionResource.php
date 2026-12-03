<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\QualityInspection\Models\QiCheckParameter;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiInspectionMeasurement;

/**
 * An inspection execution with its measurements and, per quantitative parameter, the tolerance summary of the entered values.
 *
 * @mixin QiInspection
 */
final class InspectionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'number' => $this->number,
            'control_plan_id' => $this->control_plan_id,
            'plan_version' => $this->plan_version,
            'plan' => $this->whenLoaded('plan', fn (): ?array => $this->plan === null ? null : [
                'id' => $this->plan->id,
                'code' => $this->plan->code,
                'name' => $this->plan->name,
                'instructions' => $this->plan->instructions,
                'sampling_method' => $this->plan->sampling_method,
            ]),
            'trigger_stage' => $this->trigger_stage,
            'source_type' => $this->source_type,
            'source_id' => $this->source_id,
            'source_reference' => $this->source_reference,
            'product_id' => $this->product_id,
            'lot_id' => $this->lot_id,
            'lot_code' => $this->lot_code,
            'serial_number' => $this->serial_number,
            'supplier_id' => $this->supplier_id,
            'customer_id' => $this->customer_id,
            'inspector_id' => $this->inspector_id,
            'lot_quantity' => (float) $this->lot_quantity,
            'sample_size' => $this->sample_size,
            'accept_number' => $this->accept_number,
            'reject_number' => $this->reject_number,
            'inspected_at' => $this->inspected_at?->toIso8601String(),
            'status' => $this->status,
            'result' => $this->result,
            'concession_notes' => $this->concession_notes,
            'conceded_by' => $this->conceded_by,
            'blocks_release' => $this->blocks_release,
            'ncr_id' => $this->ncr_id,
            'completed_at' => $this->completed_at?->toIso8601String(),
            'parameters' => $this->when($this->relationLoaded('plan') && $this->plan !== null && $this->plan->relationLoaded('parameters'), fn (): array => $this->plan->parameters->map(static fn (QiCheckParameter $parameter): array => [
                'id' => $parameter->id,
                'sequence' => $parameter->sequence,
                'name' => $parameter->name,
                'check_type' => $parameter->check_type,
                'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value,
                'lower_limit' => $parameter->lowerLimit(),
                'upper_limit' => $parameter->upperLimit(),
                'unit' => $parameter->unit,
                'is_critical' => $parameter->is_critical,
            ])->all()),
            'measurements' => $this->whenLoaded('measurements', fn (): array => $this->measurements->map(static fn (QiInspectionMeasurement $measurement): array => [
                'id' => $measurement->id,
                'parameter_id' => $measurement->parameter_id,
                'sample_index' => $measurement->sample_index,
                'measured_value' => $measurement->measured_value === null ? null : (float) $measurement->measured_value,
                'passed' => $measurement->passed,
                'note' => $measurement->note,
                'attachment_name' => $measurement->attachment_name,
                'has_attachment' => $measurement->attachment_path !== null,
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
