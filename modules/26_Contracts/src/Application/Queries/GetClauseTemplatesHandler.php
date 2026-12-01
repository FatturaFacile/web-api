<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Modules\Contracts\Models\ContractClauseTemplate;

final class GetClauseTemplatesHandler
{
    /**
     * @return Collection<int, ContractClauseTemplate>
     */
    public function handle(GetClauseTemplatesQuery $query): Collection
    {
        return ContractClauseTemplate::query()
            ->when($query->activeOnly, static fn (Builder $q): Builder => $q->where('is_active', true))
            ->when($query->category, static fn (Builder $q, string $c): Builder => $q->where('category', $c))
            ->when($query->governingLaw, static fn (Builder $q, string $g): Builder => $q->where('governing_law', $g))
            ->when($query->isOnerousArt1341 !== null, static fn (Builder $q): Builder => $q->where('is_onerous_art_1341', (bool) $query->isOnerousArt1341))
            ->when($query->search, static function (Builder $q, string $term): Builder {
                $needle = '%'.mb_strtolower(trim($term)).'%';

                return $q->where(static function (Builder $inner) use ($needle): void {
                    $inner->whereRaw('LOWER(code) LIKE ?', [$needle])
                        ->orWhereRaw('LOWER(title) LIKE ?', [$needle]);
                });
            })
            ->orderBy('sort_order')
            ->orderBy('code')
            ->get();
    }
}
