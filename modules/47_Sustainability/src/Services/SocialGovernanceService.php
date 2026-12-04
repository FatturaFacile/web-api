<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Models\EsgSocialGovernanceSnapshot;

/**
 * The social and governance snapshots of a reporting period. A sync pulls the metrics of the other modules into a new snapshot; a
 * manual override adds a snapshot built on the latest one with the corrected values and the reason. Snapshots are never edited,
 * so every figure of a report can be traced to the moment it was taken. Both are refused once the period is locked.
 */
final readonly class SocialGovernanceService
{
    /** @var list<string> Metrics a manual override may set. */
    public const array OverridableFields = [
        'headcount', 'fte', 'female_count', 'male_count', 'other_gender_count',
        'gender_pay_gap_unadjusted_percent', 'gender_pay_gap_adjusted_percent', 'turnover_rate_percent',
        'training_hours_per_employee', 'recordable_injuries', 'hours_worked', 'lost_days', 'ltifr', 'severity_rate',
        'model_231_compliance_score', 'whistleblowing_audit_status', 'board_female_percent',
    ];

    public function __construct(
        private EsgSocialGovernanceAggregator $aggregator,
        private SustainabilityLedger $ledger,
    ) {}

    public function latest(EsgReportingPeriod $period): ?EsgSocialGovernanceSnapshot
    {
        return EsgSocialGovernanceSnapshot::query()
            ->where('tenant_id', $period->tenant_id)
            ->where('reporting_period_id', $period->id)
            ->orderByDesc('snapshot_date')
            ->orderByDesc('created_at')
            ->first();
    }

    public function sync(EsgReportingPeriod $period, ?string $actorId): EsgSocialGovernanceSnapshot
    {
        $this->assertEditable($period);

        $metrics = $this->aggregator->aggregate((string) $period->tenant_id, $period->starts_on->toImmutable(), $period->ends_on->toImmutable());

        return DB::transaction(function () use ($period, $metrics, $actorId): EsgSocialGovernanceSnapshot {
            $snapshot = EsgSocialGovernanceSnapshot::create([
                ...$metrics,
                'tenant_id' => $period->tenant_id,
                'reporting_period_id' => $period->id,
                'snapshot_date' => min(now()->toDateString(), $period->ends_on->toDateString()),
                'is_manual_override' => false,
                'synced_by' => $actorId,
            ]);

            $this->ledger->record('ESG_SOCIAL_GOVERNANCE_SYNCED', $snapshot, ['reporting_period_id' => $period->id, 'headcount' => $snapshot->headcount]);

            return $snapshot;
        });
    }

    /**
     * @param  array<string, mixed>  $values  the corrected metrics and the reason
     */
    public function override(EsgReportingPeriod $period, array $values, ?string $actorId): EsgSocialGovernanceSnapshot
    {
        $this->assertEditable($period);

        $base = $this->latest($period);
        $changes = array_filter(array_intersect_key($values, array_flip(self::OverridableFields)), static fn (mixed $value): bool => $value !== null);

        return DB::transaction(function () use ($period, $values, $changes, $base, $actorId): EsgSocialGovernanceSnapshot {
            $snapshot = EsgSocialGovernanceSnapshot::create([
                ...($base === null ? [] : $base->only(self::OverridableFields)),
                ...$changes,
                'source_summary' => $base?->source_summary,
                'tenant_id' => $period->tenant_id,
                'reporting_period_id' => $period->id,
                'snapshot_date' => min(now()->toDateString(), $period->ends_on->toDateString()),
                'is_manual_override' => true,
                'override_reason' => (string) $values['reason'],
                'synced_by' => $actorId,
            ]);

            $this->ledger->record('ESG_SOCIAL_GOVERNANCE_OVERRIDDEN', $snapshot, ['reporting_period_id' => $period->id, 'fields' => array_keys($changes)]);

            return $snapshot;
        });
    }

    /**
     * Marks the latest snapshot as verified together with the sign-off of the period.
     */
    public function verifyLatest(EsgReportingPeriod $period, ?string $actorId): void
    {
        $this->latest($period)?->update(['verified_at' => now(), 'verified_by' => $actorId]);
    }

    private function assertEditable(EsgReportingPeriod $period): void
    {
        if (in_array($period->status, EsgReportingPeriod::LockedStatuses, true)) {
            throw ValidationException::withMessages(['status' => [__('sustainability_errors.period.closed', ['name' => $period->name])]]);
        }
    }
}
