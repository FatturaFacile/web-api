<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Illuminate\Support\Carbon;
use Modules\ReturnableTransportItems\Application\Services\DemurrageBillingService;
use Throwable;

/**
 * Monthly demurrage run of every company: the draft billings of the closed month (rental of the items still out and charge of the items that came back),
 * the automatic buyout of the items that exceeded their buyout threshold and the billing of the losses that no live billing covers yet.
 * By default the run covers the previous month; --period=YYYY-MM chooses another one; --tenant= limits it to one company; --no-buyout skips the buyouts.
 */
final class CalculateMonthlyDemurrageCommand extends Command
{
    protected $signature = 'rti:calculate-monthly-demurrage {--period= : Month to bill (YYYY-MM), default the previous month} {--tenant= : Only this company} {--no-buyout : Do not buy out items past their threshold}';

    protected $description = 'Calculates the monthly demurrage of returnable transport items and prepares the draft billings (and the automatic buyouts)';

    public function handle(TenantContext $tenants, DemurrageBillingService $billing): int
    {
        $requested = (string) $this->option('period');

        if ($requested !== '' && ! Carbon::canBeCreatedFromFormat($requested, 'Y-m')) {
            $this->error('The period must be written YYYY-MM.');

            return self::FAILURE;
        }

        $period = $requested === '' ? now()->subMonthNoOverflow() : (Carbon::createFromFormat('Y-m-d', $requested.'-01') ?? now()->subMonthNoOverflow());

        $start = $period->copy()->startOfMonth();
        $end = $period->copy()->endOfMonth();
        $failed = 0;
        $drafts = 0;

        Tenant::query()->when($this->option('tenant'), fn ($query, $id) => $query->whereKey($id))->each(function (Tenant $tenant) use ($tenants, $billing, $start, $end, &$failed, &$drafts): void {
            try {
                $tenants->runWithTenant($tenant, function () use ($billing, $start, $end, &$drafts): void {
                    $drafts += count($billing->generate($start, $end));

                    if (! $this->option('no-buyout')) {
                        $drafts += count($billing->autoBuyout($end));
                        $drafts += count($billing->billPendingBuyouts());
                    }
                });
            } catch (Throwable $exception) {
                $failed++;
                $this->error('Company '.$tenant->getKey().': '.$exception->getMessage());
            }
        });

        $this->info($drafts.' draft billing(s) prepared for '.$start->format('Y-m').'.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
