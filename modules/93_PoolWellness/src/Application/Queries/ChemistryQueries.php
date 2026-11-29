<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Queries;

use App\Models\User;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PoolWellness\Models\WaterChemistryLog;

/**
 * Reads of the water chemistry logs.
 */
final class ChemistryQueries
{
    /**
     * @param  array<string, mixed>  $filters  installation_id, from, to, compliance_status
     * @return LengthAwarePaginator<int, WaterChemistryLog>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = WaterChemistryLog::query()->with('installation')->orderByDesc('logged_at');

        foreach (['installation_id', 'compliance_status'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (! empty($filters['from'])) {
            $query->where('logged_at', '>=', $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->where('logged_at', '<=', $filters['to'].' 23:59:59');
        }

        return $query->paginate($perPage);
    }

    /**
     * Names of the operators of the logs, by user id (one query for the whole page).
     *
     * @param  iterable<WaterChemistryLog>  $logs
     * @return array<string, string>
     */
    public function operators(iterable $logs): array
    {
        $ids = [];

        foreach ($logs as $log) {
            if ($log->operator_id !== null) {
                $ids[] = $log->operator_id;
            }
        }

        return $ids === [] ? [] : User::query()->whereIn('id', array_unique($ids))->pluck('name', 'id')->map(static fn ($name): string => (string) $name)->all();
    }

    public function operatorName(?string $operatorId): ?string
    {
        if ($operatorId === null) {
            return null;
        }

        $name = User::query()->whereKey($operatorId)->value('name');

        return is_string($name) ? $name : null;
    }
}
