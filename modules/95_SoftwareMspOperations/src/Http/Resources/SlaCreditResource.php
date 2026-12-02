<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Models\MspSlaCredit;

/**
 * A service credit computed for the breached SLA targets of a period.
 *
 * @mixin MspSlaCredit
 */
final class SlaCreditResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'msp_contract_id' => $this->msp_contract_id,
            'contract_number' => $this->contract?->contract_number,
            'period_start' => $this->period_start?->toDateString(),
            'period_end' => $this->period_end?->toDateString(),
            'breach_count' => $this->breach_count,
            'gross_amount' => (float) $this->getRawOriginal('gross_amount'),
            'cap_amount' => $this->cap_amount !== null ? (float) $this->getRawOriginal('cap_amount') : null,
            'credit_amount' => (float) $this->getRawOriginal('credit_amount'),
            'status' => $this->status->value,
            'detail' => (object) ($this->detail ?? ['breaches' => []]),
            'billing_line_id' => $this->billing_line_id,
        ];
    }
}
