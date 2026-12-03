<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;

/**
 * Remittance batches filtered by type, accounting mode, status, bank and remittance date range, newest first.
 */
final readonly class GetCollectionRemittanceBatchesQuery
{
    /**
     * @param  array<string, mixed>  $filters  batch_type, accounting_mode, status, bank_account_id, from, to
     * @return LengthAwarePaginator<int, CollectionRemittanceBatch>
     */
    public function __invoke(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = CollectionRemittanceBatch::query()->with('bankAccount')->withCount('items')->orderByDesc('batch_number');

        foreach (['batch_type', 'accounting_mode', 'status'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['bank_account_id'])) {
            $query->where('company_bank_account_id', (string) $filters['bank_account_id']);
        }

        if (! empty($filters['from'])) {
            $query->whereDate('remittance_date', '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('remittance_date', '<=', (string) $filters['to']);
        }

        return $query->paginate($perPage);
    }
}
