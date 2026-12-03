<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Infrastructure\Persistence;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\ValueObjects\HoldingId;
use Modules\FxHedgingTreasury\Models\SecuritiesInvestmentPortfolio;
use Modules\FxHedgingTreasury\Models\SecuritiesTransaction;

/**
 * Persistence of the securities portfolio (tenant scoped by the model).
 */
final class SecuritiesRepository
{
    public function find(string|HoldingId $id, bool $lock = false): SecuritiesInvestmentPortfolio
    {
        $query = SecuritiesInvestmentPortfolio::query();

        if ($lock) {
            $query->lockForUpdate();
        }

        return $query->find((string) $id) ?? throw FxHedgingException::because('holding_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, SecuritiesInvestmentPortfolio>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = SecuritiesInvestmentPortfolio::query()->orderBy('asset_class')->orderBy('security_name');

        foreach (['asset_class', 'status'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['currency'])) {
            $query->where('currency', strtoupper((string) $filters['currency']));
        }

        if (! empty($filters['search'])) {
            $term = '%'.mb_strtolower((string) $filters['search']).'%';
            $query->where(static fn ($q) => $q->whereRaw('LOWER(security_name) LIKE ?', [$term])->orWhereRaw('LOWER(isin_code) LIKE ?', [$term]));
        }

        return $query->paginate($perPage);
    }

    /**
     * @return Collection<int, SecuritiesInvestmentPortfolio>
     */
    public function open(): Collection
    {
        return SecuritiesInvestmentPortfolio::query()->where('status', 'open')->get();
    }

    /**
     * @return Collection<int, SecuritiesTransaction>
     */
    public function transactions(string $holdingId): Collection
    {
        return SecuritiesTransaction::query()->where('holding_id', $holdingId)->orderByDesc('trade_date')->orderByDesc('created_at')->get();
    }
}
