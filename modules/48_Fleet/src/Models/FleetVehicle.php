<?php

declare(strict_types=1);

namespace Modules\Fleet\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;

/**
 * A company vehicle. The odometer only ever grows: it follows the readings of fuel entries, services and assignments.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $license_plate
 * @property string|null $vin
 * @property string $make
 * @property string $model
 * @property int|null $model_year
 * @property string $vehicle_type
 * @property string $fuel_type
 * @property string $status
 * @property int $initial_odometer_km
 * @property int $odometer_km
 * @property string $ownership
 * @property Carbon|null $acquired_on
 * @property Carbon|null $contract_ends_on
 * @property string|null $purchase_value
 * @property string $currency
 * @property string|null $asset_id
 * @property string|null $notes
 * @property string|null $legal_entity_id
 * @property string $fiscal_jurisdiction
 * @property Carbon|null $registration_date
 * @property Carbon|null $assignment_date
 * @property string $powertrain_type
 * @property int|null $co2_emissions_g_per_km
 * @property string|null $aci_annual_tariff_per_km
 * @property string $acquisition_type
 * @property string|null $purchase_or_catalog_price_gross
 * @property string|null $purchase_price_net_vat
 * @property Carbon|null $contract_start_date
 * @property int|null $contract_start_odometer_km
 * @property int|null $contract_mileage_limit_km
 * @property string $usage_classification
 * @property string $employee_monthly_withholding_gross
 * @property string|null $cost_center_id
 * @property string|null $lease_cap_alert_stage
 */
final class FleetVehicle extends BaseEnterpriseModel
{
    public const string Active = 'active';

    public const string Maintenance = 'maintenance';

    public const string Sold = 'sold';

    public const string Disposed = 'disposed';

    /** Vehicle of the pool: it is booked by the employees instead of being assigned to one driver. */
    public const string Pool = 'pool';

    /** @var list<string> */
    public const array Statuses = [self::Active, self::Maintenance, self::Pool, self::Sold, self::Disposed];

    /** @var list<string> */
    public const array Types = ['car', 'van', 'truck', 'motorcycle', 'bus', 'trailer', 'other'];

    /** @var list<string> */
    public const array FuelTypes = ['petrol', 'diesel', 'electric', 'hybrid', 'plugin_hybrid', 'lpg', 'cng', 'hydrogen', 'other'];

    /** @var list<string> */
    public const array Ownerships = ['owned', 'leased', 'rented'];

    protected $table = 'fleet_vehicles';

    protected function casts(): array
    {
        return [
            'model_year' => 'integer',
            'initial_odometer_km' => 'integer',
            'odometer_km' => 'integer',
            'acquired_on' => 'date',
            'contract_ends_on' => 'date',
            'purchase_value' => 'decimal:2',
            'registration_date' => 'date',
            'assignment_date' => 'date',
            'co2_emissions_g_per_km' => 'integer',
            'aci_annual_tariff_per_km' => 'decimal:4',
            'purchase_or_catalog_price_gross' => 'decimal:2',
            'purchase_price_net_vat' => 'decimal:2',
            'contract_start_date' => 'date',
            'contract_start_odometer_km' => 'integer',
            'contract_mileage_limit_km' => 'integer',
            'employee_monthly_withholding_gross' => 'decimal:2',
        ];
    }

    public function isRetired(): bool
    {
        return in_array($this->status, [self::Sold, self::Disposed], true);
    }

    /**
     * @return HasMany<FleetVehicleAssignment, $this>
     */
    public function assignments(): HasMany
    {
        return $this->hasMany(FleetVehicleAssignment::class, 'vehicle_id');
    }

    /**
     * The assignment that has not ended yet (the current driver).
     *
     * @return HasOne<FleetVehicleAssignment, $this>
     */
    public function openAssignment(): HasOne
    {
        return $this->hasOne(FleetVehicleAssignment::class, 'vehicle_id')->whereNull('ends_on')->orderByDesc('starts_on');
    }
}
