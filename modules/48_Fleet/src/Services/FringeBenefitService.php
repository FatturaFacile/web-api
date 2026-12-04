<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Illuminate\Support\Carbon;
use Illuminate\Validation\ValidationException;
use Modules\Fleet\Exceptions\FleetFiscalException;
use Modules\Fleet\Fiscal\Data\FringeBenefitData;
use Modules\Fleet\Fiscal\Data\FringePeriod;
use Modules\Fleet\Fiscal\FleetFiscalStrategyResolver;
use Modules\Fleet\Models\FleetFringeBenefitResult;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Models\FleetVehicleAssignment;

/**
 * The monthly fringe benefit of the vehicles assigned to employees. For a month (YYYY-MM) every assignment that overlaps it is
 * taxed by the strategy of the jurisdiction of its vehicle, prorated by the days of assignment (the day of the handover belongs to
 * the new driver), and stored; recalculating a month replaces the stored amounts. A vehicle that lacks a figure the rule needs
 * (ACI tariff, CO2 emissions, purchase price) is reported with the reason and does not stop the others.
 */
final readonly class FringeBenefitService
{
    public function __construct(
        private FleetFiscalProfileFactory $profiles,
        private FleetFiscalStrategyResolver $strategies,
        private PayrollFringeSync $payroll,
    ) {}

    /**
     * @return array{period: string, results: list<FleetFringeBenefitResult>, skipped: list<array<string, string|null>>}
     */
    public function calculate(string $tenantId, string $period, ?string $legalEntityId = null, bool $syncPayroll = false): array
    {
        [$year, $month] = self::parsePeriod($period);
        $start = Carbon::create($year, $month, 1)->startOfDay();
        $next = $start->copy()->addMonth();

        $assignments = FleetVehicleAssignment::query()
            ->with('vehicle')
            ->where('tenant_id', $tenantId)
            ->whereNotNull('employee_id')
            ->whereDate('starts_on', '<', $next->toDateString())
            ->where(static fn ($query) => $query->whereNull('ends_on')->orWhereDate('ends_on', '>=', $start->toDateString()))
            ->orderBy('starts_on')
            ->get();

        $results = [];
        $skipped = [];

        foreach ($assignments as $assignment) {
            $vehicle = $assignment->vehicle;

            if (! $vehicle instanceof FleetVehicle || ($legalEntityId !== null && $vehicle->legal_entity_id !== $legalEntityId)) {
                continue;
            }

            $days = $this->assignedDays($assignment, $start, $next);

            if ($days === 0) {
                continue;
            }

            try {
                $fringe = $this->fringeOf($vehicle, $assignment, new FringePeriod($year, $month, $days, (int) $start->daysInMonth, $assignment->starts_on), $start);
            } catch (FleetFiscalException $exception) {
                $skipped[] = ['vehicle_id' => $vehicle->id, 'license_plate' => $vehicle->license_plate, 'assignment_id' => $assignment->id, 'reason' => $exception->reason, 'message' => $exception->getMessage()];

                continue;
            }

            $results[] = $this->store($tenantId, $vehicle, $assignment, $period, $fringe);
        }

        if ($syncPayroll) {
            $results = array_map(fn (FleetFringeBenefitResult $result): FleetFringeBenefitResult => $this->payroll->sync($result), $results);
        }

        return ['period' => $period, 'results' => $results, 'skipped' => $skipped];
    }

    /**
     * The fringe benefit of a vehicle for a month as the strategy computes it, without storing it (the preview).
     *
     * @throws FleetFiscalException
     */
    public function fringeOf(FleetVehicle $vehicle, ?FleetVehicleAssignment $assignment, FringePeriod $period, Carbon $at): FringeBenefitData
    {
        $profile = $this->profiles->make($vehicle, $assignment, $at);
        $withholding = (string) ($assignment->employee_monthly_withholding_gross ?? $vehicle->employee_monthly_withholding_gross ?? '0');

        return $this->strategies->for($profile->jurisdiction)->monthlyFringeBenefit($profile, $period, $withholding);
    }

    /**
     * @return array{0: int, 1: int}
     */
    public static function parsePeriod(string $period): array
    {
        if (preg_match('/^(\d{4})-(0[1-9]|1[0-2])$/', $period, $parts) !== 1) {
            throw ValidationException::withMessages(['period' => [__('fleet_fiscal_errors.fringe.period_format')]]);
        }

        return [(int) $parts[1], (int) $parts[2]];
    }

    /**
     * Days of the month the assignment covers: from its start up to its end exclusive (the day of the return is the day of the next
     * driver); an assignment that starts and ends the same day holds that day.
     */
    private function assignedDays(FleetVehicleAssignment $assignment, Carbon $start, Carbon $next): int
    {
        $begin = $assignment->starts_on->copy()->startOfDay();
        $end = $assignment->ends_on === null ? null : $assignment->ends_on->copy()->startOfDay();

        if ($end !== null && $end->lte($begin)) {
            $end = $begin->copy()->addDay();
        }

        $from = $begin->lt($start) ? $start->copy() : $begin;
        $to = $end === null || $end->gt($next) ? $next->copy() : $end;

        return max(0, (int) $from->diffInDays($to));
    }

    private function store(string $tenantId, FleetVehicle $vehicle, FleetVehicleAssignment $assignment, string $period, FringeBenefitData $fringe): FleetFringeBenefitResult
    {
        $existing = FleetFringeBenefitResult::query()
            ->where('tenant_id', $tenantId)
            ->where('vehicle_id', $vehicle->id)
            ->where('assignment_id', $assignment->id)
            ->where('period', $period)
            ->first();

        $values = [
            'employee_id' => $assignment->employee_id,
            'legal_entity_id' => $vehicle->legal_entity_id,
            'jurisdiction' => $fringe->jurisdiction,
            'currency' => $fringe->currency,
            'regime' => $fringe->regime,
            'assigned_days' => $fringe->assignedDays,
            'days_in_month' => $fringe->daysInMonth,
            'base_amount' => $fringe->baseAmount,
            'percentage' => $fringe->percentage,
            'gross_benefit' => $fringe->grossBenefit,
            'employee_withholding' => $fringe->employeeWithholding,
            'net_benefit' => $fringe->netBenefit,
            'vat_private_share' => $fringe->vatPrivateShare,
            'details' => $fringe->details,
            'calculated_at' => now(),
        ];

        if ($existing !== null) {
            $existing->update($values + ['payroll_status' => FleetFringeBenefitResult::PayrollPending, 'payroll_message' => null]);

            return $existing->refresh();
        }

        return FleetFringeBenefitResult::create($values + [
            'tenant_id' => $tenantId,
            'vehicle_id' => $vehicle->id,
            'assignment_id' => $assignment->id,
            'period' => $period,
            'payroll_status' => FleetFringeBenefitResult::PayrollPending,
        ])->refresh();
    }
}
