<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletingScope;

/**
 * Document numbers of the vertical, sequential per company and year: PWC-2027-0001 (contracts), PWV-2027-000001 (visits). The unique index on
 * (tenant_id, number) is the last guard against two requests taking the same number.
 */
final class NumberGenerator
{
    /**
     * @param  class-string<Model>  $model
     * @return list<string>
     */
    public function next(string $model, string $prefix, int $year, int $width, int $count = 1): array
    {
        $stem = $prefix.'-'.$year.'-';
        $last = $model::query()->withoutGlobalScope(SoftDeletingScope::class)->where('number', 'like', $stem.'%')->max('number');
        $sequence = is_string($last) ? (int) substr($last, strlen($stem)) : 0;
        $numbers = [];

        for ($index = 1; $index <= $count; $index++) {
            $numbers[] = $stem.str_pad((string) ($sequence + $index), $width, '0', STR_PAD_LEFT);
        }

        return $numbers;
    }
}
