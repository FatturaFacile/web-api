<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Fleet\Application\Commands\AssignVehicleToEmployeeCommand;
use Modules\Fleet\Fiscal\Enums\UsageClassification;
use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Models\FleetVehicleAssignment;
use Modules\Fleet\Services\AssignmentService;
use Modules\Fleet\Services\FleetOdometerService;

/**
 * Assigns a vehicle to an employee: the open assignment of the previous driver ends on the effective date (which is the first day of
 * the new one), the new assignment keeps the fiscal usage and the monthly contribution of the employee (the history of drivers and of
 * their fringe benefit terms), and the vehicle takes the usage, the contribution and the assignment date. A vehicle of the pool that is
 * assigned leaves the pool.
 */
final readonly class AssignVehicleToEmployeeHandler
{
    public function __construct(private AssignmentService $assignments, private FleetOdometerService $odometer) {}

    public function handle(AssignVehicleToEmployeeCommand $command): FleetVehicleAssignment
    {
        $usage = UsageClassification::from($command->usageClassification);

        if ($command->employeeId === null && $usage === UsageClassification::MixedEmployeeAssigned) {
            throw ValidationException::withMessages(['employee_id' => [__('fleet_fiscal_errors.assign.employee_required')]]);
        }

        if (FleetDecimal::compare($command->monthlyWithholding, '0') < 0) {
            throw ValidationException::withMessages(['employee_monthly_withholding_gross' => [__('fleet_fiscal_errors.assign.withholding_negative')]]);
        }

        return DB::transaction(function () use ($command, $usage): FleetVehicleAssignment {
            $vehicle = $this->odometer->lockVehicle($command->vehicleId);
            $effective = Carbon::parse($command->effectiveDate)->startOfDay();
            $km = $command->odometerKm ?? $vehicle->odometer_km;
            $open = $vehicle->assignments()->whereNull('ends_on')->first();

            if ($open !== null) {
                if ($effective->lte($open->starts_on->copy()->startOfDay())) {
                    throw ValidationException::withMessages(['effective_date' => [__('fleet_fiscal_errors.assign.effective_before_start', ['date' => $open->starts_on->toDateString()])]]);
                }

                $this->assignments->end($open, ['ends_on' => $effective->toDateString(), 'end_odometer_km' => max($km, $open->start_odometer_km)]);
            }

            $assignment = $this->assignments->create((string) $vehicle->tenant_id, [
                'vehicle_id' => $vehicle->id,
                'employee_id' => $command->employeeId,
                'driver_label' => $command->driverLabel,
                'starts_on' => $effective->toDateString(),
                'start_odometer_km' => $km,
                'notes' => $command->notes,
            ]);

            $withholding = FleetDecimal::round($command->monthlyWithholding);
            $assignment->update(['usage_classification' => $usage->value, 'employee_monthly_withholding_gross' => $withholding]);
            $vehicle->refresh()->update([
                'usage_classification' => $usage->value,
                'employee_monthly_withholding_gross' => $withholding,
                'assignment_date' => $effective->toDateString(),
                'status' => $vehicle->status === FleetVehicle::Pool ? FleetVehicle::Active : $vehicle->status,
            ]);

            return $assignment->refresh();
        });
    }
}
