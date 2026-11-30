<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\PrivateSecurityVigilance\Application\Services\ComplianceService;
use Throwable;

/**
 * Daily scanner of the guard credentials: refreshes the stored status of every document and raises the alerts of the documents that end in 30 / 15 / 7
 * days or today. A company that fails does not stop the others.
 */
final class ScanExpiringCredentialsCommand extends Command
{
    protected $signature = 'private-security:scan-expiring-credentials {--tenant= : Scan one company only}';

    protected $description = 'Refresh the guard credential statuses and raise the 30 / 15 / 7 / 0 day expiry alerts';

    public function handle(ComplianceService $compliance, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $raised = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $raised += $context->runWithTenant($tenant, static fn (): int => $compliance->scanExpiring());
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($raised.' alert(s) raised.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
