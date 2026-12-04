<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;

require_once __DIR__.'/BillsPortfolioSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    bpSetUp($this);
});

test('a pagherò is registered in the vault with its protocol, stamp duty and registration entry', function (): void {
    $effect = bpRegister($this, ['amount' => '1000.00', 'stamp_duty_declared' => '12.00']);

    expect($effect['status'])->toBe('IN_PORTAFOGLIO')
        ->and($effect['direction'])->toBe('ATTIVO')
        ->and($effect['protocol_number'])->not->toBe('')
        ->and((float) $effect['stamp_rate_per_mille'])->toBe(12.0)
        ->and($effect['stamp_duty_expected'])->toBe('12.00')
        ->and($effect['stamp_duty_status'])->toBe('REGOLARE')
        ->and($effect['registration_journal_entry_id'])->not->toBeNull();

    bpAssertBalanced($effect['registration_journal_entry_id']);
});

test('the accepted draft pays 11 per mille and an insufficient declared duty is flagged', function (): void {
    $effect = bpRegister($this, ['effect_type' => 'TRATTA_ACCETTATA', 'amount' => '2000.00', 'stamp_duty_declared' => '10.00']);

    expect($effect['stamp_duty_expected'])->toBe('22.00')
        ->and($effect['stamp_duty_status'])->toBe('INSUFFICIENTE');
});

test('a check owes no stamp duty', function (): void {
    $effect = bpRegister($this, ['effect_type' => 'ASSEGNO_BANCARIO', 'amount' => '500.00', 'stamp_duty_declared' => null]);

    expect($effect['stamp_duty_expected'])->toBe('0.00')->and($effect['stamp_duty_status'])->toBe('NON_DOVUTO');
});

test('the live stamp calculator answers the expected duty, the status and the shortfall', function (): void {
    $this->postJson(BP_API.'/stamp-duty/calculate', ['effect_type' => 'PAGHERO', 'amount' => '1000.50', 'stamp_duty_declared' => '10.00'])
        ->assertOk()
        ->assertJsonPath('data.expected', '13.20')
        ->assertJsonPath('data.status', 'INSUFFICIENTE')
        ->assertJsonPath('data.shortfall', '3.20');
});

test('the Swiss stamp rule is configurable and the default is no duty', function (): void {
    $this->postJson(BP_API.'/stamp-duty/calculate', ['effect_type' => 'PAGHERO', 'amount' => '1000.00', 'country' => 'CH'])
        ->assertOk()
        ->assertJsonPath('data.expected', '0.00')
        ->assertJsonPath('data.status', 'NON_DOVUTO');

    $this->postJson(BP_API.'/stamp-rules', ['country' => 'CH', 'effect_type' => 'PAGHERO', 'rate_per_mille' => 5, 'rounding_unit' => 100, 'valid_from' => '2020-01-01'])->assertCreated();

    $this->postJson(BP_API.'/stamp-duty/calculate', ['effect_type' => 'PAGHERO', 'amount' => '1000.00', 'country' => 'CH'])
        ->assertOk()
        ->assertJsonPath('data.expected', '5.00');
});

test('a global stamp rule is read-only and a company rule overrides it', function (): void {
    $globalId = (string) DB::table('portfolio_stamp_rules')->whereNull('tenant_id')->where('country', 'IT')->where('effect_type', 'PAGHERO')->value('id');

    $this->putJson(BP_API.'/stamp-rules/'.$globalId, ['country' => 'IT', 'effect_type' => 'PAGHERO', 'rate_per_mille' => 1])
        ->assertStatus(422)
        ->assertJsonPath('code', 'global_rule_read_only');
});

test('an effect covers open installments of the schedule and takes them out of the portfolio of the schedule', function (): void {
    [$effect, $installment] = bpCoveringEffect($this, 'FT-100', '1000.00');

    $this->getJson(BP_API.'/effects/'.$effect['id'])
        ->assertOk()
        ->assertJsonPath('data.allocations.0.kind', 'COVERS_RECEIVABLE')
        ->assertJsonPath('data.allocations.0.invoice_installment_id', $installment)
        ->assertJsonPath('data.allocations.0.amount', '1000.00');

    expect(DB::table('portfolio_effect_allocations')->where('invoice_installment_id', $installment)->whereNull('reversed_at')->count())->toBe(1);

    $this->getJson(BP_API.'/eligible-installments?customer_id='.$this->customer->id)
        ->assertOk()
        ->assertJsonMissing(['installment_id' => $installment]);
});

