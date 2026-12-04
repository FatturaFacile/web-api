<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Services\Extraction\EmissionSourceExtractor;
use Modules\Sustainability\Support\Decimal;

/**
 * Automatic GHG calculation of an open reporting period (idempotent). The extractors read the fleet, facility meter, travel and
 * expense, shipment, procurement and HR data; every candidate becomes an automatic emission entry keyed by its source row.
 * A second run refreshes the unverified automatic entries whose quantity, unit or factor changed, removes those whose source
 * disappeared, and never touches verified or manual entries.
 */
final readonly class PeriodEmissionsSyncService
{
    /** Activity types a utility bill covers: meter readings inside the billing period of a bill are not counted twice. */
    private const array BillCoveredTypes = ['electricity_grid', 'natural_gas', 'district_heating', 'heating_oil', 'lpg_heating'];

    /**
     * @param  iterable<EmissionSourceExtractor>  $extractors
     */
    public function __construct(
        private iterable $extractors,
        private ActivityDataService $activities,
        private EmissionFactorService $factors,
        private ReportingPeriodService $periods,
        private SustainabilityLedger $ledger,
    ) {}

    /**
     * @return array{created: int, updated: int, unchanged: int, removed: int, preserved_verified: int, skipped: list<array{source: string, reason: string}>, by_source: array<string, int>}
     */
    public function sync(EsgReportingPeriod $period, ?string $actorId): array
    {
        $this->periods->assertRecalculable($period);

        $tenantId = (string) $period->tenant_id;
        $this->factors->installOfficialLibrary($tenantId);

        $region = $this->regionOf($tenantId);
        $candidates = [];
        $skipped = [];
        $bySource = [];

        foreach ($this->extractors as $extractor) {
            $result = $extractor->extract($tenantId, $period->starts_on->toImmutable(), $period->ends_on->toImmutable(), $region);
            $bySource[$extractor->key()] = count($result->candidates);
            $skipped = [...$skipped, ...$result->skipped];

            foreach ($result->candidates as $candidate) {
                $candidates[] = [...$candidate, 'extractor' => $extractor->key()];
            }
        }

        [$candidates, $covered] = $this->withoutBillCovered($tenantId, $period, $candidates);
        $skipped = [...$skipped, ...$covered];

        $summary = DB::transaction(fn (): array => $this->persist($period, $candidates, $actorId));
        $summary['skipped'] = [...$skipped, ...$summary['skipped']];
        $summary['by_source'] = $bySource;

        $this->ledger->record('ESG_PERIOD_AUTO_CALCULATED', $period, [
            'created' => $summary['created'],
            'updated' => $summary['updated'],
            'removed' => $summary['removed'],
            'preserved_verified' => $summary['preserved_verified'],
        ]);

        return $summary;
    }

    /**
     * @param  list<array<string, mixed>>  $candidates
     * @return array{created: int, updated: int, unchanged: int, removed: int, preserved_verified: int, skipped: list<array{source: string, reason: string}>, by_source: array<string, int>}
     */
    private function persist(EsgReportingPeriod $period, array $candidates, ?string $actorId): array
    {
        $tenantId = (string) $period->tenant_id;
        $summary = ['created' => 0, 'updated' => 0, 'unchanged' => 0, 'removed' => 0, 'preserved_verified' => 0, 'skipped' => [], 'by_source' => []];

        $existing = EsgActivityRecord::query()
            ->where('tenant_id', $tenantId)
            ->where('origin', EsgActivityRecord::OriginAutomatic)
            ->whereDate('activity_date', '>=', $period->starts_on->toDateString())
            ->whereDate('activity_date', '<=', $period->ends_on->toDateString())
            ->get()
            ->keyBy(static fn (EsgActivityRecord $record): string => $record->source_type.'|'.$record->source_id);

        $seen = [];

        foreach ($candidates as $candidate) {
            $key = $candidate['source_type'].'|'.$candidate['source_id'];

            try {
                $factor = $this->factors->resolve($tenantId, (string) $candidate['activity_type'], (string) $candidate['region'], (string) $candidate['unit']);
            } catch (ValidationException) {
                $summary['skipped'][] = ['source' => "{$candidate['source_type']}:{$candidate['source_id']}", 'reason' => 'factor_missing:'.$candidate['activity_type']];

                continue;
            }

            $seen[$key] = true;
            $record = $existing->get($key);

            if ($record === null) {
                $this->activities->create($tenantId, $this->attributesOf($period, $candidate, $factor->id), $actorId);
                $summary['created']++;

                continue;
            }

            if ($record->is_verified) {
                $summary['preserved_verified']++;

                continue;
            }

            if ($this->isUnchanged($record, $candidate, $factor->id)) {
                $summary['unchanged']++;

                continue;
            }

            $this->refresh($record, $candidate, $factor->id);
            $summary['updated']++;
        }

        foreach ($existing as $key => $record) {
            if (isset($seen[$key]) || $record->is_verified) {
                continue;
            }

            $record->delete();
            $summary['removed']++;
        }

        return $summary;
    }

    /**
     * @param  array<string, mixed>  $candidate
     * @return array<string, mixed>
     */
    private function attributesOf(EsgReportingPeriod $period, array $candidate, string $factorId): array
    {
        return [
            'emission_factor_id' => $factorId,
            'activity_type' => $candidate['activity_type'],
            'activity_date' => $candidate['activity_date'],
            'quantity' => $candidate['quantity'],
            'unit' => $candidate['unit'],
            'data_quality' => $candidate['data_quality'] ?? 'measured',
            'site' => $candidate['site'] ?? null,
            'reference' => $candidate['reference'] ?? null,
            'source_type' => $candidate['source_type'],
            'source_id' => $candidate['source_id'],
            'source_document_number' => $candidate['source_document_number'] ?? null,
            'source_document_date' => $candidate['source_document_date'] ?? null,
            'origin' => EsgActivityRecord::OriginAutomatic,
            'reporting_period_id' => $period->id,
            'audit_trail_metadata' => [...($candidate['audit_trail_metadata'] ?? []), 'extractor' => $candidate['extractor']],
        ];
    }

    /**
     * @param  array<string, mixed>  $candidate
     */
    private function isUnchanged(EsgActivityRecord $record, array $candidate, string $factorId): bool
    {
        return $record->emission_factor_id === $factorId
            && $record->unit === $candidate['unit']
            && $record->activity_date->toDateString() === $candidate['activity_date']
            && Decimal::compare((string) $record->quantity, Decimal::round((string) $candidate['quantity'], 4)) === 0;
    }

    /**
     * @param  array<string, mixed>  $candidate
     */
    private function refresh(EsgActivityRecord $record, array $candidate, string $factorId): void
    {
        $this->activities->update($record, [
            'emission_factor_id' => $factorId,
            'quantity' => $candidate['quantity'],
            'unit' => $candidate['unit'],
            'activity_date' => $candidate['activity_date'],
            'data_quality' => $candidate['data_quality'] ?? 'measured',
            'site' => $candidate['site'] ?? null,
            'reference' => $candidate['reference'] ?? null,
        ]);

        $record->refresh()->update([
            'source_document_number' => $candidate['source_document_number'] ?? null,
            'source_document_date' => $candidate['source_document_date'] ?? null,
            'audit_trail_metadata' => [...($record->audit_trail_metadata ?? []), ...($candidate['audit_trail_metadata'] ?? []), 'extractor' => $candidate['extractor']],
        ]);
    }

    /**
     * Meter readings of facility meters are dropped when an imported utility bill of the same energy covers their date.
     *
     * @param  list<array<string, mixed>>  $candidates
     * @return array{0: list<array<string, mixed>>, 1: list<array{source: string, reason: string}>}
     */
    private function withoutBillCovered(string $tenantId, EsgReportingPeriod $period, array $candidates): array
    {
        $bills = EsgActivityRecord::query()
            ->where('tenant_id', $tenantId)
            ->where('origin', EsgActivityRecord::OriginOcr)
            ->whereIn('activity_type', self::BillCoveredTypes)
            ->whereDate('activity_date', '>=', $period->starts_on->toDateString())
            ->get(['activity_type', 'audit_trail_metadata']);

        if ($bills->isEmpty()) {
            return [$candidates, []];
        }

        $kept = [];
        $skipped = [];

        foreach ($candidates as $candidate) {
            if ($candidate['extractor'] === 'facility_meters' && $this->isCovered($bills, (string) $candidate['activity_type'], (string) $candidate['activity_date'])) {
                $skipped[] = ['source' => "{$candidate['source_type']}:{$candidate['source_id']}", 'reason' => 'covered_by_utility_bill'];

                continue;
            }

            $kept[] = $candidate;
        }

        return [$kept, $skipped];
    }

    /**
     * @param  iterable<EsgActivityRecord>  $bills
     */
    private function isCovered(iterable $bills, string $type, string $date): bool
    {
        foreach ($bills as $bill) {
            $metadata = $bill->audit_trail_metadata ?? [];

            if ($bill->activity_type === $type && isset($metadata['billing_period_start'], $metadata['billing_period_end'])
                && $date >= $metadata['billing_period_start'] && $date <= $metadata['billing_period_end']) {
                return true;
            }
        }

        return false;
    }

    private function regionOf(string $tenantId): string
    {
        $country = strtoupper((string) Tenant::query()->whereKey($tenantId)->value('country'));

        return in_array($country, ['IT', 'CH'], true) ? $country : 'EU';
    }
}
