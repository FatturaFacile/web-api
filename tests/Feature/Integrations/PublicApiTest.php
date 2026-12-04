<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\Communication\Models\CommunicationTemplate;
use Modules\Integrations\Models\ApiKey;
use Modules\Integrations\Support\ApiKeyScope;
use Modules\Invoicing\Models\SalesInvoice;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

/**
 * @param  list<string>  $scopes
 */
function publicKeyFor(Tenant $tenant, array $scopes): string
{
    $token = ApiKey::TokenPrefix.Str::random(48);
    ApiKey::factory()->create([
        'tenant_id' => $tenant->id,
        'prefix' => substr($token, 0, 12),
        'key_hash' => hash('sha256', $token),
        'scopes' => $scopes,
        'expires_at' => null,
    ]);

    return $token;
}

/**
 * @param  array<string, mixed>  $data
 */
function publicCall(string $method, string $uri, string $token, array $data = []): TestResponse
{
    return test()->json($method, $uri, $data, ['Authorization' => 'Bearer '.$token]);
}

beforeEach(function (): void {
    $this->tenant = complianceTenant();
    $this->other = complianceTenant('Beta');
});

test('every public endpoint needs an API key', function (): void {
    foreach (['/api/v1/public/invoices', '/api/v1/public/clients', '/api/v1/public/f24/deadlines', '/api/v1/public/templates'] as $uri) {
        $this->getJson($uri)->assertUnauthorized();
    }
});

test('a key only reaches the endpoints of its scopes', function (): void {
    $reader = publicKeyFor($this->tenant, ['clients:read']);

    publicCall('GET', '/api/v1/public/clients', $reader)->assertOk();
    publicCall('GET', '/api/v1/public/invoices', $reader)->assertForbidden()->assertJsonPath('title', 'Forbidden Scope');
    publicCall('GET', '/api/v1/public/f24/deadlines', $reader)->assertForbidden();
    publicCall('GET', '/api/v1/public/templates', $reader)->assertForbidden();
    publicCall('POST', '/api/v1/public/invoices', $reader, [])->assertForbidden();
});

test('a write scope also reads the resource, a read scope never writes', function (): void {
    $writer = publicKeyFor($this->tenant, ['invoices:write']);
    $reader = publicKeyFor($this->tenant, ['invoices:read']);

    publicCall('GET', '/api/v1/public/invoices', $writer)->assertOk();
    publicCall('POST', '/api/v1/public/invoices', $reader, [])->assertForbidden();
});

test('invoices are listed and filtered for the tenant of the key only', function (): void {
    $client = Contact::factory()->create(['tenant_id' => $this->tenant->id]);
    $foreign = Contact::factory()->create(['tenant_id' => $this->other->id]);
    SalesInvoice::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $client->id, 'invoice_number' => 'FT-1', 'status' => 'posted']);
    SalesInvoice::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $client->id, 'invoice_number' => 'FT-2', 'status' => 'draft']);
    SalesInvoice::factory()->create(['tenant_id' => $this->other->id, 'contact_id' => $foreign->id, 'invoice_number' => 'FT-SECRET', 'status' => 'posted']);

    $token = publicKeyFor($this->tenant, ['invoices:read']);

    $all = publicCall('GET', '/api/v1/public/invoices', $token)->assertOk()->json();
    expect($all['meta']['total'])->toBe(2)->and(collect($all['data'])->pluck('number')->all())->not->toContain('FT-SECRET');

    expect(collect(publicCall('GET', '/api/v1/public/invoices?status=posted', $token)->json('data'))->pluck('number')->all())->toBe(['FT-1']);
    publicCall('GET', '/api/v1/public/invoices?status=bogus', $token)->assertUnprocessable();
});

test('one invoice is returned with its lines, and an invoice of another tenant is not found', function (): void {
    $mine = SalesInvoice::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => Contact::factory()->create(['tenant_id' => $this->tenant->id])->id]);
    $foreign = SalesInvoice::factory()->create(['tenant_id' => $this->other->id, 'contact_id' => Contact::factory()->create(['tenant_id' => $this->other->id])->id]);
    $token = publicKeyFor($this->tenant, ['invoices:read']);

    $data = publicCall('GET', "/api/v1/public/invoices/{$mine->id}", $token)->assertOk()->json('data');
    expect($data['id'])->toBe($mine->id)->and($data)->toHaveKeys(['lines', 'installments', 'sdi']);

    publicCall('GET', "/api/v1/public/invoices/{$foreign->id}", $token)->assertNotFound();
});

