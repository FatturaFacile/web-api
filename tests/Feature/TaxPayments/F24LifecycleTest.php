<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\GeneralLedger\Models\JournalEntry;

require_once __DIR__.'/TaxPaymentSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    tpSetUp($this);
    tpProfile($this);
});

test('a manual F24 gets its reference, the section subtotals and the CBI channel', function (): void {
    $f24 = tpCreateF24($this, ['lines' => [tpLinePayload(), tpLinePayload(['section' => 'inps', 'tax_code' => 'DM10', 'entity_code' => '1234', 'reference_number' => '1234567890', 'debit_amount' => '120.50'])]]);

    expect($f24)->toMatchArray([
        'reference' => 'F24-2026-0001',
        'status' => 'draft',
        'model_type' => 'ordinario',
        'taxpayer_fiscal_code' => '00743110157',
        'total_debit' => '420.50',
        'total_credit_offset' => '0.00',
        'final_net_balance' => '420.50',
        'transmission_channel' => 'cbi_home_banking',
    ])->and($f24['sections'])->toBe(['erario', 'inps'])
        ->and($f24['section_subtotals']['inps'])->toBe(['debit' => '120.50', 'credit' => '0.00'])
        ->and($f24['lines'])->toHaveCount(2);

    expect(tpCreateF24($this)['reference'])->toBe('F24-2026-0002');
});

test('an F24 without the fiscal code of the taxpayer is refused', function (): void {
    $this->putJson(TP_API.'/profile', ['fiscal_code' => null])->assertOk();

    $this->postJson(TP_API.'/f24', ['payment_due_date' => '2026-03-16', 'lines' => [tpLinePayload()]])
        ->assertStatus(422)->assertJsonPath('code', 'PROFILE_MISSING');
});

test('a credit offset switches the channel to Entratel and reserves the credit', function (): void {
    $credit = $this->postJson(TP_API.'/credits', ['tax_code' => '6099', 'credit_type' => 'vat_annual', 'credit_year' => 2025, 'original_amount' => '500.00'])->assertCreated()->json('data');

    $f24 = tpCreateF24($this, ['lines' => [tpLinePayload(), tpLinePayload(['tax_code' => '6099', 'installment' => null, 'reference_year' => '2025', 'debit_amount' => '0', 'credit_amount' => '200.00', 'tax_credit_id' => $credit['id']])]]);

    expect($f24['transmission_channel'])->toBe('ade_f24_entratel')
        ->and($f24['total_credit_offset'])->toBe('200.00')
        ->and($f24['final_net_balance'])->toBe('100.00');

    $this->getJson(TP_API.'/credits/drawer')->assertOk()
        ->assertJsonPath('data.credits.0.used_amount', '200.00')
        ->assertJsonPath('data.credits.0.residual_amount', '300.00')
        ->assertJsonPath('data.totals.residual', '300.00');

    $this->deleteJson(TP_API.'/f24/'.$f24['id'])->assertOk();

    $this->getJson(TP_API.'/credits/drawer')->assertJsonPath('data.credits.0.residual_amount', '500.00');
});

test('a credit larger than the residual balance is refused', function (): void {
    $credit = $this->postJson(TP_API.'/credits', ['tax_code' => '6099', 'credit_type' => 'vat_annual', 'credit_year' => 2025, 'original_amount' => '50.00'])->assertCreated()->json('data');

    $this->postJson(TP_API.'/f24', ['payment_due_date' => '2026-03-16', 'lines' => [tpLinePayload(), tpLinePayload(['tax_code' => '6099', 'installment' => null, 'debit_amount' => '0', 'credit_amount' => '80.00', 'tax_credit_id' => $credit['id']])]])
        ->assertStatus(422)->assertJsonPath('code', 'CREDIT_INSUFFICIENT');
});

test('validation lists the issues and a clean delegation becomes validated', function (): void {
    $f24 = tpCreateF24($this, ['lines' => [tpLinePayload(['installment' => null])]]);

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/validate')->assertOk()
        ->assertJsonPath('data.valid', false)
        ->assertJsonPath('data.issues.0.code', 'F24_FIELD_REQUIRED')
        ->assertJsonPath('data.f24.status', 'draft');

    $this->putJson(TP_API.'/f24/'.$f24['id'], ['lines' => [tpLinePayload()]])->assertOk();

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/validate')->assertOk()
        ->assertJsonPath('data.valid', true)
        ->assertJsonPath('data.f24.status', 'validated');
});

test('an offset is blocked while the overdue tax rolls exceed the threshold', function (): void {
    tpProfile($this, ['overdue_tax_rolls_amount' => '2000.00']);
    $credit = $this->postJson(TP_API.'/credits', ['tax_code' => '6099', 'credit_type' => 'vat_annual', 'credit_year' => 2025, 'original_amount' => '500.00'])->assertCreated()->json('data');
    $f24 = tpCreateF24($this, ['lines' => [tpLinePayload(), tpLinePayload(['tax_code' => '6099', 'installment' => null, 'debit_amount' => '0', 'credit_amount' => '100.00', 'tax_credit_id' => $credit['id']])]]);

    $this->getJson(TP_API.'/f24/'.$f24['id'])->assertOk()
        ->assertJsonPath('data.issues.0.code', 'F24_OFFSET_BLOCKED_OVERDUE_ROLLS');
});

