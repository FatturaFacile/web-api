<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Console\Command;
use Modules\WorkshopTireShop\Application\Commands\TriggerSeasonalTireAndInspectionCampaignCommand;
use Modules\WorkshopTireShop\Application\Handlers\TriggerSeasonalTireAndInspectionCampaignHandler;
use Throwable;

/**
 * Daily run of the seasonal tire and inspection campaign of every company that enabled it: inspection reminders 60, 30 and 15 days before the due date and
 * season reminders for the sets in the hotel. A company that fails does not stop the others; a reminder is sent once per window.
 */
final class RunCampaignsCommand extends Command
{
    protected $signature = 'workshop-tire-shop:run-campaigns {--tenant= : Run one company only} {--date= : Run as of this day (Y-m-d)} {--dry-run : List the reminders without sending them}';

    protected $description = 'Send the seasonal tire and inspection reminders of the workshop and tire shop vertical';

    public function handle(TriggerSeasonalTireAndInspectionCampaignHandler $handler, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $today = $this->option('date') !== null ? CarbonImmutable::parse((string) $this->option('date'))->startOfDay() : null;
        $dryRun = (bool) $this->option('dry-run');
        $sent = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $result = $context->runWithTenant($tenant, static fn (): array => $handler->handle(new TriggerSeasonalTireAndInspectionCampaignCommand('scheduler', $dryRun, $today)));
                $sent += $dryRun ? $result['counts']['candidates'] : $result['counts']['dispatched'];
                $failed += $result['counts']['failed'];
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($sent.' reminder(s) '.($dryRun ? 'to send.' : 'sent.'));

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
