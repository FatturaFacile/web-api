<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Actions;

use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Modules\PoolWellness\Application\Commands\BatchScheduleCampaignCommand;
use Modules\PoolWellness\Application\Services\NumberGenerator;
use Modules\PoolWellness\Domain\Enums\CampaignType;
use Modules\PoolWellness\Domain\Enums\ContractStatus;
use Modules\PoolWellness\Domain\Enums\VisitFrequency;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Enums\VisitType;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Domain\Services\CampaignPlanner;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\SeasonalContract;
use Modules\PoolWellness\Models\ServiceVisit;

/**
 * Bulk generation of the visits of a campaign across hundreds of installations:
 *   OPENING / WINTERIZING  one visit per installation whose active contract includes it, spread over the working days of the window with a crew
 *                          serving a limited number of installations a day and the installations of a zone kept together;
 *   WEEKLY_ROUTE           the recurring weekly or biweekly visits of the contracts (at most the N visits the contract sells), one geographic zone per
 *                          weekday, so that a crew drives one round per day.
 * preview() answers what execute() would create and why an installation is skipped, without writing anything.
 */
final class BatchScheduleSeasonalCampaignAction
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly CampaignPlanner $planner,
        private readonly NumberGenerator $numbers,
    ) {}

    /**
     * @return array{total: int, visits: list<array<string, mixed>>, skipped: list<array<string, mixed>>}
     *
     * @throws PoolWellnessException invalid_window
     */
    public function preview(BatchScheduleCampaignCommand $command): array
    {
        $plan = $this->plan($command);
        $visits = array_map(static fn (array $row): array => [
            'installation_id' => (string) $row['installation']->id,
            'installation_name' => $row['installation']->name,
            'zone' => $row['installation']->zone,
            'postal_code' => $row['installation']->postal_code,
            'municipality' => $row['installation']->municipality,
            'scheduled_date' => $row['date'],
            'visit_type' => $row['type'],
        ], $plan['rows']);

        return ['total' => count($visits), 'visits' => $visits, 'skipped' => $plan['skipped']];
    }

    /**
     * @return array{created: int, skipped: list<array<string, mixed>>, zones: list<array{zone: string|null, visits: int}>}
     *
     * @throws PoolWellnessException invalid_window
     */
    public function execute(BatchScheduleCampaignCommand $command): array
    {
        $plan = $this->plan($command);

        if ($plan['rows'] === []) {
            return ['created' => 0, 'skipped' => $plan['skipped'], 'zones' => []];
        }

        $tenantId = (string) $this->tenantContext->getTenantId();
        $checklists = (array) config('pool_wellness.checklists');

        DB::transaction(function () use ($plan, $command, $tenantId, $checklists): void {
            $byYear = [];

            foreach ($plan['rows'] as $index => $row) {
                $byYear[(int) substr($row['date'], 0, 4)][] = $index;
            }

            foreach ($byYear as $year => $indexes) {
                $numbers = $this->numbers->next(ServiceVisit::class, 'PWV', $year, 6, count($indexes));

                foreach ($indexes as $position => $index) {
                    $row = $plan['rows'][$index];
                    $installation = $row['installation'];

                    ServiceVisit::query()->create([
                        'tenant_id' => $tenantId,
                        'number' => $numbers[$position],
                        'installation_id' => (string) $installation->id,
                        'contract_id' => (string) $row['contract']->id,
                        'visit_type' => $row['type'],
                        'status' => VisitStatus::PLANNED->value,
                        'scheduled_date' => $row['date'],
                        'technician_id' => $command->assignTechnicianId ?? $installation->default_technician_id,
                        'crew_label' => $command->assignCrewLabel ?? $installation->crew_label,
                        'checklist' => array_map(static fn (string $code): array => ['code' => $code, 'done' => false, 'note' => null], (array) ($checklists[$row['type']] ?? [])),
                    ]);
                }
            }
        });

        $zones = [];

        foreach ($plan['rows'] as $row) {
            $zone = $row['installation']->zone;
            $zones[(string) $zone] = ['zone' => $zone, 'visits' => ($zones[(string) $zone]['visits'] ?? 0) + 1];
        }

        ksort($zones);

        return ['created' => count($plan['rows']), 'skipped' => $plan['skipped'], 'zones' => array_values($zones)];
    }

    /**
     * @return array{rows: list<array{installation: Installation, contract: SeasonalContract, type: string, date: string}>, skipped: list<array<string, mixed>>}
     */
    private function plan(BatchScheduleCampaignCommand $command): array
    {
        $type = CampaignType::from($command->campaignType);
        $from = new DateTimeImmutable($command->from);
        $to = new DateTimeImmutable($command->to);
        $days = (int) $from->diff($to)->format('%r%a');

        if ($days < 0 || $days > (int) config('pool_wellness.campaign.max_window_days')) {
            throw PoolWellnessException::because('invalid_window');
        }

        $installations = $this->installations($command);
        $contracts = $this->contracts($installations, $from, $to, $command->contractTiers);
        $skipped = [];
        $eligible = [];

        foreach ($installations as $installation) {
            $contract = $contracts[(string) $installation->id] ?? null;
            $reason = match (true) {
                $contract === null => 'NO_ACTIVE_CONTRACT',
                $type === CampaignType::OPENING && ! $contract->includes_opening => 'CONTRACT_EXCLUDES_VISIT',
                $type === CampaignType::WINTERIZING && ! $contract->includes_winterizing => 'CONTRACT_EXCLUDES_VISIT',
                $type === CampaignType::WEEKLY_ROUTE && $contract->weekly_visits_count <= 0 => 'CONTRACT_EXCLUDES_VISIT',
                default => null,
            };

            if ($reason !== null || $contract === null) {
                $skipped[] = $this->skip($installation, (string) $reason);

                continue;
            }

            $eligible[] = ['installation' => $installation, 'contract' => $contract];
        }

        return $type === CampaignType::WEEKLY_ROUTE
            ? $this->weekly($eligible, $from, $to, $skipped)
            : $this->oneOff($type, $eligible, $from, $to, $skipped);
    }

    /**
     * @param  list<array{installation: Installation, contract: SeasonalContract}>  $eligible
     * @param  list<array<string, mixed>>  $skipped
     * @return array{rows: list<array{installation: Installation, contract: SeasonalContract, type: string, date: string}>, skipped: list<array<string, mixed>>}
     */
    private function oneOff(CampaignType $type, array $eligible, DateTimeImmutable $from, DateTimeImmutable $to, array $skipped): array
    {
        $visitType = $type === CampaignType::OPENING ? VisitType::OPENING : VisitType::WINTERIZING;
        $contractIds = array_map(static fn (array $row): string => (string) $row['contract']->id, $eligible);
        $existing = $contractIds === [] ? [] : ServiceVisit::query()
            ->whereIn('contract_id', $contractIds)
            ->where('visit_type', $visitType->value)
            ->where('status', '!=', VisitStatus::CANCELLED->value)
            ->whereBetween('scheduled_date', [$from->format('Y-m-d'), $to->format('Y-m-d')])
            ->pluck('contract_id')
            ->map(static fn ($id): string => (string) $id)
            ->all();

        $open = [];

        foreach ($eligible as $row) {
            if (in_array((string) $row['contract']->id, $existing, true)) {
                $skipped[] = $this->skip($row['installation'], 'ALREADY_SCHEDULED');

                continue;
            }

            $open[] = $row;
        }

        $spread = $this->planner->spread(
            array_map(static fn (array $row): array => ['id' => (string) $row['installation']->id, 'zone' => (string) $row['installation']->zone], $open),
            $from,
            $to,
            (int) config('pool_wellness.campaign.visits_per_day'),
            array_map('intval', (array) config('pool_wellness.campaign.working_days')),
        );
        $dates = array_column($spread['scheduled'], 'date', 'id');
        $rows = [];

        foreach ($open as $row) {
            $id = (string) $row['installation']->id;

            if (! isset($dates[$id])) {
                $skipped[] = $this->skip($row['installation'], 'WINDOW_TOO_SHORT');

                continue;
            }

            $rows[] = ['installation' => $row['installation'], 'contract' => $row['contract'], 'type' => $visitType->value, 'date' => $dates[$id]];
        }

        return ['rows' => $rows, 'skipped' => $skipped];
    }

    /**
     * @param  list<array{installation: Installation, contract: SeasonalContract}>  $eligible
     * @param  list<array<string, mixed>>  $skipped
     * @return array{rows: list<array{installation: Installation, contract: SeasonalContract, type: string, date: string}>, skipped: list<array<string, mixed>>}
     */
    private function weekly(array $eligible, DateTimeImmutable $from, DateTimeImmutable $to, array $skipped): array
    {
        $workingDays = array_map('intval', (array) config('pool_wellness.campaign.working_days'));
        $zones = array_map(static fn (array $row): string => (string) $row['installation']->zone, $eligible);
        $contractIds = array_map(static fn (array $row): string => (string) $row['contract']->id, $eligible);
        $recurring = [VisitType::WEEKLY->value, VisitType::BIWEEKLY->value];
        $existing = $contractIds === [] ? collect() : ServiceVisit::query()
            ->whereIn('contract_id', $contractIds)
            ->whereIn('visit_type', $recurring)
            ->where('status', '!=', VisitStatus::CANCELLED->value)
            ->get(['contract_id', 'scheduled_date']);
        $rows = [];

        foreach ($eligible as $row) {
            $contract = $row['contract'];
            $mine = $existing->where('contract_id', (string) $contract->id);
            $left = $contract->weekly_visits_count - $mine->count();
            $biweekly = $contract->visit_frequency === VisitFrequency::BIWEEKLY;
            $weekday = $this->planner->weekdayOfZone((string) $row['installation']->zone, $zones, $workingDays);
            $taken = $mine->map(static fn (ServiceVisit $visit): string => $visit->scheduled_date->format('Y-m-d'))->all();
            $dates = $left > 0 ? array_values(array_diff($this->planner->recurringDates($from, $to, $biweekly, $weekday, $left), $taken)) : [];

            if ($dates === []) {
                $skipped[] = $this->skip($row['installation'], $left > 0 ? 'ALREADY_SCHEDULED' : 'CONTRACT_EXCLUDES_VISIT');

                continue;
            }

            foreach ($dates as $date) {
                $rows[] = ['installation' => $row['installation'], 'contract' => $contract, 'type' => ($biweekly ? VisitType::BIWEEKLY : VisitType::WEEKLY)->value, 'date' => $date];
            }
        }

        usort($rows, static fn (array $a, array $b): int => [$a['date'], (string) $a['installation']->zone, $a['installation']->name] <=> [$b['date'], (string) $b['installation']->zone, $b['installation']->name]);

        return ['rows' => $rows, 'skipped' => $skipped];
    }

    /**
     * @return list<Installation>
     */
    private function installations(BatchScheduleCampaignCommand $command): array
    {
        $query = Installation::query()->where('is_active', true)->orderBy('zone')->orderBy('postal_code')->orderBy('name');

        if ($command->zones !== []) {
            $query->whereIn('zone', $command->zones);
        }

        if ($command->postalCodes !== []) {
            $query->whereIn('postal_code', $command->postalCodes);
        }

        if ($command->technicianIds !== []) {
            $query->whereIn('default_technician_id', $command->technicianIds);
        }

        if ($command->crewLabel !== null && $command->crewLabel !== '') {
            $query->where('crew_label', $command->crewLabel);
        }

        return $query->get()->all();
    }

    /**
     * Active contract of every installation that overlaps the window (the one starting last when there are several).
     *
     * @param  list<Installation>  $installations
     * @param  list<string>  $tiers
     * @return array<string, SeasonalContract>
     */
    private function contracts(array $installations, DateTimeImmutable $from, DateTimeImmutable $to, array $tiers): array
    {
        if ($installations === []) {
            return [];
        }

        $query = SeasonalContract::query()
            ->whereIn('installation_id', array_map(static fn (Installation $installation): string => (string) $installation->id, $installations))
            ->where('status', ContractStatus::ACTIVE->value)
            ->where('starts_on', '<=', $to->format('Y-m-d'))
            ->where('ends_on', '>=', $from->format('Y-m-d'))
            ->orderBy('starts_on');

        if ($tiers !== []) {
            $query->whereIn('contract_tier', $tiers);
        }

        $map = [];

        foreach ($query->get() as $contract) {
            $map[(string) $contract->installation_id] = $contract;
        }

        return $map;
    }

    /**
     * @return array<string, mixed>
     */
    private function skip(Installation $installation, string $reason): array
    {
        return ['installation_id' => (string) $installation->id, 'installation_name' => $installation->name, 'reason_code' => $reason];
    }
}
