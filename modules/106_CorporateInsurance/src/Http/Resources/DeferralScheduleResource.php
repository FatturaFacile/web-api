<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CorporateInsurance\Models\DeferralSchedule;

/**
 * @mixin DeferralSchedule
 */
final class DeferralScheduleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'policy_id' => $this->policy_id,
            'period_start' => $this->period_start->toDateString(),
            'period_end' => $this->period_end->toDateString(),
            'fiscal_year' => (int) $this->fiscal_year,
            'days' => (int) $this->days,
            'total_days' => (int) $this->total_days,
            'amount' => (float) $this->amount,
            'status' => $this->status->value,
            'journal_entry_id' => $this->journal_entry_id,
            'posted_at' => $this->posted_at?->toIso8601String(),
        ];
    }
}
