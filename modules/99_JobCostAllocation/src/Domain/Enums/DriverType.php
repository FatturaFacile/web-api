<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Enums;

use Modules\JobCostAllocation\Domain\Enums\Concerns\HasValues;

/** Allocation key (chiave di ribaltamento) used to spread a pool over the active job orders. */
enum DriverType: string
{
    use HasValues;

    case DirectLaborHours = 'direct_labor_hours';
    case MachineHours = 'machine_hours';
    case DirectMaterialCost = 'direct_material_cost';
    case AccruedJobRevenue = 'accrued_job_revenue';
    case ProductionValue = 'production_value';
    case WorkshopSquareMeters = 'workshop_square_meters';
    case CustomWeightPercentage = 'custom_weight_percentage';

    /** A manual driver needs an operator supplied base per job (sqm, machine hours, custom %); the others are read from the job data. */
    public function isManual(): bool
    {
        return in_array($this, [self::MachineHours, self::WorkshopSquareMeters, self::CustomWeightPercentage], true);
    }
}
