<?php

declare(strict_types=1);

use Modules\NotaryVertical\Domain\Enums\DeedCategory;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Domain\Enums\MuiStatus;
use Modules\NotaryVertical\Domain\Enums\PropertyScenario;
use Modules\NotaryVertical\Domain\Enums\RepertorySeries;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Domain\Services\AmlAssessor;
use Modules\NotaryVertical\Domain\Services\BillingBreakdown;
use Modules\NotaryVertical\Domain\Services\ItalianTaxRules;
use Modules\NotaryVertical\Domain\Services\MuiXmlGenerator;
use Modules\NotaryVertical\Domain\Services\NotarialFeeRules;
use Modules\NotaryVertical\Domain\Services\SwissTaxRules;

function ntItaly(): ItalianTaxRules
{
    return new ItalianTaxRules((array) config('notary_vertical.italy'));
}

function ntSwiss(): SwissTaxRules
{
    return new SwissTaxRules((array) config('notary_vertical.switzerland.cantons'));
}

/**
 * @return list<array{from: float|int|string, to: float|int|string|null, fixed: float|int|string, percent: float|int|string}>
 */
function ntBrackets(string $jurisdiction = 'IT'): array
{
    return (array) config('notary_vertical.fee_brackets.'.$jurisdiction);
}

test('the cadastral value is the income revalued by 5 percent times the multiplier of the property', function (): void {
    $rules = ntItaly();

    // 800 x 1.05 x 110 = 92,400.00 (multiplier 115.5) and 800 x 1.05 x 120 = 100,800.00 (multiplier 126)
    expect($rules->cadastralValueCents(800, 'A/2', PropertyScenario::PRIMA_CASA))->toBe(9240000)
        ->and($rules->cadastralValueCents(800, 'A/2', PropertyScenario::SECONDA_CASA))->toBe(10080000)
        // A/10 and D/5 use 80 (84), D uses 60 (63), C/1 uses 40.8 (42.84)
        ->and($rules->cadastralValueCents(1000, 'A/10', PropertyScenario::SECONDA_CASA))->toBe(8400000)
        ->and($rules->cadastralValueCents(1000, 'D', PropertyScenario::SECONDA_CASA))->toBe(6300000)
        ->and($rules->cadastralValueCents(1000, 'C/1', PropertyScenario::SECONDA_CASA))->toBe(4284000);
});

test('the registration tax of a first home is 2 percent of the price with a floor of 1000 euro', function (): void {
    $rules = ntItaly();

    $sale = $rules->liquidate(['scenario' => 'prima_casa', 'price' => 250000]);
    $small = $rules->liquidate(['scenario' => 'prima_casa', 'price' => 10000]);

    expect($sale['registration_tax_cents'])->toBe(500000)
        ->and($sale['mortgage_tax_cents'])->toBe(5000)
        ->and($sale['cadastral_tax_cents'])->toBe(5000)
        ->and($sale['stamp_duty_cents'])->toBe(23000)
        ->and($sale['mortgage_fee_cents'])->toBe(3500)
        ->and($sale['total_cents'])->toBe(536500)
        ->and($small['registration_tax_cents'])->toBe(100000);
});

test('the second home pays 9 percent and the agricultural land 12 or 15 percent', function (): void {
    $rules = ntItaly();

    expect($rules->liquidate(['scenario' => 'seconda_casa', 'price' => 200000])['registration_tax_cents'])->toBe(1800000)
        ->and($rules->liquidate(['scenario' => 'agricultural_land', 'price' => 100000])['registration_tax_cents'])->toBe(1200000)
        ->and($rules->liquidate(['scenario' => 'agricultural_land_other', 'price' => 100000])['registration_tax_cents'])->toBe(1500000);
});

