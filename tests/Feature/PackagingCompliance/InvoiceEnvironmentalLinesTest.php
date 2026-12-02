<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Invoicing\Models\SalesInvoiceItem;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Models\EnvironmentalContributionEntry;
use Modules\PackagingCompliance\Models\EnvironmentalDocumentNotice;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

require_once __DIR__.'/PackagingSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => pkgSetUp($this));

test('an invoice of products with a packaging profile carries one CONAI line per material and books the entries', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());
    $invoice = pkgInvoice($this, pkgCustomer(), [[$product, 120, 10.0, 22.0]]);

    $lines = $invoice->items->sortBy('environmental_line')->values();

    expect($invoice->items)->toHaveCount(4)
        ->and($invoice->items->whereNull('environmental_line'))->toHaveCount(1)
        ->and($lines->pluck('environmental_line')->filter()->values()->all())->toBe(['CONTRIBUTION:CONAI:GLASS:22', 'CONTRIBUTION:CONAI:PAPER:22', 'CONTRIBUTION:CONAI:WOOD:22'])
        ->and($lines->pluck('description')->filter(static fn ($text): bool => str_contains((string) $text, 'CONAI'))->all())->toContain('Contributo ambientale CONAI - Vetro')
        // 1,200.00 of goods + 1.01 + 0.08 + 0.20 of contribution, VAT 22% on the sum.
        ->and((float) $invoice->total_net)->toBe(1201.29)
        ->and(round((float) $invoice->total_tax, 2))->toBe(264.28)
        ->and($invoice->notes)->toBeNull();

    $entries = EnvironmentalContributionEntry::query()->where('document_id', $invoice->id)->orderBy('tariff_code')->get();

    expect($entries)->toHaveCount(3)
        ->and($entries->pluck('tariff_code')->all())->toBe(['GLASS', 'PAPER', 'WOOD'])
        ->and((float) $entries[0]->weight_kg)->toEqual(42.0)
        ->and((float) $entries[0]->net_amount)->toBe(1.01)
        ->and($entries[0]->scheme)->toBe('CONAI')
        ->and($entries[0]->country_iso)->toBe('IT')
        ->and($entries[0]->invoice_item_id)->not->toBeNull();

    $this->getJson(PKG_API.'/invoices/'.$invoice->id.'/packaging')->assertOk()
        ->assertJsonPath('data.can_recalculate', true)
        ->assertJsonCount(3, 'data.contributions')
        ->assertJsonPath('data.totals.contribution_net', 1.29)
        ->assertJsonPath('data.totals.deposit_total', 0);
});

test('an invoice without a packaging profile is left as it is', function (): void {
    $product = pkgProduct('Servizio');
    $invoice = pkgInvoice($this, pkgCustomer(), [[$product, 2, 50.0, 22.0]]);

    expect($invoice->items)->toHaveCount(1)
        ->and((float) $invoice->total_net)->toEqual(100.0)
        ->and(EnvironmentalContributionEntry::query()->count())->toBe(0);
});

test('the legend replaces the lines for a producer and the contribution is still booked for the declaration', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());
    $customer = pkgCustomer();
    $this->putJson(PKG_API.'/contacts/'.$customer->id.'/environmental-profile', ['conai_status' => 'PRODUTTORE_PRIMO_CESSIONARIO'])->assertOk();

    $invoice = pkgInvoice($this, $customer, [[$product, 120, 10.0, 22.0]]);

    expect($invoice->items)->toHaveCount(1)
        ->and((float) $invoice->total_net)->toEqual(1200.0)
        ->and($invoice->notes)->toBe('Contributo Ambientale CONAI assolto')
        ->and(EnvironmentalContributionEntry::query()->where('document_id', $invoice->id)->count())->toBe(3)
        ->and(EnvironmentalContributionEntry::query()->where('document_id', $invoice->id)->value('display_mode'))->toBe('LEGEND');
});

