<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;

require_once __DIR__.'/GroupConsolidationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    gcSetUp($this);
});

test('a perimeter is created, read, changed and deleted by the finance team of the company', function (): void {
    $id = gcPerimeter($this);

    $this->getJson(GC_API."/perimeters/{$id}")->assertOk()
        ->assertJsonPath('data.code', 'GC-2025')
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.presentation_currency', 'CHF')
        ->assertJsonPath('data.accounting_standard', 'oic_17')
        ->assertJsonPath('data.holding_tenant_id', $this->tenant->id)
        ->assertJsonPath('data.nodes_count', 0);

    $this->putJson(GC_API."/perimeters/{$id}", ['name' => 'Group 2025 (revised)', 'accounting_standard' => 'swiss_gaap_fer_30'])->assertOk()
        ->assertJsonPath('data.name', 'Group 2025 (revised)')
        ->assertJsonPath('data.accounting_standard', 'swiss_gaap_fer_30');

    $this->getJson(GC_API.'/perimeters?fiscal_year=2025')->assertOk()->assertJsonPath('meta.total', 1);

    $this->deleteJson(GC_API."/perimeters/{$id}")->assertOk();
    $this->getJson(GC_API."/perimeters/{$id}")->assertNotFound();
});

test('a perimeter needs a valid period, currency and standard and a unique code', function (): void {
    gcPerimeter($this);

    $this->postJson(GC_API.'/perimeters', ['code' => 'X'])->assertUnprocessable();
    $this->postJson(GC_API.'/perimeters', [
        'code' => 'GC-2025', 'name' => 'Duplicate', 'presentation_currency' => 'CHF', 'accounting_standard' => 'oic_17',
        'fiscal_year' => 2025, 'period_start' => '2025-01-01', 'period_end' => '2025-12-31',
    ])->assertStatus(409)->assertJsonPath('code', 'perimeter_code_taken');
    $this->postJson(GC_API.'/perimeters', [
        'code' => 'GC-X', 'name' => 'Bad currency', 'presentation_currency' => 'USD', 'accounting_standard' => 'oic_17',
        'fiscal_year' => 2025, 'period_start' => '2025-01-01', 'period_end' => '2025-12-31',
    ])->assertUnprocessable();
    $this->postJson(GC_API.'/perimeters', [
        'code' => 'GC-Y', 'name' => 'Bad period', 'presentation_currency' => 'EUR', 'accounting_standard' => 'ifrs_10',
        'fiscal_year' => 2025, 'period_start' => '2025-12-31', 'period_end' => '2025-01-01',
    ])->assertUnprocessable();
});

test('the dictionary and the chart presets feed the screens', function (): void {
    $dictionary = $this->getJson(GC_API.'/dictionary')->assertOk();

    expect(collect($dictionary->json('data.standards'))->pluck('value')->all())->toBe(['oic_17', 'swiss_gaap_fer_30', 'ifrs_10'])
        ->and($dictionary->json('data.standards.0.label_key'))->toBe('CONS.ENUM.STANDARD.OIC_17')
        ->and($dictionary->json('data.currencies'))->toBe(['CHF', 'EUR'])
        ->and(collect($dictionary->json('data.companies'))->pluck('tenant_id')->all())->toContain($this->tenant->id);

    $presets = $this->getJson(GC_API.'/coa-presets?standard=ifrs_10')->assertOk();
    $codes = collect($presets->json('data.0.accounts'))->pluck('code')->all();

    expect($presets->json('data.0.standard'))->toBe('ifrs_10')
        ->and($codes)->toContain('3300')->toContain('3900')->toContain('1700');
});

test('another company never sees the perimeters of the holding', function (): void {
    $id = gcPerimeter($this);

    gcActAs($this, $this->outsider, $this->otherTenant);

    $this->getJson(GC_API."/perimeters/{$id}")->assertNotFound();
    $this->getJson(GC_API.'/perimeters')->assertOk()->assertJsonPath('meta.total', 0);
    $this->deleteJson(GC_API."/perimeters/{$id}")->assertNotFound();
});

