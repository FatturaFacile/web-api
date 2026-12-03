<?php

declare(strict_types=1);

use App\Contracts\Security\HostResolver;
use App\Models\Contact;
use App\Models\Invoice;
use App\Models\InvoiceItem;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Intrastat\Models\IntrastatDeclaration;
use Modules\Intrastat\Models\IntrastatTransmission;
use Modules\Intrastat\Transmission\AdmHttpsTransmissionChannel;
use Modules\Intrastat\Transmission\AdmSftpTransmissionChannel;
use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;
use Modules\Intrastat\Transmission\SandboxTransmissionChannel;
use Modules\Intrastat\Transmission\TransmissionChannelManager;
use Tests\Support\StaticHostResolver;

uses(RefreshDatabase::class);

const ITX = '/api/v1/intrastat/declarations';

function itxMember(Tenant $tenant, string $role = 'accountant'): User
{
    $user = User::create(['name' => ucfirst($role), 'email' => Str::random(10).'@example.it', 'password' => bcrypt('secret123'), 'locale' => 'it']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function itxActAs(User $user, Tenant $tenant): void
{
    Sanctum::actingAs($user);
    test()->flushHeaders();
    app(TenantContext::class)->clear();
    test()->withHeader('X-Tenant-Id', $tenant->id);
}

/**
 * A validated monthly sales list of April 2027 with one goods row.
 *
 * @return array<string, mixed>
 */
function itxValidatedList(Tenant $tenant, User $user): array
{
    $widget = Product::create(['tenant_id' => $tenant->id, 'sku' => 'widget', 'name' => 'Widget', 'track_inventory' => false]);
    itxActAs($user, $tenant);
    test()->putJson("/api/v1/intrastat/product-profiles/{$widget->id}", ['supply_kind' => 'goods', 'cn8_code' => '84212100', 'net_mass_kg' => 2.5, 'origin_country_code' => 'IT', 'origin_province_code' => 'MI'])->assertOk();
    app(TenantContext::class)->clear();

    $german = Contact::create(['tenant_id' => $tenant->id, 'type' => 'customer', 'company_name' => 'Kunde GmbH', 'country' => 'DE', 'vat_number' => 'DE 123456789']);
    $invoice = Invoice::create([
        'tenant_id' => $tenant->id, 'contact_id' => $german->id, 'invoice_type' => 'standard', 'invoice_number' => 'T-1', 'date' => '2027-04-03', 'currency' => 'EUR',
        'total_net' => 1000, 'total_tax' => 0, 'total_gross' => 1000, 'payment_status' => 'unpaid', 'jurisdiction' => 'IT',
    ]);
    InvoiceItem::create(['invoice_id' => $invoice->id, 'product_id' => $widget->id, 'description' => 'Widget', 'quantity' => 10, 'unit_price' => 100, 'tax_rate' => 0, 'discount_percentage' => 0, 'line_total' => 1000]);
    DB::table('invoices')->where('id', $invoice->id)->update(['status' => 'posted']);

    itxActAs($user, $tenant);
    $declaration = test()->postJson('/api/v1/intrastat/declarations/generate', [
        'flow' => 'sales', 'year' => 2027, 'periodicity' => 'M', 'period' => 4, 'includes_statistical_data' => true, 'defaults' => ['transaction_nature_a' => '1'],
    ])->assertCreated()->json('data');
    test()->postJson(ITX."/{$declaration['id']}/validate")->assertOk();

    return $declaration;
}

/**
 * @return array<string, mixed>
 */
function itxHeader(array $overrides = []): array
{
    return $overrides + ['file_channel' => 'entratel', 'customs_section_code' => '123456'];
}

beforeEach(function (): void {
    $this->travelTo('2027-05-12 09:00:00');
    app()->instance(HostResolver::class, new StaticHostResolver);
    $this->tenant = Tenant::create(['name' => 'Meccanica Rossi', 'legal_name' => 'Meccanica Rossi Srl', 'vat_number' => 'IT12345678903', 'country' => 'IT', 'default_currency' => 'EUR']);
    $this->accountant = itxMember($this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('the sandbox channel accepts the file, records the attempt and submits the list with a test protocol', function (): void {
    $declaration = itxValidatedList($this->tenant, $this->accountant);

    $this->postJson(ITX."/{$declaration['id']}/transmit", [])->assertUnprocessable();
    $attempt = $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertCreated()->json('data');

    expect($attempt)->toMatchArray(['channel' => 'sandbox', 'status' => 'sent', 'file_name' => 'ZENT0512.I01'])
        ->and($attempt['protocol_number'])->toStartWith('SBX')->and(strlen($attempt['protocol_number']))->toBeLessThanOrEqual(30)
        ->and($attempt['content_sha256'])->toMatch('/^[0-9a-f]{64}$/');

    $stored = IntrastatDeclaration::query()->findOrFail($declaration['id']);
    expect($stored->status->value)->toBe('submitted')->and($stored->protocol_number)->toBe($attempt['protocol_number']);
    expect($this->getJson(ITX."/{$declaration['id']}/transmissions")->assertOk()->json('data'))->toHaveCount(1);

    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertUnprocessable();
});

test('a list that is not validated is not transmitted', function (): void {
    $declaration = itxValidatedList($this->tenant, $this->accountant);
    DB::table('intrastat_declarations')->where('id', $declaration['id'])->update(['status' => 'draft', 'validated_at' => null]);

    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertUnprocessable()->assertJsonPath('detail', 'Only a validated list can be transmitted.');
    expect(IntrastatTransmission::query()->count())->toBe(0);
});

test('the ADM https channel posts the file with the configured authentication and reads the protocol from the answer', function (): void {
    config([
        'intrastat.transmission.default' => 'adm', 'intrastat.transmission.adm.driver' => 'https',
        'intrastat.transmission.adm.https' => ['url' => 'https://adm.example.test/intrastat', 'auth' => 'bearer', 'token' => 'secret-token', 'protocol_json_key' => 'protocol'],
    ]);
    Http::fake(['adm.example.test/*' => Http::response(['protocol' => 'ADM-2027-0042'], 200)]);
    $declaration = itxValidatedList($this->tenant, $this->accountant);

    $attempt = $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader(['transmission_date' => '2027-05-12']))->assertCreated()->json('data');

    expect($attempt)->toMatchArray(['channel' => 'adm_https', 'status' => 'sent', 'protocol_number' => 'ADM-2027-0042']);
    Http::assertSent(fn ($request): bool => $request->url() === 'https://adm.example.test/intrastat' && $request->hasHeader('Authorization', 'Bearer secret-token')
        && $request->hasHeader('X-File-Name', 'ZENT0512.I01') && str_starts_with($request->body(), 'ZENT') && str_ends_with($request->body(), "\r\n"));
    expect(IntrastatDeclaration::query()->findOrFail($declaration['id'])->status->value)->toBe('submitted');
});

test('an ADM failure, an unconfirmed answer or a missing endpoint is recorded and leaves the list validated', function (): void {
    config(['intrastat.transmission.default' => 'adm', 'intrastat.transmission.adm.driver' => 'https', 'intrastat.transmission.adm.https' => ['url' => 'https://adm.example.test/intrastat', 'auth' => 'none']]);
    $declaration = itxValidatedList($this->tenant, $this->accountant);

    Http::fake(['adm.example.test/*' => Http::response('boom', 500)]);
    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertStatus(502);

    Http::fake(['adm.example.test/*' => Http::response(['ok' => true], 200)]);
    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertStatus(502)->assertJsonPath('detail', 'The ADM service answered without a protocol: the delivery is not confirmed.');

    config(['intrastat.transmission.adm.https.url' => null]);
    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertStatus(502);

    expect(IntrastatTransmission::query()->where('status', 'failed')->count())->toBe(3)
        ->and(IntrastatDeclaration::query()->findOrFail($declaration['id'])->status->value)->toBe('validated');
});

test('the SFTP channel needs its drop configured and the manager resolves every channel', function (): void {
    config(['intrastat.transmission.default' => 'adm', 'intrastat.transmission.adm.driver' => 'sftp', 'intrastat.transmission.adm.sftp' => ['host' => null]]);
    $declaration = itxValidatedList($this->tenant, $this->accountant);

    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertStatus(502);
    expect(IntrastatTransmission::query()->firstOrFail()->channel)->toBe('adm_sftp');

    $manager = app(TransmissionChannelManager::class);
    expect($manager->channel('sandbox'))->toBeInstanceOf(SandboxTransmissionChannel::class)->and($manager->channel('adm'))->toBeInstanceOf(AdmSftpTransmissionChannel::class);
    config(['intrastat.transmission.adm.driver' => 'https']);
    expect($manager->channel('adm'))->toBeInstanceOf(AdmHttpsTransmissionChannel::class);
    expect(fn () => $manager->channel('carrier-pigeon'))->toThrow(IntrastatTransmissionException::class);
    config(['intrastat.transmission.adm.driver' => 'ftp']);
    expect(fn () => $manager->channel('adm'))->toThrow(IntrastatTransmissionException::class);
    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader(['transmission_channel' => 'bogus']))->assertUnprocessable();
});

test('the sandbox refuses a file that is not ASCII with CR LF records', function (): void {
    $sandbox = new SandboxTransmissionChannel;

    expect($sandbox->transmit('F.I01', "ZENT\r\nEUROX\r\n")->protocolNumber)->toStartWith('SBX');
    expect(fn () => $sandbox->transmit('F.I01', "ZENT\nEUROX\n"))->toThrow(IntrastatTransmissionException::class);
    expect(fn () => $sandbox->transmit('F.I01', "caff\u{00E8}\r\n"))->toThrow(IntrastatTransmissionException::class);
    expect(fn () => $sandbox->transmit('F.I01', ''))->toThrow(IntrastatTransmissionException::class);
});

test('another company cannot transmit or list the transmissions of this list', function (): void {
    $declaration = itxValidatedList($this->tenant, $this->accountant);
    $other = Tenant::create(['name' => 'Altra Srl', 'legal_name' => 'Altra Srl', 'vat_number' => 'IT01234567897', 'country' => 'IT', 'default_currency' => 'EUR']);
    itxActAs(itxMember($other), $other);

    $this->postJson(ITX."/{$declaration['id']}/transmit", itxHeader())->assertNotFound();
    $this->getJson(ITX."/{$declaration['id']}/transmissions")->assertNotFound();
    expect(IntrastatTransmission::query()->withoutGlobalScopes()->count())->toBe(0);
});
