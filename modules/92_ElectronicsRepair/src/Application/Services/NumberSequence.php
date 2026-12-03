<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletingScope;
use Illuminate\Support\Carbon;

/**
 * Human readable document numbers of the shop (RP-2027-000001 tickets, RMA-, BB-, DO-): the next number of the year in the active company.
 * The unique index of each table is the final guard against two counters racing.
 */
final class NumberSequence
{
    /**
     * @param  class-string<Model>  $model
     */
    public function next(string $model, string $column, string $prefix): string
    {
        $stem = $prefix.'-'.Carbon::now()->format('Y').'-';
        $last = $model::query()->withoutGlobalScope(SoftDeletingScope::class)->where($column, 'like', $stem.'%')->orderByDesc($column)->value($column);
        $sequence = $last === null ? 0 : (int) substr((string) $last, strlen($stem));

        return $stem.str_pad((string) ($sequence + 1), 6, '0', STR_PAD_LEFT);
    }
}
