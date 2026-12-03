<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\SoftwareMspOperations\Application\Services\SlaService;
use Throwable;

/**
 * Scans the running SLA timers of every company: each warning and each breach is raised once on the helpdesk notification pipeline. A company that fails
 * does not stop the others.
 */
final class ScanSlaCommand extends Command
{
    protected $signature = 'msp:scan-sla {--tenant= : Scan one company only}';

    protected $description = 'Raise the SLA warnings and breaches of the MSP ticket timers (once per target)';

    public function handle(SlaService $sla, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $warnings = 0;
        $breaches = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $result = $context->runWithTenant($tenant, static fn (): array => $sla->scan());
                $warnings += $result['warnings'];
                $breaches += $result['breaches'];
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($warnings.' warning(s), '.$breaches.' breach(es) raised.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
