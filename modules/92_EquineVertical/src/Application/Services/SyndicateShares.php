<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Modules\EquineVertical\Models\CoOwnershipShare;

/**
 * The shares of a horse that are in force on a date.
 */
final class SyndicateShares
{
    /**
     * @return Collection<int, CoOwnershipShare>
     */
    public function activeOn(string $dossierId, string $date): Collection
    {
        return CoOwnershipShare::query()
            ->with('owner')
            ->where('equine_patient_dossier_id', $dossierId)
            ->whereDate('valid_from', '<=', $date)
            ->where(static function ($query) use ($date): void {
                $query->whereNull('valid_to')->orWhereDate('valid_to', '>=', $date);
            })
            ->orderByDesc('is_syndicate_manager')
            ->orderByDesc('ownership_percentage')
            ->get();
    }
}
