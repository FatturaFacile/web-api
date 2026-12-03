<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\FiscalEngine\Models\FiscalRule;

uses(RefreshDatabase::class);

const FE_API = '/api/v1/fiscal-engine';

function feSetUp(object $test, string $role = 'accountant'): void
{
    $test->tenant = Tenant::create(['name' => 'Muster '.Str::upper(Str::random(5)), 'country' => 'CH', 'default_currency' => 'CHF']);
    $user = User::create(['name' => 'Fiscal '.Str::random(4), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($test->tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);

    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', $test->tenant->id);
    app(TenantContext::class)->setTenant($test->tenant);
}

test('the VAT rates endpoint answers by supply date', function (): void {
    feSetUp($this);

    $this->getJson(FE_API.'/CH/vat-rates?on=2023-12-31')->assertOk()->assertJsonPath('data.rates.standard', '7.70');
    $this->getJson(FE_API.'/ch/vat-rates?on=2024-01-01')->assertOk()->assertJsonPath('data.rates.standard', '8.10');
    $this->getJson(FE_API.'/DE/vat-rates')->assertStatus(422)->assertJsonPath('code', 'unsupported_country');
});

test('the withholding and stamp duty endpoints use the rule table', function (): void {
    feSetUp($this);

    $this->getJson(FE_API.'/CH/withholding?amount=1000&on=2026-03-01')->assertOk()
        ->assertJsonPath('data.withheld', '350.00')->assertJsonPath('data.net', '650.00');
    $this->getJson(FE_API.'/IT/stamp-duty?amount=100&on=2026-03-01')->assertOk()
        ->assertJsonPath('data.due', true)->assertJsonPath('data.amount', '2.00');
});

test('the global rules are readable and read-only, the company rules are editable', function (): void {
    feSetUp($this);

    $global = FiscalRule::query()->whereNull('tenant_id')->where('country', 'CH')->first();
    $this->getJson(FE_API.'/rules?country=CH&rule_type=vat_rate&on=2026-01-01')->assertOk()->assertJsonCount(3, 'data');
    $this->putJson(FE_API.'/rules/'.$global->id, ['notes' => 'edited'])->assertForbidden();
    $this->deleteJson(FE_API.'/rules/'.$global->id)->assertForbidden();

    $created = $this->postJson(FE_API.'/rules', [
        'country' => 'ch', 'rule_type' => 'withholding_tax', 'code' => 'cantonal_test', 'value_decimal' => 12.5, 'valid_from' => '2026-01-01',
    ])->assertCreated()->assertJsonPath('data.scope', 'company')->assertJsonPath('data.country', 'CH');

    $id = $created->json('data.id');
    $this->putJson(FE_API.'/rules/'.$id, ['valid_to' => '2026-12-31'])->assertOk()->assertJsonPath('data.valid_to', '2026-12-31');
    $this->deleteJson(FE_API.'/rules/'.$id)->assertOk();
});

test('overlapping company periods are refused', function (): void {
    feSetUp($this);
    $payload = ['country' => 'CH', 'rule_type' => 'deadline', 'code' => 'x_deadline', 'value_decimal' => 10, 'valid_from' => '2026-01-01', 'valid_to' => '2026-12-31'];

    $this->postJson(FE_API.'/rules', $payload)->assertCreated();
    $this->postJson(FE_API.'/rules', ['valid_from' => '2026-06-01', 'valid_to' => null] + $payload)->assertStatus(409)->assertJsonPath('code', 'rule_period_overlap');
});

test('a rule needs a value and a valid period', function (): void {
    feSetUp($this);

    $this->postJson(FE_API.'/rules', ['country' => 'CH', 'rule_type' => 'bogus', 'code' => 'a', 'valid_from' => '2026-01-01'])->assertUnprocessable()
        ->assertJsonValidationErrors(['rule_type', 'value_decimal']);
});

test('the preflight endpoint reports schema violations and detects the schema', function (): void {
    feSetUp($this);

    $this->postJson(FE_API.'/xml-preflight', ['xml' => '<Fornitura xmlns="urn:www.agenziaentrate.gov.it:specificheTecniche:sco:ivp"><X/></Fornitura>'])->assertOk()
        ->assertJsonPath('data.schema', 'lipe')->assertJsonPath('data.valid', false);
    $this->postJson(FE_API.'/xml-preflight', ['xml' => '<unknown/>'])->assertStatus(422)->assertJsonPath('code', 'xml_schema_undetected');
    $this->getJson(FE_API.'/xml-schemas')->assertOk()->assertJsonCount(9, 'data');
});

test('a member without finance rights can read but not write', function (): void {
    feSetUp($this, 'member');

    $this->getJson(FE_API.'/countries')->assertOk()->assertJsonPath('data', ['CH', 'IT']);
    $this->postJson(FE_API.'/rules', ['country' => 'CH', 'rule_type' => 'deadline', 'code' => 'a', 'value_decimal' => 1, 'valid_from' => '2026-01-01'])->assertForbidden();
});
