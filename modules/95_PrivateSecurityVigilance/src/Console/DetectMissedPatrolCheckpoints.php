<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\PrivateSecurityVigilance\Application\Services\PatrolService;
use Throwable;

/**
 * Detects the checkpoints whose tolerance window is over without a scan and raises the alert of the central operations room. Runs every few minutes.
 */
final class DetectMissedPatrolCheckpoints extends Command
{
    protected $signature = 'private-security:detect-missed-checkpoints {--tenant= : Evaluate one company only}';

    protected $description = 'Detect the overdue NFC patrol checkpoints and alert the central operations room';

    public function handle(PatrolService $patrols, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $missed = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $missed += $context->runWithTenant($tenant, static fn (): int => count($patrols->evaluateMissed()));
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($missed.' missed checkpoint(s) reported.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
