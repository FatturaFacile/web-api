<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityMaintenance\Models\EightDAction;
use Modules\QualityMaintenance\Models\EightDReport;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => qmcSetUp($this));

/**
 * Opens the 8D of a fresh minor non-conformity and brings it to discipline D5.
 *
 * @return array{ncr: array<string, mixed>, report: array<string, mixed>}
 */
function qmcReportAtD5(object $test): array
{
    $ncr = qmcNcr($test);
    $report = $test->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/escalate-to-8d', ['target_date' => now()->addDays(30)->toDateString()])->assertCreated()->json('data');

    // The problem of the non-conformity fills the what; the quantity is the only thing D2 still needs.
    qmcFillEightD($test, $report['id'], 5);

    return ['ncr' => $ncr, 'report' => $test->getJson(QMC_API.'/eight-d/'.$report['id'])->assertOk()->assertJsonPath('data.current_discipline', 5)->json('data')];
}

/**
 * Adds the corrective action of D5 and answers its resource.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function qmcCorrectiveAction(object $test, string $reportId, array $overrides = []): array
{
    return $test->postJson(QMC_API.'/eight-d/'.$reportId.'/actions', $overrides + ['discipline' => 5, 'type' => 'corrective', 'title' => 'Replace the worn tool', 'target_date' => now()->addDays(20)->toDateString()])
        ->assertCreated()->json('data');
}

test('an 8D report is opened standalone without a non-conformity', function (): void {
    $report = $this->postJson(QMC_API.'/eight-d', ['title' => 'Recurring burrs', 'origin' => 'other', 'kind' => 'both', 'target_date' => now()->addDays(15)->toDateString()])->assertCreated()
        ->assertJsonPath('data.title', 'Recurring burrs')
        ->assertJsonPath('data.origin', 'other')
        ->assertJsonPath('data.kind', 'both')
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.current_discipline', 1)
        ->assertJsonPath('data.d2_problem', null)
        ->assertJsonPath('data.ncrs', [])
        ->assertJsonPath('data.leader_id', (string) $this->actor->id)
        ->json('data');

    expect($report['number'])->toStartWith('8D-')->and($report['is_overdue'])->toBeFalse();
});

test('an 8D report is validated and an 8D of origin NCR needs a non-conformity of the company', function (): void {
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d', ['origin' => 'other']), 'title');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d', ['title' => 'x', 'origin' => 'telepathy']), 'origin');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d', ['title' => 'x', 'kind' => 'sideways']), 'kind');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d', ['origin' => 'ncr']), 'ncr_ids');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d', ['origin' => 'ncr', 'ncr_ids' => [(string) Str::uuid()]]), 'ncr_ids.0');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d', ['title' => 'x', 'leader_id' => (string) Str::uuid()]), 'leader_id');

    expect(EightDReport::query()->count())->toBe(0);
});

test('an 8D report opened from non-conformities takes its title and links them', function (): void {
    $first = qmcNcr($this, ['title' => 'Cracked weld']);
    $second = qmcNcr($this, ['title' => 'Porous weld']);

    $report = $this->postJson(QMC_API.'/eight-d', ['ncr_ids' => [$first['id'], $second['id']]])->assertCreated()
        ->assertJsonPath('data.origin', 'ncr')
        ->assertJsonCount(2, 'data.ncrs')
        ->json('data');

    // The title and the problem come from the first of the linked non-conformities.
    expect($report['title'])->toMatch('/(Cracked|Porous) weld/')->and($report['d2_problem']['what'])->toBeIn(['Cracked weld', 'Porous weld']);

    $this->getJson(QMC_API.'/eight-d?ncr_id='.$second['id'])->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $report['id']);
});

test('the header of an active report changes and the origin cannot', function (): void {
    $report = qmcEightD($this);

    $this->putJson(QMC_API.'/eight-d/'.$report['id'], ['title' => 'New title', 'kind' => 'preventive', 'target_date' => now()->addDays(5)->toDateString()])->assertOk()
        ->assertJsonPath('data.title', 'New title')->assertJsonPath('data.kind', 'preventive');

    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'], ['origin' => 'audit']), 'origin');
});

test('a discipline cannot be saved before the report reaches it', function (): void {
    $report = qmcEightD($this);

    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/disciplines/4', ['why_chain' => ['x'], 'escape_point' => 'y']), 'discipline');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 5, 'type' => 'corrective', 'title' => 'Too early']), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$report['id'].'/disciplines/9', [])->assertNotFound();
});

test('each discipline can be left only when its data is complete', function (): void {
    $ncr = qmcNcr($this);
    $report = $this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/escalate-to-8d')->assertCreated()->json('data');
    $id = $report['id'];

    // D1: the leader of the team is mandatory.
    $this->putJson(QMC_API.'/eight-d/'.$id, ['leader_id' => null])->assertOk();
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/1', ['leader_id' => $this->actor->id, 'members' => [['user_id' => $this->actor->id, 'role' => 'quality']]])->assertOk()
        ->assertJsonPath('data.d1_team.leader_id', (string) $this->actor->id)->assertJsonPath('data.status', 'in_progress');
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 2);

    // D2: the quantity is missing (the what comes from the non-conformity).
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/2', ['how_many' => '7 of 100', 'where' => 'Line 2'])->assertOk()->assertJsonPath('data.d2_problem.how_many', '7 of 100')->assertJsonPath('data.d2_problem.what', null);
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/2', ['what' => 'Burrs on housings', 'how_many' => '7 of 100'])->assertOk();
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 3);

    // D3: at least one containment action.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/3', ['actions' => [['description' => 'Sort the lot', 'done' => true]]])->assertOk()->assertJsonCount(1, 'data.d3_containment.actions');
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 4);

    // D4: a why and the escape point.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/4', ['why_chain' => [' ', ''], 'escape_point' => 'Final inspection'])->assertOk()->assertJsonCount(0, 'data.d4_root_cause.why_chain');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/4', ['why_chain' => ['Worn tool', 'No wear check'], 'ishikawa' => ['machine' => ['Tool wear'], 'method' => ['No SOP']]])->assertOk();
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/4', ['why_chain' => ['Worn tool', 'No wear check'], 'escape_point' => 'Final inspection', 'ishikawa' => ['machine' => ['Tool wear']]])->assertOk()
        ->assertJsonPath('data.d4_root_cause.escape_point', 'Final inspection')->assertJsonPath('data.d4_root_cause.ishikawa.machine.0', 'Tool wear')->assertJsonPath('data.d4_root_cause.ishikawa.man', []);
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 5);

    // D5: at least one corrective action.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
});

test('the data of the earlier disciplines can still be corrected and the discipline data is validated', function (): void {
    ['report' => $report] = qmcReportAtD5($this);

    $this->putJson(QMC_API.'/eight-d/'.$report['id'].'/disciplines/2', ['what' => 'Burrs on housings, corrected', 'how_many' => '9 of 100'])->assertOk()->assertJsonPath('data.d2_problem.how_many', '9 of 100')->assertJsonPath('data.current_discipline', 5);

    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/disciplines/1', []), 'leader_id');
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/disciplines/4', ['why_chain' => ['1', '2', '3', '4', '5', '6']]), 'why_chain');
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/disciplines/3', ['actions' => [['responsible_id' => (string) $this->actor->id]]]), 'actions.0.description');
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/disciplines/7', ['items' => [['type' => 'prayer', 'description' => 'x']]]), 'items.0.type');
});

test('actions have a type that belongs to their discipline and corrective actions raise a real CAPA action', function (): void {
    ['ncr' => $ncr, 'report' => $report] = qmcReportAtD5($this);
    app(TenantContext::class)->setTenant($this->tenant);

    // Containment belongs to D3 only, corrective and preventive actions to the others.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 5, 'type' => 'containment', 'title' => 'x']), 'type');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 3, 'type' => 'corrective', 'title' => 'x']), 'type');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 1, 'type' => 'corrective', 'title' => 'x']), 'discipline');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 7, 'type' => 'preventive', 'title' => 'x']), 'discipline');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 5, 'type' => 'corrective']), 'title');
    expect(QmsCapaAction::query()->count())->toBe(0);

    $action = qmcCorrectiveAction($this, $report['id'], ['assignee_id' => (string) $this->actor->id]);

    expect($action['status'])->toBe('open')->and($action['capa_action_id'])->not->toBeNull()->and($action['discipline'])->toBe(5)->and($action['type'])->toBe('corrective');

    $capa = QmsCapaAction::query()->findOrFail($action['capa_action_id']);
    expect($capa->nonconformity_id)->toBe($ncr['id'])->and($capa->type)->toBe('corrective')->and($capa->owner_id)->toBe((string) $this->actor->id)->and($capa->status)->toBe('open')
        ->and($capa->due_date->toDateString())->toBe(now()->addDays(20)->toDateString());

    // The CAPA moves the non-conformity forward and shows up on it.
    $this->getJson(QMC_API.'/ncrs/'.$ncr['id'])->assertOk()
        ->assertJsonPath('data.status', 'capa_in_progress')
        ->assertJsonPath('data.effective_status', 'capa_in_progress')
        ->assertJsonCount(1, 'data.capa_actions')
        ->assertJsonPath('data.capa_actions.0.id', $capa->id);

    // A preventive action in D5 is also mirrored by a CAPA action.
    $preventive = $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 5, 'type' => 'preventive', 'title' => 'Add a wear check to the SOP'])->assertCreated()->json('data');
    expect(QmsCapaAction::query()->count())->toBe(2)->and(QmsCapaAction::query()->findOrFail($preventive['capa_action_id'])->type)->toBe('preventive');
});

test('a containment action of a standalone report raises no CAPA action', function (): void {
    $report = qmcEightD($this);
    qmcFillEightD($this, $report['id'], 3);

    // A containment action raises no CAPA.
    $containment = $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions', ['discipline' => 3, 'type' => 'containment', 'title' => 'Sort the stock'])->assertCreated()->json('data');
    expect($containment['capa_action_id'])->toBeNull();
    app(TenantContext::class)->setTenant($this->tenant);
    expect(QmsCapaAction::query()->count())->toBe(0);
});

test('an open action can be changed, started and cancelled and a cancelled one cancels its CAPA action', function (): void {
    ['report' => $report] = qmcReportAtD5($this);
    app(TenantContext::class)->setTenant($this->tenant);
    $action = qmcCorrectiveAction($this, $report['id']);

    $this->putJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'], ['title' => 'Replace the worn tool and the holder', 'status' => 'in_progress'])->assertOk()
        ->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.title', 'Replace the worn tool and the holder');
    expect(QmsCapaAction::query()->findOrFail($action['capa_action_id'])->status)->toBe('in_progress');

    // The type and discipline of an action are fixed.
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'], ['type' => 'preventive']), 'type');
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'], ['discipline' => 6]), 'discipline');
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'], ['status' => 'done']), 'status');

    $this->putJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'], ['status' => 'cancelled'])->assertOk()->assertJsonPath('data.status', 'cancelled');
    expect(QmsCapaAction::query()->findOrFail($action['capa_action_id'])->status)->toBe('cancelled');

    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'], ['title' => 'Again']), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'].'/complete'), 'status');
    $this->putJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.Str::uuid(), ['title' => 'Ghost'])->assertNotFound();

    // D5 counts only the actions that were not cancelled.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance'), 'discipline');
});

test('D6 needs every corrective action done with evidence', function (): void {
    ['report' => $report] = qmcReportAtD5($this);
    $action = qmcCorrectiveAction($this, $report['id']);

    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance')->assertOk()->assertJsonPath('data.current_discipline', 6);

    // Not done yet.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance'), 'discipline');

    // Done without evidence is still not enough.
    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'done')->assertJsonPath('data.evidence_notes', null);
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance'), 'discipline');
});

test('the effectiveness check needs discipline D6 and finished corrective actions', function (): void {
    ['report' => $report] = qmcReportAtD5($this);
    qmcCorrectiveAction($this, $report['id']);

    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/verify-effectiveness', ['result' => 'effective']), 'discipline');

    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance')->assertOk();
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/verify-effectiveness', ['result' => 'effective']), 'actions');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/verify-effectiveness', ['result' => 'maybe']), 'result');
});

test('a negative effectiveness check sends the report back to D5 and marks the CAPA action ineffective', function (): void {
    ['report' => $report] = qmcReportAtD5($this);
    app(TenantContext::class)->setTenant($this->tenant);
    $action = qmcCorrectiveAction($this, $report['id']);

    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance')->assertOk();
    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/actions/'.$action['id'].'/complete', ['evidence_notes' => 'Tool replaced, photo in the folder'])->assertOk()->assertJsonPath('data.status', 'done');
    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance')->assertOk()->assertJsonPath('data.current_discipline', 7);

    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/verify-effectiveness', ['result' => 'not_effective', 'notes' => 'The burrs came back'])->assertOk()
        ->assertJsonPath('data.current_discipline', 5)
        ->assertJsonPath('data.status', 'in_progress')
        ->assertJsonPath('data.effectiveness_result', 'not_effective')
        ->assertJsonPath('data.effectiveness_notes', 'The burrs came back');

    expect(QmsCapaAction::query()->findOrFail($action['capa_action_id'])->status)->toBe('ineffective');
});

test('the full 8D workflow D1 to D8 closes the report and its non-conformity', function (): void {
    ['ncr' => $ncr, 'report' => $report] = qmcReportAtD5($this);
    app(TenantContext::class)->setTenant($this->tenant);
    $id = $report['id'];

    $action = qmcCorrectiveAction($this, $id, ['assignee_id' => (string) $this->actor->id]);

    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 6);
    $this->postJson(QMC_API.'/eight-d/'.$id.'/actions/'.$action['id'].'/complete', ['evidence_notes' => 'Tool replaced, photo in the folder'])->assertOk()
        ->assertJsonPath('data.status', 'done')->assertJsonPath('data.evidence_notes', 'Tool replaced, photo in the folder');
    expect(QmsCapaAction::query()->findOrFail($action['capa_action_id'])->status)->toBe('completed');

    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 7);

    // D7: a non-empty prevention list.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/7', ['items' => [['type' => 'sop', 'description' => 'Add the tool wear check to the SOP', 'done' => true]]])->assertOk()
        ->assertJsonPath('data.d7_prevention.items.0.type', 'sop');

    // Reaching D8 is reserved to approvers.
    qmcActAs($this, 'member');
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertForbidden();
    $this->getJson(QMC_API.'/eight-d/'.$id)->assertOk()->assertJsonPath('data.current_discipline', 7);

    $approver = qmcActAs($this, 'admin');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/close'), 'discipline');
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 8);
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'discipline');

    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/8', ['recognition_notes' => 'Thanks to the night shift'])->assertOk()->assertJsonPath('data.d8_closure.recognition_notes', 'Thanks to the night shift');

    // The CAPA action is completed but its effectiveness is not checked yet: the non-conformity cannot close and nothing changes.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/close', ['closure_notes' => 'All done']), 'status');
    $this->getJson(QMC_API.'/eight-d/'.$id)->assertOk()->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.closed_at', null);
    $this->getJson(QMC_API.'/ncrs/'.$ncr['id'])->assertOk()->assertJsonPath('data.status', 'capa_in_progress');

    $this->postJson(QMC_API.'/eight-d/'.$id.'/verify-effectiveness', ['result' => 'effective', 'notes' => 'No burrs in 3 production lots'])->assertOk()
        ->assertJsonPath('data.effectiveness_result', 'effective')->assertJsonPath('data.current_discipline', 8)->assertJsonPath('data.status', 'in_progress');
    expect(QmsCapaAction::query()->findOrFail($action['capa_action_id'])->status)->toBe('verified');

    $this->postJson(QMC_API.'/eight-d/'.$id.'/close', ['closure_notes' => 'All done'])->assertOk()
        ->assertJsonPath('data.status', 'verified')
        ->assertJsonPath('data.d8_closure.signed_off_by', (string) $approver->id);

    expect(EightDReport::query()->findOrFail($id)->closed_at)->not->toBeNull();

    // The non-conformity is closed by the report.
    $this->getJson(QMC_API.'/ncrs/'.$ncr['id'])->assertOk()
        ->assertJsonPath('data.status', 'closed')
        ->assertJsonPath('data.extended_status', 'closed')
        ->assertJsonPath('data.effective_status', 'closed')
        ->assertJsonPath('data.closure_notes', 'All done');

    // A closed report takes no more changes.
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/advance'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/cancel'), 'status');
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/8', ['recognition_notes' => 'x']), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$id.'/close'), 'status');
});

test('only an approver closes an 8D report and only from D8', function (): void {
    $report = qmcEightD($this);

    qmcActAs($this, 'member');
    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/close')->assertForbidden();

    qmcActAs($this, 'admin');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/close'), 'discipline');
});

test('a standalone 8D report without non-conformity closes when D8 is reached and the CAPA action is verified', function (): void {
    $report = qmcEightD($this);
    $id = $report['id'];
    qmcFillEightD($this, $id, 5);

    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/2', ['what' => 'Burrs', 'how_many' => '7 of 100'])->assertOk();
    $action = qmcCorrectiveAction($this, $id);
    app(TenantContext::class)->setTenant($this->tenant);
    expect(QmsCapaAction::query()->findOrFail($action['capa_action_id'])->nonconformity_id)->toBeNull();

    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk();
    $this->postJson(QMC_API.'/eight-d/'.$id.'/actions/'.$action['id'].'/complete', ['evidence_notes' => 'Done'])->assertOk();
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk();
    $this->putJson(QMC_API.'/eight-d/'.$id.'/disciplines/7', ['items' => [['type' => 'training', 'description' => 'Train the operators']]])->assertOk();
    $this->postJson(QMC_API.'/eight-d/'.$id.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 8);

    // Not verified: the report closes as completed, not as verified.
    $this->postJson(QMC_API.'/eight-d/'.$id.'/close')->assertOk()->assertJsonPath('data.status', 'completed');
});

test('a cancelled report cancels its open actions and their CAPA actions', function (): void {
    ['report' => $report] = qmcReportAtD5($this);
    app(TenantContext::class)->setTenant($this->tenant);
    $action = qmcCorrectiveAction($this, $report['id']);

    $this->postJson(QMC_API.'/eight-d/'.$report['id'].'/cancel', ['reason' => 'Raised by mistake'])->assertOk()
        ->assertJsonPath('data.status', 'cancelled')
        ->assertJsonPath('data.actions.0.status', 'cancelled');

    expect(EightDReport::query()->findOrFail($report['id'])->cancel_reason)->toBe('Raised by mistake')
        ->and(EightDAction::query()->findOrFail($action['id'])->status)->toBe('cancelled')
        ->and(QmsCapaAction::query()->findOrFail($action['capa_action_id'])->status)->toBe('cancelled');

    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/advance'), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/eight-d/'.$report['id'].'/cancel'), 'status');
    qmcAssertInvalid($this->putJson(QMC_API.'/eight-d/'.$report['id'], ['title' => 'x']), 'status');

    // A cancelled report no longer protects the non-conformity from a new escalation.
    $ncrId = QmsNonconformity::query()->firstOrFail()->id;
    $this->postJson(QMC_API.'/ncrs/'.$ncrId.'/escalate-to-8d')->assertCreated();
    expect(EightDReport::query()->count())->toBe(2);
});

test('8D reports are listed with filters and the overdue ones are flagged', function (): void {
    $late = qmcEightD($this, ['title' => 'Late report', 'target_date' => now()->subDays(2)->toDateString()]);
    qmcEightD($this, ['title' => 'Fresh report', 'origin' => 'audit', 'target_date' => now()->addDays(20)->toDateString()]);

    $this->getJson(QMC_API.'/eight-d')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 2);
    $this->getJson(QMC_API.'/eight-d?overdue=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $late['id'])->assertJsonPath('data.0.is_overdue', true);
    $this->getJson(QMC_API.'/eight-d?origin=audit')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.title', 'Fresh report');
    $this->getJson(QMC_API.'/eight-d?status=verified')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/eight-d?q=late')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/eight-d?leader_id='.$this->actor->id)->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(QMC_API.'/eight-d/'.Str::uuid())->assertNotFound();
});
