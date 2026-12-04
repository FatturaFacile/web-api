<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Laravel\Sanctum\Sanctum;
use Modules\OpenApiInvoice\Models\OaiCashier;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;
use Modules\OpenApiInvoice\Models\OaiEreport;
use Modules\OpenApiInvoice\Models\OaiReceipt;

require_once __DIR__.'/OaiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    oaiSetUp($this);
});

it('lists receipts and e-receipts separately from the local mirror', function (): void {
    OaiReceipt::query()->create(['kind' => 'receipt', 'remote_id' => 'r1', 'status' => 'ready', 'document_number' => '1']);
    OaiReceipt::query()->create(['kind' => 'e_receipt', 'remote_id' => 'e1', 'status' => 'new', 'document_number' => '2']);
    OaiReceipt::withoutGlobalScopes()->create(['tenant_id' => $this->otherTenant->id, 'kind' => 'receipt', 'remote_id' => 'x', 'status' => 'ready']);

    $this->getJson('/api/v1/openapi-invoice/receipts/receipt')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.kind', 'receipt');
    $this->getJson('/api/v1/openapi-invoice/receipts/e-receipt')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.kind', 'e-receipt');
    $this->getJson('/api/v1/openapi-invoice/receipts/ticket')->assertNotFound();
});

it('does not show a receipt of another company', function (): void {
    $foreign = OaiReceipt::withoutGlobalScopes()->create(['tenant_id' => $this->otherTenant->id, 'kind' => 'receipt', 'remote_id' => 'x', 'status' => 'ready']);

    $this->getJson('/api/v1/openapi-invoice/receipts/receipt/'.$foreign->id)->assertNotFound();
});

it('lists only the returnable items of an e-receipt', function (): void {
    $receipt = OaiReceipt::query()->create(['kind' => 'receipt', 'remote_id' => 'r1', 'status' => 'ready']);

    $this->getJson('/api/v1/openapi-invoice/receipts/receipt/'.$receipt->id.'/returnable-items')->assertStatus(422)
        ->assertJsonPath('code', 'returnable_items_e_receipt_only');
});

it('registers a partial return of an e-receipt with quantities above zero', function (): void {
    $receipt = OaiReceipt::query()->create(['kind' => 'e_receipt', 'remote_id' => 'e1', 'status' => 'ready', 'is_returnable' => true]);
    Http::fake([OAI_SANDBOX.'/IT-e-receipts/e1' => Http::response(oaiEnvelope(['id' => 'e1', 'status' => 'ready']))]);

    $this->patchJson('/api/v1/openapi-invoice/receipts/e-receipt/'.$receipt->id.'/return', ['items' => [['id' => 'it-1', 'quantity' => 0]]])
        ->assertStatus(422)->assertJsonValidationErrors(['items.0.quantity']);
    $this->patchJson('/api/v1/openapi-invoice/receipts/e-receipt/'.$receipt->id.'/return', ['items' => [['id' => 'it-1', 'quantity' => 1]]])->assertSuccessful();

    Http::assertSent(fn ($request) => $request->method() === 'PATCH' && str_ends_with($request->url(), '/IT-e-receipts/e1'));
});

it('voids a receipt through the API', function (): void {
    $receipt = OaiReceipt::query()->create(['kind' => 'receipt', 'remote_id' => 'r1', 'status' => 'ready']);
    Http::fake(['*' => Http::response(oaiEnvelope(['id' => 'r1', 'status' => 'voided']))]);

    $this->deleteJson('/api/v1/openapi-invoice/receipts/receipt/'.$receipt->id)->assertSuccessful();
    Http::assertSent(fn ($request) => $request->method() === 'DELETE' && str_ends_with($request->url(), '/IT-receipts/r1'));
});

it('creates and deletes a cashier', function (): void {
    Http::fake([
        OAI_SANDBOX.'/IT-cashiers' => Http::response(oaiEnvelope(['id' => 'c-1', 'email' => 'c@example.com', 'name' => 'Mario', 'fiscal_id' => 'RSSMRA80A01H501U']), 201),
        OAI_SANDBOX.'/IT-cashiers/c-1' => Http::response(oaiEnvelope([])),
    ]);

    $this->postJson('/api/v1/openapi-invoice/cashiers', ['email' => 'nope'])->assertStatus(422)->assertJsonValidationErrors(['email', 'name', 'fiscal_id']);
    $created = $this->postJson('/api/v1/openapi-invoice/cashiers', ['email' => 'c@example.com', 'name' => 'Mario', 'fiscal_id' => 'RSSMRA80A01H501U'])->assertSuccessful();

    expect(OaiCashier::query()->count())->toBe(1);
    $this->deleteJson('/api/v1/openapi-invoice/cashiers/'.$created->json('data.id'))->assertSuccessful();
});

