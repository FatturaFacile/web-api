<?php

declare(strict_types=1);

namespace Modules\Contracts\Console;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Illuminate\Console\Command;
use Modules\Contracts\Services\ClmDeadlineEscalationService;

final class CheckClmDeadlinesCommand extends Command
{
    protected $signature = 'clm:check-deadlines {--tenant= : Optional tenant UUID}';

    protected $description = 'Scan Mod 098 CLM contracts for 90/60/30-day cancellation deadlines and overdue obligations';

    public function handle(ClmDeadlineEscalationService $service): int
    {
        $tenantId = $this->option('tenant');
        $today = CarbonImmutable::today();

        $tenants = is_string($tenantId) && $tenantId !== ''
            ? Tenant::query()->where('id', $tenantId)->get()
            : Tenant::query()->get();

        foreach ($tenants as $tenant) {
            $result = $service->run((string) $tenant->id, $today);
            $this->info("Tenant {$tenant->id}: escalations={$result['escalations']}, renewed={$result['auto_renewed']}, expired={$result['expired']}, overdue_obligations={$result['overdue_obligations']}");
        }

        return self::SUCCESS;
    }
}
