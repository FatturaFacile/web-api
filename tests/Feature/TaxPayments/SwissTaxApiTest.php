<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\TaxPaymentCompliance\Models\Pain001Export;
use Sprain\SwissQrBill\DataGroup\Element\AdditionalInformation;
use Sprain\SwissQrBill\DataGroup\Element\CreditorInformation;
use Sprain\SwissQrBill\DataGroup\Element\PaymentAmountInformation;
use Sprain\SwissQrBill\DataGroup\Element\PaymentReference;
use Sprain\SwissQrBill\DataGroup\Element\StructuredAddress;
use Sprain\SwissQrBill\QrBill;

require_once __DIR__.'/TaxPaymentSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    tpSetUp($this);
    tpProfile($this);
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function tpSwissSync(object $test, array $overrides = []): array
{
    return $test->postJson(TP_API.'/swiss/schedules/sync', array_merge(['tax_year' => 2026, 'authority_level' => 'federal_direct_tax_ifd', 'ytd_profit' => '100000.00', 'as_of' => '2026-06-30'], $overrides))
        ->assertOk()->json('data');
}

function tpQrPayload(): string
{
    $bill = QrBill::create();
    $bill->setCreditorInformation(CreditorInformation::create('CH4431999123000889012'));
    $bill->setCreditor(StructuredAddress::createWithStreet('Amministrazione cantonale delle imposte', 'Viale Franscini', '8', '6500', 'Bellinzona', 'CH'));
    $bill->setPaymentAmountInformation(PaymentAmountInformation::create('CHF', 1949.75));
    $bill->setPaymentReference(PaymentReference::create(PaymentReference::TYPE_QR, '210000000003139471430009017'));
    $bill->setAdditionalInformation(AdditionalInformation::create('Acconto imposta 2026'));

    return $bill->getQrCode()->getText();
}

test('a federal direct tax plan estimates the tax from the annualised profit', function (): void {
    $schedule = tpSwissSync($this);

    expect($schedule)->toMatchArray(['tax_year' => 2026, 'authority_level' => 'federal_direct_tax_ifd'])
        ->and($schedule['estimated_final_tax_liability'])->toBe('8500.00')
        ->and($schedule['installments'])->toHaveCount(1)
        ->and($schedule['installments'][0]['status'])->toBe('planned');
});

test('the cantonal plan of Ticino has two installments and an updated plan keeps the paid ones', function (): void {
    $schedule = tpSwissSync($this, ['authority_level' => 'cantonal_and_municipal_tax', 'canton_code' => 'TI']);

    expect($schedule['estimated_final_tax_liability'])->toBe('9000.00')
        ->and($schedule['installments'])->toHaveCount(2);

    $first = $schedule['installments'][0];
    $this->postJson(TP_API.'/swiss/schedules/'.$schedule['id'].'/payments', ['installment_id' => $first['id'], 'paid_amount' => $first['billed_amount'], 'payment_date' => '2026-03-31'])->assertOk();

    $resynced = tpSwissSync($this, ['authority_level' => 'cantonal_and_municipal_tax', 'canton_code' => 'TI', 'ytd_profit' => '120000.00']);

    expect($resynced['id'])->toBe($schedule['id'])
        ->and($resynced['installments'])->toHaveCount(2)
        ->and($resynced['installments'][0]['status'])->toBe('paid');
});

test('the quarterly VAT method has four installments', function (): void {
    $schedule = tpSwissSync($this, ['authority_level' => 'estv_mwst', 'vat_method' => 'effective_quarterly', 'estimated_amount' => '4000.00']);

    expect($schedule['installments'])->toHaveCount(4);
});

test('a payment marks the installment paid, a smaller one leaves it partially paid', function (): void {
    $schedule = tpSwissSync($this);
    $installment = $schedule['installments'][0];
    $url = TP_API.'/swiss/schedules/'.$schedule['id'].'/payments';

    $partial = $this->postJson($url, ['installment_id' => $installment['id'], 'paid_amount' => '1000.00', 'payment_date' => '2026-03-31'])->assertOk()->json('data');
    expect($partial['installments'][0]['status'])->toBe('partially_paid')->and($partial['paid_advances_total'])->toBe('1000.00');

    $full = $this->postJson($url, ['installment_id' => $installment['id'], 'paid_amount' => '8500.00', 'payment_date' => '2026-03-31'])->assertOk()->json('data');
    expect($full['installments'][0]['status'])->toBe('paid');

    $this->postJson($url, ['paid_amount' => '0'])->assertStatus(422)->assertJsonValidationErrors(['installment_id', 'paid_amount', 'payment_date']);
});

