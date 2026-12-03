<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\SoftwareMspOperations\Application\Services\AssetService;
use Modules\SoftwareMspOperations\Application\Services\CloudSubscriptionService;
use Modules\SoftwareMspOperations\Application\Services\ContractService;
use Modules\SoftwareMspOperations\Application\Services\KpiService;
use Throwable;

/**
 * Daily housekeeping of the MSP operations of every company: contracts past their end date expire, the seat fees of the new billing periods are staged for the
 * invoice, the warranties and software maintenance about to expire raise their alert and the KPI snapshot of the day is stored. A company that fails does
 * not stop the others.
 */
final class DailyMaintenanceCommand extends Command
{
    protected $signature = 'msp:daily {--tenant= : Run for one company only}';

    protected $description = 'Expire the MSP contracts, stage the recurring seat fees, alert the expiring assets and store the KPI snapshot';

    public function handle(ContractService $contracts, CloudSubscriptionService $subscriptions, AssetService $assets, KpiService $kpis, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $context->runWithTenant($tenant, function () use ($contracts, $subscriptions, $assets, $kpis): void {
                    $expired = $contracts->expireDue();
                    $staged = $subscriptions->generateRecurring(null, null);
                    $alerts = $assets->scanExpiries();
                    $kpis->snapshot(null, null);
                    $this->line("{$expired} contract(s) expired, {$staged} line(s) staged, {$alerts} asset alert(s).");
                });
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
