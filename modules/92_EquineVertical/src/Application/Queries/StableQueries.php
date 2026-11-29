<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Queries;

use Illuminate\Database\Eloquent\Collection;
use Modules\EquineVertical\Domain\Enums\BoxZone;
use Modules\EquineVertical\Models\CryoStraw;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\SemenShipment;
use Modules\EquineVertical\Models\StableBox;
use Modules\EquineVertical\Models\StableDiaryEntry;

/**
 * Reads of the stable and the cryo room: box occupancy, feeding sheet, daily diary, the tank map and the semen shipments.
 */
final class StableQueries
{
    /**
     * Every box with the horse standing in it (a paddock reports its first horse) and that horse's feeding plan.
     *
     * @return list<array<string, mixed>>
     */
    public function boxes(): array
    {
        $dossiers = PatientDossier::query()->where(static fn ($query) => $query->whereNotNull('stall_box_id')->orWhereNotNull('paddock_id'))->orderBy('name')->get();
        $rows = [];

        foreach (StableBox::query()->orderBy('zone')->orderBy('box_code')->get() as $box) {
            $horse = $dossiers->first(static fn (PatientDossier $dossier): bool => $box->zone === BoxZone::PADDOCK ? $dossier->paddock_id === $box->id : $dossier->stall_box_id === $box->id);
            $rows[] = [
                'id' => (string) $box->id,
                'box_code' => $box->box_code,
                'zone' => $box->zone->value,
                'status' => $box->status->value,
                'dossier_id' => $horse === null ? null : (string) $horse->id,
                'dossier_name' => $horse?->name,
                'capacity_note' => $box->capacity_note,
                'feeding_plan' => $horse?->feeding_plan,
            ];
        }

        return $rows;
    }

    /**
     * The daily feeding sheet: one row per occupied box, with the DPA status so the stable hand sees the withdrawal restrictions.
     *
     * @return list<array<string, mixed>>
     */
    public function feedingSheet(): array
    {
        return array_values(array_map(static fn (array $row): array => [
            'box_code' => $row['box_code'],
            'zone' => $row['zone'],
            'dossier_id' => $row['dossier_id'],
            'dossier_name' => $row['dossier_name'],
            'food_chain_status' => PatientDossier::query()->whereKey($row['dossier_id'])->value('food_chain_status'),
            'feeding_plan' => $row['feeding_plan'],
        ], array_filter($this->boxes(), static fn (array $row): bool => $row['dossier_id'] !== null)));
    }

    /**
     * @return Collection<int, StableDiaryEntry>
     */
    public function diary(?string $boxId, ?string $date): Collection
    {
        return StableDiaryEntry::query()
            ->when($boxId !== null, static fn ($query) => $query->where('box_id', $boxId))
            ->when($date !== null, static fn ($query) => $query->whereDate('entry_date', $date))
            ->orderByDesc('entry_date')->orderByDesc('created_at')
            ->limit(200)
            ->get();
    }

    /**
     * Tank map: tank, canister, goblet colour and the straws of each stallion batch.
     *
     * @return array{tanks: list<array<string, mixed>>}
     */
    public function cryoMap(): array
    {
        $tanks = [];

        foreach (CryoStraw::query()->orderBy('tank_code')->orderBy('canister_number')->orderBy('goblet_color_code')->orderBy('stallion_name')->get() as $straw) {
            $tanks[$straw->tank_code]['canisters'][$straw->canister_number]['goblets'][$straw->goblet_color_code][] = [
                'id' => (string) $straw->id,
                'stallion_name' => $straw->stallion_name,
                'stallion_ueln' => $straw->stallion_ueln,
                'batch_code' => $straw->batch_code,
                'straws_available' => $straw->straws_available,
                'straws_reserved' => $straw->straws_reserved,
            ];
        }

        $result = [];

        foreach ($tanks as $tankCode => $tank) {
            $canisters = [];

            foreach ($tank['canisters'] as $number => $canister) {
                $goblets = [];

                foreach ($canister['goblets'] as $color => $straws) {
                    $goblets[] = ['goblet_color_code' => (string) $color, 'straws' => $straws];
                }

                $canisters[] = ['canister_number' => (string) $number, 'goblets' => $goblets];
            }

            $result[] = ['tank_code' => (string) $tankCode, 'canisters' => $canisters];
        }

        return ['tanks' => $result];
    }

    /**
     * @return Collection<int, SemenShipment>
     */
    public function shipments(): Collection
    {
        return SemenShipment::query()->orderByDesc('created_at')->limit(200)->get();
    }
}
