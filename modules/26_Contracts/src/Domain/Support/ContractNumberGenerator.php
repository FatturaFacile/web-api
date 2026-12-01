<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Support;

use App\Support\Database\TransactionLock;
use Carbon\CarbonImmutable;
use Modules\Contracts\Models\ContractAgreement;

/**
 * Generates sequential contract numbers per tenant and year (e.g. CTR-2026-0001).
 */
final class ContractNumberGenerator
{
    public static function nextForTenant(string $tenantId, ?string $legalEntityId = null, ?CarbonImmutable $asOf = null): string
    {
        $year = ($asOf ?? CarbonImmutable::today())->format('Y');
        $prefix = "CTR-{$year}-";

        TransactionLock::acquire('clm-contract-number:'.$tenantId.':'.($legalEntityId ?? 'all').':'.$year);

        $latest = ContractAgreement::withoutGlobalScopes()
            ->withTrashed()
            ->where('tenant_id', $tenantId)
            ->where('contract_number', 'like', $prefix.'%')
            ->orderByDesc('contract_number')
            ->value('contract_number');

        $nextSeq = 1;
        if (is_string($latest) && preg_match('/(\d+)$/', $latest, $matches) === 1) {
            $nextSeq = ((int) $matches[1]) + 1;
        }

        return $prefix.str_pad((string) $nextSeq, 4, '0', STR_PAD_LEFT);
    }
}
