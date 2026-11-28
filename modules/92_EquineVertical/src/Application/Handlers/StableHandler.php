<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Domain\Enums\BoxStatus;
use Modules\EquineVertical\Domain\Enums\BoxZone;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\StableBox;
use Modules\EquineVertical\Models\StableDiaryEntry;

/**
 * Stable boxes and paddocks, the assignment of horses to them (a box holds one horse, a paddock several) and the daily diary.
 */
final class StableHandler
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array{box_code: string, zone: string, status?: string|null, capacity_note?: string|null}  $data
     *
     * @throws EquineException box_code_in_use
     */
    public function createBox(array $data): StableBox
    {
        if (StableBox::query()->where('box_code', $data['box_code'])->exists()) {
            throw EquineException::because('box_code_in_use');
        }

        return StableBox::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'box_code' => $data['box_code'],
            'zone' => BoxZone::from($data['zone'])->value,
            'status' => BoxStatus::from($data['status'] ?? BoxStatus::AVAILABLE->value)->value,
            'capacity_note' => $data['capacity_note'] ?? null,
        ])->refresh();
    }

    /**
     * @param  array<string, mixed>  $data  zone, status, capacity_note
     *
     * @throws EquineException box_not_found, box_has_horse
     */
    public function updateBox(string $boxId, array $data): StableBox
    {
        $box = StableBox::query()->find($boxId) ?? throw EquineException::because('box_not_found', [], 404);
        $status = isset($data['status']) ? BoxStatus::from((string) $data['status']) : $box->status;

        if ($status === BoxStatus::MAINTENANCE && $status !== $box->status && $this->occupants($box)->isNotEmpty()) {
            throw EquineException::because('box_has_horse');
        }

        $box->update(array_filter([
            'zone' => isset($data['zone']) ? BoxZone::from((string) $data['zone'])->value : null,
            'status' => $status->value,
            'capacity_note' => $data['capacity_note'] ?? null,
        ], static fn (mixed $value): bool => $value !== null));

        return $box->refresh();
    }

    /**
     * Assigns a horse to the box, or (no horse) empties it.
     *
     * @throws EquineException box_not_found, dossier_not_found, box_unavailable, box_occupied
     */
    public function assign(string $boxId, ?string $dossierId): StableBox
    {
        return DB::transaction(function () use ($boxId, $dossierId): StableBox {
            $box = StableBox::query()->whereKey($boxId)->lockForUpdate()->first() ?? throw EquineException::because('box_not_found', [], 404);
            $paddock = $box->zone === BoxZone::PADDOCK;
            $column = $paddock ? 'paddock_id' : 'stall_box_id';

            if ($dossierId === null) {
                PatientDossier::query()->where($column, $box->id)->update([$column => null]);
                $this->settle($box);

                return $box->refresh();
            }

            $dossier = PatientDossier::query()->whereKey($dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404);

            if ($box->status === BoxStatus::MAINTENANCE) {
                throw EquineException::because('box_unavailable');
            }

            if (! $paddock && $this->occupants($box)->contains(static fn (PatientDossier $other): bool => $other->id !== $dossier->id)) {
                throw EquineException::because('box_occupied');
            }

            $dossier->update([$column => $box->id]);
            $this->settle($box);

            return $box->refresh();
        });
    }

    /**
     * @throws EquineException box_not_found, dossier_not_found
     */
    public function addDiaryEntry(string $boxId, ?string $dossierId, string $entryDate, string $entry, ?string $userId): StableDiaryEntry
    {
        StableBox::query()->find($boxId) ?? throw EquineException::because('box_not_found', [], 404);

        if ($dossierId !== null && ! PatientDossier::query()->whereKey($dossierId)->exists()) {
            throw EquineException::because('dossier_not_found', [], 404);
        }

        return StableDiaryEntry::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'box_id' => $boxId,
            'dossier_id' => $dossierId,
            'entry_date' => $entryDate,
            'entry' => $entry,
            'author_id' => $userId,
        ])->refresh();
    }

    /**
     * @return Collection<int, PatientDossier>
     */
    private function occupants(StableBox $box): Collection
    {
        return PatientDossier::query()->where($box->zone === BoxZone::PADDOCK ? 'paddock_id' : 'stall_box_id', $box->id)->get();
    }

    /** OCCUPIED while a horse stands in the box; back to AVAILABLE when it is emptied (quarantine and maintenance stay as set). */
    private function settle(StableBox $box): void
    {
        $occupied = $this->occupants($box)->isNotEmpty();

        if ($occupied && $box->status === BoxStatus::AVAILABLE) {
            $box->update(['status' => BoxStatus::OCCUPIED->value]);
        } elseif (! $occupied && $box->status === BoxStatus::OCCUPIED) {
            $box->update(['status' => BoxStatus::AVAILABLE->value]);
        }
    }
}
