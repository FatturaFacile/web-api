<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\ReturnableTransportItems\Application\Services\SanitationComplianceService;

/**
 * Puts every unit in the house whose periodic ADR inspection ran out into "inspection_expired", so it can no longer be dispatched (scheduled daily).
 */
final class RefreshComplianceCommand extends Command
{
    protected $signature = 'rti:refresh-compliance {--tenant= : Only this company}';

    protected $description = 'Flags the returnable transport units whose periodic inspection has expired';

    public function handle(TenantContext $tenants, SanitationComplianceService $compliance): int
    {
        $flagged = 0;

        Tenant::query()->when($this->option('tenant'), fn ($query, $id) => $query->whereKey($id))->each(function (Tenant $tenant) use ($tenants, $compliance, &$flagged): void {
            $flagged += $tenants->runWithTenant($tenant, fn (): int => $compliance->refreshExpiredInspections());
        });

        $this->info($flagged.' unit(s) flagged as inspection expired.');

        return self::SUCCESS;
    }
}
