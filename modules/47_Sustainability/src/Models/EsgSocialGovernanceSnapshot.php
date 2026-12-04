<?php

declare(strict_types=1);

namespace Modules\Sustainability\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A point-in-time snapshot of the social (S) and governance (G) metrics of a reporting period, pulled from HR, health and
 * safety and the compliance modules. Snapshots are never edited in place: a new sync or a manual override adds a row.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $reporting_period_id
 * @property Carbon $snapshot_date
 * @property int $headcount
 * @property string $fte
 * @property int $female_count
 * @property int $male_count
 * @property int $other_gender_count
 * @property string|null $gender_pay_gap_unadjusted_percent
 * @property string|null $gender_pay_gap_adjusted_percent
 * @property string|null $turnover_rate_percent
 * @property string|null $training_hours_per_employee
 * @property int $recordable_injuries
 * @property string $hours_worked
 * @property int $lost_days
 * @property string|null $ltifr
 * @property string|null $severity_rate
 * @property string|null $model_231_compliance_score
 * @property string $whistleblowing_audit_status
 * @property string|null $board_female_percent
 * @property array<string, mixed>|null $source_summary
 * @property bool $is_manual_override
 * @property string|null $override_reason
 * @property string|null $synced_by
 * @property Carbon|null $verified_at
 * @property string|null $verified_by
 */
final class EsgSocialGovernanceSnapshot extends BaseEnterpriseModel
{
    protected $table = 'esg_social_governance_snapshots';

    protected function casts(): array
    {
        return [
            'snapshot_date' => 'date',
            'headcount' => 'integer',
            'fte' => 'decimal:2',
            'female_count' => 'integer',
            'male_count' => 'integer',
            'other_gender_count' => 'integer',
            'gender_pay_gap_unadjusted_percent' => 'decimal:2',
            'gender_pay_gap_adjusted_percent' => 'decimal:2',
            'turnover_rate_percent' => 'decimal:2',
            'training_hours_per_employee' => 'decimal:2',
            'recordable_injuries' => 'integer',
            'hours_worked' => 'decimal:2',
            'lost_days' => 'integer',
            'ltifr' => 'decimal:3',
            'severity_rate' => 'decimal:3',
            'model_231_compliance_score' => 'decimal:2',
            'board_female_percent' => 'decimal:2',
            'source_summary' => 'array',
            'is_manual_override' => 'boolean',
            'verified_at' => 'datetime',
        ];
    }
}
