<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\ElectronicsRepair\Application\Handlers\ReminderHandler;

/**
 * Daily run of the unclaimed-device reminder ladder (15 / 30 / 60 / 90 / 180 days) of every company, or of one with --tenant.
 */
final class SendUnclaimedRemindersCommand extends Command
{
    protected $signature = 'erepair:unclaimed-reminders {--tenant= : Limit the run to one tenant UUID}';

    protected $description = 'Send the reminders of the devices left unclaimed at the repair counter (idempotent per ticket, step and channel)';

    public function handle(ReminderHandler $handler, TenantContext $context): int
    {
        $sent = 0;
        $failed = 0;
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();

        foreach ($tenants as $tenant) {
            $result = $context->runFor($tenant, static fn (): array => $handler->processDue());
            $sent += $result['sent'];
            $failed += $result['failed'];
        }

        $this->info("Unclaimed device reminders: {$sent} sent, {$failed} failed.");

        return self::SUCCESS;
    }
}
