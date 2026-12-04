<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ReturnableTransportItems\Models\RtiContainerType;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => rtiSetUp($this));

test('a container type is created with the commercial and compliance defaults of the issue', function (): void {
    $type = rtiIbcType($this);

    expect($type['code'])->toBe('IBC1000')
        ->and($type['category'])->toBe('ibc_tank')
        ->and($type['tracking_mode'])->toBe('serialized')
        ->and($type['billing_cycle'])->toBe('monthly')
        ->and($type['default_free_days'])->toBe(30)
        ->and($type['requires_periodic_inspection'])->toBeTrue()
        ->and($type['inspection_interval_months'])->toBe(30)
        ->and($type['is_active'])->toBeTrue();
});

test('the code of a container type is unique inside the company', function (): void {
    rtiKltType($this);

    $this->postJson(RTI_API.'/container-types', ['code' => 'KLT4328', 'name' => 'Duplicate', 'category' => 'klt_box', 'tracking_mode' => 'pool_quantitative'])
        ->assertStatus(422)->assertJsonValidationErrors(['code']);
});

test('another company can reuse the same code and never sees the types of this company', function (): void {
    $type = rtiKltType($this);
    $other = Tenant::create(['name' => 'Rti Beta', 'legal_name' => 'Rti Beta SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $otherUser = logisticsUser($other, 'admin');
    app(TenantContext::class)->setTenant($other);

    $this->postJson(RTI_API.'/container-types', ['code' => 'KLT4328', 'name' => 'KLT beta', 'category' => 'klt_box', 'tracking_mode' => 'pool_quantitative'])->assertCreated();
    $this->getJson(RTI_API.'/container-types/'.$type['id'])->assertNotFound();
    $this->getJson(RTI_API.'/container-types')->assertOk()->assertJsonCount(1, 'data');
    expect($otherUser->id)->not->toBe($this->actor->id);
});

test('a periodic inspection needs its interval in months', function (): void {
    $this->postJson(RTI_API.'/container-types', ['code' => 'IBC-X', 'name' => 'IBC', 'category' => 'ibc_tank', 'tracking_mode' => 'serialized', 'requires_periodic_inspection' => true])
        ->assertStatus(422)->assertJsonPath('code', 'INSPECTION_INTERVAL_REQUIRED');
});

test('a type with units cannot be deleted nor change its tracking mode, an unused one can be deleted', function (): void {
    $ibc = rtiIbcType($this);
    rtiUnit($this, $ibc['id'], 'IBC-000001');

    $this->deleteJson(RTI_API.'/container-types/'.$ibc['id'])->assertStatus(422)->assertJsonPath('code', 'TYPE_IN_USE');
    $this->putJson(RTI_API.'/container-types/'.$ibc['id'], ['tracking_mode' => 'pool_quantitative'])->assertStatus(422)->assertJsonPath('code', 'TYPE_IN_USE');

    $klt = rtiKltType($this);
    $this->deleteJson(RTI_API.'/container-types/'.$klt['id'])->assertOk();
    expect(RtiContainerType::query()->where('code', 'KLT4328')->exists())->toBeFalse();
});

test('the list of types filters by category and tracking mode', function (): void {
    rtiIbcType($this);
    rtiKltType($this);

    $this->getJson(RTI_API.'/container-types?tracking_mode=serialized')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.code', 'IBC1000');
    $this->getJson(RTI_API.'/container-types?category=klt_box')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.code', 'KLT4328');
});

test('the rule that wins is the most specific one: customer and type, customer, tier and type, tier, then the type default', function (): void {
    $klt = rtiKltType($this);
    $customer = (string) $this->customer->id;

    $resolve = fn (): array => $this->getJson(RTI_API.'/rules/resolve?'.http_build_query(['rti_container_type_id' => $klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => $customer]))->assertOk()->json('data');

    expect($resolve())->toMatchArray(['source' => 'container_type_default', 'free_days' => 10, 'daily_demurrage_rate' => 0.5]);

    $this->postJson(RTI_API.'/rules', ['counterparty_type' => 'customer', 'free_days' => 14, 'daily_demurrage_rate' => 0.7])->assertCreated();
    expect($resolve())->toMatchArray(['source' => 'tier_rule', 'free_days' => 14]);

    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $klt['id'], 'counterparty_type' => 'customer', 'free_days' => 20, 'daily_demurrage_rate' => 0.8])->assertCreated();
    expect($resolve())->toMatchArray(['source' => 'tier_type_rule', 'free_days' => 20]);

    $this->postJson(RTI_API.'/rules', ['counterparty_type' => 'customer', 'counterparty_id' => $customer, 'free_days' => 25, 'daily_demurrage_rate' => 0.9, 'grace_period_days' => 3])->assertCreated();
    expect($resolve())->toMatchArray(['source' => 'counterparty_rule', 'free_days' => 25, 'grace_period_days' => 3, 'exempt_days' => 28]);

    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => $customer, 'free_days' => 40, 'daily_demurrage_rate' => 1.1])->assertCreated();
    expect($resolve())->toMatchArray(['source' => 'counterparty_type_rule', 'free_days' => 40, 'daily_demurrage_rate' => 1.1]);
});

test('a rule of another customer does not apply and an expired rule is ignored', function (): void {
    $klt = rtiKltType($this);

    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->secondCustomer->id, 'free_days' => 99, 'daily_demurrage_rate' => 9])->assertCreated();
    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'free_days' => 77, 'daily_demurrage_rate' => 7, 'valid_to' => '2026-01-31'])->assertCreated();

    $this->getJson(RTI_API.'/rules/resolve?'.http_build_query(['rti_container_type_id' => $klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id]))
        ->assertOk()->assertJsonPath('data.source', 'container_type_default')->assertJsonPath('data.free_days', 10);
});

test('the buyout threshold must exceed the free days and the window must be coherent', function (): void {
    $klt = rtiKltType($this);

    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $klt['id'], 'counterparty_type' => 'customer', 'free_days' => 30, 'daily_demurrage_rate' => 1, 'grace_period_days' => 5, 'buyout_threshold_days' => 35])
        ->assertStatus(422)->assertJsonPath('code', 'BUYOUT_BEFORE_FREE_DAYS');
    $this->postJson(RTI_API.'/rules', ['counterparty_type' => 'customer', 'free_days' => 30, 'daily_demurrage_rate' => 1, 'valid_from' => '2026-06-01', 'valid_to' => '2026-05-01'])
        ->assertStatus(422)->assertJsonPath('code', 'RULE_WINDOW_INVALID');
});

test('a member of the company reads the catalog but cannot change it', function (): void {
    rtiKltType($this);
    logisticsUser($this->tenant, 'member');

    $this->getJson(RTI_API.'/container-types')->assertOk();
    $this->postJson(RTI_API.'/container-types', ['code' => 'X', 'name' => 'X', 'category' => 'other', 'tracking_mode' => 'pool_quantitative'])->assertForbidden();
});