test('the prezzo-valore option replaces the price with the revalued cadastral value of the property and of its appurtenances', function (): void {
    $rules = ntItaly();

    $main = $rules->liquidate(['scenario' => 'prima_casa', 'price' => 250000, 'prezzo_valore' => true, 'cadastral_income' => 800]);
    $withGarage = $rules->liquidate([
        'scenario' => 'prima_casa', 'price' => 250000, 'prezzo_valore' => true, 'cadastral_income' => 800, 'appurtenances' => [['category' => 'C/6', 'income' => 50]],
    ]);
    $withoutIncome = $rules->liquidate(['scenario' => 'prima_casa', 'price' => 250000, 'prezzo_valore' => true]);

    expect($main['taxable_base_cents'])->toBe(9240000)
        ->and($main['cadastral_multiplier'])->toBe(115.5)
        ->and($main['registration_tax_cents'])->toBe(184800)
        ->and($withGarage['appurtenance_value_cents'])->toBe(577500)
        ->and($withGarage['taxable_base_cents'])->toBe(9817500)
        ->and($withGarage['registration_tax_cents'])->toBe(196350)
        // Without a cadastral income the option cannot apply: the price is the base.
        ->and($withoutIncome['prezzo_valore'])->toBeFalse()
        ->and($withoutIncome['taxable_base_cents'])->toBe(25000000);
});

test('the prezzo-valore option does not apply to a sale subject to VAT', function (): void {
    $sale = ntItaly()->liquidate(['scenario' => 'vat_sale', 'price' => 300000, 'prezzo_valore' => true, 'cadastral_income' => 800]);

    expect($sale['prezzo_valore'])->toBeFalse()
        ->and($sale['registration_tax_cents'])->toBe(20000)
        ->and($sale['mortgage_tax_cents'])->toBe(20000)
        ->and($sale['cadastral_tax_cents'])->toBe(20000);
});

test('the substitute tax follows the mortgage: 0.25 percent for a first home and 2 percent for the others', function (): void {
    $rules = ntItaly();

    expect($rules->liquidate(['scenario' => 'prima_casa', 'price' => 250000, 'mortgage_amount' => 150000])['substitute_tax_cents'])->toBe(37500)
        ->and($rules->liquidate(['scenario' => 'seconda_casa', 'price' => 250000, 'mortgage_amount' => 150000])['substitute_tax_cents'])->toBe(300000)
        ->and($rules->liquidate(['scenario' => 'prima_casa', 'price' => 250000])['substitute_tax_cents'])->toBe(0)
        // A mortgage deed on its own: fixed registration and the first-home rate when the borrower buys the first home.
        ->and($rules->liquidate(['scenario' => 'fixed_deed', 'price' => 0, 'mortgage_amount' => 100000, 'substitute_prima_casa' => true])['substitute_tax_cents'])->toBe(25000)
        ->and($rules->liquidate(['scenario' => 'fixed_deed', 'price' => 0, 'mortgage_amount' => 100000])['substitute_tax_cents'])->toBe(200000);
});

test('the first-home repurchase credit is the tax paid on the previous home, up to the registration tax due', function (): void {
    $rules = ntItaly();

    $partial = $rules->liquidate(['scenario' => 'prima_casa', 'price' => 250000, 'previous_home_tax_paid' => 3000]);
    $capped = $rules->liquidate(['scenario' => 'prima_casa', 'price' => 250000, 'previous_home_tax_paid' => 8000]);
    $second = $rules->liquidate(['scenario' => 'seconda_casa', 'price' => 250000, 'previous_home_tax_paid' => 8000]);

    expect($partial['first_home_credit_cents'])->toBe(300000)
        ->and($partial['total_cents'])->toBe(236500)
        ->and($capped['first_home_credit_cents'])->toBe(500000)
        ->and($capped['total_cents'])->toBe(36500)
        ->and($second['first_home_credit_cents'])->toBe(0);
});

test('a fixed deed pays the fixed registration tax without the transcription charges', function (): void {
    $rules = ntItaly();

    $incorporation = $rules->liquidate(['scenario' => 'fixed_deed', 'price' => 0]);
    $will = $rules->liquidate(['scenario' => 'fixed_deed_low', 'price' => 0]);

    expect($incorporation['registration_tax_cents'])->toBe(20000)
        ->and($incorporation['stamp_duty_cents'])->toBe(0)
        ->and($incorporation['mortgage_fee_cents'])->toBe(0)
        ->and($will['registration_tax_cents'])->toBe(5000)
        ->and($will['total_cents'])->toBe(5000);
});

