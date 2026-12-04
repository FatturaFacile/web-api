<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SwissFiscal\Domain\Services\PaymentReference;
use Modules\Treasury\Models\PagoPaPaymentNotice;
use Modules\UniversitySis\Models\TuitionFee;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

test('a student under the ISEE-U threshold pays only the regional tax and the stamp duty with a PagoPA notice each', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id'], ['isee_u_value' => 18000, 'fiscal_code' => 'BNCGLI06C54F205X']);

    $fees = $this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2025/2026', 'study_year' => 1])->assertCreated()->json('data');

    expect($fees)->toHaveCount(2)
        ->and(array_column($fees, 'component'))->toBe(['regional_tax', 'stamp_duty'])
        ->and(array_column($fees, 'amount'))->toEqual([140.0, 16.0])
        ->and(array_column($fees, 'no_tax_area_applied'))->toBe([true, true])
        ->and($fees[0]['due_date'])->toBe('2025-09-30')
        ->and($fees[0]['pagopa_iuv_reference'])->toMatch('/^\d{13}$/');

    $notices = PagoPaPaymentNotice::query()->orderBy('amount')->get();

    expect($notices)->toHaveCount(2)
        ->and($notices->pluck('creditor_fiscal_code')->unique()->all())->toBe(['80012345678'])
        ->and($notices->pluck('debtor_fiscal_code')->unique()->all())->toBe(['BNCGLI06C54F205X'])
        ->and($notices->pluck('iuv')->sort()->values()->all())->toBe(collect($fees)->pluck('pagopa_iuv_reference')->sort()->values()->all());
});

test('above the threshold the contribution is split in installments that add up to the bracket', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id'], ['isee_u_value' => 56000]);

    $fees = collect($this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2025/2026', 'study_year' => 1, 'installments' => 3])->assertCreated()->json('data'));
    $tuition = $fees->where('component', 'tuition');

    expect($tuition)->toHaveCount(3)
        ->and(round($tuition->sum('amount'), 2))->toEqual(1300.0)
        ->and($tuition->pluck('due_date')->all())->toBe(['2025-09-30', '2025-12-30', '2026-03-30'])
        ->and($tuition->pluck('installment_number')->all())->toBe([1, 2, 3])
        ->and($fees->where('no_tax_area_applied', false))->toHaveCount(5)
        ->and(PagoPaPaymentNotice::query()->count())->toBe(5);
});

test('the merit reduction and the scholarship exemption change the amounts', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $merit = uniEnroll($this, $program['id'], ['isee_u_value' => 56000]);
    $scholar = uniEnroll($this, $program['id'], ['isee_u_value' => 15000]);

    $reduced = collect($this->postJson(UNI_API."/careers/{$merit['id']}/tuition/assess", ['academic_year' => '2025/2026', 'study_year' => 2, 'merit_cfu_by_aug10' => 45, 'installments' => 1])->assertCreated()->json('data'));
    $exempt = collect($this->postJson(UNI_API."/careers/{$scholar['id']}/tuition/assess", ['academic_year' => '2025/2026', 'dsu_scholarship_exempt' => true])->assertCreated()->json('data'));

    expect($reduced->firstWhere('component', 'tuition')['amount'])->toEqual(1170.0)
        ->and($reduced->firstWhere('component', 'tuition')['merit_reduction_amount'])->toEqual(130.0)
        ->and($exempt->pluck('component')->all())->toBe(['stamp_duty'])
        ->and($exempt[0]['dsu_scholarship_exempt'])->toBeTrue();
});

test('a new assessment replaces the open one and withdraws its notices but never one with payments', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id'], ['isee_u_value' => 56000]);
    $path = UNI_API."/careers/{$career['id']}/tuition/assess";
    $first = $this->postJson($path, ['academic_year' => '2025/2026', 'study_year' => 1, 'installments' => 2])->assertCreated()->json('data');
    $second = $this->postJson($path, ['academic_year' => '2025/2026', 'study_year' => 1, 'installments' => 1])->assertCreated()->json('data');

    expect($second)->toHaveCount(3)
        ->and(TuitionFee::query()->count())->toBe(3)
        ->and(PagoPaPaymentNotice::query()->where('status', 'cancelled')->count())->toBe(count($first))
        ->and(PagoPaPaymentNotice::query()->where('status', 'pending')->count())->toBe(3);

    $this->postJson(UNI_API."/tuition/{$second[0]['id']}/mark-paid", [])->assertOk()->assertJsonPath('data.payment_status', 'paid');
    $this->postJson($path, ['academic_year' => '2025/2026', 'study_year' => 1])->assertUnprocessable()->assertJsonPath('code', 'assessment_has_payments');
    expect(PagoPaPaymentNotice::query()->where('status', 'paid')->count())->toBe(1);
    $this->postJson(UNI_API."/tuition/{$second[0]['id']}/mark-paid", [])->assertUnprocessable()->assertJsonPath('code', 'fee_not_payable');
});

