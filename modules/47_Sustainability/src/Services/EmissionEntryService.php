<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgReportingPeriod;

/**
 * Manual carbon emission entries of the cockpit and their audit verification. An entry is an activity record linked to a
 * reporting period; a verified entry is frozen (it must be un-verified before it changes) and automatic recalculation never
 * touches it.
 */
final readonly class EmissionEntryService
{
    public function __construct(
        private ActivityDataService $activities,
        private ReportingPeriodService $periods,
        private SustainabilityLedger $ledger,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(EsgReportingPeriod $period, array $data, ?string $actorId): EsgActivityRecord
    {
        $this->periods->assertRecalculable($period);
        $this->assertInsidePeriod($period, (string) $data['activity_date']);

        return DB::transaction(function () use ($period, $data, $actorId): EsgActivityRecord {
            $record = $this->activities->create((string) $period->tenant_id, [
                ...$data,
                'reporting_period_id' => $period->id,
                'origin' => EsgActivityRecord::OriginManual,
                'source_type' => $data['source_type'] ?? 'manual_adjustment',
            ], $actorId);

            $this->ledger->record('ESG_ENTRY_RECORDED', $record, ['reporting_period_id' => $period->id, 'co2e_kg' => $record->co2e_kg]);

            return $record->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(EsgActivityRecord $record, array $data): EsgActivityRecord
    {
        if ($record->is_verified) {
            throw ValidationException::withMessages(['is_verified' => [__('sustainability_errors.entry.verified_locked')]]);
        }

        if (isset($data['activity_date']) && $record->reporting_period_id !== null) {
            $period = EsgReportingPeriod::query()->findOrFail($record->reporting_period_id);
            $this->assertInsidePeriod($period, (string) $data['activity_date']);
        }

        return $this->activities->update($record, $data);
    }

    /**
     * Marks an entry as verified (or removes the mark). Entries of a published or closed period cannot change.
     */
    public function setVerified(EsgActivityRecord $record, bool $verified, ?string $actorId): EsgActivityRecord
    {
        $locked = $this->periods->closedPeriodOn((string) $record->tenant_id, $record->activity_date->toDateString());
        if ($locked !== null) {
            throw ValidationException::withMessages(['is_verified' => [__('sustainability_errors.activity.locked', ['name' => $locked->name])]]);
        }

        $record->update([
            'is_verified' => $verified,
            'verified_by' => $verified ? $actorId : null,
            'verified_at' => $verified ? now() : null,
        ]);
        $this->ledger->record($verified ? 'ESG_ENTRY_VERIFIED' : 'ESG_ENTRY_UNVERIFIED', $record, ['co2e_kg' => $record->co2e_kg]);

        return $record->refresh();
    }

    private function assertInsidePeriod(EsgReportingPeriod $period, string $date): void
    {
        if ($date < $period->starts_on->toDateString() || $date > $period->ends_on->toDateString()) {
            throw ValidationException::withMessages(['activity_date' => [__('sustainability_errors.entry.outside_period', ['name' => $period->name])]]);
        }
    }
}
