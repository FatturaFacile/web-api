<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use App\Models\Contact;
use App\Models\Invoice;
use App\Models\InvoiceItem;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\CustomsAndPemOriginSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Customs\Models\CustomsOriginCertificate;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->seed(CustomsAndPemOriginSeeder::class);
    $this->travelTo('2028-12-10 10:00:00');
    $this->tenant = customsTenant('CH');
    $this->user = customsMember($this->tenant);
    customsSettings($this->tenant);
    customsApi($this->user, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * A cross-border invoice of the active company; each line is [description, origin type, tariff code, country of origin, amount].
 *
 * @param  list<array{0: string, 1: string|null, 2: string|null, 3: string|null, 4: float}>|null  $lines
 */
function ocInvoice(Tenant $tenant, string $importerCountry = 'IT', ?array $lines = null): Invoice
{
    $contact = customsContact($tenant, 'Importatrice SRL', $importerCountry);
    $invoice = Invoice::create([
        'tenant_id' => $tenant->id,
        'contact_id' => $contact->id,
        'invoice_number' => 'INV-'.Str::upper(Str::random(6)),
        'date' => '2028-12-01',
        'currency' => 'CHF',
    ]);

    foreach ($lines ?? [['Orologio da polso', 'preferential', '9101.2100', 'CH', 1200.0], ['Cinturino', 'preferential', '9113.9000', 'CH', 80.0], ['Imballo', 'non_preferential', null, null, 20.0]] as [$description, $origin, $hs, $country, $amount]) {
        InvoiceItem::create([
            'invoice_id' => $invoice->id,
            'description' => $description,
            'quantity' => 2,
            'unit_price' => $amount / 2,
            'line_total' => $amount,
            'origin_type' => $origin,
            'taric_code' => $hs,
            'country_of_origin' => $country,
        ]);
    }

    return $invoice->fresh();
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ocPayload(Invoice $invoice, array $overrides = []): array
{
    return ['invoice_id' => $invoice->id, 'certificate_type' => 'eur1', 'issuing_authority' => 'Ufficio doganale di Chiasso', 'issuing_place' => 'Chiasso', ...$overrides];
}

function ocHtmlPdf(): void
{
    app()->instance(PdfGenerator::class, new class implements PdfGenerator
    {
        public function render(string $view, array $data = []): string
        {
            return view($view, $data)->render();
        }
    });
}

it('lists what can be issued for an invoice', function (): void {
    $invoice = ocInvoice($this->tenant);

    $this->getJson('/api/v1/customs/origin-certificates/eligibility?invoice_id='.$invoice->id)->assertOk()
        ->assertJsonPath('data.allowed_types', ['eur1', 'eur_med'])
        ->assertJsonPath('data.evaluation.free_trade_agreement_code', 'CH-EU-1972')
        ->assertJsonPath('data.missing_hs_codes', 0)
        ->assertJsonCount(2, 'data.lines')
        ->assertJsonPath('data.lines.0.hs_code', '9101.2100')
        ->assertJsonPath('data.lines.0.origin_criterion', 'P');
});

it('issues an EUR.1 from an invoice with the parties, the validity and the goods lines', function (): void {
    $invoice = ocInvoice($this->tenant);

    $response = $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice, ['transport_details' => 'Camion TI-12345', 'remarks' => 'Spedizione parziale']))->assertCreated();

    $response->assertJsonPath('data.certificate_number', 'EUR1-2028-00001')
        ->assertJsonPath('data.status', 'issued')
        ->assertJsonPath('data.is_expired', false)
        ->assertJsonPath('data.agreement_code', 'CH-EU-1972')
        ->assertJsonPath('data.exporter_country', 'CH')
        ->assertJsonPath('data.exporter_identifier', 'CHE123456789')
        ->assertJsonPath('data.consignee_name', 'Importatrice SRL')
        ->assertJsonPath('data.consignee_country', 'IT')
        ->assertJsonPath('data.origin_country', 'CH')
        ->assertJsonPath('data.destination_country', 'IT')
        ->assertJsonPath('data.invoice_number', $invoice->invoice_number)
        ->assertJsonPath('data.issued_on', '2028-12-10')
        ->assertJsonPath('data.valid_until', '2029-04-10')
        ->assertJsonPath('data.transport_details', 'Camion TI-12345')
        ->assertJsonCount(2, 'data.lines')
        ->assertJsonPath('data.lines.0.hs_code', '9101.2100')
        ->assertJsonPath('data.lines.0.origin_criterion', 'P')
        ->assertJsonPath('data.lines.0.quantity', '2.0000')
        ->assertJsonPath('data.lines.0.value', '1200.00')
        ->assertJsonPath('data.lines.1.line_number', 2);
    expect($response->json('data.consignee_address'))->toContain('Lugano');
});

