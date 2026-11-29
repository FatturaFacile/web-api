<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\NotaryVertical\Models\BillingDocument;

require_once __DIR__.'/NotarySupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ntQuoteInput(array $overrides = []): array
{
    return array_merge(['jurisdiction' => 'IT', 'category' => 'real_estate_conveyance', 'scenario' => 'prima_casa', 'price' => 250000], $overrides);
}

test('the simulator quotes a first-home sale with the taxes outside VAT, the fees, the VAT and the grand total', function (): void {
    ntSetUp($this);

    // Taxes 5,365.00 + archive tax 157.50 = 5,522.50 outside VAT; fee 1,575.00 + Cassa 63.00 = 1,638.00 taxable; VAT 22 % = 360.36
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput())
        ->assertOk()
        ->assertJsonPath('data.currency', 'EUR')
        ->assertJsonPath('data.anticipated_total', '5522.50')
        ->assertJsonPath('data.professional.fee', '1575.00')
        ->assertJsonPath('data.professional.cassa', '63.00')
        ->assertJsonPath('data.professional.vat_rate', '22.00')
        ->assertJsonPath('data.professional.vat', '360.36')
        ->assertJsonPath('data.withholding', '0.00')
        ->assertJsonPath('data.grand_total', '7520.86')
        ->assertJsonPath('data.payable_total', '7520.86')
        ->assertJsonMissingPath('data.cents');
});

test('the anticipated lines are flagged with the VAT nature N1', function (): void {
    ntSetUp($this);

    $lines = $this->postJson(NT_API.'/simulator/quote', ntQuoteInput())->assertOk()->json('data.anticipated');

    expect(collect($lines)->pluck('code')->all())->toBe(['registration_tax', 'mortgage_tax', 'cadastral_tax', 'stamp_duty', 'mortgage_fee', 'archive_tax'])
        ->and(collect($lines)->pluck('vat_nature')->unique()->all())->toBe(['N1']);
});

test('the prezzo-valore option taxes the revalued cadastral value instead of the price', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['prezzo_valore' => true, 'cadastral_income' => 800]))
        ->assertOk()
        ->assertJsonPath('data.details.prezzo_valore', true)
        ->assertJsonPath('data.details.cadastral_multiplier', 115.5)
        ->assertJsonPath('data.details.cadastral_value', '92400.00')
        ->assertJsonPath('data.details.taxable_base', '92400.00')
        // 92,400 x 2 % = 1,848.00
        ->assertJsonPath('data.anticipated.0.amount', '1848.00');

    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['scenario' => 'seconda_casa', 'prezzo_valore' => true, 'cadastral_income' => 800]))
        ->assertOk()
        ->assertJsonPath('data.details.cadastral_multiplier', 126.0)
        ->assertJsonPath('data.details.cadastral_value', '100800.00')
        // 100,800 x 9 % = 9,072.00
        ->assertJsonPath('data.anticipated.0.amount', '9072.00');
});

test('the proportional registration tax has a floor of 1000 euro and the first-home credit is capped', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['price' => 10000]))->assertOk()->assertJsonPath('data.anticipated.0.amount', '1000.00');

    // Tax due 5,000.00: a credit of 3,000.00 reduces it, a credit of 8,000.00 cannot go below zero.
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['previous_home_tax_paid' => 3000]))->assertOk()->assertJsonPath('data.details.tax_liquidation.first_home_credit_cents', 300000)->assertJsonPath('data.details.tax_liquidation.total_cents', 236500);
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['previous_home_tax_paid' => 8000]))->assertOk()->assertJsonPath('data.details.tax_liquidation.first_home_credit_cents', 500000)->assertJsonPath('data.details.tax_liquidation.total_cents', 36500);
});

test('the substitute tax is 0.25 percent of the mortgage for a first home and 2 percent otherwise', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['mortgage_amount' => 150000]))->assertOk()->assertJsonPath('data.details.tax_liquidation.substitute_tax_cents', 37500);
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['scenario' => 'seconda_casa', 'mortgage_amount' => 150000]))->assertOk()->assertJsonPath('data.details.tax_liquidation.substitute_tax_cents', 300000);
});

test('a sale subject to VAT pays the fixed registration, mortgage and cadastral taxes of 200 euro', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['scenario' => 'vat_sale']))
        ->assertOk()
        ->assertJsonPath('data.anticipated.0.amount', '200.00')
        ->assertJsonPath('data.anticipated.1.amount', '200.00')
        ->assertJsonPath('data.anticipated.2.amount', '200.00');
});

test('a client that is a withholding agent withholds 20 percent of the fee', function (): void {
    ntSetUp($this);

    // The withholding applies to the fee only: 20 % of 1,575.00 = 315.00
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['client_is_withholding_agent' => true]))
        ->assertOk()
        ->assertJsonPath('data.withholding', '315.00')
        ->assertJsonPath('data.grand_total', '7520.86')
        ->assertJsonPath('data.payable_total', '7205.86');
});

