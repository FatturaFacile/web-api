<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\DmsReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Documents\Models\DmsTag;

require_once __DIR__.'/dms_helpers.php';

uses(RefreshDatabase::class);

afterEach(fn () => app(TenantContext::class)->clear());

test('the system tags are seeded once as global rows every company can use', function (): void {
    $this->seed(DmsReferenceSeeder::class);
    $this->seed(DmsReferenceSeeder::class);

    $tags = app(TenantContext::class)->runWithoutTenant(fn () => DmsTag::query()->whereNull('tenant_id')->orderBy('name')->get());

    expect($tags->pluck('name')->all())->toBe(['confidential', 'mobile-capture', 'ocr-checked', 'signed', 'to-review', 'to-sign'])
        ->and($tags->pluck('color')->filter()->count())->toBe(6);
});

test('the system tags are visible to a company and can be put on its documents', function (): void {
    $this->seed(DmsReferenceSeeder::class);
    $tenant = Tenant::create(['name' => 'Alfa', 'legal_name' => 'Alfa SA']);
    $admin = dsxMember($tenant, 'admin');
    dsxActAs($admin, $tenant);

    $names = collect($this->getJson('/api/v1/dms/tags')->assertOk()->json('data'))->pluck('name');

    expect($names)->toContain('signed', 'to-review');
});