test('a habitual exporter is charged for what is left of the plafond and the Mod. 6.5 reference is printed', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());
    $customer = pkgCustomer();
    $this->putJson(PKG_API.'/contacts/'.$customer->id.'/environmental-profile', [
        'conai_status' => 'ESPORTATORE_ABITUALE_MOD_6_5', 'exemption_plafond_percentage' => 50, 'exemption_protocol_reference' => 'PROT-7', 'exemption_valid_until' => '2026-12-31',
    ])->assertOk();

    $invoice = pkgInvoice($this, $customer, [[$product, 1200, 1.0, 22.0]]);
    $glass = EnvironmentalContributionEntry::query()->where('document_id', $invoice->id)->where('tariff_code', 'GLASS')->firstOrFail();

    // 1,200 bottles weigh 420 kg of glass: 10.08 gross, half exempt.
    expect((float) $glass->gross_amount)->toBe(10.08)
        ->and((float) $glass->exempt_amount)->toBe(5.04)
        ->and((float) $glass->net_amount)->toBe(5.04)
        ->and($glass->conai_status)->toBe('ESPORTATORE_ABITUALE_MOD_6_5')
        ->and($invoice->notes)->toContain('50.00%')->toContain('PROT-7')->toContain('Mod. 6.5');
});

test('goods for a foreign customer carry no contribution', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());
    $invoice = pkgInvoice($this, pkgCustomer(['country' => 'DE']), [[$product, 120, 10.0, 0.0]]);

    expect($invoice->items)->toHaveCount(1)
        ->and($invoice->notes)->toContain('esportazione')
        ->and(EnvironmentalContributionEntry::query()->where('document_id', $invoice->id)->sum('net_amount'))->toEqual(0);
});

test('a missing tariff stops the document with a readable problem', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, [['level' => 'PRIMARY', 'material' => 'GLASS', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0.3]]);

    expect(fn () => pkgInvoice($this, pkgCustomer(), [[$product, 10]], ['date' => '2019-05-01']))->toThrow(PackagingComplianceException::class);
});

test('the deposit of the pallets of a delivery note is added to its invoice outside the VAT base with nature N1', function (): void {
    $customer = pkgCustomer();
    $product = pkgProduct();
    $container = pkgContainer($this, 'EPAL', 'EPAL_PALLET', 8.0, 30);
    pkgSpec($this, $product, pkgItalianLevels((string) $container->id));
    $note = pkgNote($this, $customer, [[$product, 480]]);
    pkgMove($this, $customer, $container, 'DELIVERY_OUT', 2, '2026-03-10', ['document_type' => 'delivery_note', 'document_id' => $note->id]);

    $invoice = pkgInvoice($this, $customer, [[$product, 480, 5.0, 22.0]], ['delivery_note_id' => $note->id]);
    $deposit = SalesInvoiceItem::query()->where('invoice_id', $invoice->id)->where('environmental_line', 'like', 'DEPOSIT:%')->firstOrFail();

    expect((float) $deposit->quantity)->toEqual(2.0)
        ->and((float) $deposit->unit_price)->toEqual(8.0)
        ->and((float) $deposit->tax_rate)->toEqual(0.0)
        ->and($deposit->natura)->toBe('N1')
        ->and((float) $deposit->line_total)->toEqual(16.0)
        // 2,400.00 of goods + 4.55 of contribution + 16.00 of deposit; the VAT is only due on the goods and the contribution.
        ->and((float) $invoice->total_net)->toBe(2420.55)
        ->and(round((float) $invoice->total_tax, 2))->toEqual(529.0)
        ->and($invoice->notes)->toContain('art. 15')->toContain('N1');

    $ledger = ReturnablePackagingLedgerEntry::query()->where('document_id', $note->id)->firstOrFail();

    expect($ledger->deposit_invoice_id)->toBe($invoice->id);

    $this->getJson(PKG_API.'/invoices/'.$invoice->id.'/packaging')->assertOk()
        ->assertJsonCount(1, 'data.deposit_lines')
        ->assertJsonPath('data.deposit_lines.0.natura', 'N1')
        ->assertJsonPath('data.deposit_lines.0.regime', 'IT_ART_15_N1')
        ->assertJsonPath('data.totals.deposit_total', 16);

    // The same delivery note is not charged a second time.
    $second = pkgInvoice($this, $customer, [[$product, 10, 5.0, 22.0]], ['delivery_note_id' => $note->id]);

    expect(SalesInvoiceItem::query()->where('invoice_id', $second->id)->where('environmental_line', 'like', 'DEPOSIT:%')->count())->toBe(0);
});

