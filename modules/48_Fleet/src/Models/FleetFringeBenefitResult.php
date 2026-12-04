<?php

declare(strict_types=1);

namespace Modules\Fleet\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\HumanResources\Models\Employee;

/**
 * The fringe benefit of a vehicle assignment for one month (YYYY-MM), as calculated by the strategy of the jurisdiction, and what
 * happened to it in payroll: pending, ready for the Italian payroll (Mod 077), synced as a Swiss wage input (Mod 076 box 2.2),
 * blocked (payroll month closed) or not applicable.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $vehicle_id
 * @property string|null $assignment_id
 * @property string|null $employee_id
 * @property string|null $legal_entity_id
 * @property string $period
 * @property string $jurisdiction
 * @property string $currency
 * @property string $regime
 * @property int $assigned_days
 * @property int $days_in_month
 * @property string $base_amount
 * @property string $percentage
 * @property string $gross_benefit
 * @property string $employee_withholding
 * @property string $net_benefit
 * @property string $vat_private_share
 * @property array<string, mixed>|null $details
 * @property string $payroll_status
 * @property string|null $payroll_message
 * @property Carbon|null $payroll_synced_at
 * @property string|null $swiss_vat_adjustment_id
 * @property Carbon $calculated_at
 */
final class FleetFringeBenefitResult extends BaseEnterpriseModel
{
    public const string PayrollPending = 'pending';

    /** Italy: the amount is available to the monthly attendance validation of the Italian payroll (Mod 077). */
    public const string PayrollReady = 'ready';

    public const string PayrollSynced = 'synced';

    public const string PayrollBlocked = 'blocked';

    public const string PayrollNotApplicable = 'not_applicable';

    protected $table = 'fleet_fringe_benefit_results';

    protected function casts(): array
    {
        return [
            'assigned_days' => 'integer',
            'days_in_month' => 'integer',
            'base_amount' => 'decimal:2',
            'percentage' => 'decimal:2',
            'gross_benefit' => 'decimal:2',
            'employee_withholding' => 'decimal:2',
            'net_benefit' => 'decimal:2',
            'vat_private_share' => 'decimal:2',
            'details' => 'array',
            'payroll_synced_at' => 'datetime',
            'calculated_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<FleetVehicle, $this>
     */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(FleetVehicle::class, 'vehicle_id');
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
