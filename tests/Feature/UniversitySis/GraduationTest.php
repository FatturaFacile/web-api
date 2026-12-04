<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\UniversitySis\Models\CareerEvent;
use Modules\UniversitySis\Models\DiplomaSupplement;
use Modules\UniversitySis\Models\StudentCareer;

require_once __DIR__.'/UniSupport.php';

uses(RefreshDatabase::class);

function uniPdfA(bool $conformant = true): UploadedFile
{
    $xmp = $conformant ? '<x:xmpmeta xmlns:x="adobe:ns:meta/"><rdf:RDF><rdf:Description xmlns:pdfaid="http://www.aiim.org/pdfa/ns/id/"><pdfaid:part>1</pdfaid:part><pdfaid:conformance>B</pdfaid:conformance></rdf:Description></rdf:RDF></x:xmpmeta>' : '';

    return UploadedFile::fake()->createWithContent('thesis.pdf', "%PDF-1.7\n{$xmp}\n%%EOF");
}

/**
 * An Italian program of 18 credits with a student who passed both exams (28 and 30L).
 *
 * @return array{program: array<string, mixed>, career: array<string, mixed>}
 */
function uniGraduand(object $test): array
{
    $program = uniProgram($test, ['required_credits_cfu_ects' => 18, 'credit_rules' => [['category' => 'TAF_A', 'min' => 18, 'max' => null]], 'graduation_formula' => ['final_exam_credits' => 0]]);
    $a1 = uniCourse($test, $program['id'], 'A1', 12, 'TAF_A');
    $a2 = uniCourse($test, $program['id'], 'A2', 6, 'TAF_A');
    $career = uniEnroll($test, $program['id']);
    uniPass($test, $career['id'], $a1['id'], 28);
    uniPass($test, $career['id'], $a2['id'], 30, true);

    return ['program' => $program, 'career' => $career];
}

/**
 * Takes a thesis to the scheduled graduation session.
 *
 * @return array<string, mixed>
 */
function uniScheduledThesis(object $test, string $careerId, string $date = '2026-07-20'): array
{
    $thesis = $test->postJson(UNI_API."/careers/{$careerId}/thesis", ['thesis_title' => 'Distributed ledgers for universities', 'co_supervisor_name' => 'Dr. Marta Conti'])->assertCreated()->json('data');
    $test->postJson(UNI_API."/thesis/{$thesis['id']}/approve-supervisor")->assertOk();
    $test->postJson(UNI_API."/thesis/{$thesis['id']}/plagiarism", ['similarity_score' => 12.5])->assertOk();
    $test->post(UNI_API."/thesis/{$thesis['id']}/deposit", ['file' => uniPdfA()], ['Accept' => 'application/json'])->assertOk();

    return $test->postJson(UNI_API."/thesis/{$thesis['id']}/schedule", ['graduation_session_date' => $date])->assertOk()->json('data');
}

test('the thesis goes through supervisor approval, plagiarism check and PDF/A deposit', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $g = uniGraduand($this);
    $path = UNI_API."/careers/{$g['career']['id']}/thesis";

    $thesis = $this->postJson($path, ['thesis_title' => 'Distributed ledgers'])->assertCreated()->assertJsonPath('data.status', 'requested')->assertJsonPath('data.has_pdfa', false)->json('data');
    $this->postJson($path, ['thesis_title' => 'Another'])->assertUnprocessable()->assertJsonPath('code', 'thesis_exists');
    $deposit = fn (UploadedFile $file) => $this->post(UNI_API."/thesis/{$thesis['id']}/deposit", ['file' => $file], ['Accept' => 'application/json']);

    $deposit(uniPdfA())->assertUnprocessable()->assertJsonPath('code', 'thesis_invalid_state');
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/approve-supervisor")->assertOk()->assertJsonPath('data.status', 'supervisor_approved');
    $deposit(uniPdfA())->assertUnprocessable()->assertJsonPath('code', 'plagiarism_not_checked');
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/plagiarism", ['similarity_score' => 40])->assertOk()->assertJsonPath('data.plagiarism_similarity_score', 40);
    $deposit(uniPdfA())->assertUnprocessable()->assertJsonPath('code', 'plagiarism_above_threshold');
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/plagiarism", ['similarity_score' => 12.5])->assertOk();
    $deposit(uniPdfA(false))->assertUnprocessable()->assertJsonPath('code', 'pdfa_invalid');

    $deposited = $deposit(uniPdfA())->assertOk()->assertJsonPath('data.status', 'deposited')->assertJsonPath('data.has_pdfa', true)->json('data');

    expect($deposited['pdfa_sha256'])->toMatch('/^[0-9a-f]{64}$/');
    Storage::disk('local')->assertExists("university/{$this->tenant->id}/thesis/{$thesis['id']}.pdf");
});

