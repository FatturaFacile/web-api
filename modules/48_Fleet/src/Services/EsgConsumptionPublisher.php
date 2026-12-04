<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Illuminate\Validation\ValidationException;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\ExpenseFuelType;
use Modules\Fleet\Models\FleetExpenseLog;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Services\ActivityDataService;

/**
 * Books the energy of the fuel and charging expenses in the carbon footprint (Mod 100): diesel and petrol burnt in the company
 * vehicles are Scope 1 (mobile combustion), electricity charged from the grid is Scope 2 (purchased electricity). The emission
 * factor is frozen on the activity record by the ESG module. The distance driven stays on the expense and in the note of the record:
 * it is not booked as a second activity, the fuel already carries the emissions of those kilometres (no double counting).
 * Fuels the ESG catalog has no activity for (LPG, CNG), a company without an emission factor and a closed reporting period leave
 * the expense with the reason instead of failing it.
 */
final readonly class EsgConsumptionPublisher
{
    /**
     * @var array<string, array{type: string, unit: string}>
     */
    private const array Activities = [
        'diesel' => ['type' => 'fuel_diesel', 'unit' => 'l'],
        'petrol' => ['type' => 'fuel_petrol', 'unit' => 'l'],
        'electricity_kwh' => ['type' => 'electricity_grid', 'unit' => 'kWh'],
    ];

    public function __construct(private ActivityDataService $activities) {}

    /**
     * Books the consumption of the expense and stores the outcome on it.
     */
    public function publish(FleetExpenseLog $expense, ?string $actorId = null): FleetExpenseLog
    {
        $this->withdraw($expense);

        $fuel = ExpenseFuelType::tryFrom((string) $expense->fuel_type);
        $quantity = $expense->fuel_liters_or_kwh;

        if ($expense->expense_category !== ExpenseCategory::FuelOrEvCharging->value || $fuel === null || $quantity === null || (float) $quantity <= 0) {
            return $this->store($expense, FleetExpenseLog::EsgNotApplicable, null, null);
        }

        $activity = self::Activities[$fuel->value] ?? null;

        if ($activity === null) {
            return $this->store($expense, FleetExpenseLog::EsgUnsupported, null, null);
        }

        try {
            $record = $this->activities->create((string) $expense->tenant_id, [
                'activity_type' => $activity['type'],
                'unit' => $activity['unit'],
                'quantity' => (string) $quantity,
                'activity_date' => $expense->transaction_date->toDateString(),
                'region' => $expense->fiscal_jurisdiction === 'CH' ? 'CH' : 'EU',
                'data_quality' => 'measured',
                'reference' => 'fleet:'.$expense->id,
                'source_type' => 'fleet_expense',
                'source_id' => $expense->id,
                'notes' => $this->note($expense),
            ], $actorId);
        } catch (ValidationException $exception) {
            return $this->store($expense, array_key_exists('activity_date', $exception->errors()) ? FleetExpenseLog::EsgLocked : FleetExpenseLog::EsgNoFactor, null, null);
        }

        return $this->store($expense, FleetExpenseLog::EsgSynced, $record->id, $record->co2e_kg);
    }

    /**
     * Removes the activity record booked for the expense, when its period is still open.
     */
    public function withdraw(FleetExpenseLog $expense): void
    {
        if ($expense->esg_activity_id === null) {
            return;
        }

        $record = EsgActivityRecord::query()->find($expense->esg_activity_id);

        if ($record !== null) {
            try {
                $this->activities->delete($record);
            } catch (ValidationException) {
                // The period of the record is closed: the booking stays in the inventory.
            }
        }

        $expense->forceFill(['esg_activity_id' => null, 'esg_status' => null, 'esg_co2e_kg' => null])->save();
    }

    private function store(FleetExpenseLog $expense, string $status, ?string $activityId, ?string $co2eKg): FleetExpenseLog
    {
        $expense->forceFill(['esg_status' => $status, 'esg_activity_id' => $activityId, 'esg_co2e_kg' => $co2eKg])->save();

        return $expense;
    }

    private function note(FleetExpenseLog $expense): string
    {
        $plate = $expense->vehicle->license_plate;
        $distance = $expense->distance_km !== null ? ', '.$expense->distance_km.' km' : '';

        return 'Fleet vehicle '.$plate.$distance;
    }
}
