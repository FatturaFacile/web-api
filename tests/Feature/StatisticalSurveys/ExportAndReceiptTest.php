<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\StatisticalSurveys\Models\DeclarationRun;

require_once __DIR__.'/StatSurveysSupport.php';

uses(RefreshDatabase::class);

/**
 * The SCI/PMI obligation of a company with 50 000 of goods revenue, compiled.
 *
 * @return array{id: string, run: array<string, mixed>}
 */
function ssExportable(object $test, ?string $format = null): array
{
    Storage::fake('local');
    ssSetUp($test);
    $revenue = ssAccount($test->tenant, '40.01', 'Ricavi delle vendite di merci');
    $bank = ssAccount($test->tenant, '18.01', 'Banca');
    ssEntry($test->tenant, '2026-03-10', [[$bank, 50000, 0], [$revenue, 0, 50000]]);
    $id = ssObligation($test);
    $run = (array) $test->postJson(SS_API.'/obligations/'.$id.'/compile', $format === null ? [] : ['export_format' => $format])->assertCreated()->json('data');

    return ['id' => $id, 'run' => $run];
}

test('the official XML file is streamed with its content type and file name and the obligation is validated', function (): void {
    ['id' => $id, 'run' => $run] = ssExportable($this);

    $response = $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();
    $content = $response->streamedContent();

    expect($response->headers->get('Content-Type'))->toContain('application/xml')
        ->and($response->headers->get('Content-Disposition'))->toContain('istat_sci_pmi_2026_run1.xml')
        ->and($content)->toContain('<Indata')
        ->and($content)->toContain('rilevazione="ISTAT_SCI_PMI"')
        ->and($content)->toContain('<Campo code="revenues_goods" unit="EUR" scale="1000">50</Campo>');

    $stored = DeclarationRun::withoutGlobalScopes()->findOrFail($run['id']);
    expect($stored->generated_file_checksum)->toBe(hash('sha256', $content));
    $this->getJson(SS_API.'/obligations/'.$id)->assertOk()->assertJsonPath('data.status', 'VALIDATED')->assertJsonPath('data.latest_run.has_file', true);
});

