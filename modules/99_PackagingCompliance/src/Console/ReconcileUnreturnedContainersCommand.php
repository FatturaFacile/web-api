<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\PackagingCompliance\Application\Commands\ReconcileAndBillUnreturnedContainersCommand;
use Modules\PackagingCompliance\Application\Commands\ReconcileAndBillUnreturnedContainersHandler;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;
use Throwable;

/**
 * Bills, for every company, the returnable containers not returned by their due date as a taxable sale (draft invoices; a company that fails does not stop the
 * others). Scheduled daily.
 */
final class ReconcileUnreturnedContainersCommand extends Command
{
    protected $signature = 'packaging:reconcile-unreturned-containers {--tenant= : Reconcile one company only} {--date= : Reference date (default today)} {--partner= : One customer only} {--emit : Issue the invoices instead of leaving them as drafts (needs --user)} {--user= : User recorded on the invoices}';

    protected $description = 'Bill the returnable containers not returned by their due date as a taxable sale';

    public function handle(ReconcileAndBillUnreturnedContainersHandler $handler, TenantContext $context): int
    {
        $date = (string) ($this->option('date') ?: now()->toDateString());
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $failures = 0;

        foreach ($tenants as $tenant) {
            $context->setTenant($tenant);

            try {
                if (! ReturnablePackagingLedgerEntry::query()->where('open_unreturned_qty', '>', 0)->whereDate('due_return_date', '<', $date)->exists()) {
                    continue;
                }

                $result = $handler->handle(new ReconcileAndBillUnreturnedContainersCommand(
                    $date,
                    $this->option('partner') ?: null,
                    (bool) $this->option('emit'),
                    $this->option('user') ?: null,
                ));

                $this->info("{$tenant->name}: {$result['containers_billed']} containers billed on ".count($result['invoices']).' invoices.');
            } catch (Throwable $exception) {
                $failures++;
                $this->error("{$tenant->name}: {$exception->getMessage()}");
                report($exception);
            }
        }

        return $failures === 0 ? self::SUCCESS : self::FAILURE;
    }
}