test('the Swiss costs follow the canton: land registry fee, transfer duty, stamp emolument and capital gains tax', function (): void {
    $costs = ntSwiss()->liquidate(['canton' => 'TI', 'price' => 850000, 'acquisition_price' => 500000, 'investments' => 40000, 'holding_years' => 12]);

    expect($costs['land_registry_fee_cents'])->toBe(85000)
        ->and($costs['transfer_duty_cents'])->toBe(1275000)
        ->and($costs['stamp_emolument_cents'])->toBe(10000)
        ->and($costs['gain_cents'])->toBe(31000000)
        ->and($costs['gain_tax_rate'])->toBe(24.6)
        ->and($costs['gain_tax_cents'])->toBe(7626000)
        ->and($costs['total_cents'])->toBe(8996000);
});

test('the capital gains relief grows with the years of ownership down to the minimum share of the rate', function (): void {
    $swiss = ntSwiss();

    $short = $swiss->liquidate(['canton' => 'BS', 'price' => 500000, 'acquisition_price' => 400000, 'holding_years' => 1]);
    $long = $swiss->liquidate(['canton' => 'BS', 'price' => 500000, 'acquisition_price' => 400000, 'holding_years' => 40]);
    $unknown = $swiss->liquidate(['canton' => 'BS', 'price' => 500000, 'holding_years' => 5]);

    expect($short['gain_tax_rate'])->toBe(58.2)
        // 40 years of 3 % relief exhaust the relief: only the minimum share (10 %) of the 60 % top rate is left.
        ->and($long['gain_tax_rate'])->toBe(6.0)
        ->and($long['gain_tax_cents'])->toBeLessThan($short['gain_tax_cents'])
        // Without an acquisition price the gain cannot be estimated.
        ->and($unknown['gain_tax_cents'])->toBe(0);
});

test('an unknown canton is refused and the notary tariff has a minimum', function (): void {
    $swiss = ntSwiss();

    expect(fn () => $swiss->liquidate(['canton' => 'ZH', 'price' => 100000]))->toThrow(NotaryException::class)
        ->and($swiss->notaryFeeCents('TI', 850000))->toBe(255000)
        ->and($swiss->notaryFeeCents('TI', 100000))->toBe(60000);
});

test('the repertory fee comes from the bracket of the value: fixed amount plus a percent of the excess', function (): void {
    $fees = new NotarialFeeRules;

    // 100,000 - 500,000: 1,050 + 0.35 % of the excess over 100,000
    expect($fees->repertoryFeeCents(250000, ntBrackets()))->toBe(157500)
        ->and($fees->repertoryFeeCents(10000, ntBrackets()))->toBe(60000)
        ->and($fees->repertoryFeeCents(25000, ntBrackets()))->toBe(60000)
        ->and($fees->repertoryFeeCents(600000, ntBrackets()))->toBe(260000)
        // The open bracket over 2,000,000: 4,700 + 0.05 % of the excess.
        ->and($fees->repertoryFeeCents(3000000, ntBrackets()))->toBe(520000)
        ->and($fees->repertoryFeeCents(1000, []))->toBe(0);
});

test('the archive tax is 10 percent and the Cassa contribution 4 percent of the repertory fee', function (): void {
    $fees = new NotarialFeeRules;

    expect($fees->archiveTaxCents(157500, 10.0))->toBe(15750)
        ->and($fees->cassaCents(157500, 4.0))->toBe(6300);
});

