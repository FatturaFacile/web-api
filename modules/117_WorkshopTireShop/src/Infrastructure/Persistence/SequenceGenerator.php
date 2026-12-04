<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Persistence;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

/**
 * Gap-safe sequences of the vertical (tire deposit codes, work order numbers), one counter per company, key and year. The counter row is locked inside the
 * transaction of the caller, so two concurrent check-ins never receive the same number, and a rolled back transaction gives its number back (no gap).
 */
final readonly class SequenceGenerator
{
    public function __construct(private TenantContext $tenant)
    {
    }

    /**
     * The next number of the sequence. Must be called inside the transaction that uses the number.
     */
    public function next(string $key, int $year): int
    {
        $tenantId = (string) $this->tenant->getTenantId();
        $period = sprintf('%04d', $year);
        $now = now();

        DB::table('wts_sequences')->insertOrIgnore([
            'id' => (string) Str::uuid7(), 'tenant_id' => $tenantId, 'sequence_key' => $key, 'period' => $period, 'last_number' => 0, 'created_at' => $now, 'updated_at' => $now,
        ]);

        $row = DB::table('wts_sequences')
            ->where('tenant_id', $tenantId)->where('sequence_key', $key)->where('period', $period)
            ->lockForUpdate()
            ->first();

        $next = ((int) ($row->last_number ?? 0)) + 1;

        DB::table('wts_sequences')->where('id', $row->id)->update(['last_number' => $next, 'updated_at' => $now]);

        return $next;
    }
}