test('the module access rules separate readers, writers and members', function (): void {
    $id = gcPerimeter($this);

    gcActAs($this, $this->reader);
    $this->getJson(GC_API."/perimeters/{$id}")->assertOk();
    $this->postJson(GC_API.'/perimeters', ['code' => 'R'])->assertForbidden();
    $this->putJson(GC_API."/perimeters/{$id}", ['name' => 'Nope'])->assertForbidden();

    gcActAs($this, $this->member);
    $this->getJson(GC_API."/perimeters/{$id}")->assertForbidden();

    gcActAs($this, $this->accountant);
    $this->putJson(GC_API."/perimeters/{$id}", ['name' => 'Accountant edit'])->assertOk();
});

test('the effective ownership and the minority interest are resolved over a multi-tier chain', function (): void {
    $perimeter = gcPerimeter($this);
    $holding = gcNodeApi($this, $perimeter, 'H');
    $subHolding = gcNodeApi($this, $perimeter, 'A', ['parent_node_id' => $holding, 'direct_ownership_pct' => 80]);
    $operating = gcNodeApi($this, $perimeter, 'B', ['parent_node_id' => $subHolding, 'direct_ownership_pct' => 75]);

    $nodes = collect($this->getJson(GC_API."/perimeters/{$perimeter}/nodes")->assertOk()->json('data'))->keyBy('code');

    expect($nodes['H']['effective_ownership_pct'])->toBe('100.0000')
        ->and($nodes['H']['direct_ownership_pct'])->toBe('100.0000')
        ->and($nodes['A']['effective_ownership_pct'])->toBe('80.0000')
        ->and($nodes['A']['nci_pct'])->toBe('20.0000')
        ->and($nodes['B']['effective_ownership_pct'])->toBe('60.0000')
        ->and($nodes['B']['nci_pct'])->toBe('40.0000')
        ->and($nodes['B']['consolidation_method'])->toBe('full_100')
        ->and($nodes['B']['is_external'])->toBeTrue()
        ->and($nodes['B']['has_package'])->toBeFalse();

    // A change of the stake of the sub-holding flows down the chain.
    $this->putJson(GC_API."/nodes/{$subHolding}", ['direct_ownership_pct' => 40])->assertOk()
        ->assertJsonPath('data.consolidation_method', 'equity_method');

    $reloaded = collect($this->getJson(GC_API."/perimeters/{$perimeter}/nodes")->json('data'))->keyBy('code');
    expect($reloaded['B']['effective_ownership_pct'])->toBe('30.0000')
        ->and($reloaded['B']['nci_pct'])->toBe('70.0000')
        ->and($operating)->toBe($reloaded['B']['id']);
});

test('the ownership tree is nested and reports its consistency', function (): void {
    $perimeter = gcPerimeter($this);
    $holding = gcNodeApi($this, $perimeter, 'H');
    gcNodeApi($this, $perimeter, 'S1', ['parent_node_id' => $holding, 'direct_ownership_pct' => 70]);
    gcNodeApi($this, $perimeter, 'S2', ['parent_node_id' => $holding, 'direct_ownership_pct' => 55, 'functional_currency' => 'EUR', 'country' => 'IT']);

    $tree = $this->getJson(GC_API."/perimeters/{$perimeter}/ownership-tree")->assertOk()
        ->assertJsonPath('meta.valid', true)
        ->assertJsonPath('data.0.code', 'H');

    expect($tree->json('data.0.children'))->toHaveCount(2)
        ->and(collect($tree->json('data.0.children'))->pluck('code')->all())->toBe(['S1', 'S2']);
});

