<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\SolarOm\Domain\Services\ComplianceCalendar;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\ComplianceSchedule;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\PlantTwin;

/**
 * The regulatory cockpit: derives the recurring deadlines of a plant (SPI CEI 0-16 / 0-21 every 5 years, ADM annual declaration
 * on 31 March, ADM licence fee on 16 December, ADM fiscal meter calibration every 3 years, GSE, Swiss OIBT / ESTI and Pronovo),
 * keeps their urgency status current, records completions (which open the next cycle) and prepares the ADM declaration data.
 */
final class ComplianceHandler
{
    public function __construct(private readonly ComplianceCalendar $calendar) {}

    /**
     * Creates the missing open obligations of a plant. Idempotent: a type that has an open obligation is left alone.
     *
     * @return int number of obligations created
     *
     * @throws SolarOmException plant_not_found
     */
    public function generate(string $plantId, ?CarbonImmutable $asOf = null, ?string $userId = null): int
    {
        $plant = PlantTwin::query()->find($plantId) ?? throw SolarOmException::because('plant_not_found', [], 404);
        $asOf ??= CarbonImmutable::today();
        $created = 0;

        foreach ((array) config('solar_om.compliance') as $type => $rule) {
            if (! $this->calendar->applies($rule, (string) $plant->country, (bool) $plant->adm_officina_elettrica)) {
                continue;
            }

            if (ComplianceSchedule::query()->where('plant_id', $plant->id)->where('compliance_type', $type)->whereNull('completed_on')->exists()) {
                continue;
            }

            $this->openNext($plant, (string) $type, $rule, $asOf, $userId);
            $created++;
        }

        return $created;
    }

    /**
     * Brings the urgency status of the open obligations up to date.
     */
    public function refresh(?string $plantId = null, ?CarbonImmutable $asOf = null): void
    {
        $asOf ??= CarbonImmutable::today();
        $query = ComplianceSchedule::query()->whereNull('completed_on');

        if ($plantId !== null) {
            $query->where('plant_id', $plantId);
        }

        foreach ($query->get() as $schedule) {
            $status = $this->calendar->status(CarbonImmutable::parse($schedule->due_date), $schedule->submitted_at !== null, $asOf, (int) config('solar_om.expiring_soon_days'))->value;

            if ($status !== $schedule->status) {
                $schedule->update(['status' => $status]);
            }
        }
    }

    /**
     * Records the certificate of a fulfilled obligation and opens the next cycle.
     *
     * @param  array<string, mixed>  $data  completed_on, certificate_number, assigned_technician, work_order_id, notes
     *
     * @throws SolarOmException schedule_not_found, schedule_already_completed
     */
    public function complete(string $scheduleId, array $data, ?string $userId): ComplianceSchedule
    {
        return DB::transaction(function () use ($scheduleId, $data, $userId): ComplianceSchedule {
            $schedule = ComplianceSchedule::query()->whereKey($scheduleId)->lockForUpdate()->first() ?? throw SolarOmException::because('schedule_not_found', [], 404);

            if ($schedule->completed_on !== null) {
                throw SolarOmException::because('schedule_already_completed');
            }

            $completedOn = CarbonImmutable::parse((string) $data['completed_on']);
            $schedule->update([
                'completed_on' => $completedOn->toDateString(),
                'last_completed_date' => $completedOn->toDateString(),
                'certificate_number' => $data['certificate_number'] ?? $schedule->certificate_number,
                'assigned_technician' => $data['assigned_technician'] ?? $schedule->assigned_technician,
                'work_order_id' => $data['work_order_id'] ?? $schedule->work_order_id,
                'notes' => $data['notes'] ?? $schedule->notes,
                'status' => 'compliant',
                'updated_by' => $userId,
            ]);

            $plant = PlantTwin::query()->findOrFail($schedule->plant_id);
            $rule = (array) config('solar_om.compliance.'.$schedule->compliance_type);

            if ($rule !== []) {
                $this->openNext($plant, (string) $schedule->compliance_type, $rule, $completedOn, $userId, CarbonImmutable::parse($schedule->due_date));
            }

            return $schedule;
        });
    }