test('the declared figures are exported in the official unit', function (): void {
    ['run' => $run] = ssExportable($this);
    $field = ssField($run, 'revenues_goods');
    $this->patchJson(SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'], ['manual_override_value' => 61000, 'override_reason' => 'Late invoice'])->assertOk();

    $content = $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk()->streamedContent();

    expect($content)->toContain('<Campo code="revenues_goods" unit="EUR" scale="1000">61</Campo>');
});

test('the CSV export lists one semicolon separated record per field', function (): void {
    ['run' => $run] = ssExportable($this, 'ISTAT_CSV');

    $response = $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();

    expect($response->headers->get('Content-Type'))->toContain('text/csv')
        ->and($response->headers->get('Content-Disposition'))->toContain('.csv')
        ->and($response->streamedContent())->toContain('F;ISTAT_SCI_PMI;2026;SCI_A_REVENUES;revenues_goods;EUR;1000;50');
});

test('the XLSX export is a spreadsheet file', function (): void {
    ['run' => $run] = ssExportable($this, 'ISTAT_XLSX');

    $response = $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();

    expect($response->headers->get('Content-Type'))->toContain('spreadsheetml.sheet')
        ->and(substr($response->streamedContent(), 0, 2))->toBe('PK');
});

test('an export format of another authority is refused', function (): void {
    ssSetUp($this);
    $id = ssObligation($this);

    $this->postJson(SS_API.'/obligations/'.$id.'/compile', ['export_format' => 'UST_CSV'])->assertUnprocessable()->assertJsonPath('code', 'invalid_export_format');
});

test('the Swissdec wage statistics file carries anonymised employee records', function (): void {
    Storage::fake('local');
    ssSetUp($this, country: 'CH');
    $employee = ssEmployee($this->tenant, 'E1', ['first_name' => 'Giulia', 'full_name' => 'Giulia Rossi', 'nationality' => 'CH', 'gender' => 'F']);
    ssPayslip($this->tenant, $employee, 2026, 10, 5000);
    $id = ssObligation($this, ['authority' => 'UST_BFS_CH', 'survey_code' => 'LSE_RSS', 'periodicity' => 'BIENNIAL_EVEN_YEARS', 'reference_period' => '2026', 'mandatory_deadline' => '2026-12-15']);
    $run = ssCompile($this, $id);

    $content = $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk()->streamedContent();

    expect($run['export_format'])->toBe('SWISSDEC_ELM_XML')
        ->and($content)->toContain('<ElmStatistics xmlns="http://www.swissdec.ch/schema/elm/statistics/2.0"')
        ->and($content)->toContain('<Employees count="1">')
        ->and($content)->toContain('<standardizedGross>5000</standardizedGross>')
        ->and($content)->toContain('<gender>F</gender>')
        ->and($content)->not->toContain('Giulia')
        ->and($content)->not->toContain('Rossi');
});

test('changing a figure invalidates the generated file and reopens the validation', function (): void {
    ['id' => $id, 'run' => $run] = ssExportable($this);
    $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();
    $field = ssField($run, 'revenues_goods');

    $response = $this->patchJson(SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'], ['manual_override_value' => 60000, 'override_reason' => 'Correction'])->assertOk();

    expect($response->json('data.has_file'))->toBeFalse()
        ->and($response->json('data.obligation.status'))->toBe('DRAFT_COMPILED');
    $this->getJson(SS_API.'/obligations/'.$id)->assertOk()->assertJsonPath('data.status', 'DRAFT_COMPILED');
});

test('the submission needs the official file first', function (): void {
    ['run' => $run] = ssExportable($this);

    $this->postJson(SS_API.'/runs/'.$run['id'].'/submit-receipt', ['protocol_receipt_number' => 'ISTAT-2026-0001'])->assertUnprocessable()->assertJsonPath('code', 'export_required');
});

test('the protocol receipt is recorded with its file and the obligation is acknowledged and frozen', function (): void {
    ['id' => $id, 'run' => $run] = ssExportable($this);
    $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();

    $response = $this->post(SS_API.'/runs/'.$run['id'].'/submit-receipt', [
        'protocol_receipt_number' => 'ISTAT-2027-0042', 'submitted_at' => '2027-01-17T10:30:00+00:00', 'receipt_file' => UploadedFile::fake()->create('receipt.pdf', 120, 'application/pdf'),
    ], ['Accept' => 'application/json'])->assertOk();

    expect($response->json('data.protocol_receipt_number'))->toBe('ISTAT-2027-0042')
        ->and($response->json('data.has_receipt_attachment'))->toBeTrue()
        ->and($response->json('data.submitted_at'))->toStartWith('2027-01-17T10:30:00')
        ->and($response->json('data.obligation.status'))->toBe('ACKNOWLEDGED');

    $stored = DeclarationRun::withoutGlobalScopes()->findOrFail($run['id']);
    Storage::disk('local')->assertExists((string) $stored->receipt_attachment_path);
    $this->postJson(SS_API.'/obligations/'.$id.'/compile')->assertStatus(409)->assertJsonPath('code', 'obligation_frozen');
    $this->getJson(SS_API.'/dashboard')->assertOk()->assertJsonPath('data.submitted', 1);
});

test('a submission that the authority has not confirmed yet is only submitted', function (): void {
    ['run' => $run] = ssExportable($this);
    $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();

    $this->postJson(SS_API.'/runs/'.$run['id'].'/submit-receipt', ['protocol_receipt_number' => 'PENDING-1', 'acknowledged' => false])
        ->assertOk()->assertJsonPath('data.obligation.status', 'SUBMITTED');
});

test('the receipt needs a protocol number and a valid file', function (): void {
    ['run' => $run] = ssExportable($this);
    $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();

    $this->postJson(SS_API.'/runs/'.$run['id'].'/submit-receipt', [])->assertUnprocessable()->assertJsonValidationErrors(['protocol_receipt_number']);
    $this->post(SS_API.'/runs/'.$run['id'].'/submit-receipt', ['protocol_receipt_number' => 'X', 'receipt_file' => UploadedFile::fake()->create('virus.exe', 10)], ['Accept' => 'application/json'])
        ->assertUnprocessable()->assertJsonValidationErrors(['receipt_file']);
});

test('only the latest run can be submitted', function (): void {
    ['id' => $id, 'run' => $run] = ssExportable($this);
    $this->get(SS_API.'/runs/'.$run['id'].'/export')->assertOk();
    ssCompile($this, $id);

    $this->postJson(SS_API.'/runs/'.$run['id'].'/submit-receipt', ['protocol_receipt_number' => 'OLD-1'])->assertStatus(409)->assertJsonPath('code', 'run_not_latest');
});
