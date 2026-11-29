<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\HealthExpenses\Models\HealthExpense;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\NutritionPractice\Models\BillingDocument;

require_once __DIR__.'/NutritionSupport.php';

uses(RefreshDatabase::class);

test('a healthcare bill adds the ENPAB contribution, is VAT exempt under art. 10 n. 18 and carries the stamp duty above 77.47', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/preview', ['lines' => [['description' => 'Nutritional visit', 'amount' => 100]]])
        ->assertOk()
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->assertJsonPath('data.service_kind', 'healthcare')
        ->assertJsonPath('data.vat_nature', 'N4')
        ->assertJsonPath('data.legal_reference', 'Art. 10, comma 1, n. 18, D.P.R. 633/72')
        ->assertJsonPath('data.social_security_fund', 'ENPAB')
        ->assertJsonPath('data.social_security_cents', 400)
        ->assertJsonPath('data.vat_cents', 0)
        ->assertJsonPath('data.stamp_duty_cents', 200)
        ->assertJsonPath('data.total_cents', 10600)
        ->assertJsonPath('data.sistema_ts.applicable', true)
        ->assertJsonPath('data.sistema_ts.expense_type', 'SR');
});

test('the stamp duty is not due up to 77.47 and the medical dietologist pays the ENPAM two percent', function (): void {
    nuSetUp($this);
    $record = nuRecord($this, ['practitioner_category' => 'medical_dietologist']);

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/preview', ['lines' => [['description' => 'Visit', 'amount' => 75]]])
        ->assertOk()
        ->assertJsonPath('data.social_security_fund', 'ENPAM')
        ->assertJsonPath('data.social_security_cents', 150)
        ->assertJsonPath('data.exempt_base_cents', 7650)
        ->assertJsonPath('data.stamp_duty_cents', 0)
        ->assertJsonPath('data.total_cents', 7650);
});

test('a wellness service carries the standard VAT, no stamp duty and no Sistema TS expense', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/preview', ['service_kind' => 'wellness', 'lines' => [['description' => 'Coaching', 'amount' => 100]]])
        ->assertOk()
        ->assertJsonPath('data.vat_nature', null)
        ->assertJsonPath('data.vat_cents', 2288)
        ->assertJsonPath('data.stamp_duty_cents', 0)
        ->assertJsonPath('data.total_cents', 12688)
        ->assertJsonPath('data.sistema_ts.applicable', false)
        ->assertJsonPath('data.sistema_ts.expense_type', 'AA');
});

test('the preview of a care package bills its price and nothing is billable without lines or package', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $packageId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Weight loss 3+1', 'follow_up_visits_included' => 3, 'total_price' => 400])->assertCreated()->json('data.id');

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/preview', ['care_package_id' => $packageId])
        ->assertOk()
        ->assertJsonPath('data.net_cents', 40000)
        ->assertJsonPath('data.lines.0.description', 'Weight loss 3+1');

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/preview', [])->assertUnprocessable()->assertJsonPath('code', 'no_billable_lines');
});

test('the invoice goes through the invoicing engine and the Sistema TS expense of a private patient is registered', function (): void {
    nuSetUp($this);
    $client = nuClient($this);
    $record = nuRecord($this, ['customer_id' => (string) $client->id]);

    $documentId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['lines' => [['description' => 'Nutritional visit', 'amount' => 100]], 'payment_traceable' => true])
        ->assertCreated()
        ->assertJsonPath('data.kind', 'invoice')
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->assertJsonPath('data.net_amount', 100)
        ->assertJsonPath('data.social_security_amount', 4)
        ->assertJsonPath('data.stamp_duty_amount', 2)
        ->assertJsonPath('data.total_amount', 106)
        ->assertJsonPath('data.transmission_status', 'pending')
        ->assertJsonPath('data.payment_traceable', true)
        ->json('data.id');

    $document = BillingDocument::query()->findOrFail($documentId);
    expect(SalesInvoice::query()->whereKey($document->invoice_id)->exists())->toBeTrue();

    $expense = HealthExpense::query()->findOrFail($document->health_expense_id);
    expect($expense->expense_type)->toBe('SR')
        ->and($expense->patient_fiscal_code)->toBe('RSSGLI90H55H501X')
        ->and($expense->patient_opposition)->toBeFalse()
        ->and($expense->payment_traceable)->toBeTrue()
        ->and((float) $expense->amount)->toBe(106.0);
});

test('the opposition of the patient keeps the expense out of the transmission', function (): void {
    nuSetUp($this);
    $client = nuClient($this);
    $record = nuRecord($this, ['customer_id' => (string) $client->id, 'sistema_ts_opt_out' => true]);

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['lines' => [['description' => 'Visit', 'amount' => 80]]])
        ->assertCreated()
        ->assertJsonPath('data.transmission_status', 'opposed');

    expect(HealthExpense::query()->firstOrFail()->patient_opposition)->toBeTrue();
});

test('a business customer has no Sistema TS expense and an invoice needs a linked customer', function (): void {
    nuSetUp($this);
    $company = nuClient($this, ['company_name' => 'Gym Srl', 'vat_number' => 'IT09876543210']);
    $record = nuRecord($this, ['customer_id' => (string) $company->id]);

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['lines' => [['description' => 'Corporate wellness', 'amount' => 500]], 'service_kind' => 'wellness'])
        ->assertCreated()
        ->assertJsonPath('data.transmission_status', 'not_applicable')
        ->assertJsonPath('data.health_expense_id', null);

    $loose = nuRecord($this, ['patient_name' => 'No Customer']);
    $this->postJson(NU_API.'/records/'.$loose->id.'/billing/invoice', ['lines' => [['description' => 'Visit', 'amount' => 80]]])->assertUnprocessable()->assertJsonPath('code', 'customer_required');
});