test('the bill separates the expenses outside VAT from the taxable fee and applies the withholding to the fee only', function (): void {
    $breakdown = new BillingBreakdown;
    $anticipated = [['code' => 'registration_tax', 'cents' => 500000], ['code' => 'archive_tax', 'cents' => 15750]];

    $bill = $breakdown->compute($anticipated, 157500, 6300, 22.0, true, 20.0);
    $plain = $breakdown->compute($anticipated, 157500, 6300, 22.0, false, 20.0);

    expect($bill['anticipated_cents'])->toBe(515750)
        ->and($bill['taxable_cents'])->toBe(163800)
        ->and($bill['vat_cents'])->toBe(36036)
        ->and($bill['withholding_cents'])->toBe(31500)
        ->and($bill['gross_cents'])->toBe(715586)
        ->and($bill['payable_cents'])->toBe(684086)
        ->and($plain['withholding_cents'])->toBe(0)
        ->and($plain['payable_cents'])->toBe($plain['gross_cents']);
});

test('the anti money laundering score classifies the risk and decides the due diligence status', function (): void {
    $assessor = new AmlAssessor(5000.0, 60);
    $base = ['pep' => false, 'high_risk_country' => false, 'company_party' => false, 'beneficial_owner_identified' => false, 'cash_amount' => 0, 'deed_value' => 250000, 'complex_structure' => false, 'identity_verified' => true];

    $low = $assessor->assess($base);
    $pep = $assessor->assess([...$base, 'pep' => true]);
    $company = $assessor->assess([...$base, 'company_party' => true]);
    $high = $assessor->assess([...$base, 'pep' => true, 'high_risk_country' => true]);
    $cash = $assessor->assess([...$base, 'cash_amount' => 6000]);

    expect($low)->toBe(['score' => 0, 'level' => 'low', 'status' => 'completed', 'reasons' => []])
        ->and($pep['score'])->toBe(40)
        ->and($pep['level'])->toBe('medium')
        ->and($pep['status'])->toBe('completed')
        // A company without its beneficial owner keeps the due diligence open.
        ->and($company['reasons'])->toBe(['beneficial_owner_missing'])
        ->and($company['status'])->toBe('in_progress')
        ->and($high['level'])->toBe('high')
        ->and($high['status'])->toBe('enhanced_required')
        ->and($cash['reasons'])->toBe(['cash_above_limit'])
        ->and($assessor->assess([...$base, 'cash_amount' => 100])['reasons'])->toBe(['cash_payment'])
        ->and($assessor->assess([...$base, 'identity_verified' => false])['status'])->toBe('in_progress')
        ->and($assessor->assess([...$base, 'deed_value' => 2000000])['reasons'])->toBe(['high_value']);
});

test('the MUI XML is well formed, escapes the texts and carries the amounts with two decimals', function (): void {
    $xml = (new MuiXmlGenerator('urn:test'))->generate([
        'dossier_code' => 'FN-1', 'jurisdiction' => 'IT', 'canton' => null, 'generated_at' => '2027-01-18T09:00:00+00:00', 'category' => 'real_estate_conveyance',
        'stipulation_date' => '2027-01-18T09:00:00+00:00', 'notary_name' => 'Notaio <Demo>', 'notary_registry' => 'NOT-1',
        'repertory' => ['series' => 'atti_tra_vivi', 'year' => 2027, 'number' => 7, 'collection' => null], 'declared_value_cents' => 25000000,
        'parties' => [['role' => 'seller', 'name' => 'Rossi & Figli', 'fiscal_code' => 'RSSFGL70A01H501X']],
        'assets' => [['asset_type' => 'real_estate', 'foglio' => '12', 'particella' => '345', 'declared_price_cents' => 25000000, 'cadastral_value_cents' => 9240000]],
        'taxes' => ['registration_tax' => 500000, 'first_home_credit' => 5, 'total' => 505],
    ]);
    $document = simplexml_load_string($xml);

    expect($document)->not->toBeFalse()
        ->and($document->getName())->toBe('AdempimentoUnico')
        ->and((string) $document->Deed->Notary)->toBe('Notaio <Demo>')
        ->and((string) $document->Deed->Repertory['number'])->toBe('7')
        ->and((string) $document->Deed->DeclaredValue)->toBe('250000.00')
        ->and((string) $document->Parties->Party)->toBe('Rossi & Figli')
        ->and((string) $document->Assets->Asset->CadastralValue)->toBe('92400.00')
        ->and((string) $document->Taxes->RegistrationTax)->toBe('5000.00')
        ->and((string) $document->Taxes->FirstHomeCredit)->toBe('0.05')
        ->and((string) $document->Taxes['currency'])->toBe('EUR');
});

