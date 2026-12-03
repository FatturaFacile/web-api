<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Infrastructure\Persistence;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\ValueObjects\ContractId;
use Modules\FxHedgingTreasury\Models\ContractAllocation;
use Modules\FxHedgingTreasury\Models\FxHedgingDerivativeContract;

/**
 * Persistence of the FX derivative contract aggregate (tenant scoped by the model).
 */
final class FxContractRepository
{
    public function find(string|ContractId $id, bool $lock = false): FxHedgingDerivativeContract
    {
        $query = FxHedgingDerivativeContract::query();

        if ($lock) {
            $query->lockForUpdate();
        }

        return $query->find((string) $id) ?? throw FxHedgingException::because('contract_not_found', [], 404);
    }

    public function findAllocation(string $id, bool $lock = false): ContractAllocation
    {
        $query = ContractAllocation::query();

        if ($lock) {
            $query->lockForUpdate();
        }

        return $query->find($id) ?? throw FxHedgingException::because('allocation_not_found', [], 404);
    }

    public function codeExists(string $code): bool
    {
        return FxHedgingDerivativeContract::query()->withTrashed()->where('contract_code', $code)->exists();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, FxHedgingDerivativeContract>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = FxHedgingDerivativeContract::query()->orderByDesc('maturity_date')->orderBy('contract_code');

        foreach (['status', 'instrument_type', 'hedge_purpose', 'buy_currency', 'sell_currency'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, in_array($field, ['buy_currency', 'sell_currency'], true) ? strtoupper((string) $filters[$field]) : (string) $filters[$field]);
            }
        }

        if (! empty($filters['maturity_from'])) {
            $query->whereDate('maturity_date', '>=', (string) $filters['maturity_from']);
        }

        if (! empty($filters['maturity_to'])) {
            $query->whereDate('maturity_date', '<=', (string) $filters['maturity_to']);
        }

        return $query->paginate($perPage);
    }
}
