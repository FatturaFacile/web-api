<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources\Concerns;

use App\Models\Tenant;
use Modules\TransferPricing\Models\AllocationRun;

/**
 * Names of the entities (tenants) and run codes shown by the resources, looked up once per request.
 */
trait ResolvesEntityNames
{
    /** @var array<string, string> */
    private static array $entityNames = [];

    /** @var array<string, string> */
    private static array $runCodes = [];

    private function entityName(?string $tenantId): ?string
    {
        if ($tenantId === null) {
            return null;
        }

        return self::$entityNames[$tenantId] ??= (string) (Tenant::withoutGlobalScopes()->whereKey($tenantId)->value('name') ?? $tenantId);
    }

    private function runCode(?string $runId): ?string
    {
        if ($runId === null) {
            return null;
        }

        return self::$runCodes[$runId] ??= (string) (AllocationRun::query()->whereKey($runId)->value('run_code') ?? '');
    }
}
