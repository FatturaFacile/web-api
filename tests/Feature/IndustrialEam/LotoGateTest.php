<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\IndustrialEam\Models\EamWorkOrder;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
    $this->assetId = eamAsset($this, 'LOTO-1');
});

afterEach(function (): void {
    eamThaw();
});

/**
 * A work order that does not need the LOTO permit.
 */
function eamOrderWithoutLoto(object $test): string
{
    return eamManualOrder($test, $test->assetId, ['requires_loto' => false]);
}

it('refuses to start a work order without the signed LOTO permit', function (): void {
    $id = eamBreakdown($this, $this->assetId);

    $response = $this->postJson(EAM_API."/work-orders/{$id}/start");
    eamAssertProblem($response, 422, 'loto_permit_required');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.loto_permit_required'));

    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'Open')->assertJsonPath('data.started_at', null);
});

it('refuses to complete a work order that has no signed permit', function (): void {
    $id = eamBreakdown($this, $this->assetId);

    eamAssertProblem(eamComplete($this, $id), 422, 'loto_permit_required');

    $this->postJson(EAM_API."/work-orders/{$id}/assign", ['assigned_technician_id' => (string) $this->actor->id])->assertOk();
    eamAssertProblem(eamComplete($this, $id), 422, 'loto_permit_required');

    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'Assigned')->assertJsonPath('data.completed_at', null);
});

it('refuses a LOTO sign-off with a missing step and keeps the order open', function (): void {
    $id = eamBreakdown($this, $this->assetId);

    $response = $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1, 2, 3], 'signature' => 'M. Rossi']);
    eamAssertProblem($response, 422, 'loto_steps_incomplete');
    expect($response->json('context.missing_steps'))->toBe('4, 5, 6, 7, 8')
        ->and($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.loto_steps_incomplete', ['missing_steps' => '4, 5, 6, 7, 8']));

    $order = EamWorkOrder::query()->withoutGlobalScopes()->findOrFail($id);
    expect($order->status->value)->toBe('Open')
        ->and($order->safety_permit_signed)->toBeFalse()
        ->and($order->loto_checklist_completed_json)->toBeNull();

    // Out of range and duplicate step numbers do not fill the gaps.
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1, 1, 2, 2, 3, 9, 10], 'signature' => 'M. Rossi']), 422, 'loto_steps_incomplete');

    // An empty list is a validation error, not a permit.
    $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [], 'signature' => 'M. Rossi'])->assertStatus(422)->assertJsonValidationErrors(['completed_steps']);
});

it('validates the LOTO sign-off payload', function (): void {
    $id = eamBreakdown($this, $this->assetId);

    $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1, 2, 3, 4, 5, 6, 7, 8]])->assertStatus(422)->assertJsonValidationErrors(['signature']);
    $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['signature' => 'M. Rossi'])->assertStatus(422)->assertJsonValidationErrors(['completed_steps']);
    $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => ['one'], 'signature' => 'M. Rossi'])->assertStatus(422)->assertJsonValidationErrors(['completed_steps.0']);
    $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1, 2, 3, 4, 5, 6, 7, 8], 'signature' => 'X'])->assertStatus(422)->assertJsonValidationErrors(['signature']);
});

it('refuses a LOTO sign-off on an order that does not require it', function (): void {
    $id = eamOrderWithoutLoto($this);

    $response = $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1], 'signature' => 'M. Rossi']);
    eamAssertProblem($response, 422, 'loto_not_required');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.loto_not_required'));

    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.status', 'Open');
});

it('locks the order after the sign-off and stores the checklist', function (): void {
    $stamp = eamFreeze('2027-06-01 07:45:00');
    $id = eamBreakdown($this, $this->assetId);

    $response = eamSignLoto($this, $id, ['padlock_reference' => 'PL-0099', 'photo_references' => ['photos/lock-1.jpg', 'photos/tag-1.jpg'], 'signature' => 'Mario Rossi']);

    $response->assertJsonPath('data.status', 'LotoLocked')->assertJsonPath('data.safety_permit_signed', true);

    $checklist = $response->json('data.loto_checklist_completed');
    expect($checklist['completed_steps'])->toBe([1, 2, 3, 4, 5, 6, 7, 8])
        ->and($checklist['padlock_reference'])->toBe('PL-0099')
        ->and($checklist['photo_references'])->toBe(['photos/lock-1.jpg', 'photos/tag-1.jpg'])
        ->and($checklist['signed_by'])->toBe((string) $this->actor->id)
        ->and($checklist['signed_at'])->toBe($stamp->toIso8601String())
        ->and($checklist['signature_hash'])->toMatch('/^[a-f0-9]{64}$/');

    // The signature is stored as a hash, never in clear.
    expect(json_encode($checklist))->not->toContain('Mario Rossi');
});

