<?php

declare(strict_types=1);

use App\Models\PassiveInvoice;
use Carbon\CarbonImmutable;
use Database\Seeders\GrIrAccountMappingSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\Procurement\Models\GrIrAccountMapping;
use Modules\Procurement\Models\GrIrClosingRun;
use Modules\Procurement\Models\InvoiceMatchingRun;
use Modules\Procurement\Models\InvoiceMatchLine;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Services\GrIrPeriodClosingService;
use Tests\Support\InvoiceMatchingFixtures as Fixtures;

require_once __DIR__.'/InvoiceMatchingSupport.php';

uses(RefreshDatabase::class);

const GRIR_API = '/api/v1/procurement/grir-closings';

beforeEach(function (): void {
    matchingSetUp($this);
    $this->year = (int) now()->year;
    $this->period = "{$this->year}-03";
    // The closing of March runs on March 20: the reversal of April 1 is not due yet.
    CarbonImmutable::setTestNow(CarbonImmutable::create($this->year, 3, 20, 10));
});

afterEach(function (): void {
    CarbonImmutable::setTestNow();
});

/**
 * An order of 10 fans at 100.00 and 5 kits at 20.00, everything received on March 10 (value 1,100.00).
 *
 * @param  array<string, mixed>  $attributes
 */
function grirClosingOrder(object $test, array $attributes = []): PurchaseOrder
{
    $order = Fixtures::order($test->tenant, $test->supplier, $test->poLines, $attributes);
    $receipt = Fixtures::receive($test->tenant, $order, [1 => 10, 2 => 5], (string) $test->owner->id);
    DB::table('purchase_receipts')->where('id', $receipt->id)->update(['received_date' => "{$test->year}-03-10"]);

    return $order;
}

/**
 * Records a cleared invoice of quantities per line number against the order, dated within March.
 *
 * @param  array<int, int|string>  $quantities
 */
function grirClosingInvoice(object $test, PurchaseOrder $order, array $quantities, string $date, bool $blocked = false, string $documentType = 'TD01'): void
{
    Fixtures::in($test->tenant, function () use ($test, $order, $quantities, $date, $blocked, $documentType): void {
        $invoice = PassiveInvoice::withoutGlobalScopes()->create([
            'tenant_id' => $test->tenant->id, 'supplier_id' => $test->supplier->id, 'invoice_number' => 'FT-'.Str::random(6),
            'date' => $date, 'due_date' => $date, 'currency' => 'EUR', 'total_net' => 0, 'total_tax' => 0, 'total_amount' => 0,
            'document_type' => $documentType, 'payment_status' => 'unpaid', 'total_paid' => 0,
        ]);

        $run = InvoiceMatchingRun::create([
            'tenant_id' => $test->tenant->id, 'passive_invoice_id' => $invoice->id, 'purchase_order_id' => $order->id, 'supplier_id' => $test->supplier->id,
            'match_type' => '3_way', 'status' => $blocked ? 'blocked_discrepancy' : 'matched', 'trigger' => 'manual', 'reference_source' => 'none',
            'currency' => 'EUR', 'is_current' => true, 'evaluated_at' => now(),
        ]);

        foreach ($quantities as $lineNumber => $quantity) {
            $line = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->where('line_number', $lineNumber)->firstOrFail();
            InvoiceMatchLine::create([
                'tenant_id' => $test->tenant->id, 'run_id' => $run->id, 'purchase_order_line_id' => $line->id, 'line_number' => $lineNumber,
                'status' => 'matched', 'invoiced_quantity' => $quantity,
            ]);
        }
    });
}

/**
 * @return list<array{0: string, 1: string, 2: string}> account code, debit, credit of an entry
 */
function grirEntryLines(string $entryId): array
{
    return DB::table('journal_lines as l')->join('chart_of_accounts as a', 'a.id', '=', 'l.account_id')
        ->where('l.journal_entry_id', $entryId)->orderBy('l.line_number')
        ->get(['a.account_code', 'l.debit_amount', 'l.credit_amount'])
        ->map(static fn ($row): array => [(string) $row->account_code, number_format((float) $row->debit_amount, 2, '.', ''), number_format((float) $row->credit_amount, 2, '.', '')])
        ->all();
}

