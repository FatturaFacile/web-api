<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\LazilyRefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\FiscalRetail\Models\DailyCorrispettivo;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;
use Modules\ItalianVat\Models\AnnualVatReconciliation;
use Modules\ItalianVat\Models\VatRegisterEntry;
use Modules\ItalianVat\Services\VatRegisterBridgeService;

uses(LazilyRefreshDatabase::class);

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @return array{0: Tenant, 1: User}
 */
function bridgeTenant(): array
{
    $tenant = Tenant::factory()->create(['vat_number' => 'IT00743110157', 'fiscal_code' => '00743110157']);
    $user = User::factory()->create();
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => 'accountant', 'permissions' => json_encode([])]);
    Sanctum::actingAs($user);
    test()->withHeader('X-Tenant-Id', (string) $tenant->id);
    app(TenantContext::class)->setTenant($tenant);

    return [$tenant, $user];
}

/**
 * @param  list<array{net: string, rate: int, natura?: string}>  $lines
 */
function bridgeSalesInvoice(Tenant $tenant, array $lines, string $date = '2026-03-10', string $type = 'standard'): SalesInvoice
{
    $contact = Contact::create(['tenant_id' => $tenant->id, 'company_name' => 'Cliente Srl', 'country' => 'IT', 'vat_number' => '01234567897']);
    $invoice = SalesInvoice::factory()->create([
        'tenant_id' => $tenant->id, 'contact_id' => $contact->id, 'invoice_number' => 'FT-'.Str::upper(Str::random(5)),
        'status' => 'posted', 'date' => $date, 'invoice_type' => $type, 'jurisdiction' => 'IT',
    ]);

    foreach ($lines as $line) {
        SalesInvoiceItem::create([
            'tenant_id' => $tenant->id, 'invoice_id' => $invoice->id, 'description' => 'Riga', 'quantity' => 1,
            'unit_price' => $line['net'], 'tax_rate' => $line['rate'], 'line_total' => $line['net'], 'natura' => $line['natura'] ?? null,
        ]);
    }

    return $invoice;
}

it('records a sales invoice per VAT rate and nature, once', function (): void {
    [$tenant] = bridgeTenant();
    $invoice = bridgeSalesInvoice($tenant, [
        ['net' => '100.00', 'rate' => 22],
        ['net' => '50.00', 'rate' => 22],
        ['net' => '200.00', 'rate' => 0, 'natura' => 'N3.1'],
    ]);
    $bridge = app(VatRegisterBridgeService::class);

    $first = $bridge->recordSalesInvoice((string) $tenant->id, (string) $invoice->id);
    $second = $bridge->recordSalesInvoice((string) $tenant->id, (string) $invoice->id);

    $entries = VatRegisterEntry::withoutGlobalScopes()->where('tenant_id', $tenant->id)->where('source_id', $invoice->id)->orderBy('vat_rate')->get();

    expect($first['recorded'])->toBe(2)
        ->and($second['recorded'])->toBe(0)
        ->and($second['existing'])->toBe(2)
        ->and($entries)->toHaveCount(2)
        ->and($entries[0]->vat_nature)->toBe('N3.1')
        ->and((string) $entries[0]->taxable_amount)->toBe('200.00')
        ->and((string) $entries[1]->taxable_amount)->toBe('150.00')
        ->and((string) $entries[1]->vat_amount)->toBe('33.00')
        ->and($entries[1]->register_type)->toBe('sales');
});

it('never invents the nature of a zero-rate line: the group is reported and left out', function (): void {
    [$tenant] = bridgeTenant();
    $invoice = bridgeSalesInvoice($tenant, [['net' => '80.00', 'rate' => 0]]);

    $result = app(VatRegisterBridgeService::class)->recordSalesInvoice((string) $tenant->id, (string) $invoice->id);

    expect($result['recorded'])->toBe(0)
        ->and($result['skipped'][0]['code'])->toBe('vat_nature_required')
        ->and(VatRegisterEntry::withoutGlobalScopes()->where('source_id', $invoice->id)->count())->toBe(0);
});

