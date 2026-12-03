<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;

/**
 * @mixin ConsignmentConsumptionDeclaration
 */
final class DeclarationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'agreement_id' => $this->agreement_id,
            'declaration_type' => $this->declaration_type->value,
            'period_date' => $this->period_date->toDateString(),
            'reported_by_user_id' => $this->reported_by_user_id,
            'consumed_lines' => $this->consumed_lines_json,
            'generated_document_type' => $this->generated_document_type,
            'generated_document_id' => $this->generated_invoice_or_self_invoice_id,
            'total_net' => $this->total_net,
            'total_gross' => $this->total_gross,
            'status' => $this->status->value,
            'notes' => $this->notes,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
