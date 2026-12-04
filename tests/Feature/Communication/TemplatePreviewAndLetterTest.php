<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use App\Models\Contact;
use App\Models\Invoice;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

/**
 * @return array{0: Invoice, 1: Contact}
 */
function previewInvoice(string $tenantId, string $number = 'INV-2027-0042'): array
{
    $contact = Contact::create(['tenant_id' => $tenantId, 'type' => 'customer', 'company_name' => 'Rossi Impianti SA', 'email' => 'rossi@example.com']);
    $invoice = new Invoice(['contact_id' => $contact->id, 'invoice_type' => 'standard', 'invoice_number' => $number, 'date' => '2027-01-15', 'due_date' => '2027-02-15', 'currency' => 'CHF', 'total_net' => 100, 'total_tax' => 8, 'total_gross' => 108, 'total_paid' => 0, 'payment_status' => 'unpaid']);
    $invoice->tenant_id = $tenantId;
    $invoice->save();

    return [$invoice, $contact];
}

beforeEach(function (): void {
    $this->tenant = complianceTenant();
    $this->other = complianceTenant('Beta');
    actingAsMember($this->tenant);
});

test('the placeholder catalogue lists the dynamic placeholders with their description in the request language', function (): void {
    $placeholders = collect($this->getJson('/api/v1/communication/templates/placeholders')->assertOk()->json('data'));

    expect($placeholders->pluck('name')->all())->toContain('client_name', 'invoice_number', 'due_date', 'balance_due')
        ->and($placeholders->firstWhere('name', 'client_name')['description'])->not->toBe('communication_placeholders.client_name');
});

test('a text being typed previews with sample data and reports the placeholders it does not know', function (): void {
    $preview = $this->postJson('/api/v1/communication/templates/live-preview', [
        'subject' => 'Invoice {{ invoice_number }}', 'body' => 'Dear {{ client_name }}, see {{ nonsense }}.',
    ])->assertOk()->json('data');

    expect($preview['subject'])->toBe('Invoice INV-2027-0042')
        ->and($preview['body'])->toBe('Dear Rossi Impianti SA, see {{ nonsense }}.')
        ->and($preview['unresolved'])->toBe(['nonsense'])
        ->and($preview['uses_sample_data'])->toBeTrue();
});

test('the preview takes its values from the invoice chosen', function (): void {
    [$invoice] = previewInvoice($this->tenant->id, 'FT-77');

    $preview = $this->postJson('/api/v1/communication/templates/live-preview', [
        'subject' => 'Reminder {{ invoice_number }}', 'body' => '{{ client_name }} owes {{ balance_due }} {{ currency }} by {{ due_date }}.',
        'document_type' => 'invoice', 'document_id' => $invoice->id,
    ])->assertOk()->json('data');

    expect($preview['subject'])->toBe('Reminder FT-77')
        ->and($preview['body'])->toBe('Rossi Impianti SA owes 108.00 CHF by 2027-02-15.')
        ->and($preview['uses_sample_data'])->toBeFalse();
});

test('explicit variables win over the document and the samples', function (): void {
    [$invoice] = previewInvoice($this->tenant->id);

    $preview = $this->postJson('/api/v1/communication/templates/live-preview', [
        'body' => 'Hello {{ client_name }}', 'document_type' => 'invoice', 'document_id' => $invoice->id, 'variables' => ['client_name' => 'Override'],
    ])->assertOk()->json('data');

    expect($preview['body'])->toBe('Hello Override');
});

test('a saved template is previewed by id and the typed text replaces its saved text', function (): void {
    $id = $this->postJson('/api/v1/communication/templates', ['code' => 'payment.reminder', 'channel' => 'email', 'locale' => 'en', 'subject' => 'Reminder {{ invoice_number }}', 'body' => 'Pay {{ total }}'])->assertCreated()->json('data.id');

    expect($this->postJson('/api/v1/communication/templates/live-preview', ['template_id' => $id])->json('data.body'))->toBe('Pay 1250.00')
        ->and($this->postJson('/api/v1/communication/templates/live-preview', ['template_id' => $id, 'body' => 'New {{ total }}'])->json('data.body'))->toBe('New 1250.00');
});

test('invalid preview input is refused', function (): void {
    $this->postJson('/api/v1/communication/templates/live-preview', [])->assertUnprocessable()->assertJsonValidationErrors(['body']);
    $this->postJson('/api/v1/communication/templates/live-preview', ['body' => 'x {{ Bad }} y'])->assertUnprocessable()->assertJsonValidationErrors(['body']);
    $this->postJson('/api/v1/communication/templates/live-preview', ['body' => 'x', 'document_id' => fake()->uuid()])->assertUnprocessable()->assertJsonValidationErrors(['document_type']);
    $this->postJson('/api/v1/communication/templates/live-preview', ['body' => 'x', 'subject' => "two\nlines"])->assertUnprocessable()->assertJsonValidationErrors(['subject']);
});

test('a tenant cannot preview with the template or the invoice of another tenant', function (): void {
    [$foreignInvoice] = previewInvoice($this->other->id);

    $this->postJson('/api/v1/communication/templates/live-preview', ['body' => 'x', 'document_type' => 'invoice', 'document_id' => $foreignInvoice->id])->assertNotFound();
    $this->postJson('/api/v1/communication/templates/live-preview', ['template_id' => fake()->uuid()])->assertUnprocessable()->assertJsonValidationErrors(['template_id']);
});

test('the letter PDF is rendered on the letterhead with the filled-in text and escaped content', function (): void {
    $captured = [];
    $this->app->instance(PdfGenerator::class, new class($captured) implements PdfGenerator
    {
        public function __construct(private array &$captured) {}

        public function render(string $view, array $data = []): string
        {
            $this->captured = ['view' => $view, 'data' => $data];

            return '%PDF-fake';
        }
    });
    [$invoice] = previewInvoice($this->tenant->id);

    $response = $this->postJson('/api/v1/communication/templates/letter-pdf', [
        'subject' => 'Reminder {{ invoice_number }}', 'body' => "Dear {{ client_name }},\nplease pay.", 'document_type' => 'invoice', 'document_id' => $invoice->id,
    ])->assertOk();

    expect($response->headers->get('Content-Type'))->toBe('application/pdf')
        ->and($response->getContent())->toBe('%PDF-fake')
        ->and($captured['view'])->toBe('documents.letter')
        ->and($captured['data']['subject'])->toBe('Reminder INV-2027-0042')
        ->and($captured['data']['recipient_name'])->toBe('Rossi Impianti SA');
});

test('the letter view prints the body escaped', function (): void {
    $html = view('documents.letter', [
        'tenant' => null, 'tenant_address_lines' => [], 'branding' => [], 'date' => '2027-03-20', 'recipient_name' => null, 'subject' => null, 'body' => "<script>alert(1)</script>\nsecond",
    ])->render();

    expect($html)->not->toContain('<script>')->and($html)->toContain('&lt;script&gt;')->and($html)->toContain('<br />');
});