it('previews the goods received not invoiced at the end of the month with the accounts of the standard', function (): void {
    grirClosingOrder($this);

    $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertOk()
        ->assertJsonPath('data.period_end', "{$this->year}-03-31")
        ->assertJsonPath('data.reversal_date', "{$this->year}-04-01")
        ->assertJsonPath('data.total_amount', '1100.00')
        ->assertJsonPath('data.line_count', 2)
        ->assertJsonPath('data.accounts.accounting_standard', 'oic')
        ->assertJsonPath('data.accounts.accrued_account_code', '2020')
        ->assertJsonPath('data.existing_run', null);

    expect(GrIrClosingRun::query()->count())->toBe(0)
        ->and(JournalEntry::withoutGlobalScopes()->where('source_document_type', 'grir_period_closing')->count())->toBe(0);
});

it('ignores goods received after the period end and invoices dated after it', function (): void {
    $order = grirClosingOrder($this);
    grirClosingInvoice($this, $order, [1 => 10], "{$this->year}-04-02");
    $late = Fixtures::receive($this->tenant, $order, [1 => 3], (string) $this->owner->id);
    DB::table('purchase_receipts')->where('id', $late->id)->update(['received_date' => "{$this->year}-04-05"]);

    $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertOk()->assertJsonPath('data.total_amount', '1100.00');
});

