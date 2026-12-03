<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\OutpatientSurgeryClinic\Application\Commands\ReconcileFeesCommand;
use Modules\OutpatientSurgeryClinic\Application\Handlers\ReconcileFeesHandler;
use Throwable;

/**
 * Brings the collected amount of the accrued doctor fees of every company in line with the invoice payments received (incasso effettivo). A company that
 * fails does not stop the others.
 */
final class ReconcileDoctorFeesCommand extends Command
{
    protected $signature = 'surgery-clinic:reconcile-fees {--tenant= : Reconcile one company only}';

    protected $description = 'Reconcile the accrued doctor fees with the invoice payments received';

    public function handle(ReconcileFeesHandler $handler, TenantContext $context): int
    {
        $changed = 0;
        $failed = 0;

        foreach (Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get() as $tenant) {
            try {
                $changed += (int) $context->runWithTenant($tenant, static fn (): int => $handler->handle(new ReconcileFeesCommand(null)));
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($changed.' fee share(s) reconciled.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
