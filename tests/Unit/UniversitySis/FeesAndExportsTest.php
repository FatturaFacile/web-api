<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\UniversitySis\Domain\Services\FeqSealer;
use Modules\UniversitySis\Domain\Services\InstallmentPlanner;
use Modules\UniversitySis\Domain\Services\InstitutionalExportBuilder;
use Modules\UniversitySis\Domain\Services\ItalianTuitionCalculator;
use Modules\UniversitySis\Domain\Services\OpenBadgeBuilder;
use Modules\UniversitySis\Domain\Services\SwissFeeCalculator;

const UNI_IT_FEES = [
    'no_tax_threshold' => 22000, 'progressive_ceiling' => 90000, 'min_tuition' => 200, 'max_tuition' => 2400, 'regional_tax' => 140, 'stamp_duty' => 16,
    'merit_cfu_year_2' => 10, 'merit_cfu_year_3_plus' => 25, 'merit_reduction_cfu' => 40, 'merit_reduction_rate' => 0.10, 'rounding' => 5,
];

const UNI_CH_FEES = [
    'semester_fee' => ['cantonal' => 800.0, 'swiss' => 800.0, 'foreign' => 1600.0], 'admin_fee' => 100.0, 'installments' => 2,
    'ciu_rate_by_field_group' => ['humanities' => 9000.0, 'engineering' => 18000.0], 'default_field_group' => 'engineering',
];

test('under the ISEE-U threshold the first year pays only the regional tax and the stamp duty (No-Tax Area)', function (): void {
    $fees = (new ItalianTuitionCalculator(UNI_IT_FEES))->assess(18000, 1, null, false);

    expect($fees->componentsCents)->toBe(['tuition' => 0, 'regional_tax' => 14000, 'stamp_duty' => 1600])
        ->and($fees->noTaxAreaApplied)->toBeTrue()
        ->and($fees->totalCents())->toBe(15600)
        ->and($fees->notes)->toBe(['no_tax_area']);
});

test('the No-Tax Area is lost when the CFU earned by 10 August are not enough', function (): void {
    $calculator = new ItalianTuitionCalculator(UNI_IT_FEES);
    $short = $calculator->assess(18000, 2, 5, false);
    $enough = $calculator->assess(18000, 2, 12, false);
    $thirdYear = $calculator->assess(18000, 3, 20, false);

    expect($short->noTaxAreaApplied)->toBeFalse()
        ->and($short->componentsCents['tuition'])->toBe(20000)
        ->and($short->notes)->toContain('no_tax_area_merit_not_met')
        ->and($enough->noTaxAreaApplied)->toBeTrue()
        ->and($thirdYear->noTaxAreaApplied)->toBeFalse();
});

test('above the threshold the contribution rises linearly to the maximum and is rounded to 5 euro', function (): void {
    $calculator = new ItalianTuitionCalculator(UNI_IT_FEES);

    expect($calculator->assess(56000, 1, null, false)->componentsCents['tuition'])->toBe(130000)
        ->and($calculator->assess(200000, 1, null, false)->componentsCents['tuition'])->toBe(240000)
        ->and($calculator->assess(null, 1, null, false)->componentsCents['tuition'])->toBe(240000)
        ->and($calculator->assess(null, 1, null, false)->notes)->toContain('isee_missing_maximum_applied');
});

test('a student with enough CFU by 10 August gets the merit reduction on the contribution', function (): void {
    $fees = (new ItalianTuitionCalculator(UNI_IT_FEES))->assess(56000, 2, 40, false);

    expect($fees->meritReductionCents)->toBe(13000)
        ->and($fees->componentsCents['tuition'])->toBe(117000)
        ->and($fees->notes)->toContain('merit_reduction');
});

test('a regional scholarship holder pays only the stamp duty', function (): void {
    $fees = (new ItalianTuitionCalculator(UNI_IT_FEES))->assess(15000, 1, null, true);

    expect($fees->componentsCents)->toBe(['tuition' => 0, 'regional_tax' => 0, 'stamp_duty' => 1600])
        ->and($fees->dsuExempt)->toBeTrue()
        ->and($fees->noTaxAreaApplied)->toBeFalse();
});

