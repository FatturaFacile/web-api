<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use App\Support\Database\TransactionLock;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Tenant scoped sequential RMA numbers (RMA-2028-00001): one sequence per company and year, taken under a named transaction lock so two
 * concurrent requests never receive the same number. Must run inside a database transaction.
 */
final class RmaNumberGenerator
{
    public function next(string $tenantId): string
    {
        TransactionLock::acquire('rma-engine:number:'.$tenantId);

        $stem = 'RMA-'.now()->format('Y').'-';
        $last = RmaAuthorization::withTrashed()
            ->where('tenant_id', $tenantId)
            ->where('rma_number', 'like', $stem.'%')
            ->orderByDesc('rma_number')
            ->value('rma_number');
        $sequence = $last === null ? 1 : ((int) substr((string) $last, strlen($stem))) + 1;

        return $stem.str_pad((string) $sequence, 5, '0', STR_PAD_LEFT);
    }
}