test('export needs a validated delegation, then produces the PDF and the CBI flow', function (): void {
    Storage::fake('local');
    $this->mock(PdfGenerator::class, function ($mock): void {
        $mock->shouldReceive('render')->once()->withArgs(fn (string $view, array $data): bool => $view === 'tax-payments::f24' && $data['f24']['reference'] === 'F24-2026-0001')->andReturn('%PDF-1.7 f24');
    });
    $f24 = tpCreateF24($this);

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/export')->assertStatus(409)->assertJsonPath('code', 'F24_NOT_VALIDATED');

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/validate')->assertOk();
    $this->postJson(TP_API.'/f24/'.$f24['id'].'/export')->assertOk()
        ->assertJsonPath('data.status', 'exported')
        ->assertJsonPath('data.has_pdf', true)
        ->assertJsonPath('data.telematic_file_name', 'F24-2026-0001_CBI.CBI');

    $flow = $this->get(TP_API.'/f24/'.$f24['id'].'/download/telematic')->assertOk();
    expect($flow->getContent())->toStartWith('IB')->and(substr_count($flow->getContent(), "\r\n"))->toBe(5);

    expect($this->get(TP_API.'/f24/'.$f24['id'].'/download/pdf')->assertOk()->getContent())->toStartWith('%PDF');

    $this->putJson(TP_API.'/f24/'.$f24['id'], ['lines' => [tpLinePayload()]])->assertStatus(409)->assertJsonPath('code', 'F24_NOT_EDITABLE');
});

test('the quietanza reconciles an exported F24 and posts the bank settlement', function (): void {
    Storage::fake('local');
    $this->mock(PdfGenerator::class, fn ($mock) => $mock->shouldReceive('render')->andReturn('%PDF-1.7'));
    $f24 = tpCreateF24($this);

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/quietanza', ['protocol_number' => '12345678901234567', 'paid_on' => '2026-03-16'])->assertStatus(409)->assertJsonPath('code', 'F24_NOT_EXPORTED');

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/validate')->assertOk();
    $this->postJson(TP_API.'/f24/'.$f24['id'].'/export')->assertOk();
    $this->postJson(TP_API.'/f24/'.$f24['id'].'/quietanza', [])->assertStatus(422)->assertJsonPath('code', 'QUIETANZA_INCOMPLETE');

    $receipt = UploadedFile::fake()->createWithContent('quietanza.txt', "Ricevuta F24\nProtocollo telematico: 12345678901234567\nData pagamento 16/03/2026");

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/quietanza', ['receipt' => $receipt])->assertOk()
        ->assertJsonPath('data.status', 'paid_reconciled')
        ->assertJsonPath('data.quietanza_protocol_number', '12345678901234567')
        ->assertJsonPath('data.quietanza_paid_on', '2026-03-16')
        ->assertJsonPath('data.has_quietanza', true);

    $entry = JournalEntry::query()->where('source_document_type', 'tax_f24_payment')->where('source_document_id', $f24['id'])->firstOrFail();
    expect((float) $entry->lines()->sum('debit_amount'))->toBe(300.0)->and((float) $entry->lines()->sum('credit_amount'))->toBe(300.0);

    $this->postJson(TP_API.'/f24/'.$f24['id'].'/quietanza', ['protocol_number' => '1', 'paid_on' => '2026-03-16'])->assertStatus(409)->assertJsonPath('code', 'F24_ALREADY_RECONCILED');
});

test('the list filters by status and channel and a member can read but not write', function (): void {
    tpCreateF24($this);
    $credit = $this->postJson(TP_API.'/credits', ['tax_code' => '6099', 'credit_type' => 'vat_annual', 'credit_year' => 2025, 'original_amount' => '500.00'])->assertCreated()->json('data');
    tpCreateF24($this, ['lines' => [tpLinePayload(), tpLinePayload(['tax_code' => '6099', 'installment' => null, 'debit_amount' => '0', 'credit_amount' => '10', 'tax_credit_id' => $credit['id']])]]);

    $this->getJson(TP_API.'/f24')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(TP_API.'/f24?transmission_channel=ade_f24_entratel')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(TP_API.'/f24?status=exported')->assertOk()->assertJsonPath('meta.total', 0);

    logisticsUser($this->tenant, 'member');
    $this->getJson(TP_API.'/f24')->assertOk();
    $this->postJson(TP_API.'/f24', ['payment_due_date' => '2026-03-16', 'lines' => [tpLinePayload()]])->assertForbidden();
});
