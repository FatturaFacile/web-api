<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Invoice;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = complianceTenant();
    actingAsMember($this->tenant);
    $this->contact = Contact::create(['tenant_id' => $this->tenant->id, 'type' => 'customer', 'company_name' => 'Cliente', 'email' => 'cliente@example.com']);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function kindInvoice(object $test, string $number, array $overrides = []): Invoice
{
    $invoice = new Invoice(array_merge(['contact_id' => $test->contact->id, 'invoice_type' => 'standard', 'invoice_number' => $number, 'date' => '2027-01-15', 'due_date' => '2027-02-15', 'currency' => 'EUR', 'total_net' => 100, 'total_tax' => 22, 'total_gross' => 122, 'total_paid' => 0, 'payment_status' => 'unpaid'], $overrides));
    $invoice->tenant_id = $test->tenant->id;
    $invoice->save();

    return $invoice;
}

test('the invoice list is narrowed to proforma, credit notes or self-invoices', function (): void {
    kindInvoice($this, 'FT-1');
    kindInvoice($this, 'PF-1', ['invoice_type' => 'proforma']);
    kindInvoice($this, 'NC-1', ['invoice_type' => 'credit_note']);
    kindInvoice($this, 'AF-1', ['document_type' => 'TD17']);
    kindInvoice($this, 'AF-2', ['document_type' => 'TD21']);

    $numbers = fn (string $kind): array => collect($this->getJson("/api/v1/invoicing/invoices?document_kind={$kind}")->assertOk()->json('data'))->pluck('invoice_number')->sort()->values()->all();

    expect($numbers('proforma'))->toBe(['PF-1'])
        ->and($numbers('credit_note'))->toBe(['NC-1'])
        ->and($numbers('self_invoice'))->toBe(['AF-1', 'AF-2']);
});

test('without a kind every invoice is listed', function (): void {
    kindInvoice($this, 'FT-1');
    kindInvoice($this, 'PF-1', ['invoice_type' => 'proforma']);

    expect($this->getJson('/api/v1/invoicing/invoices')->assertOk()->json('data'))->toHaveCount(2);
});
