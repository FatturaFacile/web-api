<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Invoicing\Models\ReceivableItem;

require_once __DIR__.'/../AccountsPayable/AccountsPayableSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    apSetUp($this);
    $this->customer = treasuryInTenant($this->tenant, fn (): Contact => Contact::create(['tenant_id' => $this->tenant->id, 'company_name' => 'Cliente Alfa', 'email' => 'cliente@example.com', 'type' => 'customer', 'country' => 'IT']));
});

/**
 * @param  array<string, mixed>  $overrides
 */
function scadenzarioReceivable(object $test, string $number, string $amount, string $dueDate, array $overrides = []): ReceivableItem
{
    return treasuryInTenant($test->tenant, fn (): ReceivableItem => ReceivableItem::create(array_merge([
        'tenant_id' => $test->tenant->id, 'customer_id' => $test->customer->id, 'invoice_id' => null, 'sequence' => 1, 'document_type' => 'invoice',
        'document_number' => $number, 'currency' => 'CHF', 'original_amount' => $amount, 'open_amount' => $amount,
        'issue_date' => date('Y-m-d', (int) strtotime($dueDate.' -30 days')), 'due_date' => $dueDate, 'status' => ReceivableItem::StatusOpen,
    ], $overrides)));
}

test('receivables, payables and F24 payments appear on one calendar in date order', function (): void {
    scadenzarioReceivable($this, 'INV-1', '500.00', now()->addDays(10)->toDateString());
    apInvoice($this, $this->supplier, 'SUP-1', '200.00', 5);
    apSync($this);
    $this->postJson('/api/v1/treasury/f24/delegations', [
        'taxpayer_fiscal_code' => 'RSSMRA85T10A562S', 'taxpayer_name' => 'Rossi', 'payment_date' => now()->addDays(20)->toDateString(),
        'lines' => [['section' => 'erario', 'tax_code' => '1040', 'reference_year' => '2027', 'debit_amount' => '300.00', 'credit_amount' => '0']],
    ])->assertCreated();

    $entries = collect($this->getJson('/api/v1/treasury/scadenzario')->assertOk()->json('data'));

    expect($entries->pluck('source')->all())->toContain('receivable', 'payable', 'f24_delegation')
        ->and($entries->pluck('due_date')->all())->toBe($entries->pluck('due_date')->sort()->values()->all())
        ->and($entries->firstWhere('source', 'receivable')['counterparty'])->toBe('Cliente Alfa')
        ->and($entries->firstWhere('source', 'receivable')['direction'])->toBe('in')
        ->and($entries->firstWhere('source', 'payable')['direction'])->toBe('out');
});

test('totals are summed per currency and never mixed', function (): void {
    scadenzarioReceivable($this, 'INV-1', '500.00', now()->addDays(3)->toDateString());
    scadenzarioReceivable($this, 'INV-2', '250.00', now()->addDays(4)->toDateString(), ['currency' => 'EUR']);

    $summary = $this->getJson('/api/v1/treasury/scadenzario?sources[]=receivables')->assertOk()->json('meta.summary');

    expect($summary['CHF']['in'])->toBe('500.00')->and($summary['EUR']['in'])->toBe('250.00')->and($summary['CHF']['net'])->toBe('500.00');
});

test('paid and written off receivables and anything outside the period are left out', function (): void {
    scadenzarioReceivable($this, 'PAID', '100.00', now()->addDays(2)->toDateString(), ['status' => ReceivableItem::StatusPaid, 'open_amount' => '0.00']);
    scadenzarioReceivable($this, 'FAR', '100.00', now()->addDays(300)->toDateString());
    scadenzarioReceivable($this, 'NEAR', '100.00', now()->addDays(2)->toDateString());

    $labels = collect($this->getJson('/api/v1/treasury/scadenzario?sources[]=receivables')->json('data'))->pluck('label')->all();

    expect($labels)->toBe(['NEAR']);
});

test('an overdue receivable is flagged', function (): void {
    scadenzarioReceivable($this, 'LATE', '100.00', now()->subDays(5)->toDateString(), ['status' => ReceivableItem::StatusOverdue]);

    expect($this->getJson('/api/v1/treasury/scadenzario?sources[]=receivables')->json('data.0.overdue'))->toBeTrue();
});

test('the statutory F24 deadlines fill the calendar until a delegation covers the date', function (): void {
    $from = now()->toDateString();
    $to = now()->addDays(120)->toDateString();

    $planned = collect($this->getJson("/api/v1/treasury/scadenzario?sources[]=f24&from={$from}&to={$to}")->json('data'));

    expect($planned->where('source', 'f24_deadline'))->not->toBeEmpty()
        ->and($planned->firstWhere('source', 'f24_deadline')['amount'])->toBeNull();

    $date = $planned->firstWhere('source', 'f24_deadline')['due_date'];
    $this->postJson('/api/v1/treasury/f24/delegations', [
        'taxpayer_fiscal_code' => 'RSSMRA85T10A562S', 'taxpayer_name' => 'Rossi', 'payment_date' => $date,
        'lines' => [['section' => 'erario', 'tax_code' => '1040', 'reference_year' => '2027', 'debit_amount' => '300.00', 'credit_amount' => '0']],
    ])->assertCreated();

    $after = collect($this->getJson("/api/v1/treasury/scadenzario?sources[]=f24&from={$from}&to={$to}")->json('data'));
    expect($after->where('due_date', $date)->pluck('source')->unique()->all())->toBe(['f24_delegation']);
});

test('the period must be valid and at most 400 days', function (): void {
    $this->getJson('/api/v1/treasury/scadenzario?from=2027-05-01&to=2027-04-01')->assertUnprocessable()->assertJsonValidationErrors(['to']);
    $this->getJson('/api/v1/treasury/scadenzario?from=2027-01-01&to=2028-12-31')->assertUnprocessable()->assertJsonValidationErrors(['to']);
    $this->getJson('/api/v1/treasury/scadenzario?sources[]=nope')->assertUnprocessable()->assertJsonValidationErrors(['sources.0']);
});

test('a tenant never sees the receivables of another tenant', function (): void {
    scadenzarioReceivable($this, 'MINE', '100.00', now()->addDays(2)->toDateString());

    treasuryActor($this, 'accountant', $this->otherTenant);

    expect($this->getJson('/api/v1/treasury/scadenzario?sources[]=receivables')->assertOk()->json('data'))->toBe([]);
});