test('Swiss semester fees depend on the fiscal domicile and the intercantonal contribution is billed to the canton of origin', function (): void {
    $calculator = new SwissFeeCalculator(UNI_CH_FEES);
    $cantonal = $calculator->assess('CH', 'TI', 'TI', 'engineering');
    $swiss = $calculator->assess('CH', 'zh', 'TI', 'engineering');
    $foreign = $calculator->assess('DE', null, 'TI', null);

    expect($cantonal->componentsCents)->toBe(['semester_fee' => 160000, 'admin_fee' => 10000])
        ->and($cantonal->ciuContributionCents)->toBe(0)
        ->and($cantonal->ciuDebtorCanton)->toBeNull()
        ->and($swiss->ciuContributionCents)->toBe(1800000)
        ->and($swiss->ciuDebtorCanton)->toBe('ZH')
        ->and($swiss->totalCents())->toBe(170000)
        ->and($foreign->componentsCents['semester_fee'])->toBe(320000)
        ->and($foreign->ciuContributionCents)->toBe(0)
        ->and($calculator->domicileCategory('CH', null, 'TI'))->toBe('swiss');
});

test('an unknown field group falls back to the default group of the CIU tariff', function (): void {
    $fees = (new SwissFeeCalculator(UNI_CH_FEES))->assess('CH', 'BE', 'TI', 'astronomy');

    expect($fees->ciuContributionCents)->toBe(1800000);
});

test('installments always add up and the due dates are spaced by months', function (): void {
    $planner = new InstallmentPlanner;

    expect($planner->split(10001, 3))->toBe([3335, 3333, 3333])
        ->and(array_sum($planner->split(99999, 7)))->toBe(99999)
        ->and($planner->split(500, 0))->toBe([500]);

    $dates = $planner->dueDates(CarbonImmutable::parse('2025-11-30'), 3, 1);

    expect(array_map(static fn (CarbonImmutable $d): string => $d->toDateString(), $dates))->toBe(['2025-11-30', '2025-12-30', '2026-01-30'])
        ->and($planner->firstDue('2025/2026', '09-30')->toDateString())->toBe('2025-09-30')
        ->and($planner->firstDue('2025/2026', '02-15')->toDateString())->toBe('2026-02-15');
});

test('the ANS-MUR file lists every student with the course of study and the fees paid', function (): void {
    $xml = (new InstitutionalExportBuilder)->ansMurXml('0123', '2025/2026', [[
        'matricola' => 'M2025000001', 'fiscal_code' => 'BNCGLI06C54F205X', 'last_name' => 'Bianchi', 'first_name' => 'Giulia', 'birth_date' => '2006-03-14', 'program_code' => 'L8-ING-INF',
        'ministerial_class' => 'L-8', 'cohort_year' => 2025, 'study_year' => 1, 'status' => 'active_in_course', 'credits' => 40, 'enrolled' => true, 'fees_paid' => 156.0,
    ]]);
    $document = simplexml_load_string($xml);

    expect($document)->not->toBeFalse()
        ->and((string) $document['codiceAteneo'])->toBe('0123')
        ->and((string) $document['totaleStudenti'])->toBe('1')
        ->and((string) $document->Studente->Matricola)->toBe('M2025000001')
        ->and((string) $document->Studente->CorsoDiStudio['classe'])->toBe('L-8')
        ->and((string) $document->Studente->CorsoDiStudio->IscrittoAnnoAccademico)->toBe('S')
        ->and((string) $document->Studente->CorsoDiStudio->ImportoVersato)->toBe('156.00');
});

