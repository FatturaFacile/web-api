<?php

declare(strict_types=1);

use App\Models\Invoice;
use App\Models\InvoiceItem;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\PublicAdministration\Application\Services\PaInvoiceGuard;
use Modules\PublicAdministration\Models\IpaOffice;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    paxSetUp($this);
    $this->pa = paxContact($this->tenant);
    paxOffice();
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function paxInvoicePayload(string $contactId, array $overrides = []): array
{
    return array_merge([
        'contact_id' => $contactId,
        'invoice_type' => 'sdi_electronic',
        'date' => '2027-03-15',
        'due_date' => '2027-04-14',
        'currency' => 'EUR',
        'jurisdiction' => 'IT',
        'items' => [['description' => 'Consulting', 'quantity' => 1, 'unit_price' => 100, 'tax_rate' => 22]],
    ], $overrides);
}

/**
 * @return list<string>
 */
function paxStoredIssues(string $invoiceId): array
{
    return array_map(static fn ($issue): string => $issue->code, app(PaInvoiceGuard::class)->issues(Invoice::query()->findOrFail($invoiceId)));
}

it('enables the split payment of a sale to a public administration when the payload does not state it', function (): void {
    $response = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id))->assertCreated();

    $response->assertJsonPath('data.split_payment', true)->assertJsonPath('data.pa_split_payment_exemption', null);

    $invoice = Invoice::query()->findOrFail($response->json('data.id'));

    expect($invoice->split_payment)->toBeTrue()
        ->and((float) $invoice->total_tax)->toBe(22.0)
        ->and($invoice->amountDue())->toBe('100.00');
});

it('enables the split payment when the payload sends it as null', function (): void {
    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['split_payment' => null]))
        ->assertCreated()
        ->assertJsonPath('data.split_payment', true);
});

it('does not touch the split payment of a private customer', function (): void {
    $private = paxContact($this->tenant, ['company_name' => 'Bianchi SpA', 'vat_number' => '01234567897', 'sdi_code' => 'ABC1234']);

    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($private->id))
        ->assertCreated()
        ->assertJsonPath('data.split_payment', false)
        ->assertJsonPath('data.pa_split_payment_exemption', null);
});

it('keeps an explicit refusal of the split payment, and then the guard demands an exemption', function (): void {
    $response = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['split_payment' => false, 'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP]))
        ->assertCreated()
        ->assertJsonPath('data.split_payment', false);

    expect(paxStoredIssues($response->json('data.id')))->toBe(['split_payment_required']);

    $exempt = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['split_payment' => false, 'pa_split_payment_exemption' => 'registry_excluded', 'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP]))
        ->assertCreated()
        ->assertJsonPath('data.split_payment', false)
        ->assertJsonPath('data.pa_split_payment_exemption', 'registry_excluded');

    expect(paxStoredIssues($exempt->json('data.id')))->toBe([]);
});

it('does not split the payment of a fee subject to withholding tax, and records why', function (): void {
    $response = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['withholding_tax_enabled' => true, 'withholding_tax_percent' => 20]))
        ->assertCreated()
        ->assertJsonPath('data.split_payment', false)
        ->assertJsonPath('data.pa_split_payment_exemption', 'withholding');

    expect(Invoice::query()->findOrFail($response->json('data.id'))->withholding_tax_enabled)->toBeTrue();
});

it('does not split the payment of a reverse charge sale, and records why', function (): void {
    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['reverse_charge' => true]))
        ->assertCreated()
        ->assertJsonPath('data.split_payment', false)
        ->assertJsonPath('data.reverse_charge', true)
        ->assertJsonPath('data.pa_split_payment_exemption', 'reverse_charge');
});

it('does not split the payment of an office that IPA excludes from it', function (): void {
    // The registry states that the office is outside the split payment.
    IpaOffice::query()->where('office_code', 'UFABCD')->update(['split_payment_applicable' => false]);

    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id))
        ->assertCreated()
        ->assertJsonPath('data.split_payment', false)
        ->assertJsonPath('data.pa_split_payment_exemption', 'registry_excluded');
});

