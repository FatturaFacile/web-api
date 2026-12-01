<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\PackagingCompliance\Models\EnvironmentalDeclaration;

require_once __DIR__.'/PackagingSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => pkgSetUp($this));

/**
 * An issued invoice of 120 bottles (glass 1.01, paper 0.08, wood 0.20 of CONAI) of a customer, on a date of the first quarter.
 */
function pkgIssuedInvoice(object $test, ?string $status = 'posted', string $date = '2026-02-10'): SalesInvoice
{
    $product = pkgProduct();
    pkgSpec($test, $product, pkgItalianLevels());
    $customer = $test->customer ??= pkgCustomer();
    $invoice = pkgInvoice($test, $customer, [[$product, 120, 10.0, 22.0]], ['date' => $date]);

    // The posting engine needs the accounting set-up of the company: the declaration only reads the status.
    DB::table('invoices')->where('id', $invoice->id)->update(['status' => $status]);

    return $invoice;
}

function pkgDeclarationPayload(string $form = 'CONAI_MOD_6_1', string $country = 'IT', string $type = 'QUARTERLY', string $start = '2026-01-01', ?string $end = null): array
{
    return ['country_iso' => $country, 'consortium_or_form_code' => $form, 'period_type' => $type, 'period_start' => $start, 'period_end' => $end];
}

test('the Mod. 6.1 preview sums the issued invoices of the quarter by material without storing anything', function (): void {
    pkgIssuedInvoice($this);
    pkgIssuedInvoice($this, 'posted', '2026-03-31');
    pkgIssuedInvoice($this, 'draft', '2026-02-11');
    pkgIssuedInvoice($this, 'posted', '2026-04-01');

    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload())->assertOk()
        ->assertJsonPath('data.id', null)
        ->assertJsonPath('data.status', 'DRAFT')
        ->assertJsonPath('data.period_start', '2026-01-01')
        ->assertJsonPath('data.period_end', '2026-03-31')
        ->assertJsonCount(3, 'data.lines')
        ->assertJsonPath('data.lines.0.tariff_code', 'GLASS')
        ->assertJsonPath('data.lines.0.total_weight_kg', 84.0)
        ->assertJsonPath('data.lines.0.total_weight_tons', 0.084)
        ->assertJsonPath('data.lines.0.contribution_amount', 2.02)
        ->assertJsonPath('data.total_amount', 2.58)
        ->assertJsonPath('data.currency', 'EUR');

    expect(EnvironmentalDeclaration::query()->count())->toBe(0);
});

test('the period type sets the end of the period and a declaration can be stored, finalized and listed', function (): void {
    pkgIssuedInvoice($this, 'posted', '2026-02-10');

    foreach ([['MONTHLY', '2026-02-01', '2026-02-28'], ['QUARTERLY', '2026-01-01', '2026-03-31'], ['ANNUAL', '2026-01-01', '2026-12-31']] as [$type, $start, $end]) {
        $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('CONAI_MOD_6_10', 'IT', $type, $start))->assertOk()->assertJsonPath('data.period_end', $end);
    }

    $id = (string) $this->postJson(PKG_API.'/packaging/declarations', pkgDeclarationPayload('CONAI_MOD_6_1', 'IT', 'MONTHLY', '2026-02-01'))->assertCreated()
        ->assertJsonPath('data.status', 'DRAFT')
        ->assertJsonPath('data.total_amount', 1.29)
        ->json('data.id');

    $this->postJson(PKG_API.'/packaging/declarations/'.$id.'/finalize')->assertOk()->assertJsonPath('data.status', 'FINALIZED');
    $this->postJson(PKG_API.'/packaging/declarations/'.$id.'/finalize')->assertUnprocessable()->assertJsonPath('code', 'declaration_not_draft');

    $this->getJson(PKG_API.'/packaging/declarations/'.$id)->assertOk()->assertJsonCount(3, 'data.lines');
    $this->getJson(PKG_API.'/packaging/declarations?country_iso=IT&form=CONAI_MOD_6_1&status=FINALIZED')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1);
    $this->getJson(PKG_API.'/packaging/declarations?status=DRAFT')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(PKG_API.'/packaging/declarations/'.Str::uuid())->assertNotFound();
});

test('a form of another country is refused', function (): void {
    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('SWICO', 'IT'))->assertUnprocessable()->assertJsonValidationErrors(['consortium_or_form_code']);
    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('CONAI_MOD_6_1', 'IT', 'WEEKLY'))->assertUnprocessable()->assertJsonValidationErrors(['period_type']);
    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('CONAI_MOD_6_1', 'IT', 'MONTHLY', '2026-02-01', '2026-01-01'))->assertUnprocessable()->assertJsonValidationErrors(['period_end']);
});

