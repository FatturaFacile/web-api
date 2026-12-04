<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Handlers;

use Illuminate\Support\Carbon;
use Modules\Fleet\Application\Queries\GetFleetCostPerKmAnalyticsQuery;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\ExpenseFuelType;
use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Models\FleetDeadline;
use Modules\Fleet\Models\FleetExpenseLog;
use Modules\Fleet\Models\FleetFuelEntry;
use Modules\Fleet\Models\FleetIncident;
use Modules\Fleet\Models\FleetServiceRecord;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Services\LeaseCapService;

/**
 * Cost of ownership and efficiency of the fleet for a period. The running cost of a vehicle is what its expense log records (the
 * net amount plus the VAT that is not recovered), plus the services, the incidents and the compliance deadlines that fall in the
 * period; the fuel entries of the Fleet module count as fuel only when the expense log has no fuel for the vehicle in the period (so the
 * same refuelling is never counted twice). The total cost of ownership adds the purchase value. The distance is the highest odometer
 * reading of the period less the last reading before it (the initial odometer of the vehicle for the first period). The fuel efficiency
 * is litres (or kWh) per 100 km between the first and the last fuel reading of the period, leaving out the first fill (full tank method).
 * Amounts are summed as recorded, without currency conversion.
 */
final readonly class GetFleetCostPerKmAnalyticsHandler
{
    public function __construct(private LeaseCapService $leaseCaps) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetFleetCostPerKmAnalyticsQuery $query): array
    {
        $to = $query->to !== null ? Carbon::parse($query->to)->startOfDay() : Carbon::today();
        $from = $query->from !== null ? Carbon::parse($query->from)->startOfDay() : $to->copy()->subYear()->addDay();

        $vehicles = FleetVehicle::query()
            ->where('tenant_id', $query->tenantId)
            ->when($query->vehicleId !== null, static fn ($builder) => $builder->whereKey($query->vehicleId))
            ->orderBy('license_plate')
            ->get();

        $rows = $vehicles->map(fn (FleetVehicle $vehicle): array => $this->row($vehicle, $from, $to))->all();
        $running = '0';
        $distance = 0;
        $deductible = '0';

        foreach ($rows as $row) {
            $running = FleetDecimal::add($running, $row['running_cost']);
            $deductible = FleetDecimal::add($deductible, $row['deductible_cost']);

            if ($row['distance_km'] !== null) {
                $distance += $row['distance_km'];
            }
        }

        return [
            'period' => ['from' => $from->toDateString(), 'to' => $to->toDateString()],
            'totals' => [
                'running_cost' => FleetDecimal::round($running),
                'deductible_cost' => FleetDecimal::round($deductible),
                'distance_km' => $distance,
                'cost_per_km' => $distance > 0 ? FleetDecimal::round(FleetDecimal::div($running, (string) $distance), 4) : null,
                'vehicles' => count($rows),
                'lease_cap_warnings' => count(array_filter($rows, static fn (array $row): bool => $row['lease'] !== null && $row['lease']['status'] !== LeaseCapService::Ok)),
            ],
            'per_vehicle' => $rows,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function row(FleetVehicle $vehicle, Carbon $from, Carbon $to): array
    {
        $window = static fn ($builder, string $column) => $builder->where('vehicle_id', $vehicle->id)->whereDate($column, '>=', $from->toDateString())->whereDate($column, '<=', $to->toDateString());

        $expenses = $window(FleetExpenseLog::query(), 'transaction_date')->orderBy('transaction_date')->orderBy('odometer_km')->get();
        $byCategory = [];
        $deductible = '0';
        $expenseCost = '0';

        foreach (ExpenseCategory::cases() as $category) {
            $byCategory[$category->value] = '0';
        }

        foreach ($expenses as $expense) {
            $cost = FleetDecimal::add((string) $expense->net_amount, (string) $expense->non_deductible_vat_amount);
            $byCategory[$expense->expense_category] = FleetDecimal::add($byCategory[$expense->expense_category] ?? '0', $cost);
            $expenseCost = FleetDecimal::add($expenseCost, $cost);
            $deductible = FleetDecimal::add($deductible, (string) $expense->deductible_cost_amount);
        }

        $legacyFuel = $window(FleetFuelEntry::query(), 'entry_date')->get();
        $hasFuelLogs = $expenses->contains(static fn (FleetExpenseLog $expense): bool => $expense->expense_category === ExpenseCategory::FuelOrEvCharging->value);
        $fuelFromEntries = $hasFuelLogs ? '0' : (string) $legacyFuel->sum('total_cost');
        $services = (string) $window(FleetServiceRecord::query(), 'service_date')->sum('cost');
        $incidents = (string) $window(FleetIncident::query()->where('payment_status', '!=', FleetIncident::Cancelled), 'occurred_on')->sum('amount');
        $deadlines = (string) $window(FleetDeadline::query(), 'expires_on')->sum('cost');
        $running = FleetDecimal::add(FleetDecimal::add(FleetDecimal::add($expenseCost, $fuelFromEntries), FleetDecimal::add($services, $incidents)), $deadlines);
        $distance = $this->distance($vehicle, $from, $to, $expenses->all(), $legacyFuel->all());
        $purchase = (string) ($vehicle->purchase_value ?? $vehicle->purchase_price_net_vat ?? '0');

        return [
            'vehicle_id' => $vehicle->id,
            'license_plate' => $vehicle->license_plate,
            'make' => $vehicle->make,
            'model' => $vehicle->model,
            'odometer_km' => $vehicle->odometer_km,
            'distance_km' => $distance,
            'cost_by_category' => array_map(static fn (string $amount): string => FleetDecimal::round($amount), $byCategory),
            'fuel_cost' => FleetDecimal::round(FleetDecimal::add($byCategory[ExpenseCategory::FuelOrEvCharging->value], $fuelFromEntries)),
            'service_cost' => FleetDecimal::round($services),
            'incident_cost' => FleetDecimal::round($incidents),
            'deadline_cost' => FleetDecimal::round($deadlines),
            'running_cost' => FleetDecimal::round($running),
            'deductible_cost' => FleetDecimal::round($deductible),
            'purchase_value' => FleetDecimal::round($purchase),
            'total_cost_of_ownership' => FleetDecimal::round(FleetDecimal::add($purchase, $running)),
            'cost_per_km' => $distance !== null && $distance > 0 ? FleetDecimal::round(FleetDecimal::div($running, (string) $distance), 4) : null,
            'fuel_efficiency' => $this->efficiency($expenses->all()),
            'lease' => $this->leaseCaps->projection($vehicle, $to),
        ];
    }

    /**
     * @param  list<FleetExpenseLog>  $expenses
     * @param  list<FleetFuelEntry>  $fuel
     */
    private function distance(FleetVehicle $vehicle, Carbon $from, Carbon $to, array $expenses, array $fuel): ?int
    {
        $readings = [];

        foreach ($expenses as $expense) {
            if ($expense->odometer_km !== null) {
                $readings[] = $expense->odometer_km;
            }
        }

        foreach ($fuel as $entry) {
            $readings[] = $entry->odometer_km;
        }

        if ($readings === []) {
            return null;
        }

        $before = max(
            (int) FleetExpenseLog::query()->where('vehicle_id', $vehicle->id)->whereDate('transaction_date', '<', $from->toDateString())->max('odometer_km'),
            (int) FleetFuelEntry::query()->where('vehicle_id', $vehicle->id)->whereDate('entry_date', '<', $from->toDateString())->max('odometer_km'),
        );
        $start = $before > 0 ? $before : (int) $vehicle->initial_odometer_km;

        return max(0, max($readings) - $start);
    }

    /**
     * Litres or kWh per 100 km of the fuel expenses with an odometer reading (full tank method).
     *
     * @param  list<FleetExpenseLog>  $expenses
     * @return array{unit: string, value: string}|null
     */
    private function efficiency(array $expenses): ?array
    {
        $fills = array_values(array_filter($expenses, static fn (FleetExpenseLog $expense): bool => $expense->expense_category === ExpenseCategory::FuelOrEvCharging->value && $expense->odometer_km !== null && $expense->fuel_liters_or_kwh !== null && (float) $expense->fuel_liters_or_kwh > 0));

        if (count($fills) < 2) {
            return null;
        }

        usort($fills, static fn (FleetExpenseLog $a, FleetExpenseLog $b): int => $a->odometer_km <=> $b->odometer_km);
        $span = $fills[count($fills) - 1]->odometer_km - $fills[0]->odometer_km;

        if ($span <= 0) {
            return null;
        }

        $quantity = '0';

        foreach (array_slice($fills, 1) as $fill) {
            $quantity = FleetDecimal::add($quantity, (string) $fill->fuel_liters_or_kwh);
        }

        $electric = $fills[0]->fuel_type === ExpenseFuelType::Electricity->value;

        return ['unit' => $electric ? 'kwh_per_100km' : 'l_per_100km', 'value' => FleetDecimal::round(FleetDecimal::mul(FleetDecimal::div($quantity, (string) $span), '100'), 3)];
    }
}