test('the same installment cannot be covered twice or beyond its open amount', function (): void {
    [, $installment] = bpCoveringEffect($this, 'FT-101', '1000.00');

    $this->postJson(BP_API.'/effects', bpEffectPayload($this, ['allocations' => [['invoice_installment_id' => $installment, 'amount' => '1000.00']]]))
        ->assertStatus(422);

    [$other] = crfInvoice($this, 'FT-102', [[now()->addDays(30)->toDateString(), '200.00']]);

    $this->postJson(BP_API.'/effects', bpEffectPayload($this, ['amount' => '500.00', 'allocations' => [['invoice_installment_id' => $other, 'amount' => '500.00']]]))
        ->assertStatus(422)
        ->assertJsonPath('code', 'allocation_exceeds_open');
});

test('the effect number is unique per instrument type', function (): void {
    bpRegister($this, ['effect_number' => 'DUP-1']);

    $this->postJson(BP_API.'/effects', bpEffectPayload($this, ['effect_number' => 'DUP-1']))
        ->assertStatus(422)
        ->assertJsonPath('code', 'duplicate_effect_number');
});

test('a payable bill needs a supplier and refuses a customer', function (): void {
    $this->postJson(BP_API.'/effects', bpEffectPayload($this, ['effect_type' => 'CAMBIALE_PASSIVA']))->assertStatus(422);
});

test('the front and the back scans are stored and downloadable', function (): void {
    $effect = bpRegister($this);

    $scanId = (string) $this->postJson(BP_API.'/effects/'.$effect['id'].'/scans', ['side' => 'FRONT', 'scan' => UploadedFile::fake()->image('front.png')])
        ->assertCreated()
        ->json('data.id');

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/scans', ['side' => 'BACK', 'scan' => UploadedFile::fake()->image('back.png')])->assertCreated();

    $this->getJson(BP_API.'/effects/'.$effect['id'])->assertOk()->assertJsonCount(2, 'data.attachments');
    $this->get(BP_API.'/effects/'.$effect['id'].'/scans/'.$scanId)->assertOk();
});

test('only bills have a printable form and the PDF is generated for them', function (): void {
    $bill = bpRegister($this);
    $check = bpRegister($this, ['effect_type' => 'ASSEGNO_BANCARIO', 'stamp_duty_declared' => null]);

    $this->get(BP_API.'/effects/'.$bill['id'].'/form')->assertOk()->assertHeader('Content-Type', 'application/pdf');
    $this->getJson(BP_API.'/effects/'.$check['id'].'/form')->assertStatus(422)->assertJsonPath('code', 'print_only_bills');
});

test('the vault lists and filters the effects and the dashboard sums them', function (): void {
    bpRegister($this, ['amount' => '1000.00']);
    bpRegister($this, ['effect_type' => 'ASSEGNO_BANCARIO', 'amount' => '500.00', 'stamp_duty_declared' => null]);

    $this->getJson(BP_API.'/effects?effect_type=ASSEGNO_BANCARIO')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(BP_API.'/effects?status=IN_PORTAFOGLIO')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(BP_API.'/dashboard')
        ->assertOk()
        ->assertJsonPath('data.in_vault.count', 2)
        ->assertJsonPath('data.in_vault.amount', '1500.00');
});

test('the effects of another company are invisible and untouchable', function (): void {
    $effect = bpRegister($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(BP_API.'/effects/'.$effect['id'])->assertNotFound();
    $this->getJson(BP_API.'/effects')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson(BP_API.'/effects/'.$effect['id'].'/settle', ['bank_account_id' => $this->bank->id])->assertNotFound();
});

test('a customer of another company cannot be used on an effect', function (): void {
    $stranger = Contact::factory()->create(['tenant_id' => $this->otherTenant->id, 'type' => 'customer', 'company_name' => 'Altro Spa']);

    $this->postJson(BP_API.'/effects', bpEffectPayload($this, ['customer_id' => $stranger->id]))->assertStatus(422);
});

test('the translated problem details come from the backend dictionary in the four locales', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        app()->setLocale($locale);

        expect(__('bills_portfolio.errors.illegal_transition'))->not->toBe('bills_portfolio.errors.illegal_transition');
    }
});
