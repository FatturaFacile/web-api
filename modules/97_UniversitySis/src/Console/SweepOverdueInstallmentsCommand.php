<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\UniversitySis\Application\Handlers\TuitionHandler;
use Throwable;

/**
 * Flags the fee installments past their due date as overdue for every company: the administrative hold (morosita) that blocks the exam bookings. A company
 * that fails does not stop the others.
 */
final class SweepOverdueInstallmentsCommand extends Command
{
    protected $signature = 'university:sweep-overdue-installments {--tenant= : Sweep one company only}';

    protected $description = 'Flag the university fee installments past their due date as overdue (administrative hold)';

    public function handle(TuitionHandler $tuition, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $flagged = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $flagged += $context->runWithTenant($tenant, static fn (): int => $tuition->sweepOverdue());
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($flagged.' installment(s) flagged as overdue.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