test('a Swiss deed produces the Grundbuch notification in Swiss francs', function (): void {
    $xml = (new MuiXmlGenerator('urn:test'))->generate([
        'dossier_code' => 'FN-2', 'jurisdiction' => 'CH', 'canton' => 'TI', 'generated_at' => '2027-01-18T09:00:00+00:00', 'category' => 'real_estate_conveyance',
        'repertory' => [], 'declared_value_cents' => 0, 'parties' => [], 'assets' => [['asset_type' => 'real_estate', 'egrid' => 'CH123456789012']], 'taxes' => ['land_registry_fee' => 85000],
    ]);
    $document = simplexml_load_string($xml);

    expect($document->getName())->toBe('GrundbuchNotification')
        ->and((string) $document->Header->Canton)->toBe('TI')
        ->and((string) $document->Assets->Asset->Egrid)->toBe('CH123456789012')
        ->and((string) $document->Taxes['currency'])->toBe('CHF')
        ->and((string) $document->Taxes->LandRegistryFee)->toBe('850.00');
});

test('the dossier workflow only goes forward and the submission can be generated again after a rejection', function (): void {
    expect(DossierStatus::DRAFT->canMoveTo(DossierStatus::DUE_DILIGENCE))->toBeTrue()
        ->and(DossierStatus::DRAFT->canMoveTo(DossierStatus::STIPULATED))->toBeFalse()
        ->and(DossierStatus::DUE_DILIGENCE->canMoveTo(DossierStatus::DRAFT))->toBeTrue()
        ->and(DossierStatus::STIPULATED->canMoveTo(DossierStatus::DRAFT))->toBeFalse()
        ->and(DossierStatus::ARCHIVED->next())->toBe([])
        ->and(DossierStatus::STIPULATED->isStipulated())->toBeTrue()
        ->and(DossierStatus::READY_FOR_DEED->isStipulated())->toBeFalse()
        ->and(MuiStatus::GENERATED->canMoveTo(MuiStatus::TRANSMITTED))->toBeTrue()
        ->and(MuiStatus::TRANSMITTED->canMoveTo(MuiStatus::TRANSCRIBED_CLEAN))->toBeFalse()
        ->and(MuiStatus::REGISTERED->canMoveTo(MuiStatus::TRANSCRIBED_CLEAN))->toBeTrue()
        ->and(MuiStatus::REJECTED->canMoveTo(MuiStatus::GENERATED))->toBeTrue()
        ->and(MuiStatus::TRANSCRIBED_CLEAN->next())->toBe([]);
});

test('every deed category belongs to the right repertory series', function (): void {
    expect(DeedCategory::SUCCESSION_WILL->series())->toBe(RepertorySeries::ULTIMA_VOLONTA)
        ->and(DeedCategory::PROTEST->series())->toBe(RepertorySeries::PROTESTI)
        ->and(DeedCategory::REAL_ESTATE_CONVEYANCE->series())->toBe(RepertorySeries::ATTI_TRA_VIVI)
        ->and(DeedCategory::DONATION->series())->toBe(RepertorySeries::ATTI_TRA_VIVI)
        ->and(DeedCategory::REAL_ESTATE_CONVEYANCE->isRealEstate())->toBeTrue()
        ->and(DeedCategory::MORTGAGE_DEED->isRealEstate())->toBeFalse()
        ->and(DeedCategory::PROTEST->isValueless())->toBeTrue();

    foreach (DeedCategory::cases() as $category) {
        expect(config('notary_vertical.category_series.'.$category->value))->toBe($category->series()->value);
    }
});