test('the Mod. 6.5 summary reports the exemption granted to a habitual exporter within its plafond', function (): void {
    $this->customer = pkgCustomer();
    $this->putJson(PKG_API.'/contacts/'.$this->customer->id.'/environmental-profile', [
        'conai_status' => 'ESPORTATORE_ABITUALE_MOD_6_5', 'exemption_plafond_percentage' => 50, 'exemption_protocol_reference' => 'PROT-9',
    ])->assertOk();
    pkgIssuedInvoice($this);

    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('CONAI_MOD_6_5_SUMMARY'))->assertOk()
        ->assertJsonCount(3, 'data.lines')
        ->assertJsonPath('data.lines.0.tariff_code', 'GLASS')
        // Half of the 42 kg of glass is exempt.
        ->assertJsonPath('data.lines.0.exempt_weight_kg', 21.0)
        ->assertJsonPath('data.lines.0.net_weight_kg', 21.0);
});

test('the exports are downloadable as CSV, XML and PDF and a finalized declaration becomes exported', function (): void {
    pkgIssuedInvoice($this);
    $id = (string) $this->postJson(PKG_API.'/packaging/declarations', pkgDeclarationPayload())->assertCreated()->json('data.id');

    $csv = $this->get(PKG_API.'/packaging/declarations/'.$id.'/export?format=csv');
    $csv->assertOk()->assertHeader('Content-Type', 'text/csv; charset=UTF-8');

    expect($csv->getContent())->toContain('CONAI_MOD_6_1')->toContain('GLASS;GLASS;42.000000');

    $xml = $this->get(PKG_API.'/packaging/declarations/'.$id.'/export?format=xml')->assertOk();

    expect($xml->getContent())->toContain('<EnvironmentalDeclaration form="CONAI_MOD_6_1"')->toContain('code="GLASS"');

    $this->getJson(PKG_API.'/packaging/declarations/'.$id.'/export?format=docx')->assertUnprocessable()->assertJsonValidationErrors(['format']);

    // The PDF view renders with the declaration, the totals and the translated headings (the PDF engine itself is replaced by the plain HTML).
    app()->instance(PdfGenerator::class, new class implements PdfGenerator
    {
        public function render(string $view, array $data = []): string
        {
            return view($view, $data)->render();
        }
    });
    $pdf = $this->get(PKG_API.'/packaging/declarations/'.$id.'/export?format=pdf')->assertOk();

    expect($pdf->getContent())->toContain('CONAI Mod. 6.1')->toContain('GLASS')->toContain('42.000');

    $this->postJson(PKG_API.'/packaging/declarations/'.$id.'/finalize')->assertOk();
    $this->get(PKG_API.'/packaging/declarations/'.$id.'/export?format=csv')->assertOk();

    expect(EnvironmentalDeclaration::query()->findOrFail($id)->status)->toBe('EXPORTED');
});

test('the Swiss reports are listed per consortium in francs', function (): void {
    pkgSetUp($this, 'CH');
    $product = pkgProduct('Laptop');
    pkgSpec($this, $product, [[
        'level' => 'PRIMARY', 'material' => 'NONE', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0,
        'swico_sens_tariff_code_ch' => 'SWICO_W3', 'inobat_battery_category_ch' => 'INOBAT_LITHIUM', 'battery_weight_kg' => 0.3,
    ]]);
    $invoice = pkgInvoice($this, pkgCustomer(['country' => 'CH']), [[$product, 3, 900.0, 8.1]], ['currency' => 'CHF', 'date' => '2026-02-10']);
    DB::table('invoices')->where('id', $invoice->id)->update(['status' => 'posted']);

    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('SWICO', 'CH'))->assertOk()
        ->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.lines.0.tariff_code', 'SWICO_W3')
        ->assertJsonPath('data.lines.0.total_units', 3.0)
        ->assertJsonPath('data.total_amount', 6.9);

    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('INOBAT', 'CH'))->assertOk()
        ->assertJsonPath('data.lines.0.total_weight_kg', 0.9)
        ->assertJsonPath('data.total_amount', 4.05);

    $this->postJson(PKG_API.'/packaging/declarations/preview', pkgDeclarationPayload('VETROSWISS', 'CH'))->assertOk()->assertJsonCount(0, 'data.lines')->assertJsonPath('data.total_amount', 0.0);
});
