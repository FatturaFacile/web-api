<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\F24CreditCeiling;

/**
 * @mixin F24CreditCeiling
 */
final class QuotaResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'project_id' => filled($this->project_id) ? (string) $this->project_id : null,
            'dossier_id' => filled($this->dossier_id) ? (string) $this->dossier_id : null,
            'tax_code' => $this->tax_code,
            'installment_year' => $this->installment_year,
            'installment_number' => $this->installment_number,
            'total_installments' => $this->total_installments,
            'allocated_quota_amount' => is_numeric($this->allocated_quota_amount) ? (float) $this->allocated_quota_amount : null,
            'utilized_amount' => is_numeric($this->utilized_amount) ? (float) $this->utilized_amount : null,
            'available_balance' => is_numeric($this->available_balance) ? (float) $this->available_balance : null,
            'unlock_condition_met' => $this->unlock_condition_met,
            'status' => $this->status->value,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
