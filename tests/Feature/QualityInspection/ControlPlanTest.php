<?php

declare(strict_types=1);

use App\Models\ProductCategory;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/QualityInspectionSupport.php';

uses(RefreshDatabase::class);

test('a control plan is created with its ordered parameters and listed with filters', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);

    $plan = qiCreatePlan($this, (string) $product->id);

    expect($plan['version'])->toBe(1)
        ->and($plan['parameters'])->toHaveCount(2)
        ->and($plan['parameters'][0]['name'])->toBe('Diameter')
        ->and($plan['parameters'][0]['lower_limit'])->toBe(9.9)
        ->and($plan['parameters'][0]['is_critical'])->toBeTrue();

    $this->getJson(QI_API.'/control-plans?stage=inbound_goods_receipt&product_id='.$product->id)
        ->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.code', $plan['code']);
    $this->getJson(QI_API.'/control-plans?stage=pre_shipment')->assertOk()->assertJsonPath('meta.total', 0);
});

test('the sampling method needs its own settings and a plan needs a product or a category', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);

    $this->postJson(QI_API.'/control-plans', qiPlanPayload((string) $product->id, ['sampling_method' => 'periodic_every_n']))
        ->assertStatus(422)->assertJsonPath('code', 'sampling_every_n_required');
    $this->postJson(QI_API.'/control-plans', qiPlanPayload((string) $product->id, ['sampling_method' => 'iso2859_aql']))
        ->assertStatus(422);
    $this->postJson(QI_API.'/control-plans', qiPlanPayload((string) $product->id, ['product_id' => null]))
        ->assertStatus(422)->assertJsonPath('code', 'plan_scope_required');

    $aql = $this->postJson(QI_API.'/control-plans', qiPlanPayload((string) $product->id, ['sampling_method' => 'iso2859_aql', 'aql' => 1.5, 'inspection_level' => 'III']))
        ->assertCreated();

    expect($aql->json('data.aql'))->toBe(1.5)->and($aql->json('data.inspection_level'))->toBe('III');
});

test('tolerance limits cannot be inverted and the plan code is unique', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $payload = qiPlanPayload((string) $product->id);
    $payload['parameters'][0]['lower_limit'] = 11;

    $this->postJson(QI_API.'/control-plans', $payload)->assertStatus(422)->assertJsonPath('code', 'tolerance_limits_inverted');

    $plan = qiCreatePlan($this, (string) $product->id);
    $this->postJson(QI_API.'/control-plans', qiPlanPayload((string) $product->id, ['code' => $plan['code']]))
        ->assertStatus(422)->assertJsonPath('code', 'plan_code_taken');
});

test('a new version copies the parameters, deactivates the old plan and a used plan is locked and cannot be deleted', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);

    $version = $this->postJson(QI_API.'/control-plans/'.$plan['id'].'/new-version')->assertCreated()->json('data');

    expect($version['version'])->toBe(2)->and($version['code'])->toBe($plan['code'])->and($version['parameters'])->toHaveCount(2);
    $this->getJson(QI_API.'/control-plans/'.$plan['id'])->assertOk()->assertJsonPath('data.is_active', false);

    qiOpenInspection($this, $version, (string) $product->id);

    $this->putJson(QI_API.'/control-plans/'.$version['id'], ['parameters' => [['name' => 'X', 'check_type' => 'pass_fail_visual']]])
        ->assertStatus(422)->assertJsonPath('code', 'plan_parameters_locked');
    $this->deleteJson(QI_API.'/control-plans/'.$version['id'])->assertStatus(422)->assertJsonPath('code', 'plan_in_use');
    $this->deleteJson(QI_API.'/control-plans/'.$plan['id'])->assertOk();
});

test('the AQL preview returns the ISO 2859-1 plan and the lookups list the enumerations', function (): void {
    qiSetUp($this);

    $this->getJson(QI_API.'/control-plans-aql?lot_size=500&aql=1&level=II')->assertOk()
        ->assertJsonPath('data.code_letter', 'H')->assertJsonPath('data.sample_size', 50)->assertJsonPath('data.accept', 1)->assertJsonPath('data.reject', 2);
    $this->getJson(QI_API.'/control-plans-aql?lot_size=500&aql=3.3')->assertStatus(422);
    $this->getJson(QI_API.'/inspection-lookups')->assertOk()
        ->assertJsonPath('data.trigger_stages.0', 'inbound_goods_receipt')->assertJsonPath('data.eight_d_disciplines.7', 'd8');
});

test('the plans of another company are invisible', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);

    treasuryActAs($this, treasuryActor($this, 'owner', $this->otherTenant), $this->otherTenant);

    $this->getJson(QI_API.'/control-plans')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(QI_API.'/control-plans/'.$plan['id'])->assertNotFound();
});

test('a plan of a product category applies to the products of that category and the product plan wins', function (): void {
    $gateway = qiSetUp($this);
    $product = qiProduct($this);
    $category = treasuryInTenant($this->tenant, fn () => ProductCategory::create(['tenant_id' => $this->tenant->id, 'name' => 'Shafts']));
    $gateway->category = (string) $category->id;

    $this->postJson(QI_API.'/control-plans', qiPlanPayload((string) $product->id, ['product_id' => null, 'product_category_id' => (string) $category->id]))->assertCreated();

    $opened = $this->postJson(QI_API.'/inspections', ['trigger_stage' => 'inbound_goods_receipt', 'product_id' => (string) $product->id, 'quantity' => 1])->assertCreated();
    expect($opened->json('data'))->toHaveCount(1);

    $own = qiCreatePlan($this, (string) $product->id, ['code' => 'OWN-PLAN']);
    $second = $this->postJson(QI_API.'/inspections', ['trigger_stage' => 'inbound_goods_receipt', 'product_id' => (string) $product->id, 'quantity' => 1, 'source_type' => 'x', 'source_id' => '66666666-6666-4666-8666-666666666666'])->assertCreated();

    expect($second->json('data'))->toHaveCount(1)->and($second->json('data.0.control_plan_id'))->toBe($own['id']);
});