test('the QR-bill of the authority is read and linked to the installment', function (): void {
    $schedule = tpSwissSync($this);
    $installment = $schedule['installments'][0];

    $linked = $this->postJson(TP_API.'/swiss/schedules/'.$schedule['id'].'/installments/'.$installment['id'].'/qr-bill', ['qr_payload' => tpQrPayload()])->assertOk()->json('data');

    expect($linked['installments'][0])->toMatchArray(['has_qr_bill' => true, 'qr_bill_iban' => 'CH4431999123000889012', 'qr_bill_reference' => '210000000003139471430009017'])
        ->and($linked['installments'][0]['qr_bill_creditor'])->toContain('Amministrazione');

    $this->postJson(TP_API.'/swiss/schedules/'.$schedule['id'].'/installments/'.$installment['id'].'/qr-bill', ['qr_payload' => 'not a qr bill'])->assertStatus(422);
});

test('the pain.001 order needs a QR-bill and the XML can be downloaded', function (): void {
    $schedule = tpSwissSync($this);
    $installment = $schedule['installments'][0];

    $this->postJson(TP_API.'/swiss/schedules/'.$schedule['id'].'/pain001', ['version' => '09'])->assertStatus(422);

    $this->postJson(TP_API.'/swiss/schedules/'.$schedule['id'].'/installments/'.$installment['id'].'/qr-bill', ['qr_payload' => tpQrPayload()])->assertOk();

    $export = $this->postJson(TP_API.'/swiss/schedules/'.$schedule['id'].'/pain001', ['version' => '09', 'execution_date' => now()->addDays(14)->toDateString()])->assertCreated()->json('data');

    expect(Pain001Export::query()->count())->toBe(1);

    $xml = $this->get(TP_API.'/swiss/pain001/'.$export['id'].'/download')->assertOk()->getContent();
    expect($xml)->toContain('pain.001.001.09')->and($xml)->toContain('CH4431999123000889012');
});

test('the late payment cost uses the default interest of the authority', function (): void {
    $this->postJson(TP_API.'/swiss/late-payment-cost', ['tax_year' => 2026, 'authority_level' => 'federal_direct_tax_ifd', 'amount' => '10000.00', 'due_date' => '2026-03-31', 'payment_date' => '2026-06-30'])->assertOk()
        ->assertJsonStructure(['data' => ['default_interest_rate', 'remunerative_interest_rate', 'day_basis', 'default_interest', 'lines']]);

    $this->postJson(TP_API.'/swiss/late-payment-cost', ['tax_year' => 2026, 'authority_level' => 'federal_direct_tax_ifd', 'amount' => '10000.00', 'due_date' => '2026-03-31', 'payment_date' => '2026-03-01'])->assertStatus(422)->assertJsonValidationErrors('payment_date');
});

test('the schedule detail comes with its compliance issues and the list is filterable', function (): void {
    $schedule = tpSwissSync($this);

    $this->getJson(TP_API.'/swiss/schedules/'.$schedule['id'])->assertOk()
        ->assertJsonPath('data.schedule.id', $schedule['id'])
        ->assertJsonStructure(['data' => ['schedule', 'issues']]);

    $this->getJson(TP_API.'/swiss/schedules')->assertOk()->assertJsonPath('meta.total', 1);
});

test('the sync request is validated and a member cannot write', function (): void {
    $this->postJson(TP_API.'/swiss/schedules/sync', ['tax_year' => 1990, 'authority_level' => 'nope'])->assertStatus(422)->assertJsonValidationErrors(['tax_year', 'authority_level']);

    logisticsUser($this->tenant, 'member');
    $this->getJson(TP_API.'/swiss/schedules')->assertOk();
    $this->postJson(TP_API.'/swiss/schedules/sync', ['tax_year' => 2026, 'authority_level' => 'federal_direct_tax_ifd'])->assertForbidden();
});