test('a care package is invoiced once', function (): void {
    nuSetUp($this);
    $client = nuClient($this);
    $record = nuRecord($this, ['customer_id' => (string) $client->id]);
    $packageId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Pack', 'follow_up_visits_included' => 3, 'total_price' => 400])->assertCreated()->json('data.id');

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['care_package_id' => $packageId])->assertCreated()->assertJsonPath('data.net_amount', 400);
    $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['care_package_id' => $packageId])->assertUnprocessable()->assertJsonPath('code', 'package_already_invoiced');
    $this->getJson(NU_API.'/records/'.$record->id.'/billing/documents')->assertOk()->assertJsonCount(1, 'data');
});

test('the Sistema TS outcome is recorded with the protocol or the rejection', function (): void {
    nuSetUp($this);
    $client = nuClient($this);
    $record = nuRecord($this, ['customer_id' => (string) $client->id]);
    $documentId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['lines' => [['description' => 'Visit', 'amount' => 80]]])->assertCreated()->json('data.id');

    $this->postJson(NU_API.'/billing/documents/'.$documentId.'/transmission', ['accepted' => true])->assertUnprocessable()->assertJsonValidationErrors(['transmission_protocol']);
    $this->postJson(NU_API.'/billing/documents/'.$documentId.'/transmission', ['accepted' => false])->assertOk()->assertJsonPath('data.transmission_status', 'rejected');
    $this->postJson(NU_API.'/billing/documents/'.$documentId.'/transmission', ['accepted' => true, 'transmission_protocol' => 'TS-2027-000123'])
        ->assertOk()
        ->assertJsonPath('data.transmission_status', 'transmitted')
        ->assertJsonPath('data.transmission_protocol', 'TS-2027-000123');
    $this->postJson(NU_API.'/billing/documents/'.$documentId.'/transmission', ['accepted' => false])->assertUnprocessable()->assertJsonPath('code', 'transmission_not_applicable');
});

test('the Swiss tariff 590 bill is the units of five minutes times the tax point value, VAT exempt', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $this->putJson(NU_API.'/billing/profile', ['jurisdiction' => 'CH', 'zsr_number' => 'A123456', 'gln' => '7601000123456', 'canton' => 'TI', 'tax_point_value' => 1.1])->assertOk()->assertJsonPath('data.jurisdiction', 'CH');

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/preview', ['services' => [['code' => '590.10'], ['code' => '590.20', 'quantity' => 2], ['code' => '590.30', 'units' => 5]]])
        ->assertOk()
        ->assertJsonPath('data.jurisdiction', 'CH')
        ->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.total_units', 29)
        ->assertJsonPath('data.net_cents', 3190)
        ->assertJsonPath('data.vat_cents', 0)
        ->assertJsonPath('data.lines.0.code', '590.10')
        ->assertJsonPath('data.lines.0.amount_cents', 1320);

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/preview', ['services' => [['code' => '590.99']]])->assertUnprocessable()->assertJsonValidationErrors(['services.0.code']);
});

test('the Swiss invoice needs the ZSR and GLN numbers and produces the XML payload', function (): void {
    nuSetUp($this);
    $client = nuClient($this, ['country' => 'CH']);
    $record = nuRecord($this, ['customer_id' => (string) $client->id]);
    $this->putJson(NU_API.'/billing/profile', ['jurisdiction' => 'CH', 'canton' => 'TI'])->assertOk();

    $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['services' => [['code' => '590.10']]])->assertUnprocessable()->assertJsonPath('code', 'swiss_profile_incomplete');

    $this->putJson(NU_API.'/billing/profile', ['zsr_number' => 'A123456', 'gln' => '7601000123456'])->assertOk();
    $documentId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/billing/invoice', ['services' => [['code' => '590.10']]])
        ->assertCreated()
        ->assertJsonPath('data.jurisdiction', 'CH')
        ->assertJsonPath('data.has_xml', true)
        ->assertJsonPath('data.transmission_status', 'not_applicable')
        ->json('data.id');

    $xml = $this->get(NU_API.'/billing/documents/'.$documentId.'/xml');
    $xml->assertOk();
    expect($xml->headers->get('Content-Type'))->toContain('application/xml')
        ->and((string) $xml->getContent())->toContain('tariff_type="590"')->toContain('zsr="A123456"')->toContain('code="590.10"');
    expect(HealthExpense::query()->count())->toBe(0);
});

test('the fiscal profile starts from the company country and validates the Swiss identifiers', function (): void {
    nuSetUp($this);

    $this->getJson(NU_API.'/billing/profile')->assertOk()->assertJsonPath('data.jurisdiction', 'IT')->assertJsonPath('data.bollo_charged_to_patient', true)->assertJsonPath('data.sistema_ts_enabled', true);
    $this->putJson(NU_API.'/billing/profile', ['zsr_number' => '123', 'gln' => '12'])->assertUnprocessable()->assertJsonValidationErrors(['zsr_number', 'gln']);
    $this->putJson(NU_API.'/billing/profile', ['cassa_rate_override' => 0, 'bollo_charged_to_patient' => false])->assertOk()->assertJsonPath('data.cassa_rate_override', 0);
});