it('nets partial invoices, returns and blocked or credit note documents out of the accrual', function (): void {
    $order = grirClosingOrder($this);
    grirClosingInvoice($this, $order, [1 => 4], "{$this->year}-03-15");
    grirClosingInvoice($this, $order, [2 => 5], "{$this->year}-03-16", blocked: true);
    grirClosingInvoice($this, $order, [2 => 5], "{$this->year}-03-17", documentType: 'TD04');
    $kits = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->where('line_number', 2)->firstOrFail();
    $returnId = (string) Str::uuid7();
    DB::table('purchase_returns')->insert(['id' => $returnId, 'tenant_id' => $this->tenant->id, 'purchase_order_id' => $order->id, 'supplier_id' => $this->supplier->id, 'return_number' => 'RTV-1', 'return_date' => "{$this->year}-03-18", 'returned_by_user_id' => $this->owner->id, 'status' => 'shipped', 'created_at' => now(), 'updated_at' => now()]);
    DB::table('purchase_return_lines')->insert(['id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'purchase_return_id' => $returnId, 'purchase_order_line_id' => $kits->id, 'quantity_returned' => 2, 'unit_price' => 20, 'line_total' => 40, 'created_at' => now(), 'updated_at' => now()]);

    // Fans: 10 received - 4 invoiced = 6 x 100 = 600. Kits: 5 received - 2 returned = 3 x 20 = 60 (blocked invoice and credit note do not count).
    $response = $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertOk()->assertJsonPath('data.total_amount', '660.00');
    expect(collect($response->json('data.lines'))->pluck('open_quantity')->all())->toEqualCanonicalizing(['6.0000', '3.0000']);
});

it('reports an over-invoice without accruing it', function (): void {
    $order = grirClosingOrder($this);
    grirClosingInvoice($this, $order, [1 => 12, 2 => 5], "{$this->year}-03-15");

    $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertOk()
        ->assertJsonPath('data.total_amount', '0.00')
        ->assertJsonPath('data.line_count', 0);
});

it('posts the accrual with its lines and leaves the reversal pending before the first day of the next period', function (): void {
    $order = grirClosingOrder($this);

    $response = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()
        ->assertJsonPath('data.status', 'posted')
        ->assertJsonPath('data.reversal_status', 'pending')
        ->assertJsonPath('data.total_amount', '1100.00')
        ->assertJsonPath('data.accounting_standard', 'oic')
        ->assertJsonCount(2, 'data.lines');

    $run = GrIrClosingRun::query()->findOrFail($response->json('data.id'));
    $entry = JournalEntry::withoutGlobalScopes()->findOrFail($run->journal_entry_id);

    expect($entry->status)->toBe('posted')
        ->and($entry->posting_date->toDateString())->toBe("{$this->year}-03-31")
        ->and($entry->source_document_type)->toBe('grir_period_closing')
        ->and(grirEntryLines((string) $entry->id))->toBe([['2010', '1100.00', '0.00'], ['2020', '0.00', '1100.00']])
        ->and($run->lines()->where('purchase_order_id', $order->id)->count())->toBe(2);
});

it('is idempotent per tenant and period', function (): void {
    grirClosingOrder($this);

    $first = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated();
    $second = $this->postJson(GRIR_API, ['period' => $this->period])->assertOk();

    expect($second->json('data.id'))->toBe($first->json('data.id'))
        ->and(GrIrClosingRun::query()->count())->toBe(1)
        ->and(JournalEntry::withoutGlobalScopes()->where('source_document_type', 'grir_period_closing')->count())->toBe(1);

    $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertJsonPath('data.existing_run.id', $first->json('data.id'));
});

it('posts the reversal on the first day of the next period when it is due', function (): void {
    grirClosingOrder($this);
    CarbonImmutable::setTestNow(CarbonImmutable::create($this->year, 4, 1, 4, 40));

    $response = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()
        ->assertJsonPath('data.status', 'reversed')
        ->assertJsonPath('data.reversal_status', 'posted');

    $run = GrIrClosingRun::query()->findOrFail($response->json('data.id'));
    $reversal = JournalEntry::withoutGlobalScopes()->findOrFail($run->reversal_journal_entry_id);

    expect($reversal->posting_date->toDateString())->toBe("{$this->year}-04-01")
        ->and($reversal->journal_type)->toBe('reversing')
        ->and((string) $reversal->reversal_journal_entry_id)->toBe((string) $run->journal_entry_id)
        ->and(grirEntryLines((string) $reversal->id))->toBe([['2010', '0.00', '1100.00'], ['2020', '1100.00', '0.00']]);
});

it('reverses a pending accrual on request and refuses to reverse it twice', function (): void {
    grirClosingOrder($this);
    $id = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()->json('data.id');

    $this->postJson(GRIR_API."/{$id}/reverse", ['reason' => 'Corrected by hand', 'reversal_date' => "{$this->year}-04-02"])->assertOk()
        ->assertJsonPath('data.status', 'reversed')
        ->assertJsonPath('data.reversal_date', "{$this->year}-04-02")
        ->assertJsonPath('data.reversal_reason', 'Corrected by hand');

    $this->postJson(GRIR_API."/{$id}/reverse")->assertUnprocessable()->assertJsonValidationErrors('status');
});

it('refuses a reversal dated within the closed period', function (): void {
    grirClosingOrder($this);
    $id = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()->json('data.id');

    $this->postJson(GRIR_API."/{$id}/reverse", ['reversal_date' => "{$this->year}-03-31"])->assertUnprocessable()->assertJsonValidationErrors('reversal_date');
});

it('posts the pending reversals whose date has come', function (): void {
    grirClosingOrder($this);
    $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated();
    $service = app(GrIrPeriodClosingService::class);

    expect($service->reverseAllDue((string) $this->tenant->id, CarbonImmutable::create($this->year, 3, 31)))->toBe(0);

    CarbonImmutable::setTestNow(CarbonImmutable::create($this->year, 4, 2));
    expect($service->reverseAllDue((string) $this->tenant->id, CarbonImmutable::today()))->toBe(1)
        ->and($service->reverseAllDue((string) $this->tenant->id, CarbonImmutable::today()))->toBe(0)
        ->and(GrIrClosingRun::query()->firstOrFail()->reversal_status)->toBe('posted');
});

it('records a closing without entry when nothing is to be accrued', function (): void {
    $response = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()
        ->assertJsonPath('data.status', 'no_accrual')
        ->assertJsonPath('data.reversal_status', 'not_required')
        ->assertJsonPath('data.journal_entry_id', null);

    expect(JournalEntry::withoutGlobalScopes()->where('source_document_type', 'grir_period_closing')->count())->toBe(0);
    $this->postJson(GRIR_API.'/'.$response->json('data.id').'/reverse')->assertUnprocessable();
});

it('uses the Swiss OR mapping for a Swiss company and values a foreign order in the accounting currency', function (): void {
    $this->tenant->update(['country' => 'CH', 'default_currency' => 'CHF']);
    grirClosingOrder($this, ['currency' => 'EUR', 'exchange_rate' => '0.950000']);

    $response = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()
        ->assertJsonPath('data.accounting_standard', 'swiss_or')
        ->assertJsonPath('data.accrued_account_code', '2300')
        ->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.total_amount', '1045.00');

    $entry = JournalEntry::withoutGlobalScopes()->findOrFail(GrIrClosingRun::query()->findOrFail($response->json('data.id'))->journal_entry_id);
    expect(grirEntryLines((string) $entry->id))->toBe([['2010', '1045.00', '0.00'], ['2300', '0.00', '1045.00']]);
});

it('lets the company override the default mapping of its standard', function (): void {
    $this->seed(GrIrAccountMappingSeeder::class);
    grirClosingOrder($this);

    $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertJsonPath('data.accounts.source', 'default')->assertJsonPath('data.accounts.accrued_account_code', '2020');

    Fixtures::in($this->tenant, fn () => GrIrAccountMapping::create([
        'tenant_id' => $this->tenant->id, 'accounting_standard' => 'oic', 'clearing_account_code' => '2010', 'clearing_account_name' => 'GR/IR clearing',
        'accrued_account_code' => '2088', 'accrued_account_name' => 'Fatture da ricevere propri', 'is_active' => true,
    ]));

    $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertJsonPath('data.accounts.source', 'tenant')->assertJsonPath('data.accounts.accrued_account_code', '2088');
});

it('seeds one global default per accounting standard, idempotently', function (): void {
    $this->seed(GrIrAccountMappingSeeder::class);
    $this->seed(GrIrAccountMappingSeeder::class);

    $rows = GrIrAccountMapping::withoutGlobalScopes()->whereNull('tenant_id')->orderBy('accounting_standard')->get();

    expect($rows->pluck('accounting_standard')->all())->toBe(['oic', 'swiss_or'])
        ->and($rows->pluck('accrued_account_code')->all())->toBe(['2020', '2300']);
});

it('never shows or accrues the data of another tenant', function (): void {
    grirClosingOrder($this);
    $id = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()->json('data.id');

    $otherUser = treasuryActor($this, 'owner', $this->otherTenant);
    treasuryActAs($this, $otherUser, $this->otherTenant);

    $this->getJson(GRIR_API.'/preview?period='.$this->period)->assertOk()->assertJsonPath('data.total_amount', '0.00')->assertJsonPath('data.existing_run', null);
    $this->getJson(GRIR_API)->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(GRIR_API."/{$id}")->assertNotFound();
    $this->postJson(GRIR_API."/{$id}/reverse")->assertNotFound();
    $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()->assertJsonPath('data.status', 'no_accrual');

    expect(GrIrClosingRun::withoutGlobalScopes()->count())->toBe(2);
});

it('lists the closings newest period first and shows one with its lines', function (): void {
    grirClosingOrder($this);
    $march = $this->postJson(GRIR_API, ['period' => $this->period])->assertCreated()->json('data.id');
    $this->postJson(GRIR_API, ['period' => "{$this->year}-02"])->assertCreated();

    $list = $this->getJson(GRIR_API)->assertOk()->assertJsonCount(2, 'data');
    expect(collect($list->json('data'))->pluck('period_key')->all())->toBe(["{$this->year}-03", "{$this->year}-02"]);

    $this->getJson(GRIR_API."/{$march}")->assertOk()->assertJsonCount(2, 'data.lines')->assertJsonPath('data.lines.0.open_quantity', '10.0000');
});

it('validates the period and restricts the closing to the accounting roles', function (): void {
    $this->postJson(GRIR_API, ['period' => '2028-13'])->assertUnprocessable()->assertJsonValidationErrors('period');
    $this->getJson(GRIR_API.'/preview')->assertUnprocessable()->assertJsonValidationErrors('period');

    treasuryActAs($this, treasuryActor($this, 'accountant_readonly'));
    $this->getJson(GRIR_API)->assertOk();
    $this->postJson(GRIR_API, ['period' => $this->period])->assertForbidden();

    treasuryActAs($this, treasuryActor($this, 'warehouse'));
    $this->getJson(GRIR_API)->assertForbidden();
});

it('closes the previous month of every tenant from the artisan command, once', function (): void {
    grirClosingOrder($this);
    CarbonImmutable::setTestNow(CarbonImmutable::create($this->year, 4, 1, 4, 40));

    $this->artisan('procurement:grir-close', ['--tenant' => (string) $this->tenant->id])
        ->expectsOutputToContain('Periods closed: 1, reversals posted: 1')
        ->assertSuccessful();

    $run = GrIrClosingRun::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->firstOrFail();
    expect($run->period_key)->toBe($this->period)->and($run->status)->toBe('reversed');

    $this->artisan('procurement:grir-close', ['--tenant' => (string) $this->tenant->id])
        ->expectsOutputToContain('Periods closed: 0, reversals posted: 0')
        ->assertSuccessful();

    expect(JournalEntry::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->where('source_document_type', 'grir_period_closing')->count())->toBe(1);
});

it('refuses an invalid period of the artisan command', function (): void {
    $this->artisan('procurement:grir-close', ['--period' => 'march'])->assertExitCode(2);
});
