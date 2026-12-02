<?php

declare(strict_types=1);

use App\Actions\Sdi\SendInvoiceToSdi;
use App\Models\Invoice;
use App\Models\InvoiceSdiMetadata;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\PublicAdministration\Application\Services\PaInvoiceGuard;
use Modules\PublicAdministration\Domain\ValueObjects\PaIssue;
use Modules\PublicAdministration\Models\IpaOffice;
use Modules\SDI\Services\SdiPreflight;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    paxSetUp($this);
    $this->pa = paxContact($this->tenant, ['is_public_administration' => true]);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An invoice to the public administration that passes every rule: a verified office, the CIG and CUP on the header and the split payment.
 *
 * @param  array<string, mixed>  $attributes
 * @param  list<array<string, mixed>>|null  $items
 */
function paxValidInvoice(array $attributes = [], ?array $items = null, bool $office = true): Invoice
{
    if ($office && ! IpaOffice::query()->where('office_code', 'UFABCD')->exists()) {
        paxOffice();
    }

    return paxInvoice(test()->pa, array_merge(['split_payment' => true, 'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP], $attributes), $items);
}

/**
 * @return list<string>
 */
function paxCodes(Invoice $invoice): array
{
    $fresh = Invoice::query()->findOrFail($invoice->id);

    return array_map(static fn (PaIssue $issue): string => $issue->code, app(PaInvoiceGuard::class)->issues($fresh));
}

/**
 * @return array<string, list<string>> the messages of the pre-flight by field, empty when the invoice may be sent
 */
function paxPreflight(Invoice $invoice): array
{
    $fresh = Invoice::query()->with(['tenant', 'contact.addresses', 'items'])->findOrFail($invoice->id);

    try {
        app(SdiPreflight::class)->assertReady($fresh);
    } catch (ValidationException $e) {
        return $e->errors();
    }

    return [];
}

// ------------------------------------------------------------ The guard

it('lets an invoice through that has a verified office, the CIG and CUP and the split payment', function (): void {
    $invoice = paxValidInvoice();

    expect(app(PaInvoiceGuard::class)->appliesTo($invoice))->toBeTrue()
        ->and(paxCodes($invoice))->toBe([])
        ->and(paxPreflight($invoice))->toBe([]);
});

it('does not apply to a private customer', function (): void {
    $private = paxContact($this->tenant, ['company_name' => 'Bianchi SpA', 'vat_number' => '01234567897', 'sdi_code' => 'ABC1234']);
    $invoice = paxInvoice($private);

    expect(app(PaInvoiceGuard::class)->appliesTo($invoice))->toBeFalse()
        ->and(paxCodes($invoice))->toBe([])
        ->and(paxPreflight($invoice))->toBe([]);
});

it('treats a customer with a six character office code as a public administration even when it is not flagged', function (): void {
    $unflagged = paxContact($this->tenant, ['company_name' => 'Comune di Roma', 'vat_number' => '01234567897', 'sdi_code' => 'UFABCD', 'is_public_administration' => false]);

    expect(PaInvoiceGuard::isPublicAdministration($unflagged))->toBeTrue()
        ->and(PaInvoiceGuard::isPublicAdministration(paxContact($this->tenant, ['vat_number' => '01234567897', 'sdi_code' => 'ABC1234', 'is_public_administration' => false])))->toBeFalse();
});

it('accepts the CIG and the CUP stated on every line instead of the header', function (): void {
    $invoice = paxValidInvoice(
        ['pa_cig' => null, 'pa_cup' => null, 'total_net' => 200, 'total_tax' => 44, 'total_gross' => 244],
        [['pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP], ['pa_cig' => PAX_CIG_2, 'pa_cup' => PAX_CUP_2]],
    );

    expect(paxCodes($invoice))->toBe([]);
});

it('blocks an invoice whose CIG or CUP is missing on a line', function (): void {
    $invoice = paxValidInvoice(
        ['pa_cig' => null, 'pa_cup' => null, 'total_net' => 200, 'total_tax' => 44, 'total_gross' => 244],
        [['pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP], []],
    );

    expect(paxCodes($invoice))->toBe(['cig_missing', 'cup_missing']);
});

it('accepts a statutory exemption instead of the CIG and CUP', function (): void {
    expect(paxCodes(paxValidInvoice(['pa_cig' => null, 'pa_cup' => null, 'pa_cig_exemption_reason' => 'inter_administration'])))->toBe([])
        ->and(paxCodes(paxValidInvoice(['pa_cig' => null, 'pa_cup' => null, 'pa_cig_exemption_reason' => 'because'])))->toContain('cig_exemption_invalid');
});

it('requires the CUP unless the supplier turned it off', function (): void {
    $invoice = paxValidInvoice(['pa_cup' => null]);

    expect(paxCodes($invoice))->toBe(['cup_missing']);

    config(['public_administration.require_cup' => false]);

    expect(paxCodes($invoice))->toBe([]);
});

it('blocks a CIG or CUP that is not formally valid on the header and on a line', function (): void {
    $header = paxValidInvoice(['pa_cig' => '123', 'pa_cup' => 'ABC']);
    $line = paxValidInvoice([], [['pa_cig' => 'SHORT']]);

    expect(paxCodes($header))->toBe(['cig_invalid', 'cup_invalid'])
        ->and(paxCodes($line))->toBe(['cig_invalid']);
});

it('blocks an office that the registry does not know, in every state the registry can answer', function (): void {
    // An empty registry cannot confirm anything.
    $unavailable = paxValidInvoice(office: false);
    expect(paxCodes($unavailable))->toBe(['ipa_unavailable']);

    // A registry that does not list the code.
    paxOffice(['office_code' => 'OTHER1']);
    expect(paxCodes($unavailable))->toBe(['ipa_not_found']);

    // An office closed on IPA, or one whose e-invoicing service is off.
    paxOffice(['office_code' => 'UFABCD', 'status' => 'inactive']);
    expect(paxCodes($unavailable))->toBe(['ipa_inactive']);

    IpaOffice::query()->where('office_code', 'UFABCD')->update(['status' => 'active', 'e_invoicing_active' => false]);
    expect(paxCodes($unavailable))->toBe(['ipa_inactive']);

    IpaOffice::query()->where('office_code', 'UFABCD')->update(['e_invoicing_active' => true]);
    expect(paxCodes($unavailable))->toBe([]);
});

it('trusts a customer verified recently while the registry is empty, and not one verified long ago', function (): void {
    $invoice = paxValidInvoice(office: false);

    $this->pa->forceFill(['ipa_status' => 'active', 'ipa_verified_at' => now()->subDays(10)])->save();
    expect(paxCodes($invoice))->toBe([]);

    $this->pa->forceFill(['ipa_verified_at' => now()->subDays(100)])->save();
    expect(paxCodes($invoice))->toBe(['ipa_unavailable']);
});

it('blocks a customer without an office code or with a code of the wrong shape', function (): void {
    $invoice = paxValidInvoice();

    $this->pa->forceFill(['sdi_code' => null])->save();
    expect(paxCodes($invoice))->toBe(['ipa_code_missing']);

    $this->pa->forceFill(['sdi_code' => 'ABC1234'])->save();
    expect(paxCodes($invoice))->toBe(['ipa_code_format']);
});

it('requires the split payment of a sale to a public administration, unless the law excludes it', function (array $attributes, ?array $items, bool $blocked): void {
    $invoice = paxValidInvoice(array_merge(['split_payment' => false], $attributes), $items);

    expect(in_array('split_payment_required', paxCodes($invoice), true))->toBe($blocked);
})->with([
    'switched off without a reason' => [[], null, true],
    'an exemption reason is recorded' => [['pa_split_payment_exemption' => 'withholding'], null, false],
    'reverse charge' => [['reverse_charge' => true], null, false],
    'withholding tax' => [['withholding_tax_enabled' => true], null, false],
    'no VAT on any line' => [[], [['tax_rate' => 0]], false],
]);

it('requires the order reference of a healthcare entity of the SSN', function (): void {
    $this->pa->forceFill(['is_healthcare_entity' => true])->save();
    $invoice = paxValidInvoice();

    expect(paxCodes($invoice))->toBe(['nso_reference_missing']);

    Invoice::query()->whereKey($invoice->id)->update(['pa_reference_id' => 'ORD-77']);
    expect(paxCodes($invoice))->toBe([]);

    Invoice::query()->whereKey($invoice->id)->update(['pa_reference_id' => null, 'nso_order_id' => (string) Str::uuid()]);
    expect(paxCodes($invoice))->toBe([]);
});

// ------------------------------------------------------------ The pre-flight and the transmission

it('blocks the transmission with one localized message per field', function (): void {
    $this->pa->forceFill(['is_healthcare_entity' => true])->save();
    $invoice = paxValidInvoice(['pa_cig' => null, 'pa_cup' => null, 'split_payment' => false], null, office: false);

    $errors = paxPreflight($invoice);

    expect(array_keys($errors))->toEqualCanonicalizing(['pa_cig', 'pa_cup', 'contact.sdi_code', 'split_payment', 'nso_order_id'])
        ->and($errors['pa_cig'][0])->toContain('The CIG is missing')
        ->and($errors['pa_cup'][0])->toContain('The CUP is missing')
        ->and($errors['contact.sdi_code'][0])->toContain('UFABCD')
        ->and($errors['split_payment'][0])->toContain('Split payment is mandatory')
        ->and($errors['nso_order_id'][0])->toContain('without an order reference');
});

it('refuses to transmit an invoice that breaks a rule of the public administration before anything is sent', function (): void {
    $invoice = paxValidInvoice(['pa_cig' => null]);

    try {
        app(SendInvoiceToSdi::class)->execute($invoice);
        $this->fail('The invoice should have been refused.');
    } catch (ValidationException $e) {
        expect($e->errors())->toHaveKey('pa_cig');
    }

    expect(InvoiceSdiMetadata::query()->where('invoice_id', $invoice->id)->exists())->toBeFalse();
});

it('transmits a valid invoice to a public administration as FPA12', function (): void {
    $invoice = paxValidInvoice();

    $metadata = app(SendInvoiceToSdi::class)->execute($invoice);

    expect($metadata->sdi_status)->toBe('sending')
        ->and($metadata->transmission_format)->toBe('FPA12')
        ->and($metadata->xml_content)->toContain('<CodiceDestinatario>UFABCD</CodiceDestinatario>')->toContain('<CodiceCIG>'.PAX_CIG.'</CodiceCIG>');
});

it('reports a schema violation of the file in the language of the user, before the file leaves', function (): void {
    // The document number is limited to 20 characters by the FatturaPA schema.
    $invoice = paxValidInvoice(['invoice_number' => 'INV-2027-0001-ABCDEFGHIJKLMNO']);

    try {
        app(SendInvoiceToSdi::class)->execute($invoice);
        $this->fail('The file should have been refused.');
    } catch (ValidationException $e) {
        expect($e->errors())->toHaveKey('invoice')
            ->and($e->errors()['invoice'][0])->toContain('FatturaPA schema violation');
    }

    expect(InvoiceSdiMetadata::query()->where('invoice_id', $invoice->id)->value('sdi_status'))->not->toBe('sending');
});

// ------------------------------------------------------------ The validation endpoint

it('answers the validation of a valid invoice with the format and no issue', function (): void {
    $invoice = paxValidInvoice();

    $this->getJson(PAX_API."/invoices/{$invoice->id}/validation")
        ->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.valid', true)
        ->assertJsonPath('data.format', 'FPA12')
        ->assertJsonPath('data.public_administration', true)
        ->assertJsonPath('data.issues', [])
        ->assertJsonPath('data.schema_errors', []);
});

it('answers the validation of a blocked invoice with the structured issues', function (): void {
    $invoice = paxValidInvoice(['pa_cig' => null], [['pa_cig' => 'BAD']]);

    $response = $this->getJson(PAX_API."/invoices/{$invoice->id}/validation")->assertOk()->assertJsonPath('data.valid', false);

    expect($response->json('data.issues'))->toContain([
        'code' => 'cig_invalid',
        'field' => 'items.0.pa_cig',
        'line' => 1,
        'message' => 'The CIG "BAD" is not valid: 10 alphanumeric characters are required.',
    ]);
});

it('answers in the language of the request', function (): void {
    $invoice = paxValidInvoice(['pa_cig' => null]);

    $this->withHeader('X-Language-Code', 'it')->getJson(PAX_API."/invoices/{$invoice->id}/validation")
        ->assertOk()
        ->assertJsonFragment(['code' => 'cig_missing', 'field' => 'pa_cig', 'line' => null, 'message' => 'Manca il CIG: indicalo in testata o su ogni riga, oppure registra un motivo di esclusione.']);
});

it('reports the schema violations of the file among the issues', function (): void {
    $invoice = paxValidInvoice(['invoice_number' => 'INV-2027-0001-ABCDEFGHIJKLMNO']);

    $response = $this->getJson(PAX_API."/invoices/{$invoice->id}/validation")->assertOk()->assertJsonPath('data.valid', false);

    expect($response->json('data.schema_errors'))->not->toBeEmpty()
        ->and(array_column($response->json('data.issues'), 'code'))->toContain('xsd_violation');
});

it('validates a private invoice against the schema without the rules of the public administration', function (): void {
    $private = paxContact($this->tenant, ['company_name' => 'Bianchi SpA', 'vat_number' => '01234567897', 'sdi_code' => 'ABC1234']);
    $invoice = paxInvoice($private);

    $this->getJson(PAX_API."/invoices/{$invoice->id}/validation")
        ->assertOk()
        ->assertJsonPath('data.valid', true)
        ->assertJsonPath('data.format', 'FPR12')
        ->assertJsonPath('data.public_administration', false);
});

it('does not validate an invoice that does not exist or belongs to another company', function (): void {
    $other = paxTenant('Verdi Srl', '01234567897');
    app(TenantContext::class)->setTenant($other);
    $foreign = paxInvoice(paxContact($other));
    app(TenantContext::class)->setTenant($this->tenant);

    $this->getJson(PAX_API."/invoices/{$foreign->id}/validation")->assertNotFound();
    $this->getJson(PAX_API.'/invoices/'.Str::uuid().'/validation')->assertNotFound();
});

// ------------------------------------------------------------ Split payment preview and dictionary

it('previews the split payment and the net payable of a document', function (): void {
    $this->postJson(PAX_API.'/split-payment/preview', [
        'contact_id' => $this->pa->id, 'total_gross' => 122, 'total_tax' => 22, 'items' => [['tax_rate' => 22]],
    ])->assertOk()
        ->assertJsonPath('data.public_administration', true)
        ->assertJsonPath('data.applies', true)
        ->assertJsonPath('data.reason', null)
        ->assertJsonPath('data.split_payment_vat', '22.00')
        ->assertJsonPath('data.net_payable', '100.00');

    $this->postJson(PAX_API.'/split-payment/preview', [
        'contact_id' => $this->pa->id, 'total_gross' => 122, 'total_tax' => 22, 'withholding_tax_enabled' => true, 'withholding_amount' => 20, 'items' => [['tax_rate' => 22]],
    ])->assertOk()
        ->assertJsonPath('data.applies', false)
        ->assertJsonPath('data.reason', 'withholding')
        ->assertJsonPath('data.reason_label', 'Fee subject to withholding tax')
        ->assertJsonPath('data.split_payment_vat', '0.00')
        ->assertJsonPath('data.net_payable', '102.00');

    $private = paxContact($this->tenant, ['company_name' => 'Bianchi SpA', 'vat_number' => '01234567897', 'sdi_code' => 'ABC1234']);
    $this->postJson(PAX_API.'/split-payment/preview', [
        'contact_id' => $private->id, 'total_gross' => 122, 'total_tax' => 22, 'items' => [['tax_rate' => 22]],
    ])->assertOk()->assertJsonPath('data.applies', false)->assertJsonPath('data.reason', 'not_public_administration');
});

it('refuses the preview of a customer of another company', function (): void {
    $other = paxTenant('Verdi Srl', '01234567897');
    app(TenantContext::class)->setTenant($other);
    $foreign = paxContact($other);
    app(TenantContext::class)->setTenant($this->tenant);

    $this->postJson(PAX_API.'/split-payment/preview', ['contact_id' => $foreign->id, 'total_gross' => 122, 'total_tax' => 22, 'items' => [['tax_rate' => 22]]])
        ->assertUnprocessable()->assertJsonValidationErrors('contact_id');
});

it('serves the dictionary of the feature in the language of the request, with its catalogues', function (): void {
    $english = $this->getJson(PAX_API.'/dictionary')->assertOk()->assertJsonPath('data.locale', 'en');
    $italian = $this->withHeader('X-Language-Code', 'it')->getJson(PAX_API.'/dictionary')->assertOk()->assertJsonPath('data.locale', 'it');

    expect($english->json('data.texts')['PA.NSO.STATUS.accepted'])->toBe('Accepted')
        ->and($italian->json('data.texts')['PA.NSO.STATUS.accepted'])->toBe('Accettato')
        ->and($english->json('data.catalogs.cig_exemption_reasons'))->toContain('in_house')->toContain('other_statutory')
        ->and($english->json('data.catalogs.nso_statuses'))->toBe(['received', 'accepted', 'rejected', 'modified', 'cancelled', 'invoiced'])
        ->and($english->json('data.catalogs.patterns.cig'))->toBe('^[0-9A-Za-z]{10}$');
});
