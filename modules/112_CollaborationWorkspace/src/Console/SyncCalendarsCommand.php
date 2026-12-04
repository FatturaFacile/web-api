<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Console;

use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Console\Command;
use Modules\CollaborationWorkspace\Application\Commands\SyncUserCalendarDeltaCommand;
use Modules\CollaborationWorkspace\Application\Handlers\SyncUserCalendarDeltaHandler;
use Modules\CollaborationWorkspace\Jobs\SyncUserCalendarJob;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;

/**
 * Queues the delta synchronisation of every calendar binding (scheduled every few minutes). Options narrow it to one company or one binding; --now runs the
 * synchronisation in this process instead of queueing it.
 */
final class SyncCalendarsCommand extends Command
{
    protected $signature = 'collaboration:sync-calendars {--tenant= : only the bindings of this company} {--binding= : only this binding} {--now : run here instead of queueing}';

    protected $description = 'Synchronise the Outlook and Google calendars of the users with the ERP (delta sync).';

    public function handle(SyncUserCalendarDeltaHandler $handler): int
    {
        $count = 0;

        $bindings = CalendarSyncBinding::query()->withoutGlobalScope(TenantScope::class)
            ->when($this->option('tenant'), fn ($query, $tenant) => $query->where('tenant_id', (string) $tenant))
            ->when($this->option('binding'), fn ($query, $binding) => $query->whereKey((string) $binding))
            ->whereNotNull('tenant_id');

        foreach ($bindings->cursor() as $binding) {
            $count++;

            if ($this->option('now')) {
                $handler->handle(new SyncUserCalendarDeltaCommand((string) $binding->tenant_id, (string) $binding->id));

                continue;
            }

            SyncUserCalendarJob::dispatch((string) $binding->tenant_id, (string) $binding->id);
        }

        $this->info($count.' calendar binding(s) '.($this->option('now') ? 'synchronised' : 'queued').'.');

        return self::SUCCESS;
    }
}