test('the Italian fees need the fiscal code of the creditor for the payment notices', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this, ['creditor_fiscal_code' => null])['id']);

    $this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2025/2026'])->assertUnprocessable()->assertJsonPath('code', 'creditor_fiscal_code_missing');
    expect(TuitionFee::query()->count())->toBe(0);
});

test('a Swiss student pays semester fees with a valid QR reference and the canton of origin owes the CIU contribution', function (): void {
    uniSetUp($this);
    $program = uniSwissProgram($this);
    $zurich = uniEnroll($this, $program['id'], ['tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'ZH', 'isee_u_value' => null]);
    $ticino = uniEnroll($this, $program['id'], ['tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'TI', 'isee_u_value' => null]);

    $fees = collect($this->postJson(UNI_API."/careers/{$zurich['id']}/tuition/assess", ['academic_year' => '2025/2026'])->assertCreated()->json('data'));
    $payable = $fees->where('component', '!=', 'ciu_contribution');
    $ciu = $fees->firstWhere('component', 'ciu_contribution');

    expect($fees->pluck('component')->all())->toBe(['semester_fee', 'semester_fee', 'admin_fee', 'ciu_contribution'])
        ->and($payable->pluck('currency')->unique()->all())->toBe(['CHF'])
        ->and($payable->where('component', 'semester_fee')->pluck('amount')->all())->toEqual([800.0, 800.0])
        ->and($payable->where('component', 'semester_fee')->pluck('due_date')->all())->toBe(['2025-09-15', '2026-03-15'])
        ->and($ciu['amount'])->toEqual(0.0)
        ->and($ciu['intercantonal_ciu_contribution_amount'])->toEqual(18000.0)
        ->and($ciu['intercantonal_debtor_canton'])->toBe('ZH')
        ->and($ciu['qr_bill_reference'])->toBeNull();

    foreach ($payable as $fee) {
        expect(PaymentReference::isValidQrReference($fee['qr_bill_reference']))->toBeTrue()->and($fee['pagopa_iuv_reference'])->toBeNull();
    }

    expect($payable->pluck('qr_bill_reference')->unique())->toHaveCount(3);

    $local = collect($this->postJson(UNI_API."/careers/{$ticino['id']}/tuition/assess", ['academic_year' => '2025/2026'])->assertCreated()->json('data'));

    expect($local->pluck('component')->all())->toBe(['semester_fee', 'semester_fee', 'admin_fee'])
        ->and(PagoPaPaymentNotice::query()->count())->toBe(0);
});

test('a foreign student pays the higher semester fee', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniSwissProgram($this)['id'], ['tax_domicile_country' => 'DE', 'isee_u_value' => null]);

    $fees = collect($this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2025/2026'])->assertCreated()->json('data'));

    expect($fees->where('component', 'semester_fee')->pluck('amount')->all())->toEqual([1600.0, 1600.0])->and($fees->pluck('component')->contains('ciu_contribution'))->toBeFalse();
});

test('an installment past its due date is overdue and blocks the student until it is paid', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id'], ['isee_u_value' => 56000]);
    $fees = $this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2024/2025', 'study_year' => 1, 'installments' => 1])->assertCreated()->json('data');

    $before = $this->getJson(UNI_API."/careers/{$career['id']}/tuition")->assertOk()->json('data');

    expect($before['overdue_installments'])->toBe(3);
    $this->postJson(UNI_API.'/tuition/sweep-overdue')->assertOk()->assertJsonPath('data.flagged', 3);
    $this->getJson(UNI_API.'/tuition?overdue=1')->assertOk()->assertJsonCount(3, 'data')->assertJsonPath('data.0.payment_status', 'overdue');

    foreach ($fees as $fee) {
        $this->postJson(UNI_API."/tuition/{$fee['id']}/mark-paid", [])->assertOk();
    }

    $this->getJson(UNI_API."/careers/{$career['id']}/tuition")->assertOk()->assertJsonPath('data.overdue_installments', 0);
    $this->postJson(UNI_API.'/tuition/sweep-overdue')->assertOk()->assertJsonPath('data.flagged', 0);
});

test('the overdue sweep command flags the installments of every company', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id'], ['isee_u_value' => 56000]);
    $this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2024/2025', 'study_year' => 1, 'installments' => 1])->assertCreated();

    $this->artisan('university:sweep-overdue-installments')->assertSuccessful();

    expect(TuitionFee::withoutGlobalScopes()->where('payment_status', 'overdue')->count())->toBe(3);
});

test('the exports return the institutional files for the academic year', function (): void {
    uniSetUp($this);
    $program = uniProgram($this);
    $career = uniEnroll($this, $program['id'], ['isee_u_value' => 18000, 'fiscal_code' => 'BNCGLI06C54F205X']);
    $this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2025/2026', 'study_year' => 1])->assertCreated();

    $ans = $this->postJson(UNI_API.'/exports/ans_mur', ['academic_year' => '2025/2026', 'institution_code' => '0123'])->assertOk()->json('data');

    expect($ans['files'][0]['filename'])->toBe('ans-mur-2025-2026.xml')
        ->and($ans['summary']['students'])->toBe(1)
        ->and((string) simplexml_load_string($ans['files'][0]['content'])->Studente->CodiceFiscale)->toBe('BNCGLI06C54F205X');
    $this->postJson(UNI_API.'/exports/ans_mur', ['academic_year' => '2025/2026'])->assertUnprocessable()->assertJsonPath('code', 'institution_code_missing');
    $this->postJson(UNI_API.'/exports/ans_mur', [])->assertUnprocessable()->assertJsonValidationErrors(['academic_year']);
    $this->postJson(UNI_API.'/exports/unknown', ['academic_year' => '2025/2026'])->assertNotFound()->assertJsonPath('code', 'export_kind_invalid');
});

test('the 730 export reports each paid payment once', function (): void {
    uniSetUp($this);
    $career = uniEnroll($this, uniProgram($this)['id'], ['isee_u_value' => 18000, 'fiscal_code' => 'BNCGLI06C54F205X']);
    $fees = $this->postJson(UNI_API."/careers/{$career['id']}/tuition/assess", ['academic_year' => '2025/2026', 'study_year' => 1])->assertCreated()->json('data');

    foreach ($fees as $fee) {
        $this->postJson(UNI_API."/tuition/{$fee['id']}/mark-paid", ['paid_at' => '2026-01-20'])->assertOk();
    }

    $first = $this->postJson(UNI_API.'/exports/precompilato_730', ['tax_year' => 2026])->assertOk()->json('data');

    expect($first['summary'])->toMatchArray(['rows' => 1, 'total' => 140.0, 'tax_year' => 2026])
        ->and(array_column($first['files'], 'filename'))->toBe(['precompilato-730-2026.xml', 'precompilato-730-2026.csv'])
        ->and(TuitionFee::query()->whereNotNull('reported_to_730_precompilato_at')->count())->toBe(1);
    $this->postJson(UNI_API.'/exports/precompilato_730', ['tax_year' => 2026])->assertOk()->assertJsonPath('data.summary.rows', 0);
    $this->postJson(UNI_API.'/exports/precompilato_730', ['tax_year' => 2026, 'include_reported' => true])->assertOk()->assertJsonPath('data.summary.rows', 1);
});

test('the Swiss exports list the students with the federal identifier and bill the cantons', function (): void {
    uniSetUp($this);
    $program = uniSwissProgram($this);
    $zurich = uniEnroll($this, $program['id'], ['tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'ZH', 'isee_u_value' => null, 'sius_federal_id_ch' => '756.1234.5678.97']);
    $this->postJson(UNI_API."/careers/{$zurich['id']}/tuition/assess", ['academic_year' => '2025/2026'])->assertCreated();

    $sius = $this->postJson(UNI_API.'/exports/sius_shis', ['academic_year' => '2025/2026', 'institution_code' => 'SUPSI'])->assertOk()->json('data');
    $ciu = $this->postJson(UNI_API.'/exports/ciu_invoice', ['academic_year' => '2025/2026'])->assertOk()->json('data');
    $invoice = json_decode($ciu['files'][0]['content'], true);

    expect($sius['files'][0]['content'])->toContain('756.1234.5678.97')->and($sius['files'][0]['content'])->toContain('FH-BSC-INF')
        ->and($invoice['invoices'][0]['debtor_canton'])->toBe('ZH')
        ->and($invoice['total'])->toEqual(18000.0);
});
