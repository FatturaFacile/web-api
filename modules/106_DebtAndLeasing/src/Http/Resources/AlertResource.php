<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Models\BankGuaranteeAlert;

/**
 * @mixin BankGuaranteeAlert
 */
final class AlertResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bank_guarantee_id' => $this->bank_guarantee_id,
            'credit_facility_line_id' => $this->credit_facility_line_id,
            'alert_type' => $this->alert_type,
            'severity' => $this->severity,
            'due_date' => $this->due_date->toDateString(),
            'params' => $this->params ?? [],
            'status' => $this->status,
            'acknowledged_at' => $this->acknowledged_at?->toIso8601String(),
        ];
    }
}