    /**
     * Records the upload to the portal that receives it (DSO, GAUDI, ADM, Pronovo).
     *
     * @throws SolarOmException schedule_not_found, schedule_already_completed
     */
    public function submit(string $scheduleId, ?string $portalReference, ?string $userId): ComplianceSchedule
    {
        $schedule = ComplianceSchedule::query()->find($scheduleId) ?? throw SolarOmException::because('schedule_not_found', [], 404);

        if ($schedule->completed_on !== null) {
            throw SolarOmException::because('schedule_already_completed');
        }

        $schedule->update(['status' => 'submitted', 'submitted_at' => now(), 'portal_reference' => $portalReference, 'updated_by' => $userId]);

        return $schedule;
    }

    /**
     * The figures of the ADM annual declaration (energy produced, self-consumed and injected into the grid) of a calendar year.
     *
     * @return array{plant_code: string, year: int, produced_kwh: float, self_consumed_kwh: float, grid_injected_kwh: float, days_with_data: int, officina_elettrica: bool, due_date: string}
     *
     * @throws SolarOmException plant_not_found
     */
    public function admDeclaration(string $plantId, int $year): array
    {
        $plant = PlantTwin::query()->find($plantId) ?? throw SolarOmException::because('plant_not_found', [], 404);
        $rows = DailyMetric::query()->where('plant_id', $plant->id)->whereNull('inverter_id')
            ->whereDate('metric_date', '>=', $year.'-01-01')->whereDate('metric_date', '<=', $year.'-12-31')->get();
        $produced = (float) $rows->sum('actual_ac_energy_kwh');
        $injected = (float) $rows->sum(static fn (DailyMetric $row): float => (float) ($row->grid_injected_kwh ?? $row->actual_ac_energy_kwh));
        $self = (float) $rows->sum(static fn (DailyMetric $row): float => (float) ($row->self_consumed_kwh ?? 0.0));

        return [
            'plant_code' => (string) $plant->code,
            'year' => $year,
            'produced_kwh' => round($produced, 3),
            'self_consumed_kwh' => round($self, 3),
            'grid_injected_kwh' => round($injected, 3),
            'days_with_data' => $rows->count(),
            'officina_elettrica' => (bool) $plant->adm_officina_elettrica,
            'due_date' => ($year + 1).'-03-31',
        ];
    }

    /**
     * @param  array<string, mixed>  $rule
     */
    private function openNext(PlantTwin $plant, string $type, array $rule, CarbonImmutable $asOf, ?string $userId, ?CarbonImmutable $previousDue = null): ComplianceSchedule
    {
        $last = ComplianceSchedule::query()->where('plant_id', $plant->id)->where('compliance_type', $type)->whereNotNull('completed_on')->max('completed_on');
        $lastDate = $last === null ? null : CarbonImmutable::parse((string) $last);
        $commissioning = $plant->commissioning_date === null ? null : CarbonImmutable::parse($plant->commissioning_date);
        $due = $previousDue !== null ? $this->calendar->nextAfterCompletion($rule, $previousDue, $asOf) : $this->calendar->nextDue($rule, $lastDate, $commissioning, $asOf);

        // A date column is stored with its time on SQLite: look it up by date, not by equality.
        $existing = ComplianceSchedule::query()->where('plant_id', $plant->id)->where('compliance_type', $type)->whereDate('due_date', $due->toDateString())->first();

        if ($existing !== null) {
            return $existing;
        }

        return ComplianceSchedule::query()->create([
            'plant_id' => $plant->id,
            'compliance_type' => $type,
            'due_date' => $due->toDateString(),
            'last_completed_date' => $lastDate?->toDateString(),
            'status' => $this->calendar->status($due, false, CarbonImmutable::today(), (int) config('solar_om.expiring_soon_days'))->value,
            'created_by' => $userId,
        ]);
    }
}
