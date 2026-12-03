<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\PartnerPayment;

/**
 * @mixin PartnerPayment
 */
final class PartnerPaymentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'project_id' => filled($this->project_id) ? (string) $this->project_id : null,
            'milestone_id' => filled($this->milestone_id) ? (string) $this->milestone_id : null,
            'partner_code' => $this->partner_code,
            'invoice_ref' => $this->invoice_ref,
            'amount' => is_numeric($this->amount) ? (float) $this->amount : null,
            'paid_at' => $this->paid_at?->toDateString(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