test('recalculating a draft invoice replaces the generated lines instead of adding them again', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());
    $invoice = pkgInvoice($this, pkgCustomer(), [[$product, 120, 10.0, 22.0]]);

    // The company doubles the glass tariff: the draft keeps the old amounts until it is recalculated.
    $this->postJson(PKG_API.'/packaging/tariffs', [
        'scheme' => 'CONAI', 'tariff_code' => 'GLASS', 'material' => 'GLASS', 'basis' => 'WEIGHT', 'rate_per_ton' => 48, 'currency' => 'EUR', 'valid_from' => '2026-01-01',
    ])->assertCreated();

    foreach ([1, 2] as $run) {
        $this->postJson(PKG_API.'/invoices/'.$invoice->id.'/packaging/recalculate')->assertOk()
            ->assertJsonCount(3, 'data.contributions')
            ->assertJsonPath('data.totals.contribution_net', 2.3);
    }

    $invoice->refresh()->load('items');

    // 42 kg of glass at 48 EUR/t = 2.02: 2.02 + 0.08 + 0.20 = 2.30.
    expect($invoice->items)->toHaveCount(4)
        ->and((float) $invoice->total_net)->toBe(1202.3)
        ->and(EnvironmentalContributionEntry::query()->where('document_id', $invoice->id)->count())->toBe(3);
});

test('recalculating removes the legal notice it added before and keeps the text of the user', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());
    $customer = pkgCustomer();
    $this->putJson(PKG_API.'/contacts/'.$customer->id.'/environmental-profile', ['conai_status' => 'PICCOLO_COMMERCIANTE'])->assertOk();
    $invoice = pkgInvoice($this, $customer, [[$product, 120, 10.0, 22.0]], ['notes' => 'Consegna al piano']);

    expect($invoice->notes)->toBe("Consegna al piano\nContributo Ambientale CONAI assolto");

    $this->postJson(PKG_API.'/invoices/'.$invoice->id.'/packaging/recalculate')->assertOk()->assertJsonPath('data.notices.0.text', 'Contributo Ambientale CONAI assolto');

    expect($invoice->refresh()->notes)->toBe("Consegna al piano\nContributo Ambientale CONAI assolto")
        ->and(EnvironmentalDocumentNotice::query()->where('document_id', $invoice->id)->count())->toBe(1);
});

test('only a draft sales invoice can be recalculated', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());
    $invoice = pkgInvoice($this, pkgCustomer(), [[$product, 120, 10.0, 22.0]]);

    DB::table('invoices')->where('id', $invoice->id)->update(['status' => 'posted']);

    $this->postJson(PKG_API.'/invoices/'.$invoice->id.'/packaging/recalculate')->assertUnprocessable()->assertJsonPath('code', 'invoice_not_editable');
    $this->getJson(PKG_API.'/invoices/'.$invoice->id.'/packaging')->assertOk()->assertJsonPath('data.can_recalculate', false);
    $this->postJson(PKG_API.'/invoices/'.Str::uuid().'/packaging/recalculate')->assertNotFound();
});

test('a Swiss invoice carries the SWICO and INOBAT fees in francs', function (): void {
    pkgSetUp($this, 'CH');
    $product = pkgProduct('Laptop');
    pkgSpec($this, $product, [[
        'level' => 'PRIMARY', 'material' => 'NONE', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0,
        'swico_sens_tariff_code_ch' => 'SWICO_W3', 'inobat_battery_category_ch' => 'INOBAT_LITHIUM', 'battery_weight_kg' => 0.3,
    ]]);

    $invoice = pkgInvoice($this, pkgCustomer(['country' => 'CH', 'document_language' => 'de']), [[$product, 3, 900.0, 8.1]], ['currency' => 'CHF', 'jurisdiction' => 'CH']);

    expect($invoice->items)->toHaveCount(3)
        ->and($invoice->items->pluck('description')->filter()->contains(static fn ($text): bool => str_contains((string) $text, 'Umweltbeitrag SWICO')))->toBeTrue()
        // 3 x 2.30 (SWICO) + 0.9 kg x 4.50 (INOBAT lithium) = 10.95 on top of 2,700.00.
        ->and((float) $invoice->total_net)->toBe(2710.95)
        ->and(EnvironmentalContributionEntry::query()->where('document_id', $invoice->id)->pluck('scheme')->sort()->values()->all())->toBe(['INOBAT', 'SWICO']);
});
