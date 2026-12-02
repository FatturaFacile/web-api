<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Models\BankGuaranteeCommission;

/**
 * @mixin BankGuaranteeCommission
 */
final class CommissionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bank_guarantee_id' => $this->bank_guarantee_id,
            'period_start_date' => $this->period_start_date->toDateString(),
            'period_end_date' => $this->period_end_date->toDateString(),
            'due_date' => $this->due_date->toDateString(),
            'base_amount' => bcadd((string) $this->base_amount, '0', 2),
            'rate_percent' => (string) $this->rate_percent,
            'commission_amount' => bcadd((string) $this->commission_amount, '0', 2),
            'status' => $this->status,
            'journal_entry_id' => $this->journal_entry_id,
        ];
    }
}
