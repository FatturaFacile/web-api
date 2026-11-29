<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/StatSurveysSupport.php';

uses(RefreshDatabase::class);

test('an obligation is scheduled with its statutory deadline and a pending status', function (): void {
    ssSetUp($this);

    $this->postJson(SS_API.'/obligations', ssObligationPayload())
        ->assertCreated()
        ->assertJsonPath('data.survey_code', 'ISTAT_SCI_PMI')
        ->assertJsonPath('data.status', 'PENDING')
        ->assertJsonPath('data.mandatory_deadline', '2027-06-30')
        ->assertJsonPath('data.is_sanctionable', true)
        ->assertJsonPath('data.is_overdue', false)
        ->assertJsonPath('data.latest_run', null);
});

test('the survey must belong to the authority and the period must fit the periodicity', function (): void {
    ssSetUp($this);

    $this->postJson(SS_API.'/obligations', ssObligationPayload(['authority' => 'UST_BFS_CH']))->assertUnprocessable()->assertJsonPath('code', 'survey_authority_mismatch');
    $this->postJson(SS_API.'/obligations', ssObligationPayload(['survey_code' => 'ISTAT_VELA', 'periodicity' => 'QUARTERLY', 'reference_period' => '2026-07']))->assertUnprocessable()->assertJsonPath('code', 'invalid_reference_period');
    $this->postJson(SS_API.'/obligations', ssObligationPayload(['reference_period' => 'abc']))->assertUnprocessable()->assertJsonValidationErrors(['reference_period']);
});

test('the wage structure survey is collected in even years only', function (): void {
    ssSetUp($this, country: 'CH');
    $payload = ['authority' => 'UST_BFS_CH', 'survey_code' => 'LSE_RSS', 'periodicity' => 'BIENNIAL_EVEN_YEARS', 'mandatory_deadline' => '2027-12-15'];

    $this->postJson(SS_API.'/obligations', ssObligationPayload($payload + ['reference_year' => 2027, 'reference_period' => '2027']))->assertUnprocessable()->assertJsonPath('code', 'biennial_even_year_required');
    $this->postJson(SS_API.'/obligations', ssObligationPayload($payload + ['reference_year' => 2026, 'reference_period' => '2026']))->assertCreated();
});

test('the same survey and period is scheduled once', function (): void {
    ssSetUp($this);
    ssObligation($this);

    $this->postJson(SS_API.'/obligations', ssObligationPayload())->assertStatus(409)->assertJsonPath('code', 'duplicate_obligation');
});

test('the list is filtered by authority, survey, year, status and deadline alert', function (): void {
    ssSetUp($this);
    ssObligation($this, ['mandatory_deadline' => '2027-01-10']);
    ssObligation($this, ['survey_code' => 'ISTAT_FOI', 'periodicity' => 'MONTHLY', 'reference_period' => '2026-12', 'mandatory_deadline' => '2027-01-25']);
    ssObligation($this, ['authority' => 'UST_BFS_CH', 'survey_code' => 'WS', 'mandatory_deadline' => '2027-06-30']);

    $this->getJson(SS_API.'/obligations')->assertOk()->assertJsonPath('meta.total', 3);
    $this->getJson(SS_API.'/obligations?authority=UST_BFS_CH')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.survey_code', 'WS');
    $this->getJson(SS_API.'/obligations?survey_code=ISTAT_FOI')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(SS_API.'/obligations?alert=overdue')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.is_overdue', true);
    $this->getJson(SS_API.'/obligations?alert=upcoming')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.survey_code', 'ISTAT_FOI');
    $this->getJson(SS_API.'/obligations?status=VALIDATED')->assertOk()->assertJsonPath('meta.total', 0);
});

test('the dashboard counts active, upcoming, sanctionable, overdue and submitted obligations', function (): void {
    ssSetUp($this);
    ssObligation($this, ['mandatory_deadline' => '2027-01-10']);
    ssObligation($this, ['survey_code' => 'ISTAT_FOI', 'periodicity' => 'MONTHLY', 'reference_period' => '2026-12', 'mandatory_deadline' => '2027-01-25']);
    ssObligation($this, ['survey_code' => 'ISTAT_DETT', 'periodicity' => 'MONTHLY', 'reference_period' => '2026-11', 'mandatory_deadline' => '2027-09-25', 'is_sanctionable' => false]);

    $this->getJson(SS_API.'/dashboard')->assertOk()
        ->assertJsonPath('data.active', 3)
        ->assertJsonPath('data.upcoming_30_days', 1)
        ->assertJsonPath('data.overdue', 1)
        ->assertJsonPath('data.sanctionable_alerts', 2)
        ->assertJsonPath('data.submitted', 0);
});

