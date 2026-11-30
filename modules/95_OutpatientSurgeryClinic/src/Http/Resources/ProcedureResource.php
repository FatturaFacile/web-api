<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * @mixin SurgicalProcedure
 */
final class ProcedureResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        // The detail view (checklists loaded) carries the clinical text and the anaesthesia chart; the lists do not.
        $detail = $this->resource->relationLoaded('checklists');

        return [
            'id' => $this->id,
            'procedure_code' => $this->procedure_code,
            'patient_reference' => $this->patient_reference,
            'patient_name' => $this->patient_name,
            'jurisdiction' => $this->jurisdiction->value,
            'care_setting' => $this->care_setting->value,
            'tariff_system' => $this->tariff_system,
            'tariff_code' => $this->tariff_code,
            'procedure_name' => $this->procedure_name,
            'status' => $this->status->value,
            'operating_room_id' => $this->operating_room_id,
            'recovery_room_id' => $this->recovery_room_id,
            'lead_surgeon_id' => $this->lead_surgeon_id,
            'assistant_surgeon_id' => $this->assistant_surgeon_id,
            'anesthesiologist_id' => $this->anesthesiologist_id,
            'scrub_nurse_id' => $this->scrub_nurse_id,
            'sterile_instrument_kit_id' => $this->sterile_instrument_kit_id,
            'prep_start_at' => $this->prep_start_at->toIso8601String(),
            'surgery_start_at' => $this->surgery_start_at->toIso8601String(),
            'surgery_end_at' => $this->surgery_end_at->toIso8601String(),
            'blocked_until_at' => $this->blocked_until_at->toIso8601String(),
            'recovery_start_at' => $this->recovery_start_at?->toIso8601String(),
            'recovery_end_at' => $this->recovery_end_at?->toIso8601String(),
            'prep_minutes' => $this->prep_minutes,
            'duration_minutes' => $this->duration_minutes,
            'turnover_minutes' => $this->turnover_minutes,
            'sanitization_minutes' => $this->sanitization_minutes,
            'recovery_minutes' => $this->recovery_minutes,
            'counts' => [
                'gauze_initial' => $this->gauze_count_initial,
                'gauze_final' => $this->gauze_count_final,
                'instruments_initial' => $this->instrument_count_initial,
                'instruments_final' => $this->instrument_count_final,
                'reconciled' => $this->counts_reconciled,
                'mismatch' => $this->gauze_count_final !== null && ! $this->counts_reconciled,
            ],
            'incision_at' => $this->incision_at?->toIso8601String(),
            'closed_at' => $this->closed_at?->toIso8601String(),
            'billable_amount' => (float) $this->billable_amount,
            'room_rental_amount' => (float) $this->room_rental_amount,
            'materials_amount' => (float) $this->materials_amount,
            'currency' => $this->currency,
            'invoice_id' => $this->invoice_id,
            'customer_id' => $this->customer_id,
            'team' => [
                'lead_surgeon' => $this->whenLoaded('leadSurgeon', fn () => $this->leadSurgeon->name),
                'assistant_surgeon' => $this->whenLoaded('assistantSurgeon', fn () => $this->assistantSurgeon?->name),
                'anesthesiologist' => $this->whenLoaded('anesthesiologist', fn () => $this->anesthesiologist->name),
                'scrub_nurse' => $this->whenLoaded('scrubNurse', fn () => $this->scrubNurse->name),
            ],
            'operating_room' => $this->whenLoaded('operatingRoom', fn () => ['id' => (string) $this->operatingRoom->id, 'code' => $this->operatingRoom->code, 'name' => $this->operatingRoom->name]),
            'recovery_room' => $this->whenLoaded('recoveryRoom', fn () => $this->recoveryRoom === null ? null : ['id' => (string) $this->recoveryRoom->id, 'code' => $this->recoveryRoom->code, 'name' => $this->recoveryRoom->name]),
            'kit' => $this->whenLoaded('kit', fn () => $this->kit === null ? null : ['id' => (string) $this->kit->id, 'code' => $this->kit->code, 'name' => $this->kit->name, 'status' => $this->kit->status->value]),
            // Clinical text and the anaesthesia chart only in the detail view.
            'patient_birth_date' => $this->when($detail, fn () => $this->patient_birth_date),
            'patient_insurance_number' => $this->when($detail, fn () => $this->patient_insurance_number),
            'clinical_notes' => $this->when($detail, fn () => $this->clinical_notes),
            'anesthesia_record' => $this->when($detail, fn () => $this->anesthesia_record === null ? null : json_decode($this->anesthesia_record, true)),
            'checklists' => $this->whenLoaded('checklists', fn () => ChecklistResource::collection($this->checklists)),
            'implants' => $this->whenLoaded('implants', fn () => ImplantLogResource::collection($this->implants)),
            'drugs' => $this->whenLoaded('drugs', fn () => DrugAdministrationResource::collection($this->drugs)),
            'claims' => $this->whenLoaded('claims', fn () => ClaimResource::collection($this->claims)),
            'fee_splits' => $this->whenLoaded('feeSplits', fn () => FeeSplitResource::collection($this->feeSplits)),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
