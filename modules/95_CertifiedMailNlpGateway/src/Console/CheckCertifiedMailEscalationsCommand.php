<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\CertifiedMailNlpGateway\Application\Services\EscalationService;
use Throwable;

/**
 * Anti-forfeiture check: refreshes the traffic light of the peremptory deadlines and escalates the acts nobody took charge of (24 hours, or at once when a
 * deadline is critical) to the legal / administrative managers of each company.
 */
final class CheckCertifiedMailEscalationsCommand extends Command
{
    protected $signature = 'certified-mail:check-escalations {--tenant= : Check one company only}';

    protected $description = 'Escalate the certified acts that nobody took charge of within 24 hours, or whose deadline is critical';

    public function handle(EscalationService $escalation, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $escalated = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $escalated += $context->runWithTenant($tenant, static fn (): int => $escalation->run());
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($escalated.' message(s) escalated.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
