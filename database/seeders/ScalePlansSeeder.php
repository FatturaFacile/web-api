<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\PlatformScalability\Models\ScalePlan;

/**
 * Global scale plans (tenant_id null): API rate limits, concurrent heavy jobs and batch/payload/export ceilings per plan code (Mod 264). The values are
 * the built-in plans of config/scalability.php; a deployment tunes them by editing the rows (or adds a row of one tenant to override its plan).
 * Idempotent by plan code: an edited row is never overwritten.
 */
class ScalePlansSeeder extends Seeder
{
    public function run(TenantContext $tenantContext): void
    {
        $tenantContext->runAsGlobal(function (): void {
            foreach ((array) config('scalability.plans', []) as $code => $limits) {
                ScalePlan::query()->withoutGlobalScopes()->firstOrCreate(['tenant_id' => null, 'plan_code' => (string) $code], (array) $limits);
            }
        });
    }
}
