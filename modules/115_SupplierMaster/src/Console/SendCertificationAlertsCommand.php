<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\SupplierMaster\Services\CertificationAlertService;
use Throwable;

/**
 * Daily scheduler of the supplier certification expiry alerts (in-app and e-mail) of every company. A company that fails
 * does not stop the others; an alert is sent once per certificate, threshold and expiry date.
 */
final class SendCertificationAlertsCommand extends Command
{
    protected $signature = 'supplier-master:certification-alerts {--tenant= : Alert one company only}';

    protected $description = 'Send the expiry alerts of the supplier certifications (30 / 15 days and the expiry day by default)';

    public function handle(CertificationAlertService $alerts, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $sent = 0;
        $expired = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $result = $context->runWithTenant($tenant, static fn (): array => $alerts->run());
                $sent += $result['alerts'];
                $expired += $result['expired'];
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($sent.' alert(s) sent, '.$expired.' certification(s) expired.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
