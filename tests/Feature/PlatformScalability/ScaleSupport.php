<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Storage;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Models\ScalePlan;
use Modules\PlatformScalability\Support\TaskStatus;
use Modules\PlatformScalability\Support\TenantCache;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const PS_API = '/api/v1/platform';

/**
 * Builders of the platform scalability tests (Mod 264): two companies, an administrator signed in on the first one, a faked shared task disk and a
 * clean cache, so the rate limiter, the tenant cache and the artifacts of one test never leak into another.
 */
function psSetUp(object $test, string $role = 'admin'): void
{
    Cache::flush();
    config(['scalability.tasks.disk' => 'ps-tasks']);
    Storage::fake('ps-tasks');
    $test->tenant = Tenant::create(['name' => 'Scala Alfa', 'legal_name' => 'Scala Alfa Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->otherTenant = Tenant::create(['name' => 'Scala Beta', 'legal_name' => 'Scala Beta Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function psContact(Tenant $tenant, array $overrides = []): Contact
{
    return treasuryInTenant($tenant, fn (): Contact => Contact::query()->create(array_merge([
        'tenant_id' => $tenant->id, 'type' => 'customer', 'legal_type' => 'company', 'country' => 'IT', 'company_name' => 'Cliente '.bin2hex(random_bytes(3)),
        'email' => bin2hex(random_bytes(4)).'@example.test',
    ], $overrides)));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function psProduct(Tenant $tenant, array $overrides = []): Product
{
    return treasuryInTenant($tenant, fn (): Product => Product::query()->create(array_merge([
        'tenant_id' => $tenant->id, 'sku' => 'SKU-'.strtoupper(bin2hex(random_bytes(3))), 'name' => 'Prodotto '.bin2hex(random_bytes(2)), 'unit_measure' => 'PZ',
        'cost_price' => 5, 'sale_price' => 9, 'tax_rate' => 22,
    ], $overrides)));
}

/**
 * Overrides the limits of the plan of one tenant.
 *
 * @param  array<string, int>  $limits
 */
function psLimits(Tenant $tenant, array $limits): void
{
    $values = array_merge(config('scalability.plans.default'), $limits);

    treasuryInTenant($tenant, fn () => ScalePlan::query()->withoutGlobalScopes()->updateOrCreate(
        ['tenant_id' => $tenant->id, 'plan_code' => 'default'],
        $values,
    ));
    app(TenantCache::class)->invalidate($tenant->id, 'settings');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function psTask(Tenant $tenant, User $user, array $overrides = []): BackgroundTask
{
    return app(TenantContext::class)->runWithTenant($tenant, fn (): BackgroundTask => BackgroundTask::query()->create(array_merge([
        'tenant_id' => $tenant->id, 'user_id' => $user->id, 'type' => 'export', 'queue' => 'reports', 'status' => TaskStatus::Pending->value,
        'parameters' => ['resource' => 'contacts', 'format' => 'csv'],
    ], $overrides)));
}