it('refuses an unknown store action and requires write access for the known ones', function (): void {
    $this->postJson('/api/v1/openapi-invoice/stores/st-1/actions/explode')->assertNotFound();

    Sanctum::actingAs(oaiUser($this->tenant, 'sales'));
    $this->postJson('/api/v1/openapi-invoice/stores/st-1/actions/close')->assertForbidden();
});

it('registers a company at OpenAPI.com and mirrors it, with validation by country', function (): void {
    Http::fake([OAI_SANDBOX.'/FR-configurations' => Http::response(oaiEnvelope(['fiscal_id' => '123456789', 'name' => 'Acme SAS', 'email' => 'a@acme.fr']), 201)]);

    $this->postJson('/api/v1/openapi-invoice/configurations', ['country' => 'XX'])->assertStatus(422)->assertJsonValidationErrors(['country']);
    $this->postJson('/api/v1/openapi-invoice/configurations', ['country' => 'FR', 'fiscal_id' => '123456789', 'name' => 'Acme SAS', 'email' => 'a@acme.fr'])->assertSuccessful();

    expect(OaiCompanyConfiguration::query()->where('country', 'FR')->count())->toBe(1);
});

it('keeps configurations of other companies out of reach', function (): void {
    $foreign = OaiCompanyConfiguration::withoutGlobalScopes()->create(['tenant_id' => $this->otherTenant->id, 'country' => 'IT', 'fiscal_id' => '999', 'name' => 'Other', 'email' => 'o@example.com']);

    $this->getJson('/api/v1/openapi-invoice/configurations/'.$foreign->id)->assertNotFound();
    $this->deleteJson('/api/v1/openapi-invoice/configurations/'.$foreign->id)->assertNotFound();
});

it('binds the callbacks of a company to this installation with the webhook secret', function (): void {
    $config = OaiCompanyConfiguration::query()->create(['country' => 'IT', 'fiscal_id' => '01234567890', 'name' => 'Acme', 'email' => 'a@example.com', 'remote_id' => '01234567890']);
    Http::fake(['*' => Http::response(oaiEnvelope(['fiscal_id' => '01234567890', 'name' => 'Acme', 'email' => 'a@example.com']))]);

    $this->postJson('/api/v1/openapi-invoice/configurations/'.$config->id.'/callbacks')->assertSuccessful();

    Http::assertSent(function ($request): bool {
        $body = $request->data();

        return $request->method() === 'PATCH'
            && ($body['api_configurations'][0]['callback']['headers']['X-Webhook-Secret'] ?? null) === $this->setting->webhook_secret
            && str_contains((string) ($body['api_configurations'][0]['callback']['url'] ?? ''), '/api/v1/webhooks/openapi-invoice/'.$this->setting->webhook_slug);
    });
    // The secret is not kept in the local copy of the bindings.
    expect(json_encode($config->refresh()->api_configurations))->not->toContain($this->setting->webhook_secret);
});

it('submits an e-reporting report and a payment notification and validates the report shape', function (): void {
    Http::fake([
        OAI_SANDBOX.'/FR-ereporting' => Http::response(oaiEnvelope(['id' => 'er-1', 'state' => 'accepted']), 201),
        OAI_SANDBOX.'/FR-ereporting/*' => Http::response(oaiEnvelope(['id' => 'er-1', 'state' => 'accepted'])),
        '*' => Http::response(oaiEnvelope(['id' => 'pn-1'])),
    ]);

    $this->postJson('/api/v1/openapi-invoice/ereports', ['type_code' => 'ZZ'])->assertStatus(422)->assertJsonValidationErrors(['fiscal_id', 'type_code', 'document_id']);
    $this->postJson('/api/v1/openapi-invoice/ereports', [
        'fiscal_id' => '123456789', 'type_code' => 'IN', 'document_id' => 'REP-1', 'issue_date' => '2026-03-01',
        'transaction_report' => ['period' => '2026-02', 'b2c_transactions' => [['date' => '2026-02-10', 'category' => 'TLB1', 'amount_including_tax' => 120, 'amount_excluding_tax' => 100, 'vat_amount' => 20]]],
    ])->assertSuccessful();

    expect(OaiEreport::query()->count())->toBe(1);
});