test('the statutory calendar of a year is generated for the Italian surveys and is idempotent', function (): void {
    ssSetUp($this);

    // SCI/PMI 1 + VELA 4 + FOI 12 + DETT 12
    $this->postJson(SS_API.'/obligations/seed-calendar', ['year' => 2027, 'authorities' => ['ISTAT_IT'], 'include_all' => true])
        ->assertCreated()
        ->assertJsonCount(29, 'data.created')
        ->assertJsonPath('data.skipped', 0);
    $this->postJson(SS_API.'/obligations/seed-calendar', ['year' => 2027, 'authorities' => ['ISTAT_IT'], 'include_all' => true])
        ->assertCreated()
        ->assertJsonCount(0, 'data.created')
        ->assertJsonPath('data.skipped', 29);
});

test('the Swiss calendar has the wage structure survey in even years only', function (): void {
    ssSetUp($this, country: 'CH');

    // LSE 1 + BESTA 4 + WS 1 + HESTA 12 in an even year, without LSE in an odd one
    $this->postJson(SS_API.'/obligations/seed-calendar', ['year' => 2026, 'authorities' => ['UST_BFS_CH'], 'include_all' => true])->assertCreated()->assertJsonCount(18, 'data.created');
    $this->postJson(SS_API.'/obligations/seed-calendar', ['year' => 2027, 'authorities' => ['UST_BFS_CH'], 'include_all' => true])->assertCreated()->assertJsonCount(17, 'data.created');
});

test('the calendar leaves out the surveys without a source in the company unless all are requested', function (): void {
    ssSetUp($this);

    // no employees, invoices, counter sales or stays: only SCI/PMI remains for Italy
    $this->postJson(SS_API.'/obligations/seed-calendar', ['year' => 2027])->assertCreated()->assertJsonCount(1, 'data.created');
});

test('the authority follows the country of the company when none is requested', function (): void {
    ssSetUp($this, country: 'CH');

    $response = $this->postJson(SS_API.'/obligations/seed-calendar', ['year' => 2026, 'include_all' => true])->assertCreated();

    expect(collect($response->json('data.created'))->pluck('authority')->unique()->all())->toBe(['UST_BFS_CH']);
});

test('an obligation is changed until it is submitted and deleted with its runs', function (): void {
    ssSetUp($this);
    $id = ssObligation($this);

    $this->putJson(SS_API.'/obligations/'.$id, ['mandatory_deadline' => '2027-07-15', 'notes' => 'Extension granted'])
        ->assertOk()->assertJsonPath('data.mandatory_deadline', '2027-07-15')->assertJsonPath('data.notes', 'Extension granted');

    ssCompile($this, $id);
    $this->deleteJson(SS_API.'/obligations/'.$id)->assertOk();
    $this->getJson(SS_API.'/obligations/'.$id)->assertNotFound();
});

test('a submitted obligation is frozen', function (): void {
    ssSetUp($this);
    $id = ssObligation($this);
    ssObligationRow($id)->forceFill(['status' => 'ACKNOWLEDGED'])->save();

    $this->putJson(SS_API.'/obligations/'.$id, ['notes' => 'x'])->assertStatus(409)->assertJsonPath('code', 'obligation_frozen');
    $this->deleteJson(SS_API.'/obligations/'.$id)->assertStatus(409)->assertJsonPath('code', 'obligation_frozen');
    $this->postJson(SS_API.'/obligations/'.$id.'/compile')->assertStatus(409)->assertJsonPath('code', 'obligation_frozen');
});

test('a company never sees the obligations of another company', function (): void {
    ssSetUp($this);
    $id = ssObligation($this);
    $other = treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(SS_API.'/obligations')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(SS_API.'/obligations/'.$id)->assertNotFound();
    $this->putJson(SS_API.'/obligations/'.$id, ['notes' => 'x'])->assertNotFound();
    expect($other)->not->toBeNull();
});

test('a member may read but not write the surveys', function (): void {
    ssSetUp($this, 'member');

    $this->getJson(SS_API.'/obligations')->assertOk();
    $this->postJson(SS_API.'/obligations', ssObligationPayload())->assertForbidden();
});

test('the catalog lists the surveys with their authority, periodicity and export formats', function (): void {
    ssSetUp($this);

    $response = $this->getJson(SS_API.'/catalog')->assertOk()->assertJsonCount(8, 'data.surveys');
    $lse = collect($response->json('data.surveys'))->firstWhere('survey_code', 'LSE_RSS');

    expect($lse['authority'])->toBe('UST_BFS_CH')
        ->and($lse['periodicity'])->toBe('BIENNIAL_EVEN_YEARS')
        ->and($lse['export_formats'])->toBe(['SWISSDEC_ELM_XML', 'UST_CSV']);
});
