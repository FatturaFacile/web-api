<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\SupplierMaster\Services\VendorRatingService;
use Throwable;

/**
 * Batch recalculation of the vendor rating of every supplier (all companies, or one with --tenant).
 */
final class RecalculateRatingsCommand extends Command
{
    protected $signature = 'supplier-master:recalculate-ratings {--tenant= : Recalculate one company only}';

    protected $description = 'Recalculate the vendor rating (OTIF, quality, price, compliance) of every supplier';

    public function handle(VendorRatingService $ratings, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $rated = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $rated += $context->runWithTenant($tenant, static fn (): int => $ratings->recalculateAll('batch'));
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($rated.' supplier(s) rated.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
