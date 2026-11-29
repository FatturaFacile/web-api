<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\BillingDocument;

/**
 * @mixin BillingDocument
 */
final class BillingDocumentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'nutrition_record_id' => $this->nutrition_record_id,
            'care_package_id' => $this->care_package_id,
            'kind' => $this->kind->value,
            'jurisdiction' => $this->jurisdiction->value,
            'service_kind' => $this->service_kind?->value,
            'currency' => $this->currency,
            'net_amount' => (float) $this->net_amount,
            'social_security_amount' => (float) $this->social_security_amount,
            'vat_amount' => (float) $this->vat_amount,
            'stamp_duty_amount' => (float) $this->stamp_duty_amount,
            'total_amount' => (float) $this->total_amount,
            'breakdown' => $this->breakdown,
            'invoice_id' => $this->invoice_id,
            'health_expense_id' => $this->health_expense_id,
            'transmission_status' => $this->transmission_status->value,
            'transmission_protocol' => $this->transmission_protocol,
            'payment_traceable' => $this->payment_traceable,
            'has_xml' => $this->xml_payload !== null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
