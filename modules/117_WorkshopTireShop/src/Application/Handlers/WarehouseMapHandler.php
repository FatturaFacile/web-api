<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Modules\WorkshopTireShop\Application\Queries\WarehouseMapQuery;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Domain\Contracts\TireBinGateway;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Models\TireDeposit;

/**
 * The warehouse map built from the real bins of the inventory module and the deposits in them: zone, aisle, rack, shelf and bin with capacity and occupancy,
 * the deposits of each bin and which of them match the filters (plate, deposit code, customer, season) so the map can highlight them.
 */
final readonly class WarehouseMapHandler
{
    public function __construct(private TireBinGateway $bins, private CompanyContext $company)
    {
    }

    /**
     * @return array{zones: list<array<string, mixed>>, totals: array<string, int|float>, unassigned_deposits: list<array<string, mixed>>, matched_deposit_ids: list<string>}
     */
    public function handle(WarehouseMapQuery $query): array
    {
        $deposits = TireDeposit::query()->with(['vehicle', 'customer'])->whereIn('status', DepositStatus::occupyingValues())->orderBy('checked_in_at')->get();
        $matched = [];
        $byBin = [];
        $unassigned = [];

        foreach ($deposits as $deposit) {
            $row = $this->depositRow($deposit, $query);

            if ($row['matches']) {
                $matched[] = $row['id'];
            }

            if ($deposit->warehouse_location_bin_id === null) {
                $unassigned[] = $row;
            } else {
                $byBin[(string) $deposit->warehouse_location_bin_id][] = $row;
            }
        }

        $zones = [];
        $capacity = 0;
        $occupied = 0;

        foreach ($this->bins->bins() as $slot) {
            $zoneKey = (string) ($slot->zoneCode ?? '-');
            $aisleKey = (string) ($slot->aisleCode ?? '-');
            $rackKey = (string) ($slot->rackCode ?? '-');
            $inBin = $byBin[$slot->id] ?? [];
            $capacity += $slot->capacitySets;
            $occupied += count($inBin);

            $zones[$zoneKey]['code'] = $zoneKey;
            $zones[$zoneKey]['aisles'][$aisleKey]['code'] = $aisleKey;
            $zones[$zoneKey]['aisles'][$aisleKey]['racks'][$rackKey]['code'] = $rackKey;
            $zones[$zoneKey]['aisles'][$aisleKey]['racks'][$rackKey]['bins'][] = $slot->toArray() + [
                'occupied' => count($inBin),
                'free' => max(0, $slot->capacitySets - count($inBin)),
                'matches' => array_reduce($inBin, static fn (bool $carry, array $row): bool => $carry || $row['matches'], false),
                'deposits' => $inBin,
            ];
        }

        return [
            'zones' => array_values(array_map(static fn (array $zone): array => [
                'code' => $zone['code'],
                'aisles' => array_values(array_map(static fn (array $aisle): array => [
                    'code' => $aisle['code'],
                    'racks' => array_values($aisle['racks']),
                ], $zone['aisles'])),
            ], $zones)),
            'totals' => [
                'bins' => count($this->bins->bins()), 'capacity_sets' => $capacity, 'occupied_sets' => $occupied, 'free_sets' => max(0, $capacity - $occupied),
                'utilisation_pct' => $capacity === 0 ? 0.0 : round($occupied / $capacity * 100, 1), 'unassigned_sets' => count($unassigned),
            ],
            'unassigned_deposits' => $unassigned,
            'matched_deposit_ids' => $matched,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function depositRow(TireDeposit $deposit, WarehouseMapQuery $query): array
    {
        $plate = (string) $deposit->vehicle?->license_plate;
        $customerName = $this->company->customerName($deposit->customer);
        $filtered = $query->search !== null || $query->customerId !== null || $query->seasonType !== null;
        $matches = ! $filtered || (
            ($query->search === null || $this->contains($query->search, [$plate, $deposit->deposit_code, $customerName]))
            && ($query->customerId === null || (string) $deposit->customer_id === $query->customerId)
            && ($query->seasonType === null || $deposit->season_type->value === $query->seasonType)
        );

        return [
            'id' => (string) $deposit->id, 'deposit_code' => $deposit->deposit_code, 'license_plate' => $plate, 'customer_id' => $deposit->customer_id,
            'customer_name' => $customerName, 'season_type' => $deposit->season_type->value, 'tire_size' => $deposit->tire_size, 'status' => $deposit->status->value,
            'checked_in_at' => $deposit->checked_in_at->toIso8601String(), 'matches' => $filtered && $matches,
        ];
    }

    /**
     * @param  list<string>  $haystack
     */
    private function contains(string $needle, array $haystack): bool
    {
        $plain = mb_strtolower(trim($needle));
        $plate = mb_strtolower(LookupKey::normalize($needle));

        foreach ($haystack as $value) {
            $lower = mb_strtolower($value);

            if ($plain !== '' && (str_contains($lower, $plain) || ($plate !== '' && str_contains(mb_strtolower(LookupKey::normalize($value)), $plate)))) {
                return true;
            }
        }

        return false;
    }
}