it('accepts the steps in any order and ignores the extra numbers', function (): void {
    $id = eamBreakdown($this, $this->assetId);

    $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [8, 7, 6, 5, 4, 3, 2, 1, 1, 12], 'signature' => 'M. Rossi'])->assertOk()
        ->assertJsonPath('data.status', 'LotoLocked')
        ->assertJsonPath('data.loto_checklist_completed.completed_steps', [1, 2, 3, 4, 5, 6, 7, 8, 12]);
});

it('starts the work after the sign-off', function (): void {
    $stamp = eamFreeze('2027-06-01 07:45:00');
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);

    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk()
        ->assertJsonPath('data.status', 'InProgress')
        ->assertJsonPath('data.started_at', $stamp->toIso8601String())
        ->assertJsonPath('data.safety_permit_signed', true);
});

it('does not sign the same permit twice', function (): void {
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);

    $response = $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1, 2, 3, 4, 5, 6, 7, 8], 'signature' => 'M. Rossi']);
    eamAssertProblem($response, 409, 'invalid_transition');
    expect($response->json('context.from'))->toBe('LotoLocked')->and($response->json('context.to'))->toBe('LotoLocked');
});

it('does not sign a permit once the work has started', function (): void {
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1, 2, 3, 4, 5, 6, 7, 8], 'signature' => 'M. Rossi']), 409, 'invalid_transition');
});

it('completes a locked and started order', function (): void {
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamComplete($this, $id)->assertOk()->assertJsonPath('data.status', 'Completed');
});

it('refuses to complete an order that was signed but never started', function (): void {
    $id = eamBreakdown($this, $this->assetId);
    eamSignLoto($this, $id);

    eamAssertProblem(eamComplete($this, $id), 409, 'invalid_transition');
});

it('starts an order without LOTO directly', function (): void {
    $id = eamOrderWithoutLoto($this);

    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.requires_loto', false)->assertJsonPath('data.loto_steps', [])->assertJsonPath('data.status', 'Open');
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk()->assertJsonPath('data.status', 'InProgress')->assertJsonPath('data.safety_permit_signed', false);
    eamComplete($this, $id)->assertOk()->assertJsonPath('data.status', 'Completed');
});

it('adds or drops the LOTO requirement of an order that has not started', function (): void {
    $id = eamOrderWithoutLoto($this);

    $this->putJson(EAM_API."/work-orders/{$id}", ['requires_loto' => true])->assertOk()
        ->assertJsonPath('data.requires_loto', true)
        ->assertJsonPath('data.loto_template_code', 'LOTO_IT_DLGS81')
        ->assertJsonCount(8, 'data.loto_steps');

    // From then on the work cannot start without the permit.
    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$id}/start"), 422, 'loto_permit_required');

    $this->putJson(EAM_API."/work-orders/{$id}", ['requires_loto' => false])->assertOk()->assertJsonPath('data.requires_loto', false)->assertJsonPath('data.loto_steps', []);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    // Once the work runs the requirement is frozen.
    $this->putJson(EAM_API."/work-orders/{$id}", ['requires_loto' => true, 'priority' => 'High'])->assertOk()->assertJsonPath('data.requires_loto', false)->assertJsonPath('data.priority', 'High');
});

it('needs every step of the explicit procedure of a plan', function (): void {
    eamFreeze('2027-03-01 09:00:00');
    eamPlan($this, $this->assetId, [
        'calendar_interval_days' => 1,
        'requires_loto' => true,
        'safety_lockout_procedure_loto' => ['steps' => [['step' => 1, 'text' => 'Open the breaker'], ['step' => 2, 'text' => 'Lock and tag the breaker']]],
    ]);

    eamFreeze('2027-03-02 09:00:00');
    $id = (string) $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(1, 'data.generated')->json('data.generated.0.id');

    eamAssertProblem($this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1], 'signature' => 'M. Rossi']), 422, 'loto_steps_incomplete');
    $this->postJson(EAM_API."/work-orders/{$id}/sign-loto", ['completed_steps' => [1, 2], 'signature' => 'M. Rossi'])->assertOk()->assertJsonPath('data.status', 'LotoLocked');
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk()->assertJsonPath('data.status', 'InProgress');
});
