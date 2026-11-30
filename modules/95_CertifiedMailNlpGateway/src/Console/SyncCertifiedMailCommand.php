<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\CertifiedMailNlpGateway\Application\Services\PreservationService;
use Modules\CertifiedMailNlpGateway\Application\Services\SyncService;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Throwable;

/**
 * Polls the certified mailboxes of every company (or one) whose polling interval has elapsed, ingests the new messages and aligns the preservation state of
 * the envelopes with the preservation batches. A mailbox or a company that fails does not stop the others.
 */
final class SyncCertifiedMailCommand extends Command
{
    protected $signature = 'certified-mail:sync {--tenant= : Poll one company only} {--force : Ignore the polling interval}';

    protected $description = 'Read the new messages of the certified mailboxes (PEC, IncaMail, PrivaSphere), analyze them and open the deadlines';

    public function handle(SyncService $sync, PreservationService $preservation, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $created = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $created += $context->runWithTenant($tenant, function () use ($sync, $preservation): int {
                    $new = 0;

                    foreach (CertifiedMailAccount::query()->where('is_active', true)->get() as $account) {
                        if ($this->option('force') || $account->isDue(now())) {
                            $new += $sync->sync($account)['new_messages'];
                        }
                    }

                    $preservation->syncStates();

                    return $new;
                });
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($created.' new certified message(s).');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