test('the graduation session needs the deposited thesis and all the credits but the final exam', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $program = uniProgram($this, ['required_credits_cfu_ects' => 18, 'credit_rules' => [['category' => 'TAF_A', 'min' => 18, 'max' => null]], 'graduation_formula' => ['final_exam_credits' => 3]]);
    $a1 = uniCourse($this, $program['id'], 'A1', 12, 'TAF_A');
    uniCourse($this, $program['id'], 'A2', 6, 'TAF_A');
    $career = uniEnroll($this, $program['id']);
    $thesis = $this->postJson(UNI_API."/careers/{$career['id']}/thesis", ['thesis_title' => 'Short'])->assertCreated()->json('data');
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/schedule", ['graduation_session_date' => '2026-07-20'])->assertUnprocessable()->assertJsonPath('code', 'thesis_invalid_state');
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/approve-supervisor")->assertOk();
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/plagiarism", ['similarity_score' => 5])->assertOk();
    $this->post(UNI_API."/thesis/{$thesis['id']}/deposit", ['file' => uniPdfA()], ['Accept' => 'application/json'])->assertOk();
    uniPass($this, $career['id'], $a1['id'], 27);

    $this->postJson(UNI_API."/thesis/{$thesis['id']}/schedule", ['graduation_session_date' => '2026-07-20'])->assertUnprocessable()->assertJsonPath('code', 'credits_insufficient')->assertJsonPath('context.missing', 3);
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/schedule", ['graduation_session_date' => '2026-01-01'])->assertUnprocessable()->assertJsonValidationErrors(['graduation_session_date']);
});

test('the degree gets the exact base, the commission points, the bilingual supplement and the Open Badge', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $g = uniGraduand($this);
    $thesis = uniScheduledThesis($this, $g['career']['id']);
    $graduate = UNI_API."/thesis/{$thesis['id']}/graduate";
    $payload = ['graduation_date' => '2026-07-20', 'commission_bonus_points' => 2, 'commission_laude' => false, 'primary_language' => 'it', 'virtual_stamp_duty_auth' => 'AUT-2026/0001'];

    $this->postJson($graduate, array_diff_key($payload, ['virtual_stamp_duty_auth' => 1]))->assertUnprocessable()->assertJsonPath('code', 'virtual_stamp_duty_missing');
    $result = $this->postJson($graduate, $payload)->assertOk()->assertJsonPath('data.thesis.status', 'graduated')->assertJsonPath('data.thesis.final_grade_display', '109/110')->json('data');

    expect($result['thesis']['starting_weighted_base_110'])->toEqual(107.31)
        ->and($result['thesis']['final_grade_numeric'])->toEqual(109.0)
        ->and($result['thesis']['virtual_stamp_duty_auth'])->toBe('AUT-2026/0001')
        ->and($result['supplement']['sections'])->toHaveCount(8)
        ->and($result['supplement']['sections'][0]['title'])->toBe(['it' => 'Informazioni sul titolare del titolo', 'en' => 'Information identifying the holder of the qualification'])
        ->and($result['supplement']['open_badge']['type'])->toBe(['VerifiableCredential', 'OpenBadgeCredential'])
        ->and($result['supplement']['verifiable_credential_hash'])->toMatch('/^[0-9a-f]{64}$/');

    $fields = collect($result['supplement']['sections'])->pluck('fields')->flatten(1)->keyBy('key');

    expect($fields['family_name']['label'])->toBe(['it' => 'Cognome', 'en' => 'Family name'])
        ->and($fields['overall_classification']['value'])->toBe('109/110')
        ->and($fields['thesis_title']['value'])->toBe('Distributed ledgers for universities')
        ->and($fields['courses']['value'])->toHaveCount(2)
        ->and($fields['grading_scheme']['value']['en'])->toContain('18 (pass) to 30');

    $career = StudentCareer::query()->findOrFail($g['career']['id']);

    expect($career->enrollment_status->value)->toBe('graduated')
        ->and((float) $career->projected_graduation_base)->toEqual(107.31)
        ->and(CareerEvent::query()->where('student_career_id', $career->id)->where('event_type', 'graduation')->count())->toBe(1);
    $this->postJson($graduate, $payload)->assertUnprocessable()->assertJsonPath('code', 'thesis_invalid_state');
});

test('the honours need the full 110 and the starting base counts the in-course and honours bonus', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $g = uniGraduand($this);
    $thesis = uniScheduledThesis($this, $g['career']['id']);
    $graduate = UNI_API."/thesis/{$thesis['id']}/graduate";
    $payload = ['graduation_date' => '2026-07-20', 'commission_bonus_points' => 2, 'commission_laude' => true, 'primary_language' => 'de', 'virtual_stamp_duty_auth' => 'AUT-1'];

    $this->postJson($graduate, $payload)->assertUnprocessable()->assertJsonPath('code', 'laude_requires_full_marks');
    $this->postJson($graduate, ['commission_bonus_points' => 9] + $payload)->assertUnprocessable()->assertJsonPath('code', 'commission_bonus_out_of_range');
    expect($this->getJson(UNI_API."/careers/{$g['career']['id']}")->json('data.career.enrollment_status'))->toBe('active_in_course');

    $this->postJson($graduate, ['commission_bonus_points' => 3] + $payload)->assertOk()->assertJsonPath('data.thesis.final_grade_display', '110/110 e Lode')->assertJsonPath('data.thesis.commission_laude', true)
        ->assertJsonPath('data.supplement.primary_language', 'de')->assertJsonPath('data.supplement.sections.0.title.de', 'Angaben zur Person der Abschlussinhaberin oder des Abschlussinhabers');
});

