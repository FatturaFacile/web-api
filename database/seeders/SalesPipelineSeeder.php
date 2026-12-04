<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\CRM\Services\SalesPipelineService;

/**
 * Default sales pipelines, stages and loss reasons of every tenant, labelled in it-CH, de-CH, fr-CH, en and it-IT.
 * Idempotent: matched by code, existing configuration is kept and only missing rows and labels are added.
 */
final class SalesPipelineSeeder extends Seeder
{
    public function run(): void
    {
        $service = app(SalesPipelineService::class);

        // Each tenant is installed in its own context: the tenant scope would otherwise hide its rows from the idempotency checks.
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, static fn (): array => $service->installCatalog((string) $tenant->id));
        }
    }
}