it('numbers certificates per type and year and lets the caller choose a unique number', function (): void {
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant)))->assertCreated()->assertJsonPath('data.certificate_number', 'EUR1-2028-00001');
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant)))->assertCreated()->assertJsonPath('data.certificate_number', 'EUR1-2028-00002');
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant), ['certificate_type' => 'eur_med']))->assertCreated()->assertJsonPath('data.certificate_number', 'EURMED-2028-00001');
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant), ['certificate_number' => 'FORM-77']))->assertCreated()->assertJsonPath('data.certificate_number', 'FORM-77');
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant), ['certificate_number' => 'FORM-77']))->assertUnprocessable()->assertJsonValidationErrors('certificate_number');
});

it('refuses a certificate type the agreement does not provide', function (): void {
    $invoice = ocInvoice($this->tenant, 'GB');

    $this->getJson('/api/v1/customs/origin-certificates/eligibility?invoice_id='.$invoice->id)->assertOk()->assertJsonPath('data.allowed_types', ['eur1']);
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice, ['certificate_type' => 'eur_med']))->assertUnprocessable()->assertSee('does not provide the EUR_MED');
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice, ['certificate_type' => 'atr']))->assertUnprocessable();
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertCreated()->assertJsonPath('data.agreement_code', 'CH-UK-FTA');
});

it('refuses an invoice that no agreement covers', function (): void {
    $invoice = ocInvoice($this->tenant, 'US');

    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertUnprocessable()->assertSee('No free trade agreement covers');
});

it('issues an A.TR for Turkey through the customs union', function (): void {
    $invoice = ocInvoice($this->tenant, 'TR');

    $this->getJson('/api/v1/customs/origin-certificates/eligibility?invoice_id='.$invoice->id)->assertOk()->assertJsonPath('data.allowed_types', ['atr']);
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice, ['certificate_type' => 'atr']))->assertCreated()
        ->assertJsonPath('data.certificate_number', 'ATR-2028-00001')
        ->assertJsonPath('data.destination_country', 'TR')
        ->assertJsonPath('data.agreement_code', null);
});

it('refuses an invoice without preferential lines or with a line that has no tariff code', function (): void {
    $plain = ocInvoice($this->tenant, 'IT', [['Merce', 'non_preferential', '9101.2100', 'CH', 100.0]]);
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($plain))->assertUnprocessable()->assertSee('no line marked as preferential');

    $incomplete = ocInvoice($this->tenant, 'IT', [['Orologio senza voce', 'preferential', null, 'CH', 100.0]]);
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($incomplete))->assertUnprocessable()->assertSee('tariff code is missing');
});

it('takes the tariff code, criterion and weight of a line from the payload', function (): void {
    $invoice = ocInvoice($this->tenant, 'IT', [['Orologio senza voce', 'preferential', null, 'DE', 100.0]]);
    $item = $invoice->items->first();

    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice, ['lines' => [[
        'invoice_item_id' => $item->id, 'hs_code' => '9102 21 00', 'origin_criterion' => 'W', 'origin_criterion_detail' => 'CTH', 'gross_weight_kg' => '1.250',
    ]]]))->assertCreated()
        ->assertJsonPath('data.lines.0.hs_code', '91022100')
        ->assertJsonPath('data.lines.0.origin_criterion', 'W')
        ->assertJsonPath('data.lines.0.origin_criterion_detail', 'CTH')
        ->assertJsonPath('data.lines.0.gross_weight_kg', '1.250');

    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant), ['lines' => [['invoice_item_id' => (string) Str::uuid(), 'origin_criterion' => 'Z']]]))
        ->assertUnprocessable()->assertJsonValidationErrors('lines.0.origin_criterion');
});

