<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletingScope;

/**
 * Work order numbers, sequential per company and year: EAM-2028-000001. The unique index on (tenant_id, work_order_number) is the last guard against two
 * requests taking the same number.
 */
final class NumberGenerator
{
    /**
     * @param  class-string<Model>  $model
     */
    public function next(string $model, string $prefix = 'EAM', ?int $year = null): string
    {
        $stem = $prefix.'-'.($year ?? (int) now()->format('Y')).'-';
        $last = $model::query()->withoutGlobalScope(SoftDeletingScope::class)->where('work_order_number', 'like', $stem.'%')->max('work_order_number');
        $sequence = is_string($last) ? (int) substr($last, strlen($stem)) : 0;

        return $stem.str_pad((string) ($sequence + 1), 6, '0', STR_PAD_LEFT);
    }
}
