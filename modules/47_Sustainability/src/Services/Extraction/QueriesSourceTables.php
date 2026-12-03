<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Ramsey\Uuid\Uuid;

/**
 * Shared helpers of the extractors: tenant-scoped table queries that tolerate a missing table, and the deterministic uuid
 * of a derived emission line.
 */
trait QueriesSourceTables
{
    /**
     * A query on the table with the alias, scoped to the tenant and without soft-deleted rows; null when the table does
     * not exist (the module is not installed).
     */
    private function source(string $table, string $alias, string $tenantId): ?Builder
    {
        if (! Schema::hasTable($table)) {
            return null;
        }

        $query = DB::table("{$table} as {$alias}")->where("{$alias}.tenant_id", $tenantId);

        if (Schema::hasColumn($table, 'deleted_at')) {
            $query->whereNull("{$alias}.deleted_at");
        }

        return $query;
    }

    /**
     * Same name, same uuid: the key of a line derived from a source row (several emission lines of one document).
     */
    private function derivedId(string ...$parts): string
    {
        return Uuid::uuid5(Uuid::NAMESPACE_URL, 'esg:'.implode('|', $parts))->toString();
    }

    private function dateOf(mixed $value): string
    {
        return substr((string) $value, 0, 10);
    }
}
