<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\TuitionFee;

/**
 * A fee installment or the CIU contribution row of an assessment.
 *
 * @mixin TuitionFee
 */
final class TuitionFeeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'student_career_id' => $this->student_career_id,
            'assessment_id' => $this->assessment_id,
            'academic_year' => $this->academic_year,
            'regime' => $this->regime->value,
            'component' => $this->component->value,
            'no_tax_area_applied' => $this->no_tax_area_applied,
            'merit_cfu_by_aug10' => $this->merit_cfu_by_aug10,
            'merit_reduction_amount' => (float) $this->merit_reduction_amount,
            'dsu_scholarship_exempt' => $this->dsu_scholarship_exempt,
            'intercantonal_ciu_contribution_amount' => $this->intercantonal_ciu_contribution_amount === null ? null : (float) $this->intercantonal_ciu_contribution_amount,
            'intercantonal_debtor_canton' => $this->intercantonal_debtor_canton,
            'installment_number' => $this->installment_number,
            'installments_total' => $this->installments_total,
            'amount' => (float) $this->amount,
            'currency' => $this->currency,
            'due_date' => $this->due_date->toDateString(),
            'payment_status' => $this->payment_status->value,
            'paid_at' => $this->paid_at?->toIso8601String(),
            'pagopa_iuv_reference' => $this->pagopa_iuv_reference,
            'qr_bill_reference' => $this->qr_bill_reference,
            'reported_to_730_precompilato_at' => $this->reported_to_730_precompilato_at?->toIso8601String(),
        ];
    }
}
