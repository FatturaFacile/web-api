<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\MultiEchelonInventory\Domain\ValueObjects\PolicyDefaults;
use Modules\MultiEchelonInventory\Models\InventoryOptimizationPolicy;

/**
 * Multi-echelon inventory optimization (Mod 235): the UI texts of the workspace (matrix quadrants, parameter table, balancing, working capital
 * and policy drawer, in it / en / de / fr) come from the frontend translation seeder (MultiEchelonInventoryUiFrontendTranslations, registered in
 * FrontendTranslationSeeder); this seeder stores, for every existing company, the default optimization policy template (ABC 80 / 15 / 5 on revenue
 * over 12 months, XYZ at CV 0.5 / 1.0, 9-quadrant service levels, 60 excess stock days). Idempotent: a company that already has a default policy
 * keeps its own values. Not part of TestingSeeder: the tests build what they need.
 */
final class MultiEchelonInventoryOptimizationSeeder extends Seeder
{
    public function run(): void
    {
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, static function () use ($tenant): void {
                InventoryOptimizationPolicy::query()->firstOrCreate(
                    ['tenant_id' => (string) $tenant->id, 'warehouse_id' => null],
                    PolicyDefaults::attributes(),
                );
            });
        }
    }
}
