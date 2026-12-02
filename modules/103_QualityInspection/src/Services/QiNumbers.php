<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use App\Support\Database\TransactionLock;
use Illuminate\Support\Facades\DB;

/**
 * Progressive numbers per company and year (NCR-2028-0001, CAPA-2028-0001, QI-2028-0001, COA-2028-0001), taken under a transaction-level
 * advisory lock on PostgreSQL so two concurrent requests never read the same last number. The unique index (tenant, number) is the final
 * guard. Call it inside the transaction that inserts the row.
 */
final class QiNumbers
{
    public const string Inspection = 'QI';

    public const string Ncr = 'NCR';

    public const string EightD = 'CAPA';

    public const string Certificate = 'COA';

    public function next(string $table, string $prefix, ?string $tenantId): string
    {
        $year = now()->format('Y');
        $like = "{$prefix}-{$year}-%";

        TransactionLock::acquire("{$table}:{$tenantId}");

        $last = DB::table($table)
            ->when($tenantId === null, static fn ($query) => $query->whereNull('tenant_id'), static fn ($query) => $query->where('tenant_id', $tenantId))
            ->where('number', 'like', $like)
            ->max('number');
        $sequence = $last === null ? 1 : ((int) substr((string) $last, -4)) + 1;

        return sprintf('%s-%s-%04d', $prefix, $year, $sequence);
    }
}
