<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Persistence;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Modules\WorkshopTireShop\Domain\Contracts\RegulatoryTariffRepository;
use Modules\WorkshopTireShop\Domain\ValueObjects\ChDisposalTariff;
use Modules\WorkshopTireShop\Domain\ValueObjects\PfuBracket;
use Modules\WorkshopTireShop\Models\ChDisposalTariffRow;
use Modules\WorkshopTireShop\Models\PfuBracketRow;

/**
 * Regulatory tariffs from the database: the rows of the company win over the global reference rows with the same code.
 */
final class EloquentTariffRepository implements RegulatoryTariffRepository
{
    public function pfuBrackets(CarbonImmutable $on): array
    {
        $rows = $this->valid(PfuBracketRow::query(), $on)->orderBy('min_weight_kg')->get();
        $byCode = [];

        foreach ($rows->sortBy(fn (PfuBracketRow $row): int => $row->tenant_id === null ? 1 : 0) as $row) {
            $byCode[$row->code] ??= $row;
        }

        $brackets = array_map(
            static fn (PfuBracketRow $row): PfuBracket => new PfuBracket($row->code, (float) $row->min_weight_kg, (float) $row->max_weight_kg, (string) $row->contribution_amount, $row->vat_regime, $row->currency),
            array_values($byCode),
        );

        usort($brackets, static fn (PfuBracket $a, PfuBracket $b): int => $a->minWeightKg <=> $b->minWeightKg);

        return $brackets;
    }

    public function chDisposalTariffs(CarbonImmutable $on): array
    {
        $rows = $this->valid(ChDisposalTariffRow::query(), $on)->get();
        $byCategory = [];

        foreach ($rows->sortBy(fn (ChDisposalTariffRow $row): int => $row->tenant_id === null ? 1 : 0) as $row) {
            $byCategory[$row->tire_category->value] ??= new ChDisposalTariff($row->code, $row->tire_category, (string) $row->amount_per_unit, $row->vat_regime, $row->currency);
        }

        return array_values($byCategory);
    }

    /**
     * @template TModel of \Illuminate\Database\Eloquent\Model
     *
     * @param  Builder<TModel>  $query
     * @return Builder<TModel>
     */
    private function valid(Builder $query, CarbonImmutable $on): Builder
    {
        return $query
            ->whereDate('valid_from', '<=', $on->toDateString())
            ->where(static fn (Builder $inner) => $inner->whereNull('valid_to')->orWhereDate('valid_to', '>=', $on->toDateString()));
    }
}