test('a draft is created through the API, never issued, and only for a client of the tenant', function (): void {
    $client = Contact::factory()->create(['tenant_id' => $this->tenant->id]);
    $foreign = Contact::factory()->create(['tenant_id' => $this->other->id]);
    $token = publicKeyFor($this->tenant, ['invoices:write']);
    $payload = ['client_id' => $client->id, 'lines' => [['description' => 'Consulting', 'quantity' => 2, 'unit_price' => 100, 'tax_rate' => 22]]];

    $created = publicCall('POST', '/api/v1/public/invoices', $token, $payload)->assertCreated()->json('data');
    expect($created['status'])->toBe('draft')->and($created['total_gross'])->toBe('244.00')->and($created['type'])->toBe('standard');

    $proforma = publicCall('POST', '/api/v1/public/invoices', $token, [...$payload, 'invoice_type' => 'proforma'])->assertCreated()->json('data');
    expect($proforma['type'])->toBe('proforma');

    publicCall('POST', '/api/v1/public/invoices', $token, [...$payload, 'client_id' => $foreign->id])->assertUnprocessable()->assertJsonValidationErrors(['client_id']);
    publicCall('POST', '/api/v1/public/invoices', $token, [...$payload, 'invoice_type' => 'credit_note'])->assertUnprocessable();
    publicCall('POST', '/api/v1/public/invoices', $token, ['client_id' => $client->id, 'lines' => []])->assertUnprocessable();
});

test('clients are searched within the tenant', function (): void {
    Contact::factory()->create(['tenant_id' => $this->tenant->id, 'company_name' => 'Rossi Impianti Srl']);
    Contact::factory()->create(['tenant_id' => $this->other->id, 'company_name' => 'Rossi Segreta Srl']);
    $token = publicKeyFor($this->tenant, ['clients:read']);

    $names = collect(publicCall('GET', '/api/v1/public/clients?search=rossi', $token)->assertOk()->json('data'))->pluck('name')->all();

    expect($names)->toBe(['Rossi Impianti Srl']);
});

test('F24 deadlines and templates answer for the tenant', function (): void {
    CommunicationTemplate::query()->create(['tenant_id' => $this->tenant->id, 'code' => 'invoice.sent', 'channel' => 'email', 'locale' => 'it', 'subject' => 'Fattura', 'body' => 'Ciao', 'is_active' => true]);
    CommunicationTemplate::query()->create(['tenant_id' => $this->other->id, 'code' => 'secret', 'channel' => 'email', 'locale' => 'it', 'subject' => 'x', 'body' => 'y', 'is_active' => true]);
    $token = publicKeyFor($this->tenant, ['f24:read', 'templates:read']);

    $f24 = publicCall('GET', '/api/v1/public/f24/deadlines?days_ahead=30', $token)->assertOk()->json();
    expect($f24['data'])->toBe([])->and($f24['meta']['total_payable'])->toBe('0.00');

    $templates = publicCall('GET', '/api/v1/public/templates?channel=email', $token)->assertOk()->json('data');
    expect(collect($templates)->pluck('code')->all())->toBe(['invoice.sent']);
});

test('the public API is rate limited like any API key request', function (): void {
    config(['api_keys.rate_limit_per_minute' => 1]);
    $token = publicKeyFor($this->tenant, ['clients:read']);

    publicCall('GET', '/api/v1/public/clients', $token)->assertOk()->assertHeader('X-RateLimit-Remaining', '0');
    publicCall('GET', '/api/v1/public/clients', $token)->assertStatus(429);
});

test('keys are created with resource scopes through the management API, and unknown scopes are refused', function (): void {
    actingAsMember($this->tenant);

    $created = $this->postJson('/api/v1/integrations/api-keys', ['name' => 'ERP', 'scopes' => ['invoices:read', 'invoices:write', 'f24:read']])->assertCreated()->json('data');
    expect($created['scopes'])->toBe(['invoices:read', 'invoices:write', 'f24:read']);

    publicCall('GET', '/api/v1/public/invoices', $created['token'])->assertOk();
    publicCall('GET', '/api/v1/public/clients', $created['token'])->assertForbidden();

    $this->postJson('/api/v1/integrations/api-keys', ['name' => 'Bad', 'scopes' => ['invoices:delete']])->assertUnprocessable();
    $this->postJson('/api/v1/integrations/api-keys', ['name' => 'Bad', 'scopes' => ['payroll:read']])->assertUnprocessable();
});

test('resource scopes resolve to the module that bounds them', function (): void {
    expect(ApiKeyScope::resolve('invoices:write'))->toBe(['module' => 'invoicing', 'access' => 'write'])
        ->and(ApiKeyScope::resolve('reporting.read'))->toBe(['module' => 'reporting', 'access' => 'read'])
        ->and(ApiKeyScope::resolve('invoices:admin'))->toBeNull()
        ->and(ApiKeyScope::resolve('unknown:read'))->toBeNull()
        ->and(ApiKeyScope::resolve('nonsense'))->toBeNull();
});
