<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Database\Seeders\ScalePlansSeeder;
use Modules\PlatformScalability\Models\ScalePlan;
use Modules\PlatformScalability\Services\ScaleLimits;
use Modules\PlatformScalability\Support\TenantCache;

require_once __DIR__.'/ScaleSupport.php';

beforeEach(function (): void {
    psSetUp($this);
});

test('a tenant without plan rows gets the built-in limits of its plan code', function (): void {
    $limits = app(ScaleLimits::class)->forTenant($this->tenant->id);

    expect($limits['plan_code'])->toBe('default')
        ->and($limits['api_requests_per_minute'])->toBe(config('scalability.plans.default.api_requests_per_minute'))
        ->and($limits['concurrent_heavy_jobs'])->toBe(config('scalability.plans.default.concurrent_heavy_jobs'));
});

test('the seeded global plan row wins over the built-in values', function (): void {
    (new ScalePlansSeeder)->run(app(TenantContext::class));
    ScalePlan::query()->withoutGlobalScopes()->whereNull('tenant_id')->where('plan_code', 'default')->update(['api_requests_per_minute' => 123]);
    app(TenantCache::class)->invalidate(null, 'settings');

    expect(app(ScaleLimits::class)->forTenant($this->tenant->id)['api_requests_per_minute'])->toBe(123);
});

test('the plan seeder is idempotent and never overwrites an edited row', function (): void {
    $seeder = new ScalePlansSeeder;
    $seeder->run(app(TenantContext::class));
    ScalePlan::query()->withoutGlobalScopes()->whereNull('tenant_id')->where('plan_code', 'starter')->update(['max_batch_rows' => 7]);
    $seeder->run(app(TenantContext::class));

    expect(ScalePlan::query()->withoutGlobalScopes()->whereNull('tenant_id')->count())->toBe(count(config('scalability.plans')))
        ->and((int) ScalePlan::query()->withoutGlobalScopes()->whereNull('tenant_id')->where('plan_code', 'starter')->value('max_batch_rows'))->toBe(7);
});

test('a plan code of the tenant selects its plan and a tenant row overrides it for that tenant only', function (): void {
    $this->tenant->forceFill(['plan_code' => 'starter'])->save();
    psLimits($this->otherTenant, ['concurrent_heavy_jobs' => 9]);
    app(TenantCache::class)->invalidate($this->tenant->id, 'settings');

    expect(app(ScaleLimits::class)->forTenant($this->tenant->id)['concurrent_heavy_jobs'])->toBe(config('scalability.plans.starter.concurrent_heavy_jobs'))
        ->and(app(ScaleLimits::class)->forTenant($this->otherTenant->id)['concurrent_heavy_jobs'])->toBe(9);
});

test('changing the plan of a tenant is picked up at once, without waiting for the cache to expire', function (): void {
    $limits = app(ScaleLimits::class);
    expect($limits->forTenant($this->tenant->id)['plan_code'])->toBe('default');

    $this->tenant->forceFill(['plan_code' => 'enterprise'])->save();

    expect($limits->forTenant($this->tenant->id)['plan_code'])->toBe('enterprise');
});

test('the limits endpoint shows the plan and the current usage', function (): void {
    $this->getJson(PS_API.'/limits')->assertOk()
        ->assertJsonPath('data.limits.plan_code', 'default')
        ->assertJsonPath('data.usage.running_tasks', 0)
        ->assertJsonPath('data.usage.queued_tasks', 0);
});

test('a tenant over its request quota is refused with a localized problem document and the others keep working', function (): void {
    psLimits($this->tenant, ['api_requests_per_minute' => 3, 'api_requests_per_user_per_minute' => 100]);

    foreach (range(1, 3) as $ignored) {
        $this->getJson(PS_API.'/limits')->assertOk();
    }

    $refused = $this->getJson(PS_API.'/limits')->assertStatus(429);

    expect($refused->headers->get('Retry-After'))->not->toBeNull()
        ->and($refused->json('code'))->toBe('rate_limited')
        ->and($refused->headers->get('Content-Type'))->toContain('application/problem+json');

    treasuryActAs($this, treasuryActor($this, 'admin', $this->otherTenant), $this->otherTenant);
    $this->getJson(PS_API.'/limits')->assertOk();
});

test('the per user quota stops one user without stopping the rest of the tenant', function (): void {
    psLimits($this->tenant, ['api_requests_per_minute' => 100, 'api_requests_per_user_per_minute' => 2]);

    $this->getJson(PS_API.'/limits')->assertOk();
    $this->getJson(PS_API.'/limits')->assertOk();
    $this->getJson(PS_API.'/limits')->assertStatus(429);

    treasuryActAs($this, treasuryActor($this, 'accountant'), $this->tenant);
    $this->getJson(PS_API.'/limits')->assertOk();
});

test('the refusal text follows the language of the request', function (): void {
    psLimits($this->tenant, ['api_requests_per_minute' => 1, 'api_requests_per_user_per_minute' => 100]);
    $this->getJson(PS_API.'/limits')->assertOk();

    $this->withHeader('X-Language-Code', 'de')->getJson(PS_API.'/limits')->assertStatus(429)
        ->assertJsonPath('detail', trans('scalability.errors.rate_limited', ['seconds' => 60], 'de'));
});

test('a request body above the payload ceiling of the plan is refused with 413', function (): void {
    psLimits($this->tenant, ['max_payload_kb' => 1]);

    $this->call('POST', PS_API.'/exports', [], [], [], ['CONTENT_TYPE' => 'application/json', 'HTTP_ACCEPT' => 'application/json', 'CONTENT_LENGTH' => 4096], '{"resource":"contacts","format":"csv"}')
        ->assertStatus(413)->assertJsonPath('code', 'payload_too_large');
});

test('a list longer than the batch ceiling of the plan is refused with 413', function (): void {
    psLimits($this->tenant, ['max_batch_rows' => 2]);

    $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'csv', 'items' => [1, 2, 3]])->assertStatus(413)->assertJsonPath('code', 'batch_too_large');
});
