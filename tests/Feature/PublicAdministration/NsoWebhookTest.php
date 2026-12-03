<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\PublicAdministration\Models\NsoOrder;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    // The access point of PEPPOL signs its call: nobody is signed in.
    paxSetUp($this, signIn: false);
    config(['public_administration.nso.webhook_secret' => 'whsec_test_secret']);
    paxProduct('SKU-A');
    $this->asl = paxContact($this->tenant, ['nso_endpoint_id' => '0201:UFABCD', 'is_public_administration' => true, 'is_healthcare_entity' => true]);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * The call of the access point: the raw UBL document with its HMAC SHA-256 signature.
 *
 * @param  array<string, string>  $headers
 */
function paxWebhook(object $test, string $tenantId, string $xml, ?string $signature = null, array $headers = []): TestResponse
{
    $signature ??= hash_hmac('sha256', $xml, 'whsec_test_secret');
    $server = ['CONTENT_TYPE' => 'application/xml', 'HTTP_ACCEPT' => 'application/json'];

    if ($signature !== '') {
        $server['HTTP_X_NSO_SIGNATURE'] = $signature;
    }

    foreach ($headers as $name => $value) {
        $server['HTTP_'.strtoupper(str_replace('-', '_', $name))] = $value;
    }

    return $test->call('POST', "/api/v1/webhooks/nso/orders/{$tenantId}", [], [], [], $server, $xml);
}

it('stores the order of a signed call in the company of the URL and matches it', function (): void {
    $xml = paxOrderXml(['cig' => PAX_CIG]);

    paxWebhook($this, $this->tenant->id, $xml)
        ->assertCreated()
        ->assertJsonPath('success', true)
        ->assertJsonPath('message', 'NSO document received')
        ->assertJsonPath('data.status', 'received');

    $order = NsoOrder::withoutGlobalScopes()->where('order_id', 'ORD-9001')->firstOrFail();

    expect($order->tenant_id)->toBe($this->tenant->id)
        ->and($order->received_via)->toBe('webhook')
        ->and($order->contact_id)->toBe($this->asl->id)
        ->and($order->match_status)->toBe('matched')
        ->and($order->sales_order_id)->not->toBeNull()
        ->and($order->xml_content)->toBe($xml);
});

it('answers a call that is received again with the order already stored', function (): void {
    $xml = paxOrderXml();

    $first = paxWebhook($this, $this->tenant->id, $xml)->assertCreated();
    $second = paxWebhook($this, $this->tenant->id, $xml)->assertCreated();

    expect($second->json('data.id'))->toBe($first->json('data.id'))
        ->and(NsoOrder::withoutGlobalScopes()->count())->toBe(1);
});

it('accepts the signature in upper case hexadecimal', function (): void {
    $xml = paxOrderXml();

    paxWebhook($this, $this->tenant->id, $xml, strtoupper(hash_hmac('sha256', $xml, 'whsec_test_secret')))->assertCreated();
});

it('refuses a call without a signature or with a wrong one', function (?string $signature): void {
    $xml = paxOrderXml();

    paxWebhook($this, $this->tenant->id, $xml, $signature)->assertForbidden();

    expect(NsoOrder::withoutGlobalScopes()->count())->toBe(0);
})->with([
    'no signature' => [''],
    'signature of another secret' => [hash_hmac('sha256', 'x', 'another-secret')],
    'signature of another body' => [hash_hmac('sha256', 'another body', 'whsec_test_secret')],
    'not a signature' => ['signature'],
]);

it('refuses a call whose body was changed after it was signed', function (): void {
    $xml = paxOrderXml();
    $signature = hash_hmac('sha256', $xml, 'whsec_test_secret');

    paxWebhook($this, $this->tenant->id, str_replace('ORD-9001', 'ORD-9999', $xml), $signature)->assertForbidden();

    expect(NsoOrder::withoutGlobalScopes()->count())->toBe(0);
});

it('refuses every call while no secret is configured, whatever the signature', function (?string $secret): void {
    config(['public_administration.nso.webhook_secret' => $secret]);
    $xml = paxOrderXml();

    paxWebhook($this, $this->tenant->id, $xml, hash_hmac('sha256', $xml, 'whsec_test_secret'))->assertForbidden();
    paxWebhook($this, $this->tenant->id, $xml, 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855')->assertForbidden();

    expect(NsoOrder::withoutGlobalScopes()->count())->toBe(0);
})->with([[null], ['']]);

it('answers 404 for a company that does not exist, once the signature is right', function (): void {
    paxWebhook($this, (string) Str::uuid(), paxOrderXml())->assertNotFound();
});

it('does not route a call whose company is not a UUID', function (): void {
    paxWebhook($this, 'not-a-uuid', paxOrderXml())->assertNotFound();
});

it('answers a document that cannot be read with the localized message', function (): void {
    $response = paxWebhook($this, $this->tenant->id, 'not xml')->assertUnprocessable()->assertJsonValidationErrors('nso');

    expect($response->json('errors.nso.0'))->toBe('The file is not valid XML.')
        ->and(NsoOrder::withoutGlobalScopes()->count())->toBe(0);
});

it('refuses a document addressed to another company than the one of the URL', function (): void {
    $other = paxTenant('Verdi Srl', '01234567897');

    $response = paxWebhook($this, $other->id, paxOrderXml())->assertUnprocessable()->assertJsonValidationErrors('nso');

    expect($response->json('errors.nso.0'))->toBe('The order is addressed to another supplier (VAT 00811720580).')
        ->and(NsoOrder::withoutGlobalScopes()->count())->toBe(0);
});

it('keeps the order of each company in its own company when the same number arrives for both', function (): void {
    $other = paxTenant('Verdi Srl', '01234567897');

    paxWebhook($this, $this->tenant->id, paxOrderXml())->assertCreated();
    paxWebhook($this, $other->id, paxOrderXml(['supplier_vat' => 'IT01234567897']))->assertCreated();

    $orders = NsoOrder::withoutGlobalScopes()->where('order_id', 'ORD-9001')->get();

    expect($orders)->toHaveCount(2)
        ->and($orders->pluck('tenant_id')->sort()->values()->all())->toBe(collect([$this->tenant->id, $other->id])->sort()->values()->all())
        ->and($orders->firstWhere('tenant_id', $other->id)?->contact_id)->toBeNull()
        ->and($orders->firstWhere('tenant_id', $this->tenant->id)?->contact_id)->toBe($this->asl->id);
});

it('does not leave the company of the call in the context of the process', function (): void {
    $other = paxTenant('Verdi Srl', '01234567897');

    paxWebhook($this, $other->id, paxOrderXml(['supplier_vat' => 'IT01234567897']))->assertCreated();

    expect(app(TenantContext::class)->getTenantId())->toBe($this->tenant->id);
});