it('records a credit note with negative amounts and skips the invoices of another tenant', function (): void {
    [$tenant] = bridgeTenant();
    $note = bridgeSalesInvoice($tenant, [['net' => '100.00', 'rate' => 22]], '2026-04-01', 'credit_note');
    $bridge = app(VatRegisterBridgeService::class);

    $bridge->recordSalesInvoice((string) $tenant->id, (string) $note->id);
    $entry = VatRegisterEntry::withoutGlobalScopes()->where('source_id', $note->id)->firstOrFail();

    expect((string) $entry->taxable_amount)->toBe('-100.00')
        ->and($entry->document_kind)->toBe('credit_note');

    $other = Tenant::factory()->create();

    expect($bridge->recordSalesInvoice((string) $other->id, (string) $note->id))->toBe(['recorded' => 0, 'existing' => 0, 'skipped' => []]);
});

it('records the closed days of corrispettivi in the receipts register, once', function (): void {
    [$tenant] = bridgeTenant();
    DailyCorrispettivo::factory()->create(['tenant_id' => $tenant->id, 'business_date' => '2026-11-05']);
    DailyCorrispettivo::factory()->create(['tenant_id' => $tenant->id, 'business_date' => '2026-12-20']);

    $this->postJson('/api/v1/italian-vat/register-bridge/corrispettivi', ['from' => '2026-11-01', 'to' => '2026-11-30'])
        ->assertOk()
        ->assertJsonPath('data.recorded', 1);

    $this->postJson('/api/v1/italian-vat/register-bridge/corrispettivi', ['from' => '2026-11-01', 'to' => '2026-11-30'])
        ->assertOk()
        ->assertJsonPath('data.recorded', 0)
        ->assertJsonPath('data.existing', 1);

    $entry = VatRegisterEntry::withoutGlobalScopes()->where('tenant_id', $tenant->id)->firstOrFail();

    expect($entry->register_type)->toBe('receipts')
        ->and((string) $entry->taxable_amount)->toBe('1229.51');

    $this->postJson('/api/v1/italian-vat/register-bridge/corrispettivi', ['from' => '2026-12-01', 'to' => '2026-11-01'])->assertUnprocessable();
});

it('exports the annual VAT summary as XML, PDF-ready JSON and refuses a year not calculated', function (): void {
    [$tenant] = bridgeTenant();

    $this->getJson('/api/v1/italian-vat/annual-vat/2026/export')->assertNotFound();

    AnnualVatReconciliation::create([
        'tenant_id' => $tenant->id, 'year' => 2026, 'status' => 'draft', 'periods' => [['month' => 1, 'vat_due' => '10.00']],
        'total_output_vat' => '500.00', 'total_input_vat' => '200.00', 'annual_debit' => '300.00', 'is_reconciled' => true,
    ]);
    $invoice = bridgeSalesInvoice($tenant, [['net' => '1000.00', 'rate' => 22]]);
    app(VatRegisterBridgeService::class)->recordSalesInvoice((string) $tenant->id, (string) $invoice->id);

    $xml = $this->get('/api/v1/italian-vat/annual-vat/2026/export');
    $xml->assertOk();
    expect($xml->headers->get('Content-Type'))->toContain('application/xml')
        ->and($xml->headers->get('Content-Disposition'))->toContain('riepilogo-iva-annuale-2026.xml');

    $dom = new DOMDocument;
    $dom->loadXML($xml->getContent());
    $xpath = new DOMXPath($dom);

    expect($xpath->evaluate('string(/RiepilogoDichiarazioneIvaAnnuale/@anno)'))->toBe('2026')
        ->and($xpath->evaluate('string(//Contribuente/PartitaIVA)'))->toBe('IT00743110157')
        ->and($xpath->evaluate('string(//RegistroVendite/Totali/Imponibile)'))->toBe('1000.00')
        ->and($xpath->evaluate('string(//RegistroVendite/Totali/Imposta)'))->toBe('220.00')
        ->and($xpath->evaluate('string(//Risultato/DebitoAnnuale)'))->toBe('300.00');

    $this->getJson('/api/v1/italian-vat/annual-vat/2026/export?format=json')
        ->assertOk()
        ->assertJsonPath('data.year', 2026)
        ->assertJsonPath('data.registers.sales.totals.taxable', '1000.00');

    $this->getJson('/api/v1/italian-vat/annual-vat/2026/export?format=csv')->assertUnprocessable();
});

it('keeps another tenant out of the annual summary', function (): void {
    [$tenant] = bridgeTenant();
    $other = Tenant::factory()->create();
    AnnualVatReconciliation::create(['tenant_id' => $other->id, 'year' => 2026, 'status' => 'draft', 'periods' => []]);

    $this->getJson('/api/v1/italian-vat/annual-vat/2026/export')->assertNotFound();
    expect(CarbonImmutable::parse('2026-01-01')->year)->toBe(2026);
});
