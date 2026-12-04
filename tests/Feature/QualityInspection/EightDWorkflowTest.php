<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/QualityInspectionSupport.php';

uses(RefreshDatabase::class);

test('an 8D investigation is opened for NCRs, numbered and starts at D1', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);

    $eightD = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data');

    expect($eightD['number'])->toMatch('/^CAPA-\d{4}-0001$/')
        ->and($eightD['status'])->toBe('open')
        ->and($eightD['current_discipline'])->toBe('d1')
        ->and($eightD['ncrs'])->toHaveCount(1);

    $this->postJson(QI_API.'/eight-d', ['title' => 'No NCR'])->assertStatus(422);
    $this->getJson(QI_API.'/ncrs/'.$ncr['id'])->assertOk()->assertJsonPath('data.eight_d.0.id', $eightD['id']);
});

test('a discipline cannot be left before its content is there', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);
    $id = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data.id');
    $base = QI_API.'/eight-d/'.$id;

    $this->postJson($base.'/advance')->assertStatus(422)->assertJsonPath('code', 'discipline_incomplete')->assertJsonPath('context.discipline', 'd1');

    $this->putJson($base, ['lead_owner_id' => (string) $this->actor->id])->assertOk();
    $this->postJson($base.'/advance')->assertOk()->assertJsonPath('data.current_discipline', 'd2')->assertJsonPath('data.status', 'in_progress');
    $this->postJson($base.'/advance')->assertStatus(422)->assertJsonPath('context.discipline', 'd2');
});

test('the 5 whys and the Ishikawa 6M categories are normalised and kept', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);
    $id = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data.id');

    $saved = $this->putJson(QI_API.'/eight-d/'.$id, [
        'five_whys' => [['why' => 'Why cracked?', 'answer' => 'Brittle'], ['why' => '', 'answer' => ''], ['why' => 'Why brittle?', 'answer' => 'Wrong resin']],
        'ishikawa' => ['material' => ['Wrong resin', '  '], 'method' => ['No incoming check']],
    ])->assertOk()->json('data');

    expect($saved['five_whys'])->toHaveCount(2)
        ->and($saved['ishikawa']['material'])->toBe(['Wrong resin'])
        ->and($saved['ishikawa']['method'])->toBe(['No incoming check'])
        ->and($saved['ishikawa']['man'])->toBe([])
        ->and(array_keys($saved['ishikawa']))->toHaveCount(6);

    $this->putJson(QI_API.'/eight-d/'.$id, ['ishikawa' => ['colour' => ['x']]])->assertOk();
});

test('the tasks of D3, D5 and D7 carry an assignee and a due date and report when they are overdue', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);
    $id = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data.id');

    $actions = $this->postJson(QI_API.'/eight-d/'.$id.'/actions', ['kind' => 'containment', 'description' => 'Sort the stock', 'assignee_id' => (string) $this->actor->id, 'due_date' => now()->subDay()->toDateString()])
        ->assertOk()->json('data.actions');

    expect($actions[0]['is_overdue'])->toBeTrue()->and($actions[0]['status'])->toBe('open');

    $actionId = $actions[0]['id'];
    $this->putJson(QI_API.'/eight-d/'.$id.'/actions/'.$actionId, ['status' => 'completed'])->assertOk()
        ->assertJsonPath('data.actions.0.is_overdue', false)->assertJsonPath('data.actions.0.status', 'completed');
    $this->deleteJson(QI_API.'/eight-d/'.$id.'/actions/'.$actionId)->assertOk()->assertJsonCount(0, 'data.actions');
});

test('the full path D1 to D8 closes the investigation with the sign-off', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);
    $id = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data.id');

    qiCloseEightD($this, $id);

    $closed = $this->getJson(QI_API.'/eight-d/'.$id)->assertOk()->json('data');

    expect($closed['status'])->toBe('closed')
        ->and($closed['current_discipline'])->toBe('d8')
        ->and($closed['verification_outcome'])->toBe('effective')
        ->and($closed['signed_off_by'])->toBe((string) $this->actor->id)
        ->and($closed['signed_off_at'])->not->toBeNull();

    $this->putJson(QI_API.'/eight-d/'.$id, ['title' => 'Changed'])->assertStatus(422)->assertJsonPath('code', 'eight_d_closed');
});

test('a verification that finds the actions not effective sends the investigation back to D4', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);
    $id = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data.id');
    $base = QI_API.'/eight-d/'.$id;
    $due = now()->addDays(5)->toDateString();
    $lead = (string) $this->actor->id;

    $this->postJson($base.'/verify', ['outcome' => 'effective'])->assertStatus(422)->assertJsonPath('code', 'not_in_d8');

    $this->putJson($base, ['lead_owner_id' => $lead, 'problem_description' => ['what' => 'x'], 'five_whys' => [['why' => 'a', 'answer' => 'b']], 'validation_notes' => 'v', 'effectiveness_check_date' => $due])->assertOk();
    $this->postJson($base.'/advance')->assertOk();
    $this->postJson($base.'/advance')->assertOk();
    $this->postJson($base.'/actions', ['kind' => 'containment', 'description' => 'c', 'due_date' => $due])->assertOk();
    $this->postJson($base.'/advance')->assertOk();
    $this->postJson($base.'/advance')->assertOk();
    $this->postJson($base.'/actions', ['kind' => 'corrective', 'description' => 'k', 'due_date' => $due])->assertOk();
    $this->postJson($base.'/advance')->assertOk();
    $this->postJson($base.'/advance')->assertStatus(422)->assertJsonPath('context.discipline', 'd6');
    collect($this->getJson($base)->json('data.actions'))->where('kind', 'corrective')->each(fn (array $action) => $this->putJson($base.'/actions/'.$action['id'], ['status' => 'completed'])->assertOk());
    $this->postJson($base.'/advance')->assertOk();
    $this->postJson($base.'/actions', ['kind' => 'preventive', 'description' => 'p', 'due_date' => $due])->assertOk();
    $this->postJson($base.'/advance')->assertOk();

    $this->postJson($base.'/verify', ['outcome' => 'not_effective', 'notes' => 'Cracks again'])->assertOk()
        ->assertJsonPath('data.current_discipline', 'd4')->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.verification_outcome', 'pending');
});

test('one more NCR can be linked to an investigation and only approvers verify', function (): void {
    qiSetUp($this);
    $first = qiOpenNcr($this);
    $second = qiOpenNcr($this, ['title' => 'Second failure']);
    $id = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$first['id']]])->assertCreated()->json('data.id');

    $this->postJson(QI_API.'/eight-d/'.$id.'/ncrs', ['ncr_id' => $second['id']])->assertOk()->assertJsonCount(2, 'data.ncrs');
    $this->getJson(QI_API.'/eight-d?ncr_id='.$second['id'])->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(QI_API.'/eight-d?status=closed')->assertOk()->assertJsonPath('meta.total', 0);
});

test('a member cannot sign off the verification', function (): void {
    qiSetUp($this, 'member');
    $ncr = qiOpenNcr($this);
    $id = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data.id');

    $this->postJson(QI_API.'/eight-d/'.$id.'/verify', ['outcome' => 'effective'])->assertForbidden();
});
