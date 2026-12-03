<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

uses(RefreshDatabase::class);

const VST_API = '/api/v1/tax-payments/swiss/verrechnungssteuer';

function vstSetUp(object $test): void
{
    $test->travelTo('2026-03-10 10:00:00');
    $test->tenant = Tenant::create(['name' => 'Muster '.Str::upper(Str::random(5)), 'country' => 'CH', 'default_currency' => 'CHF']);
    $user = User::create(['name' => 'Tax '.Str::random(4), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($test->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'accountant', 'permissions' => json_encode([])]);

    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', $test->tenant->id);
    app(TenantContext::class)->setTenant($test->tenant);
}

test('the preview computes the 35 percent tax, the net amount and both deadlines', function (): void {
    vstSetUp($this);

    $this->postJson(VST_API.'/preview', ['gross_amount' => 10000, 'due_date' => '2026-03-05'])->assertOk()
        ->assertJsonPath('data.rate', '35.00')->assertJsonPath('data.tax', '3500.00')->assertJsonPath('data.net', '6500.00')
        ->assertJsonPath('data.payment_deadline', '2026-04-04')->assertJsonPath('data.claim_deadline', '2029-12-31');
});

test('a dividend declaration stores the tax and walks declare then payment', function (): void {
    vstSetUp($this);

    $id = $this->postJson(VST_API.'/declarations', [
        'form_code' => '103', 'due_date' => '2026-03-05', 'gross_amount' => 20000, 'beneficiary_name' => 'Anna Muster', 'beneficiary_country' => 'ch',
    ])->assertCreated()
        ->assertJsonPath('data.tax_amount', '7000.00')->assertJsonPath('data.net_amount', '13000.00')->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.payment_deadline', '2026-04-04')->assertJsonPath('data.days_remaining', 25)->assertJsonPath('data.overdue', false)
        ->json('data.id');

    $this->postJson(VST_API.'/declarations/'.$id.'/payment', ['paid_on' => '2026-03-20', 'amount' => 7000])->assertStatus(409)->assertJsonPath('code', 'VST_NOT_DECLARED');
    $this->postJson(VST_API.'/declarations/'.$id.'/declare')->assertOk()->assertJsonPath('data.status', 'declared');
    $this->postJson(VST_API.'/declarations/'.$id.'/declare')->assertStatus(409)->assertJsonPath('code', 'VST_ALREADY_DECLARED');
    $this->postJson(VST_API.'/declarations/'.$id.'/payment', ['paid_on' => '2026-03-20', 'amount' => 6999.99])->assertStatus(422)->assertJsonPath('code', 'VST_PAYMENT_INSUFFICIENT');
    $this->postJson(VST_API.'/declarations/'.$id.'/payment', ['paid_on' => '2026-03-20', 'amount' => 7000, 'payment_reference' => 'ESTV-1'])->assertOk()
        ->assertJsonPath('data.status', 'paid')->assertJsonPath('data.paid_late', false)->assertJsonPath('data.days_remaining', null);
    $this->postJson(VST_API.'/declarations/'.$id.'/payment', ['paid_on' => '2026-03-21', 'amount' => 7000])->assertStatus(409)->assertJsonPath('code', 'VST_ALREADY_PAID');
});

test('a payment after the 30 days is accepted and shown as late', function (): void {
    vstSetUp($this);
    $id = $this->postJson(VST_API.'/declarations', ['form_code' => '102', 'due_date' => '2026-01-10', 'gross_amount' => 1000])->assertCreated()
        ->assertJsonPath('data.overdue', true)->json('data.id');
    $this->postJson(VST_API.'/declarations/'.$id.'/declare')->assertOk();

    $this->postJson(VST_API.'/declarations/'.$id.'/payment', ['paid_on' => '2026-03-01', 'amount' => 350])->assertOk()->assertJsonPath('data.paid_late', true);
});

test('the deadline tracker lists the open items, the nearest first, with overdue flags', function (): void {
    vstSetUp($this);
    $this->postJson(VST_API.'/declarations', ['form_code' => '103', 'due_date' => '2026-01-10', 'gross_amount' => 1000])->assertCreated();
    $this->postJson(VST_API.'/declarations', ['form_code' => '103', 'due_date' => '2026-03-05', 'gross_amount' => 1000])->assertCreated();
    $this->postJson(VST_API.'/refund-claims', ['due_date' => '2026-03-05', 'gross_income' => 1000])->assertCreated();

    $response = $this->getJson(VST_API.'/deadlines')->assertOk()->assertJsonCount(3, 'data');

    expect($response->json('data.0.overdue'))->toBeTrue()
        ->and($response->json('data.0.kind'))->toBe('declaration_payment')
        ->and($response->json('data.1.overdue'))->toBeFalse()
        ->and($response->json('data.2.kind'))->toBe('refund_claim')
        ->and($response->json('data.2.deadline'))->toBe('2029-12-31');
});

test('a refund claim takes the benefit data from its declaration and walks file then refund', function (): void {
    vstSetUp($this);
    $declaration = $this->postJson(VST_API.'/declarations', ['form_code' => '103', 'due_date' => '2026-03-05', 'gross_amount' => 10000])->assertCreated()->json('data.id');

    $claim = $this->postJson(VST_API.'/refund-claims', ['declaration_id' => $declaration])->assertCreated()
        ->assertJsonPath('data.withheld_amount', '3500.00')->assertJsonPath('data.refund_amount', '3500.00')
        ->assertJsonPath('data.claim_deadline', '2029-12-31')->assertJsonPath('data.status', 'draft');
    $id = $claim->json('data.id');

    $this->postJson(VST_API.'/refund-claims/'.$id.'/refund', ['paid_on' => '2026-06-01', 'amount' => 3500])->assertStatus(409)->assertJsonPath('code', 'VST_CLAIM_NOT_FILED');
    $this->postJson(VST_API.'/refund-claims/'.$id.'/file')->assertOk()->assertJsonPath('data.status', 'filed');
    $this->postJson(VST_API.'/refund-claims/'.$id.'/file')->assertStatus(409)->assertJsonPath('code', 'VST_CLAIM_ALREADY_FILED');
    $this->postJson(VST_API.'/refund-claims/'.$id.'/refund', ['paid_on' => '2026-06-01', 'amount' => 3500])->assertOk()
        ->assertJsonPath('data.status', 'refunded')->assertJsonPath('data.refunded_amount', '3500.00');
});

test('a refund claim past its expiry cannot be filed', function (): void {
    vstSetUp($this);
    $id = $this->postJson(VST_API.'/refund-claims', ['due_date' => '2022-03-05', 'gross_income' => 1000])->assertCreated()
        ->assertJsonPath('data.claim_deadline', '2025-12-31')->assertJsonPath('data.expired', true)->json('data.id');

    $this->postJson(VST_API.'/refund-claims/'.$id.'/file')->assertStatus(422)->assertJsonPath('code', 'VST_CLAIM_EXPIRED');
});

test('the declaration and claim payloads are validated', function (): void {
    vstSetUp($this);

    $this->postJson(VST_API.'/declarations', ['form_code' => '999', 'gross_amount' => -5])->assertUnprocessable()->assertJsonValidationErrors(['form_code', 'due_date', 'gross_amount']);
    $this->postJson(VST_API.'/refund-claims', [])->assertUnprocessable()->assertJsonValidationErrors(['due_date', 'gross_income']);
});