it('defaults to processed (W) when the goods do not originate in the exporter country', function (): void {
    $invoice = ocInvoice($this->tenant, 'IT', [['Movimento importato', 'preferential', '9108.1100', 'JP', 100.0]]);

    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertCreated()->assertJsonPath('data.lines.0.origin_criterion', 'W');
});

it('refuses a second valid certificate of the same type for an invoice', function (): void {
    $invoice = ocInvoice($this->tenant);

    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertCreated();
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertUnprocessable()->assertSee('already has a valid');
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice, ['certificate_type' => 'eur_med']))->assertCreated();
});

it('links the certificate to a declaration of the company', function (): void {
    $declaration = customsDeclaration($this->tenant, $this->user);
    $invoice = ocInvoice($this->tenant);

    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice, ['declaration_id' => $declaration->id]))->assertCreated()->assertJsonPath('data.declaration_id', $declaration->id);
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant), ['declaration_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonValidationErrors('declaration_id');
});

it('cancels a valid certificate once and lets the invoice have another one afterwards', function (): void {
    $invoice = ocInvoice($this->tenant);
    $id = $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->json('data.id');

    $this->postJson("/api/v1/customs/origin-certificates/{$id}/cancel", [])->assertUnprocessable()->assertJsonValidationErrors('reason');
    $this->postJson("/api/v1/customs/origin-certificates/{$id}/cancel", ['reason' => 'Goods not exported'])->assertOk()
        ->assertJsonPath('data.status', 'cancelled')
        ->assertJsonPath('data.cancellation_reason', 'Goods not exported')
        ->assertJsonPath('data.is_expired', false);
    $this->postJson("/api/v1/customs/origin-certificates/{$id}/cancel", ['reason' => 'again'])->assertUnprocessable()->assertSee('only a valid certificate');
    $this->postJson("/api/v1/customs/origin-certificates/{$id}/replace", ['reason' => 'late'])->assertUnprocessable();
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertCreated()->assertJsonPath('data.certificate_number', 'EUR1-2028-00002');
});

it('replaces a valid certificate with a copy that points back to it', function (): void {
    $invoice = ocInvoice($this->tenant);
    $old = $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->json('data');

    $new = $this->postJson("/api/v1/customs/origin-certificates/{$old['id']}/replace", ['reason' => 'Lost original', 'issued_on' => '2028-12-20', 'remarks' => 'Duplicate'])->assertCreated();

    $new->assertJsonPath('data.certificate_number', 'EUR1-2028-00002')
        ->assertJsonPath('data.status', 'issued')
        ->assertJsonPath('data.replaces_id', $old['id'])
        ->assertJsonPath('data.remarks', 'Duplicate')
        ->assertJsonPath('data.issued_on', '2028-12-20')
        ->assertJsonPath('data.valid_until', '2029-04-20')
        ->assertJsonPath('data.issuing_authority', 'Ufficio doganale di Chiasso')
        ->assertJsonCount(2, 'data.lines');
    $this->getJson("/api/v1/customs/origin-certificates/{$old['id']}")->assertOk()
        ->assertJsonPath('data.status', 'replaced')
        ->assertJsonPath('data.replaced_by_id', $new->json('data.id'))
        ->assertJsonPath('data.cancellation_reason', 'Lost original');
    $this->postJson("/api/v1/customs/origin-certificates/{$old['id']}/replace", ['reason' => 'twice'])->assertUnprocessable();
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertUnprocessable()->assertSee('already has a valid');
});

it('marks a certificate as expired after its validity', function (): void {
    $id = $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant)))->json('data.id');

    $this->travelTo('2029-04-10 23:00:00');
    $this->getJson("/api/v1/customs/origin-certificates/{$id}")->assertOk()->assertJsonPath('data.is_expired', false);

    $this->travelTo('2029-04-11 08:00:00');
    $this->getJson("/api/v1/customs/origin-certificates/{$id}")->assertOk()->assertJsonPath('data.is_expired', true)->assertJsonPath('data.status', 'issued');
});