test('the 730 precompilato export totals the paid university expenses in XML and CSV', function (): void {
    $result = (new InstitutionalExportBuilder)->precompilato730('80012345678', 2026, [
        ['student_fiscal_code' => 'BNCGLI06C54F205X', 'payer_fiscal_code' => 'BNCPLA70A01H501Z', 'iuv' => '00000000012', 'paid_on' => '2026-01-10', 'amount' => 140.0, 'component' => 'regional_tax'],
        ['student_fiscal_code' => 'RSSMRC06L02H501Y', 'payer_fiscal_code' => null, 'iuv' => null, 'paid_on' => '2026-02-01', 'amount' => 433.33, 'component' => 'tuition'],
    ]);
    $lines = explode("\n", trim($result['csv']));

    expect($result['rows'])->toBe(2)
        ->and($result['total'])->toBe(573.33)
        ->and($lines)->toHaveCount(3)
        ->and($lines[0])->toStartWith('anno_imposta,codice_fiscale_studente')
        ->and($lines[2])->toContain('RSSMRC06L02H501Y,RSSMRC06L02H501Y')
        ->and((string) simplexml_load_string($result['xml'])->TotaleImporto)->toBe('573.33');
});

test('the SIUS / SHIS file is a semicolon CSV with the federal identifier', function (): void {
    $csv = (new InstitutionalExportBuilder)->siusShisCsv('SUPSI', '2025/2026', [[
        'federal_id' => '756.1234.5678.97', 'matricola' => 'M2025000002', 'birth_date' => '2005-11-08', 'program_code' => 'BSC-INF', 'sius_code' => 'FH-BSC-INF', 'level' => 'bachelor',
        'cohort_year' => 2025, 'status' => 'active_in_course', 'credits' => 27, 'canton_of_origin' => 'ZH', 'domicile_country' => 'CH',
    ]]);
    $lines = explode("\n", trim($csv));

    expect($lines[0])->toStartWith('hochschule;studienjahr;ahv_bfs_id')
        ->and($lines[1])->toBe('SUPSI;2025/2026;756.1234.5678.97;M2025000002;2005-11-08;BSC-INF;FH-BSC-INF;bachelor;2025;active_in_course;27;ZH;CH');
});

test('the CIU invoice groups the contributions by debtor canton', function (): void {
    $invoice = (new InstitutionalExportBuilder)->ciuInvoice('2025/2026', [
        ['canton' => 'ZH', 'matricola' => 'M1', 'student' => 'Keller Lena', 'program' => 'BSC-INF', 'field_group' => 'engineering', 'amount' => 18000.0],
        ['canton' => 'BE', 'matricola' => 'M2', 'student' => 'Muster Hans', 'program' => 'BSC-INF', 'field_group' => 'engineering', 'amount' => 18000.0],
        ['canton' => 'ZH', 'matricola' => 'M3', 'student' => 'Meier Eva', 'program' => 'BSC-INF', 'field_group' => 'engineering', 'amount' => 18000.0],
    ]);

    expect(array_column($invoice['invoices'], 'debtor_canton'))->toBe(['BE', 'ZH'])
        ->and($invoice['invoices'][1]['total'])->toBe(36000.0)
        ->and($invoice['invoices'][1]['lines'])->toHaveCount(2)
        ->and($invoice['total'])->toBe(54000.0);
});

test('the Open Badge credential carries an integrity hash of its canonical JSON', function (): void {
    $builder = new OpenBadgeBuilder;
    $args = [
        '0198c000-0000-7000-8000-000000000001', ['https://www.w3.org/ns/credentials/v2'], ['name' => 'Universita Demo', 'url' => 'https://demo.example'],
        ['id' => '0198c000-0000-7000-8000-000000000002', 'family_name' => 'Bianchi', 'given_name' => 'Giulia', 'matricola' => 'M2025000001'],
        ['name' => 'Ingegneria Informatica', 'level' => 'bachelor', 'credits' => 180, 'grade' => '110/110 e Lode', 'language' => 'it'], CarbonImmutable::parse('2028-07-20 10:00:00'),
    ];
    $result = $builder->build(...$args);

    expect($result['credential']['type'])->toBe(['VerifiableCredential', 'OpenBadgeCredential'])
        ->and($result['credential']['credentialSubject']['result'][0]['value'])->toBe('110/110 e Lode')
        ->and($result['hash'])->toBe(hash('sha256', (new FeqSealer)->canonical($result['credential'])))
        ->and($builder->build(...$args)['hash'])->toBe($result['hash']);

    $args[4]['grade'] = '110/110';

    expect($builder->build(...$args)['hash'])->not->toBe($result['hash']);
});
