<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletingScope;

/**
 * Document numbers of the module, sequential per company and year: WO-2028-000001 (work orders), RR-2028-000001 (reorder requests). The unique index on
 * (tenant_id, number) is the last guard against two requests taking the same number.
 */
final class NumberGenerator
{
    /**
     * @param  class-string<Model>  $model
     */
    public function next(string $model, string $prefix, ?int $year = null): string
    {
        $stem = $prefix.'-'.($year ?? (int) now()->format('Y')).'-';
        $last = $model::query()->withoutGlobalScope(SoftDeletingScope::class)->where('number', 'like', $stem.'%')->max('number');
        $sequence = is_string($last) ? (int) substr($last, strlen($stem)) : 0;

        return $stem.str_pad((string) ($sequence + 1), 6, '0', STR_PAD_LEFT);
    }
}