it('lists and filters certificates', function (): void {
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant)))->assertCreated();
    $second = $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant), ['certificate_type' => 'eur_med']))->json('data.id');
    $this->postJson("/api/v1/customs/origin-certificates/{$second}/cancel", ['reason' => 'x'])->assertOk();

    $this->getJson('/api/v1/customs/origin-certificates')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.lines_count', 2);
    $this->getJson('/api/v1/customs/origin-certificates?status=cancelled')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $second);
    $this->getJson('/api/v1/customs/origin-certificates?certificate_type=eur1')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/customs/origin-certificates?search=eurmed')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/customs/origin-certificates?search=importatrice')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/customs/origin-certificates?status=bogus')->assertUnprocessable();
});

it('prints the certificate in the numbered boxes and marks a cancelled one', function (): void {
    ocHtmlPdf();
    $id = $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant), ['transport_details' => 'Camion TI-12345']))->json('data.id');

    $html = $this->get("/api/v1/customs/origin-certificates/{$id}/pdf")->assertOk()->assertHeader('Content-Type', 'application/pdf')->getContent();
    expect($html)->toContain('EUR1-2028-00001')->toContain('Certificato di circolazione EUR.1')->toContain('Movement certificate EUR.1')
        ->toContain('9101.2100')->toContain('Ufficio doganale di Chiasso')->toContain('Camion TI-12345')->toContain('2029-04-10')
        ->not->toContain('ANNULLATO');

    $german = $this->get("/api/v1/customs/origin-certificates/{$id}/pdf?language=it_de")->assertOk()->getContent();
    expect($german)->toContain('Warenverkehrsbescheinigung EUR.1');
    $this->getJson("/api/v1/customs/origin-certificates/{$id}/pdf?language=xx")->assertUnprocessable()->assertJsonValidationErrors('language');

    $this->postJson("/api/v1/customs/origin-certificates/{$id}/cancel", ['reason' => 'x'])->assertOk();
    expect($this->get("/api/v1/customs/origin-certificates/{$id}/pdf")->getContent())->toContain('ANNULLATO')->toContain('CANCELLED');
});

it('prints the certificate that replaces another with its reference', function (): void {
    ocHtmlPdf();
    $old = $this->postJson('/api/v1/customs/origin-certificates', ocPayload(ocInvoice($this->tenant)))->json('data.id');
    $new = $this->postJson("/api/v1/customs/origin-certificates/{$old}/replace", ['reason' => 'Lost'])->json('data.id');

    expect($this->get("/api/v1/customs/origin-certificates/{$new}/pdf")->getContent())->toContain('EUR1-2028-00001');
    expect($this->get("/api/v1/customs/origin-certificates/{$old}/pdf")->getContent())->toContain('SOSTITUITO');
});

it('keeps certificates and invoices inside the company', function (): void {
    $invoice = ocInvoice($this->tenant);
    $id = $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->json('data.id');

    $stranger = customsTenant('CH');
    customsApi(customsMember($stranger), $stranger);
    customsSettings($stranger);

    $this->getJson('/api/v1/customs/origin-certificates')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson("/api/v1/customs/origin-certificates/{$id}")->assertNotFound();
    $this->getJson("/api/v1/customs/origin-certificates/{$id}/pdf")->assertNotFound();
    $this->postJson("/api/v1/customs/origin-certificates/{$id}/cancel", ['reason' => 'x'])->assertNotFound();
    $this->postJson("/api/v1/customs/origin-certificates/{$id}/replace", ['reason' => 'x'])->assertNotFound();
    $this->postJson('/api/v1/customs/origin-certificates', ocPayload($invoice))->assertUnprocessable()->assertJsonValidationErrors('invoice_id');
    $this->getJson('/api/v1/customs/origin-certificates/eligibility?invoice_id='.$invoice->id)->assertUnprocessable()->assertJsonValidationErrors('invoice_id');

    expect(CustomsOriginCertificate::withoutGlobalScopes()->where('tenant_id', $stranger->id)->count())->toBe(0)
        ->and(Contact::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBeGreaterThan(0);
});