it('stores the CIG and CUP of the header and of the lines in upper case and returns them', function (): void {
    $response = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, [
        'pa_cig' => ' z1a2b3c4d5 ',
        'pa_cup' => 'j12f20000230001',
        'pa_reference_block' => 'order',
        'pa_reference_id' => 'ORD-77',
        'pa_reference_date' => '2027-02-10',
        'items' => [
            ['description' => 'First', 'quantity' => 1, 'unit_price' => 100, 'tax_rate' => 22, 'pa_cig' => '8123456789'],
            ['description' => 'Second', 'quantity' => 2, 'unit_price' => 50, 'tax_rate' => 22, 'pa_cig' => 'z1a2b3c4d5', 'pa_cup' => 'b11a20000100001'],
        ],
    ]))->assertCreated()
        ->assertJsonPath('data.pa_cig', PAX_CIG)
        ->assertJsonPath('data.pa_cup', PAX_CUP)
        ->assertJsonPath('data.pa_reference_block', 'order')
        ->assertJsonPath('data.pa_reference_id', 'ORD-77')
        ->assertJsonPath('data.pa_reference_date', '2027-02-10');

    $id = $response->json('data.id');
    $lines = InvoiceItem::query()->where('invoice_id', $id)->orderBy('id')->get();

    expect($lines)->toHaveCount(2)
        ->and($lines[0]->pa_cig)->toBe('8123456789')
        ->and($lines[0]->pa_cup)->toBeNull()
        ->and($lines[1]->pa_cig)->toBe(PAX_CIG)
        ->and($lines[1]->pa_cup)->toBe(PAX_CUP_2);

    $this->getJson("/api/v1/sales/invoices/{$id}")
        ->assertOk()
        ->assertJsonPath('data.pa_cig', PAX_CIG)
        ->assertJsonPath('data.items.0.pa_cig', '8123456789')
        ->assertJsonPath('data.items.1.pa_cig', PAX_CIG)
        ->assertJsonPath('data.items.1.pa_cup', PAX_CUP_2);

    expect(paxStoredIssues($id))->toBe([]);
});

it('treats an empty CIG as no CIG', function (): void {
    $response = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['pa_cig' => '   ', 'pa_cup' => '']))->assertCreated();

    expect($response->json('data.pa_cig'))->toBeNull()->and($response->json('data.pa_cup'))->toBeNull()
        ->and(paxStoredIssues($response->json('data.id')))->toBe(['cig_missing', 'cup_missing']);
});

it('stores the exemption reason of the CIG', function (): void {
    $response = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['pa_cig_exemption_reason' => 'in_house']))
        ->assertCreated()
        ->assertJsonPath('data.pa_cig_exemption_reason', 'in_house');

    expect(paxStoredIssues($response->json('data.id')))->toBe([]);
});

it('refuses a malformed CIG or CUP with the localized message', function (): void {
    $header = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['pa_cig' => '123']))->assertUnprocessable()->assertJsonValidationErrors('pa_cig');
    $cup = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['pa_cup' => '112F20000230001']))->assertUnprocessable()->assertJsonValidationErrors('pa_cup');
    $line = $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, [
        'items' => [['description' => 'First', 'quantity' => 1, 'unit_price' => 100, 'tax_rate' => 22, 'pa_cig' => 'TOO-SHORT']],
    ]))->assertUnprocessable()->assertJsonValidationErrors('items.0.pa_cig');

    expect($header->json('errors.pa_cig.0'))->toBe('The CIG "123" is not valid: 10 alphanumeric characters are required.')
        ->and($cup->json('errors.pa_cup.0'))->toBe('The CUP "112F20000230001" is not valid: 15 alphanumeric characters starting with a letter are required.')
        ->and($line->json('errors')['items.0.pa_cig'][0])->toBe('The CIG "TOO-SHORT" is not valid: 10 alphanumeric characters are required.')
        ->and(Invoice::query()->count())->toBe(0);
});

it('refuses an unknown exemption reason or reference block', function (): void {
    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['pa_cig_exemption_reason' => 'because']))->assertUnprocessable()->assertJsonValidationErrors('pa_cig_exemption_reason');
    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['pa_reference_block' => 'invoice']))->assertUnprocessable()->assertJsonValidationErrors('pa_reference_block');
});

it('refuses a reference to an NSO order of another company', function (): void {
    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['nso_order_id' => (string) Str::uuid()]))
        ->assertUnprocessable()
        ->assertJsonValidationErrors('nso_order_id');

    ['order' => $order] = paxNsoOrder();

    $this->postJson('/api/v1/sales/invoices', paxInvoicePayload($this->pa->id, ['nso_order_id' => $order->id, 'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP]))
        ->assertCreated()
        ->assertJsonPath('data.nso_order_id', $order->id);
});
