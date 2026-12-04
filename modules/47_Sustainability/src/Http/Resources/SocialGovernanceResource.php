<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Sustainability\Models\EsgSocialGovernanceSnapshot;

/**
 * A social and governance snapshot of a reporting period.
 *
 * @mixin EsgSocialGovernanceSnapshot
 */
final class SocialGovernanceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'reporting_period_id' => $this->reporting_period_id,
            'snapshot_date' => $this->snapshot_date->toDateString(),
            'headcount' => $this->headcount,
            'fte' => $this->fte,
            'female_count' => $this->female_count,
            'male_count' => $this->male_count,
            'other_gender_count' => $this->other_gender_count,
            'gender_pay_gap_unadjusted_percent' => $this->gender_pay_gap_unadjusted_percent,
            'gender_pay_gap_adjusted_percent' => $this->gender_pay_gap_adjusted_percent,
            'turnover_rate_percent' => $this->turnover_rate_percent,
            'training_hours_per_employee' => $this->training_hours_per_employee,
            'recordable_injuries' => $this->recordable_injuries,
            'hours_worked' => $this->hours_worked,
            'lost_days' => $this->lost_days,
            'ltifr' => $this->ltifr,
            'severity_rate' => $this->severity_rate,
            'model_231_compliance_score' => $this->model_231_compliance_score,
            'whistleblowing_audit_status' => $this->whistleblowing_audit_status,
            'board_female_percent' => $this->board_female_percent,
            'source_summary' => $this->source_summary,
            'is_manual_override' => $this->is_manual_override,
            'override_reason' => $this->override_reason,
            'verified_at' => $this->verified_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