test('a Swiss deed is quoted with the cantonal fees, the capital gains estimate and the Swiss VAT', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/simulator/quote', [
        'jurisdiction' => 'CH', 'category' => 'real_estate_conveyance', 'canton' => 'TI', 'price' => 850000, 'acquisition_price' => 500000, 'investments' => 40000, 'holding_years' => 12,
    ])
        ->assertOk()
        ->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.anticipated_total', '89960.00')
        ->assertJsonPath('data.details.gain', '310000.00')
        ->assertJsonPath('data.details.gain_tax_rate', 24.6)
        // Notary tariff 0.3 % of 850,000 = 2,550.00; VAT 8.1 % = 206.55
        ->assertJsonPath('data.professional.fee', '2550.00')
        ->assertJsonPath('data.professional.vat_rate', '8.10')
        ->assertJsonPath('data.professional.vat', '206.55')
        ->assertJsonPath('data.grand_total', '92716.55');
});

test('the simulator validates its input', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['scenario' => null]))->assertUnprocessable()->assertJsonPath('code', 'scenario_required');
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['jurisdiction' => 'CH']))->assertUnprocessable()->assertJsonPath('code', 'canton_required');
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['price' => -1]))->assertUnprocessable()->assertJsonValidationErrors(['price']);
    $this->postJson(NT_API.'/simulator/quote', ntQuoteInput(['appurtenances' => [['category' => 'A/2', 'income' => 10]]]))->assertUnprocessable()->assertJsonValidationErrors(['appurtenances.0.category']);
});

test('a will pays the fixed fee and the fixed registration tax', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/simulator/quote', ['jurisdiction' => 'IT', 'category' => 'succession_will', 'price' => 0])
        ->assertOk()
        ->assertJsonPath('data.professional.fee', '300.00')
        ->assertJsonPath('data.anticipated.0.code', 'registration_tax')
        ->assertJsonPath('data.anticipated.0.amount', '50.00');
});

test('the quote of a dossier lists the lines outside VAT and the taxable professional lines', function (): void {
    ntSetUp($this);
    $dossier = ntReady($this);

    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/billing/quote')
        ->assertCreated()
        ->assertJsonPath('data.kind', 'quote')
        ->assertJsonPath('data.channel', 'fatturapa')
        ->assertJsonPath('data.anticipated_total', '5522.50')
        ->assertJsonPath('data.taxable_total', '1638.00')
        ->assertJsonPath('data.vat_total', '360.36')
        ->assertJsonPath('data.gross_total', '7520.86')
        ->assertJsonPath('data.invoice_id', null);

    $lines = collect(BillingDocument::query()->firstOrFail()->lines);
    expect($lines->where('vat_nature', 'N1')->count())->toBe(6)
        ->and($lines->where('tax_rate', 22)->pluck('code')->values()->all())->toBe(['professional_fee', 'cassa_contribution']);
});

test('the invoice needs the stipulation and the client and is issued once through the invoicing engine', function (): void {
    ntSetUp($this);
    $client = ntClient($this);
    $ready = ntReady($this, ['client_contact_id' => (string) $client->id, 'client_is_withholding_agent' => true]);

    $this->postJson(NT_API.'/dossiers/'.$ready->id.'/billing/invoice')->assertUnprocessable()->assertJsonPath('code', 'dossier_not_stipulated');
    $this->postJson(NT_API.'/dossiers/'.$ready->id.'/stipulate')->assertOk();

    $response = $this->postJson(NT_API.'/dossiers/'.$ready->id.'/billing/invoice')
        ->assertCreated()
        ->assertJsonPath('data.kind', 'invoice')
        ->assertJsonPath('data.withholding_total', '315.00')
        ->assertJsonPath('data.payable_total', '7205.86');

    $invoice = SalesInvoice::query()->findOrFail((string) $response->json('data.invoice_id'));
    expect($invoice->items->count())->toBeGreaterThanOrEqual(8)
        ->and((string) $invoice->contact_id)->toBe((string) $client->id)
        ->and((bool) $invoice->withholding_tax_enabled)->toBeTrue();

    $this->postJson(NT_API.'/dossiers/'.$ready->id.'/billing/invoice')->assertUnprocessable()->assertJsonPath('code', 'invoice_already_issued');
});

test('an invoice without a client is refused', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this);

    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/billing/invoice')->assertUnprocessable()->assertJsonPath('code', 'client_required');
});

test('the first-home credit reduces the registration tax line of the invoice instead of becoming a negative line', function (): void {
    ntSetUp($this);
    $client = ntClient($this);
    $dossier = ntStipulated($this, ['client_contact_id' => (string) $client->id, 'previous_home_tax_paid' => 3000]);

    $response = $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/billing/invoice')->assertCreated();
    $registration = collect($response->json('data.lines'))->firstWhere('code', 'registration_tax');

    expect($registration['amount'])->toEqual(2000)
        ->and(collect($response->json('data.lines'))->pluck('code')->contains('first_home_credit'))->toBeFalse();
});
