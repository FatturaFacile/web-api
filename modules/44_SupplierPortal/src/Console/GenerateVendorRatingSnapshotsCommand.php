<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\SupplierPortal\Enums\VendorRatingTrigger;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingProfileService;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingSnapshotService;

/**
 * Daily generation of the scheduled vendor rating snapshots of every company (or the one given): seeds the default
 * profile of a company that has none, then rates every supplier over the rolling window of the profile. Running it twice
 * on the same day rewrites the same snapshots (unique per supplier and period end).
 */
final class GenerateVendorRatingSnapshotsCommand extends Command
{
    protected $signature = 'vendor-rating:snapshot {--tenant= : Only this tenant id} {--supplier= : Only this supplier id (needs --tenant)}';

    protected $description = 'Generate the scheduled vendor rating snapshots (ISO 9001 tiers A, B, C and BLOCKED) of the suppliers';

    public function handle(TenantContext $tenantContext, VendorRatingSnapshotService $snapshots, VendorRatingProfileService $profiles): int
    {
        if ($this->option('supplier') !== null && $this->option('tenant') === null) {
            $this->error('The --supplier option needs --tenant.');

            return self::INVALID;
        }

        $written = 0;

        Tenant::query()
            ->when($this->option('tenant') !== null, fn ($query) => $query->whereKey((string) $this->option('tenant')))
            ->each(function (Tenant $tenant) use ($tenantContext, $snapshots, $profiles, &$written): void {
                $tenantContext->runWithTenant($tenant, static fn () => $profiles->ensureDefault((string) $tenant->id));

                $written += $this->option('supplier') !== null
                    ? ($snapshots->capture((string) $tenant->id, (string) $this->option('supplier'), VendorRatingTrigger::Scheduled) !== null ? 1 : 0)
                    : $snapshots->captureAll((string) $tenant->id, VendorRatingTrigger::Scheduled);
            });

        $this->info("Vendor rating snapshots written: {$written}");

        return self::SUCCESS;
    }
}
