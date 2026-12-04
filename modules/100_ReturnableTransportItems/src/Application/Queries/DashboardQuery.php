<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Queries;

use App\Models\Contact;
use Modules\ReturnableTransportItems\Application\Services\CustodyBalanceProjector;
use Modules\ReturnableTransportItems\Domain\Enums\BillingStatus;
use Modules\ReturnableTransportItems\Domain\Enums\PickupStatus;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageMath;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBilling;
use Modules\ReturnableTransportItems\Models\RtiPickupRequest;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

/**
 * KPIs of the RTI dashboard: serialized assets by state, quantities out with the counterparties, overdue custody, demurrage accrued and not yet billed (per
 * currency), open pickup requests and the billings waiting for approval.
 */
final class DashboardQuery
{
    public function __construct(private readonly DemurrageMath $math) {}

    /**
     * @return array<string, mixed>
     */
    public function run(): array
    {
        $status = RtiSerializedUnit::query()->selectRaw('status, COUNT(*) as total')->groupBy('status')->pluck('total', 'status')->map(static fn ($total): int => (int) $total)->all();
        $count = static fn (UnitStatus ...$states): int => array_sum(array_map(static fn (UnitStatus $state): int => $status[$state->value] ?? 0, $states));
        $horizon = now()->addDays(30)->toDateString();

        $types = RtiContainerType::query()->get()->keyBy(fn (RtiContainerType $type): string => (string) $type->getKey());
        $balances = RtiCustodyBalance::query()->where(fn ($query) => $query->where('quantity_in_custody', '>', 0)->orWhere('accrued_unbilled_demurrage', '>', 0))->get();

        $accrued = [];

        foreach ($balances as $balance) {
            $currency = $types[$balance->rti_container_type_id]->currency ?? 'EUR';
            $accrued[$currency] = round(($accrued[$currency] ?? 0.0) + $balance->accrued_unbilled_demurrage, 2);
        }

        $overdueUnits = 0;
        $today = now();

        foreach (RtiCustodyMovement::query()->whereNotNull('rti_serialized_unit_id')->where('is_fully_closed', false)->whereIn('movement_type', CustodyBalanceProjector::openingTypes())->get() as $movement) {
            if ($this->math->daysHeld($movement->movement_date, $today) > $movement->free_days_applied + $movement->grace_days_applied) {
                $overdueUnits++;
            }
        }

        $holders = $balances->groupBy(fn (RtiCustodyBalance $balance): string => $balance->counterparty_type->value.'|'.$balance->counterparty_id)->map(function ($rows, string $key): array {
            [$kind, $id] = explode('|', $key);

            return ['counterparty_type' => $kind, 'counterparty_id' => $id, 'quantity' => round((float) $rows->sum('quantity_in_custody'), 3), 'overdue_quantity' => round((float) $rows->sum('overdue_quantity'), 3)];
        })->sortByDesc('quantity')->take(5)->values();
        $names = Contact::query()->whereIn('id', $holders->pluck('counterparty_id')->all())->get()->mapWithKeys(static fn (Contact $contact): array => [(string) $contact->getKey() => (string) ($contact->company_name ?: trim((string) $contact->first_name.' '.(string) $contact->last_name))]);

        return [
            'units' => [
                'total' => array_sum($status),
                'available_clean' => $count(UnitStatus::AvailableClean),
                'in_use_in_house' => $count(UnitStatus::InUseInHouse),
                'at_customers' => $count(UnitStatus::AtCustomer, UnitStatus::AtSupplier),
                'pending_sanitation' => $count(UnitStatus::ReturnedPendingSanitation, UnitStatus::InSanitation),
                'adr_expired' => $count(UnitStatus::InspectionExpired),
                'quarantined' => $count(UnitStatus::QuarantinedIncompatible),
                'maintenance' => $count(UnitStatus::Maintenance),
                'lost_billed' => $count(UnitStatus::LostBilled),
                'inspection_due_30_days' => RtiSerializedUnit::query()->whereNotNull('next_inspection_due_at')->where('next_inspection_due_at', '>=', now()->toDateString())->where('next_inspection_due_at', '<=', $horizon)->count(),
                'by_status' => $status,
            ],
            'custody' => [
                'quantity_out' => round((float) $balances->sum('quantity_in_custody'), 3),
                'pool_quantity_out' => round((float) $balances->filter(fn (RtiCustodyBalance $balance): bool => ($types[$balance->rti_container_type_id]->tracking_mode->value ?? '') === 'pool_quantitative')->sum('quantity_in_custody'), 3),
                'overdue_quantity' => round((float) $balances->sum('overdue_quantity'), 3),
                'overdue_units' => $overdueUnits,
                'counterparties' => $balances->where('quantity_in_custody', '>', 0)->unique(fn (RtiCustodyBalance $balance): string => $balance->counterparty_type->value.'|'.$balance->counterparty_id)->count(),
            ],
            'demurrage' => [
                'accrued_unbilled' => $accrued,
                'draft_billings' => RtiDemurrageBilling::query()->where('status', BillingStatus::Draft->value)->count(),
                'approved_billings' => RtiDemurrageBilling::query()->where('status', BillingStatus::Approved->value)->count(),
            ],
            'pickups' => [
                'pending' => RtiPickupRequest::query()->where('status', PickupStatus::Pending->value)->count(),
                'scheduled' => RtiPickupRequest::query()->where('status', PickupStatus::ScheduledOnRoute->value)->count(),
            ],
            'top_holders' => $holders->map(static fn (array $row): array => $row + ['counterparty_name' => $names[$row['counterparty_id']] ?? ''])->all(),
        ];
    }
}
