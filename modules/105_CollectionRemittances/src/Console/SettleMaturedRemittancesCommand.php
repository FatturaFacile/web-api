<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\CollectionRemittances\Application\Commands\SettleMaturedRemittanceItemsCommand;
use Modules\CollectionRemittances\Application\Commands\SettleMaturedRemittanceItemsHandler;
use Throwable;

/**
 * Daily maturity settlement of the remittance items of every company: the items that matured without an unpaid return within the grace days are
 * collected, the transitory accounts close and the credit lines are released. A company that fails does not stop the others.
 */
final class SettleMaturedRemittancesCommand extends Command
{
    protected $signature = 'collections:settle-matured {--as-of= : Settle up to this date (Y-m-d, default today)} {--tenant= : Settle one company only}';

    protected $description = 'Settle the matured collection remittance items and release the bank credit lines';

    public function handle(SettleMaturedRemittanceItemsHandler $handler, TenantContext $context): int
    {
        $asOf = (string) ($this->option('as-of') ?: now()->toDateString());
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $items = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $summary = $context->runWithTenant($tenant, static fn (): array => $handler->handle(new SettleMaturedRemittanceItemsCommand($asOf)));
                $items += $summary['items'];
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($items.' item(s) settled.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
