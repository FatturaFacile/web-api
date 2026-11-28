<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Services;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Yearly document numbers of the module (LOT-2027-0001, BAG-2027-0001, DDT-TR-2027-0001): the next free number of a company, counting the
 * deleted rows too so that a number is never reused. The unique index of every table is the last line of defence against a race.
 */
final class NumberSequence
{
    /**
     * @param  class-string<BaseEnterpriseModel>  $model
     */
    public function next(string $model, string $column, string $prefix): string
    {
        $stem = $prefix.'-'.now()->year.'-';
        $count = $model::query()->withTrashed()->where($column, 'like', $stem.'%')->count();

        do {
            $count++;
            $number = $stem.sprintf('%04d', $count);
        } while ($model::query()->withTrashed()->where($column, $number)->exists());

        return $number;
    }
}