test('a node cannot become its own descendant and a node with subsidiaries cannot be removed', function (): void {
    $perimeter = gcPerimeter($this);
    $holding = gcNodeApi($this, $perimeter, 'H');
    $child = gcNodeApi($this, $perimeter, 'S1', ['parent_node_id' => $holding, 'direct_ownership_pct' => 70]);
    $grandChild = gcNodeApi($this, $perimeter, 'S2', ['parent_node_id' => $child, 'direct_ownership_pct' => 60]);

    $this->putJson(GC_API."/nodes/{$child}", ['parent_node_id' => $grandChild])->assertUnprocessable()->assertJsonPath('code', 'ownership_cycle');
    $this->deleteJson(GC_API."/nodes/{$child}")->assertStatus(409)->assertJsonPath('code', 'node_has_children');
    $this->deleteJson(GC_API."/nodes/{$grandChild}")->assertOk();
    $this->deleteJson(GC_API."/nodes/{$child}")->assertOk();
});

test('the node code is unique in the perimeter and the stake must be a percentage', function (): void {
    $perimeter = gcPerimeter($this);
    $holding = gcNodeApi($this, $perimeter, 'H');

    $this->postJson(GC_API."/perimeters/{$perimeter}/nodes", [
        'parent_node_id' => $holding, 'code' => 'H', 'name' => 'Same code', 'country' => 'CH', 'functional_currency' => 'CHF', 'direct_ownership_pct' => 50,
    ])->assertStatus(409)->assertJsonPath('code', 'node_code_taken');

    $this->postJson(GC_API."/perimeters/{$perimeter}/nodes", [
        'parent_node_id' => $holding, 'code' => 'Z', 'name' => 'Too much', 'country' => 'CH', 'functional_currency' => 'CHF', 'direct_ownership_pct' => 120,
    ])->assertUnprocessable();

    $this->postJson(GC_API."/perimeters/{$perimeter}/nodes", [
        'parent_node_id' => $holding, 'code' => 'W', 'name' => 'Goodwill years', 'country' => 'CH', 'functional_currency' => 'CHF', 'direct_ownership_pct' => 60,
        'goodwill_amortization_years' => 12,
    ])->assertUnprocessable();
});

test('an internal entity must be a company of the platform the user is a member of', function (): void {
    $perimeter = gcPerimeter($this);
    $holding = gcNodeApi($this, $perimeter, 'H');
    $stranger = Tenant::create(['name' => 'Stranger', 'legal_name' => 'Stranger AG', 'country' => 'CH', 'default_currency' => 'CHF']);

    $this->postJson(GC_API."/perimeters/{$perimeter}/nodes", [
        'parent_node_id' => $holding, 'code' => 'ST', 'name' => 'Not a member', 'country' => 'CH', 'functional_currency' => 'CHF', 'direct_ownership_pct' => 100,
        'company_tenant_id' => $stranger->id,
    ])->assertUnprocessable()->assertJsonPath('code', 'company_not_found');

    $this->owner->tenants()->attach($this->otherTenant->id, ['id' => (string) Str::uuid(), 'role' => 'owner', 'permissions' => json_encode([])]);

    $this->postJson(GC_API."/perimeters/{$perimeter}/nodes", [
        'parent_node_id' => $holding, 'code' => 'IT', 'name' => 'Internal', 'country' => 'IT', 'functional_currency' => 'EUR', 'direct_ownership_pct' => 100,
        'company_tenant_id' => (string) Str::uuid(),
    ])->assertUnprocessable()->assertJsonPath('code', 'company_not_found');

    $id = gcNodeApi($this, $perimeter, 'IT', [
        'parent_node_id' => $holding, 'name' => 'Internal', 'country' => 'IT', 'functional_currency' => 'EUR', 'direct_ownership_pct' => 100,
        'company_tenant_id' => $this->otherTenant->id,
    ]);

    $this->getJson(GC_API."/perimeters/{$perimeter}/nodes")->assertOk();
    expect(collect($this->getJson(GC_API."/perimeters/{$perimeter}/nodes")->json('data'))->firstWhere('id', $id)['is_external'])->toBeFalse();
});
