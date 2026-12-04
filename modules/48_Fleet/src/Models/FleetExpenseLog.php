<?php

declare(strict_types=1);

namespace Modules\Fleet\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * An expense of a vehicle (fuel or charging, toll, maintenance, lease installment, insurance) with the VAT and direct tax split
 * of the fiscal strategy of its jurisdiction, frozen when it is recorded. Fuel and charging also carry the ESG booking.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $vehicle_id
 * @property Carbon $transaction_date
 * @property string $expense_category
 * @property string|null $fuel_type
 * @property string|null $fuel_liters_or_kwh
 * @property int|null $odometer_km
 * @property int|null $distance_km
 * @property string $net_amount
 * @property string $vat_amount
 * @property string $gross_amount
 * @property string $currency
 * @property string $fiscal_jurisdiction
 * @property string|null $usage_classification
 * @property string $deductible_vat_percent
 * @property string $non_deductible_vat_amount
 * @property string $deductible_cost_percent
 * @property string $deductible_cost_amount
 * @property string|null $vendor_invoice_id
 * @property string|null $vendor
 * @property string|null $external_reference
 * @property string $source
 * @property string|null $import_batch_id
 * @property string|null $esg_activity_id
 * @property string|null $esg_status
 * @property string|null $esg_co2e_kg
 * @property string|null $notes
 */
final class FleetExpenseLog extends BaseEnterpriseModel
{
    public const string SourceManual = 'manual';

    public const string SourceCsv = 'csv';

    public const string SourceInvoice = 'invoice';

    public const string EsgSynced = 'synced';

    public const string EsgNoFactor = 'no_factor';

    public const string EsgUnsupported = 'unsupported';

    public const string EsgNotApplicable = 'not_applicable';

    /** The period of the ESG inventory is closed: the consumption cannot be booked any more. */
    public const string EsgLocked = 'locked';

    protected $table = 'fleet_expense_logs';

    protected function casts(): array
    {
        return [
            'transaction_date' => 'date',
            'fuel_liters_or_kwh' => 'decimal:3',
            'odometer_km' => 'integer',
            'distance_km' => 'integer',
            'net_amount' => 'decimal:2',
            'vat_amount' => 'decimal:2',
            'gross_amount' => 'decimal:2',
            'deductible_vat_percent' => 'decimal:2',
            'non_deductible_vat_amount' => 'decimal:2',
            'deductible_cost_percent' => 'decimal:2',
            'deductible_cost_amount' => 'decimal:2',
            'esg_co2e_kg' => 'decimal:4',
        ];
    }

    /**
     * @return BelongsTo<FleetVehicle, $this>
     */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(FleetVehicle::class, 'vehicle_id');
    }
}