test('the supplement is rendered as printable bilingual HTML and the badge as JSON-LD', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $g = uniGraduand($this);
    $thesis = uniScheduledThesis($this, $g['career']['id']);
    $this->postJson(UNI_API."/thesis/{$thesis['id']}/graduate", ['graduation_date' => '2026-07-20', 'commission_bonus_points' => 0, 'primary_language' => 'fr', 'virtual_stamp_duty_auth' => 'AUT-2'])->assertOk();

    $html = $this->get(UNI_API."/thesis/{$thesis['id']}/diploma-supplement?format=html")->assertOk();

    expect($html->headers->get('Content-Type'))->toContain('text/html')
        ->and($html->getContent())->toContain('<html lang="fr">')->toContain('Test Program')->toContain('Informations sur le titulaire du diplôme')->toContain('Information identifying the holder of the qualification');

    $badge = $this->get(UNI_API."/thesis/{$thesis['id']}/open-badge")->assertOk();
    $supplement = DiplomaSupplement::query()->firstOrFail();

    expect($badge->headers->get('Content-Type'))->toContain('application/ld+json')
        ->and($badge->headers->get('X-Credential-Hash'))->toBe($supplement->verifiable_credential_hash)
        ->and(json_decode((string) $badge->getContent(), true)['credentialSubject']['achievement']['achievementType'])->toBe('Degree');
});

test('a Swiss degree is graded on the 1 to 6 scale and needs no stamp duty', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $program = uniSwissProgram($this, ['required_credits_cfu_ects' => 12, 'credit_rules' => [['category' => 'CORE', 'min' => 6]]]);
    $c1 = uniCourse($this, $program['id'], 'C1', 6, 'CORE');
    $c2 = uniCourse($this, $program['id'], 'C2', 6, 'CORE');
    $career = uniEnroll($this, $program['id'], ['tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'TI', 'isee_u_value' => null]);
    uniPass($this, $career['id'], $c1['id'], 5.5);
    uniPass($this, $career['id'], $c2['id'], 6.0);
    $thesis = uniScheduledThesis($this, $career['id']);

    $result = $this->postJson(UNI_API."/thesis/{$thesis['id']}/graduate", ['graduation_date' => '2026-07-20', 'primary_language' => 'de'])->assertOk()->json('data');

    expect($result['thesis']['final_grade_display'])->toBe('5.75')
        ->and($result['thesis']['starting_weighted_base_110'])->toEqual(5.75)
        ->and($result['thesis']['commission_laude'])->toBeFalse()
        ->and($result['supplement']['sections'][2]['fields'][0]['value']['de'])->toBe('Erster Zyklus - Bachelor');
});

test('a degree needs at least one graded exam', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $program = uniProgram($this, ['required_credits_cfu_ects' => 6, 'credit_rules' => [['category' => 'TAF_A', 'min' => 6]]]);
    $course = uniCourse($this, $program['id'], 'A1', 6, 'TAF_A');
    $career = uniEnroll($this, $program['id']);
    $this->postJson(UNI_API."/careers/{$career['id']}/transfer-in", ['institution' => 'Other University', 'items' => [['course_module_id' => $course['id']]]])->assertOk();
    $thesis = uniScheduledThesis($this, $career['id']);

    $this->postJson(UNI_API."/thesis/{$thesis['id']}/graduate", ['graduation_date' => '2026-07-20', 'primary_language' => 'it', 'virtual_stamp_duty_auth' => 'AUT-3'])->assertUnprocessable()->assertJsonPath('code', 'no_graded_exams');
    $this->getJson(UNI_API."/thesis/{$thesis['id']}/diploma-supplement")->assertNotFound()->assertJsonPath('code', 'supplement_not_found');
});

test('the graduation overview lists the theses of a career and the registrar lists every session', function (): void {
    uniSetUp($this);
    Storage::fake('local');
    $g = uniGraduand($this);
    $thesis = uniScheduledThesis($this, $g['career']['id']);

    $this->getJson(UNI_API."/careers/{$g['career']['id']}/graduation")->assertOk()->assertJsonCount(1, 'data.theses')->assertJsonPath('data.theses.0.id', $thesis['id'])->assertJsonPath('data.supplement_thesis_ids', []);
    $this->getJson(UNI_API.'/thesis?status=scheduled')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(UNI_API.'/dashboard')->assertOk()->assertJsonPath('data.graduations_scheduled', 1);
});
