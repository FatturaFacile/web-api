<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;
use Modules\IndustrialEam\Domain\Strategies\ChSuvaEkAsPrSGMacchineStrategy;
use Modules\IndustrialEam\Domain\Strategies\ItDlgs81AllegatoVIMacchineInailStrategy;
use Modules\IndustrialEam\Domain\ValueObjects\RegisterContext;
use Modules\IndustrialEam\Models\EamRegisterEntry;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
    eamFreeze('2027-06-15 10:00:00');
    $this->itAsset = eamAsset($this, 'SR-IT', 'machine');
    $this->chAsset = eamAsset($this, 'SR-CH', 'machine', null, ['jurisdiction' => 'CH_SUVA']);
});

afterEach(function (): void {
    eamThaw();
});

/**
 * Writes an inspection into the register by hand (a compliant machine register check unless overridden).
 *
 * @param  array<string, mixed>  $overrides
 */
function eamInspect(object $test, string $assetId, array $overrides = []): TestResponse
{
    return $test->postJson(EAM_API.'/safety-register/inspections', array_merge([
        'asset_id' => $assetId,
        'inspection_type' => 'machine_register',
        'outcome' => 'Compliant',
        'inspector_name' => 'Ing. Verdi',
    ], $overrides))->assertCreated();
}

function eamContext(bool $requiresLoto, bool $permitSigned, int $done, int $total, TaxCreditProgram $program = TaxCreditProgram::None, ?string $appraisal = null, ?InspectionOutcome $override = null): RegisterContext
{
    return new RegisterContext('M-1', 'Press', 'CorrectiveBreakdown', 'EAM-2027-000001', $requiresLoto, $permitSigned, $done, $total, 30, $program, $appraisal, null, $override);
}

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Entries written at completion
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('writes an Italian register entry with the Art. 71 reference when an order is completed', function (): void {
    $id = eamClosedBreakdown($this, $this->itAsset, 45);
    $number = $this->getJson(EAM_API."/work-orders/{$id}")->json('data.work_order_number');

    $response = $this->getJson(EAM_API.'/safety-register?jurisdiction=IT_DLGS81')->assertOk()->assertJsonPath('meta.total', 1);
    $entry = $response->json('data.0');

    expect($entry['jurisdiction'])->toBe('IT_DLGS81')
        ->and($entry['regulation_reference'])->toContain('Art. 71')->toContain('Allegato VI')
        ->and($entry['inspection_type'])->toBe('maintenance_intervention')
        ->and($entry['outcome'])->toBe('Compliant')
        ->and($entry['work_order_id'])->toBe($id)
        ->and($entry['work_order_number'])->toBe($number)
        ->and($entry['asset_code'])->toBe('SR-IT')
        ->and($entry['inspector_name'])->toBe($this->actor->name)
        ->and($entry['entry_hash'])->toMatch('/^[a-f0-9]{64}$/')
        ->and($entry['previous_hash'])->toBeNull()
        ->and($entry['checklist_snapshot']['loto'])->toBe(['required' => true, 'permit_signed' => true, 'steps_done' => 8, 'steps_total' => 8, 'template' => 'LOTO_IT_DLGS81'])
        ->and($entry['checklist_snapshot']['downtime_minutes'])->toBe(45)
        ->and($entry['checklist_snapshot']['failure_code_iso14224'])->toBe('FM-BRD')
        ->and($entry['checklist_snapshot']['jurisdiction_rules']['tax_credit']['program'])->toBe('none')
        ->and($entry['checklist_snapshot']['jurisdiction_rules']['tax_credit']['configuration_preserved'])->toBeTrue()
        ->and($entry['checklist_snapshot']['loto_checklist']['completed_steps'])->toHaveCount(8);

    // The Swiss register has nothing.
    $this->getJson(EAM_API.'/safety-register?jurisdiction=CH_SUVA')->assertOk()->assertJsonPath('meta.total', 0);
});

it('writes a Swiss register entry for a Swiss asset', function (): void {
    eamClosedBreakdown($this, $this->chAsset, 45);

    $entry = $this->getJson(EAM_API.'/safety-register?jurisdiction=CH_SUVA')->assertOk()->assertJsonPath('meta.total', 1)->json('data.0');

    expect($entry['jurisdiction'])->toBe('CH_SUVA')
        ->and($entry['regulation_reference'])->toContain('SUVA')
        ->and($entry['outcome'])->toBe('Compliant')
        ->and($entry['checklist_snapshot']['loto']['template'])->toBe('LOTO_CH_SUVA')
        ->and($entry['checklist_snapshot']['jurisdiction_rules']['stop_to_danger_checklist'])->toBe('LOTO_CH_SUVA')
        ->and($entry['checklist_snapshot']['jurisdiction_rules']['coordination_commission'])->toBe('EKAS 6508')
        ->and($entry['checklist_snapshot']['jurisdiction_rules'])->not->toHaveKey('tax_credit');

    $this->getJson(EAM_API.'/safety-register?jurisdiction=IT_DLGS81')->assertOk()->assertJsonPath('meta.total', 0);
});

it('takes the inspection data of the technician into the entry', function (): void {
    $id = eamManualOrder($this, $this->itAsset, ['maintenance_type' => 'SafetyInspection']);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();

    eamComplete($this, $id, [
        'inspection_type' => 'forklift',
        'inspector_name' => 'Geom. Neri',
        'inspector_license_or_body' => 'INAIL Torino',
        'next_mandatory_inspection_date' => '2028-06-30',
        'checklist_results' => ['brakes' => 'ok', 'forks' => 'ok'],
    ])->assertOk();

    $entry = $this->getJson(EAM_API.'/safety-register')->assertOk()->json('data.0');
    expect($entry['inspection_type'])->toBe('forklift')
        ->and($entry['regulation_reference'])->toContain('Allegato VII')
        ->and($entry['inspector_name'])->toBe('Geom. Neri')
        ->and($entry['inspector_license_or_body'])->toBe('INAIL Torino')
        ->and($entry['next_mandatory_inspection_date'])->toBe('2028-06-30')
        ->and($entry['checklist_snapshot']['checklist_results'])->toBe(['brakes' => 'ok', 'forks' => 'ok']);
});

it('files a safety inspection order under its own type', function (): void {
    $id = eamManualOrder($this, $this->itAsset, ['maintenance_type' => 'SafetyInspection']);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    eamComplete($this, $id)->assertOk();

    $this->getJson(EAM_API.'/safety-register')->assertOk()->assertJsonPath('data.0.inspection_type', 'safety_inspection');
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Outcome rules
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('lets the explicit outcome of the inspector win', function (string $outcome): void {
    $id = eamClosedBreakdown($this, $this->itAsset, 30, ['inspection_outcome' => $outcome]);

    $this->getJson(EAM_API.'/safety-register')->assertOk()->assertJsonPath('data.0.outcome', $outcome)->assertJsonPath('data.0.work_order_id', $id);
})->with(['Compliant', 'CompliantWithNotes', 'NonCompliantBlocked']);

it('keeps the machine blocked after a non compliant inspection until a compliant one', function (): void {
    $blocked = eamClosedBreakdown($this, $this->itAsset, 30, ['inspection_outcome' => 'NonCompliantBlocked']);

    $this->getJson(EAM_API."/assets/{$this->itAsset}")->assertOk()->assertJsonPath('data.status', 'under_maintenance');
    $block = DB::table('ieam_capacity_blocks')->where('work_order_id', $blocked)->first();
    expect($block->released_at)->toBeNull();
    $this->getJson(EAM_API.'/safety-register')->assertOk()->assertJsonPath('data.0.checklist_snapshot.jurisdiction_rules.tax_credit.configuration_preserved', false);

    // A later compliant work releases the machine and the held block.
    eamFreeze('2027-06-16 08:00:00');
    $id = eamManualOrder($this, $this->itAsset);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    eamFreeze('2027-06-16 09:00:00');
    eamComplete($this, $id)->assertOk();

    $this->getJson(EAM_API."/assets/{$this->itAsset}")->assertOk()->assertJsonPath('data.status', 'operational');
    expect(DB::table('ieam_capacity_blocks')->where('work_order_id', $blocked)->value('released_at'))->not->toBeNull();
    $this->getJson(EAM_API.'/safety-register?jurisdiction=IT_DLGS81')->assertOk()->assertJsonPath('meta.total', 2)->assertJsonPath('data.0.outcome', 'Compliant');
});

it('does not block the machine for a compliant with notes outcome', function (): void {
    eamClosedBreakdown($this, $this->itAsset, 30, ['inspection_outcome' => 'CompliantWithNotes']);

    $this->getJson(EAM_API."/assets/{$this->itAsset}")->assertOk()->assertJsonPath('data.status', 'operational');
});

it('judges a work order from its LOTO permit in the Italian strategy', function (): void {
    $strategy = new ItDlgs81AllegatoVIMacchineInailStrategy;

    expect($strategy->evaluateOutcome(eamContext(true, false, 0, 8)))->toBe(InspectionOutcome::NonCompliantBlocked)
        ->and($strategy->evaluateOutcome(eamContext(true, true, 5, 8)))->toBe(InspectionOutcome::CompliantWithNotes)
        ->and($strategy->evaluateOutcome(eamContext(true, true, 8, 8)))->toBe(InspectionOutcome::Compliant)
        ->and($strategy->evaluateOutcome(eamContext(false, false, 0, 0)))->toBe(InspectionOutcome::Compliant)
        ->and($strategy->evaluateOutcome(eamContext(true, false, 0, 8, override: InspectionOutcome::Compliant)))->toBe(InspectionOutcome::Compliant);
});

it('judges a work order from its LOTO permit in the Swiss strategy', function (): void {
    $strategy = new ChSuvaEkAsPrSGMacchineStrategy;

    expect($strategy->evaluateOutcome(eamContext(true, false, 0, 8)))->toBe(InspectionOutcome::NonCompliantBlocked)
        ->and($strategy->evaluateOutcome(eamContext(true, true, 7, 8)))->toBe(InspectionOutcome::CompliantWithNotes)
        ->and($strategy->evaluateOutcome(eamContext(true, true, 8, 8)))->toBe(InspectionOutcome::Compliant)
        ->and($strategy->evaluateOutcome(eamContext(false, false, 0, 0, override: InspectionOutcome::NonCompliantBlocked)))->toBe(InspectionOutcome::NonCompliantBlocked)
        // The tax credit appraisal is an Italian matter.
        ->and($strategy->evaluateOutcome(eamContext(false, false, 0, 0, TaxCreditProgram::Industria40)))->toBe(InspectionOutcome::Compliant)
        ->and($strategy->findings(TaxCreditProgram::Industria40, null))->toBe([]);
});

it('downgrades an Italian machine under the tax credit without sworn appraisal to compliant with notes', function (): void {
    $strategy = new ItDlgs81AllegatoVIMacchineInailStrategy;

    expect($strategy->evaluateOutcome(eamContext(false, false, 0, 0, TaxCreditProgram::Industria40)))->toBe(InspectionOutcome::CompliantWithNotes)
        ->and($strategy->evaluateOutcome(eamContext(false, false, 0, 0, TaxCreditProgram::Transizione50, '')))->toBe(InspectionOutcome::CompliantWithNotes)
        ->and($strategy->evaluateOutcome(eamContext(false, false, 0, 0, TaxCreditProgram::Industria40, 'PERIZIA-2026/17')))->toBe(InspectionOutcome::Compliant)
        ->and($strategy->evaluateOutcome(eamContext(false, false, 0, 0, TaxCreditProgram::None)))->toBe(InspectionOutcome::Compliant)
        ->and($strategy->evaluateOutcome(eamContext(true, false, 0, 8, TaxCreditProgram::Industria40)))->toBe(InspectionOutcome::NonCompliantBlocked)
        ->and($strategy->findings(TaxCreditProgram::Industria40, null))->toBe(['missing_appraisal'])
        ->and($strategy->findings(TaxCreditProgram::Industria40, 'PERIZIA-2026/17'))->toBe([])
        ->and($strategy->findings(TaxCreditProgram::None, null))->toBe([]);
});

it('records every outcome through a manual inspection', function (string $outcome): void {
    $response = eamInspect($this, $this->itAsset, ['outcome' => $outcome, 'notes' => 'Visit of the notified body']);

    $response->assertJsonPath('data.outcome', $outcome)
        ->assertJsonPath('data.jurisdiction', 'IT_DLGS81')
        ->assertJsonPath('data.work_order_id', null)
        ->assertJsonPath('data.inspector_name', 'Ing. Verdi')
        ->assertJsonPath('data.notes', 'Visit of the notified body')
        ->assertJsonPath('data.checklist_snapshot.template', 'INSP_IT_ALLEGATO_VI')
        ->assertJsonPath('data.checklist_snapshot.outcome', $outcome);
    expect($response->json('data.regulation_reference'))->toContain('Art. 71');
})->with(['Compliant', 'CompliantWithNotes', 'NonCompliantBlocked']);

it('takes the Swiss template and reference for a Swiss manual inspection', function (): void {
    $response = eamInspect($this, $this->chAsset, ['inspection_type' => 'machine_safety', 'checklist_results' => ['guards' => 'ok']]);

    $response->assertJsonPath('data.jurisdiction', 'CH_SUVA')
        ->assertJsonPath('data.checklist_snapshot.template', 'INSP_CH_OMACCH')
        ->assertJsonPath('data.checklist_snapshot.tax_credit', null)
        ->assertJsonPath('data.checklist_snapshot.checklist_results', ['guards' => 'ok']);
    expect($response->json('data.regulation_reference'))->toContain('OMacch');

    // An explicit template code and jurisdiction are kept.
    eamInspect($this, $this->itAsset, ['jurisdiction' => 'CH_SUVA', 'checklist_template_code' => 'INSP_CUSTOM'])
        ->assertJsonPath('data.jurisdiction', 'CH_SUVA')
        ->assertJsonPath('data.checklist_snapshot.template', 'INSP_CUSTOM');
});

it('falls back to the general regulation for an unknown inspection type', function (): void {
    $response = eamInspect($this, $this->itAsset, ['inspection_type' => 'electrical_walkthrough']);

    expect($response->json('data.regulation_reference'))->toContain('Art. 71')->toContain('DPR 462/2001');
});

it('validates the manual inspection', function (): void {
    $this->postJson(EAM_API.'/safety-register/inspections', ['asset_id' => $this->itAsset])->assertStatus(422)->assertJsonValidationErrors(['inspection_type', 'outcome', 'inspector_name']);
    $this->postJson(EAM_API.'/safety-register/inspections', ['asset_id' => $this->itAsset, 'inspection_type' => 'forklift', 'outcome' => 'Fine', 'inspector_name' => 'X'])->assertStatus(422)->assertJsonValidationErrors(['outcome']);
    $this->postJson(EAM_API.'/safety-register/inspections', ['asset_id' => (string) Str::uuid(), 'inspection_type' => 'forklift', 'outcome' => 'Compliant', 'inspector_name' => 'X'])->assertNotFound();
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Italian tax credit appraisal
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('notes the missing sworn appraisal of a machine under the Industria 4.0 tax credit', function (): void {
    $asset = eamAsset($this, 'SR-TAX', 'machine', null, ['tax_credit_program' => 'industria_4_0']);

    eamClosedBreakdown($this, $asset, 30);
    $entry = $this->getJson(EAM_API.'/safety-register')->assertOk()->json('data.0');

    expect($entry['outcome'])->toBe('CompliantWithNotes')
        ->and($entry['checklist_snapshot']['jurisdiction_rules']['tax_credit'])->toBe(['program' => 'industria_4_0', 'appraisal_reference' => null, 'appraisal_date' => null, 'configuration_preserved' => true]);

    // With the appraisal on file the same work is fully compliant.
    $this->putJson(EAM_API."/assets/{$asset}", ['sworn_appraisal_reference' => 'PERIZIA-2026/17', 'sworn_appraisal_date' => '2026-12-20'])->assertOk();
    eamFreeze('2027-06-16 08:00:00');
    eamClosedBreakdown($this, $asset, 30);

    $latest = $this->getJson(EAM_API.'/safety-register')->assertOk()->json('data.0');
    expect($latest['outcome'])->toBe('Compliant')
        ->and($latest['checklist_snapshot']['jurisdiction_rules']['tax_credit']['appraisal_reference'])->toBe('PERIZIA-2026/17')
        ->and($latest['checklist_snapshot']['jurisdiction_rules']['tax_credit']['appraisal_date'])->toBe('2026-12-20');
});

it('lists the missing appraisal as a finding of the due inspections', function (): void {
    $asset = eamAsset($this, 'SR-FIND', 'machine', null, ['tax_credit_program' => 'transizione_5_0']);
    $plain = eamAsset($this, 'SR-PLAIN');
    $swiss = eamAsset($this, 'SR-SWISS', 'machine', null, ['jurisdiction' => 'CH_SUVA', 'tax_credit_program' => 'industria_4_0']);

    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $asset, 'inspection_type' => 'machine_register'])->assertCreated()->assertJsonPath('data.findings', ['missing_appraisal']);
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $plain, 'inspection_type' => 'machine_register'])->assertCreated()->assertJsonPath('data.findings', []);
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $swiss, 'inspection_type' => 'machine_safety'])->assertCreated()->assertJsonPath('data.findings', []);

    $rows = collect($this->getJson(EAM_API.'/safety-register/due')->assertOk()->json('data'))->keyBy('asset_id');
    expect($rows[$asset]['findings'])->toBe(['missing_appraisal'])->and($rows[$plain]['findings'])->toBe([])->and($rows[$swiss]['findings'])->toBe([]);

    $this->putJson(EAM_API."/assets/{$asset}", ['sworn_appraisal_reference' => 'PERIZIA-2027/01'])->assertOk();
    $this->getJson(EAM_API.'/safety-register/due?jurisdiction=IT_DLGS81')->assertOk()->assertJsonPath('data.0.findings', []);
});

it('shows the machines under the tax credit in the export, with the finding in the language of the user', function (): void {
    eamAsset($this, 'SR-EXP', 'machine', null, ['tax_credit_program' => 'industria_4_0']);
    eamAsset($this, 'SR-EXP-OK', 'machine', null, ['tax_credit_program' => 'transizione_5_0', 'sworn_appraisal_reference' => 'PERIZIA-1', 'sworn_appraisal_date' => '2026-11-02']);
    eamAsset($this, 'SR-EXP-NONE');

    $report = $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json')->assertOk()->json('data');
    $byCode = collect($report['tax_credit_assets'])->keyBy('asset_code');

    expect($byCode->keys()->sort()->values()->all())->toBe(['SR-EXP', 'SR-EXP-OK'])
        ->and($byCode['SR-EXP']['program'])->toBe(eamText($this, 'EAM.ENUM.TAX_CREDIT.industria_4_0'))
        ->and($byCode['SR-EXP']['appraisal_reference'])->toBeNull()
        ->and($byCode['SR-EXP']['findings'])->toBe([eamText($this, 'EAM.REG.FINDING.missing_appraisal')])
        ->and($byCode['SR-EXP-OK']['appraisal_reference'])->toBe('PERIZIA-1')
        ->and($byCode['SR-EXP-OK']['appraisal_date'])->toBe('2026-11-02')
        ->and($byCode['SR-EXP-OK']['findings'])->toBe([]);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Hash chain and immutability
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('chains the entries by hash per jurisdiction and signs each one', function (): void {
    $first = eamInspect($this, $this->itAsset)->json('data');
    $swissFirst = eamInspect($this, $this->chAsset, ['inspection_type' => 'machine_safety'])->json('data');
    $second = eamInspect($this, $this->itAsset, ['inspection_type' => 'forklift'])->json('data');
    $third = eamInspect($this, $this->itAsset, ['inspection_type' => 'lifting_crane', 'outcome' => 'CompliantWithNotes'])->json('data');
    $swissSecond = eamInspect($this, $this->chAsset, ['inspection_type' => 'forklift'])->json('data');

    expect($first['previous_hash'])->toBeNull()
        ->and($second['previous_hash'])->toBe($first['entry_hash'])
        ->and($third['previous_hash'])->toBe($second['entry_hash'])
        ->and($swissFirst['previous_hash'])->toBeNull()
        ->and($swissSecond['previous_hash'])->toBe($swissFirst['entry_hash']);

    $hashes = array_column([$first, $second, $third, $swissFirst, $swissSecond], 'entry_hash');
    expect(array_unique($hashes))->toHaveCount(5);

    foreach ([$first, $second, $third, $swissFirst, $swissSecond] as $entry) {
        expect($entry['entry_hash'])->toMatch('/^[a-f0-9]{64}$/');

        $signature = (array) json_decode((string) $entry['digital_signature_payload'], true);
        expect($signature['algorithm'])->toBe('HMAC-SHA256')
            ->and($signature['signed_by'])->toBe((string) $this->actor->id)
            ->and($signature['signed_at'])->toBe('2027-06-15T10:00:00Z')
            ->and($signature['signature'])->toBe(hash_hmac('sha256', $entry['entry_hash'], (string) config('app.key')));
    }

    foreach (['IT_DLGS81', 'CH_SUVA'] as $jurisdiction) {
        $this->getJson(EAM_API."/safety-register/export?jurisdiction={$jurisdiction}&format=json")->assertOk()->assertJsonPath('data.chain_valid', true);
    }
});

it('refuses to change or delete a register entry', function (): void {
    eamInspect($this, $this->itAsset);
    $entry = EamRegisterEntry::query()->withoutGlobalScopes()->firstOrFail();

    expect(fn () => $entry->update(['notes' => 'Rewritten history']))->toThrow(LogicException::class);
    expect(fn () => $entry->delete())->toThrow(LogicException::class);
    expect(fn () => $entry->forceDelete())->toThrow(LogicException::class);

    $reloaded = EamRegisterEntry::query()->withoutGlobalScopes()->firstOrFail();
    expect($reloaded->notes)->toBeNull()->and(EamRegisterEntry::query()->withoutGlobalScopes()->count())->toBe(1);
});

it('breaks the chain of the export when an entry is altered in the database', function (): void {
    eamInspect($this, $this->itAsset);
    $second = (string) eamInspect($this, $this->itAsset, ['inspection_type' => 'forklift'])->json('data.id');
    eamInspect($this, $this->itAsset, ['inspection_type' => 'lifting_crane']);
    eamInspect($this, $this->chAsset, ['inspection_type' => 'machine_safety']);

    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json')->assertOk()->assertJsonPath('data.chain_valid', true);

    DB::table('ieam_register_entries')->where('id', $second)->update(['inspector_name' => 'Forged Name']);

    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json')->assertOk()->assertJsonPath('data.chain_valid', false);
    // The other jurisdiction keeps its own, intact chain.
    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=CH_SUVA&format=json')->assertOk()->assertJsonPath('data.chain_valid', true);
});

it('breaks the chain of the export when an entry is removed from the database', function (): void {
    eamInspect($this, $this->itAsset);
    $second = (string) eamInspect($this, $this->itAsset, ['inspection_type' => 'forklift'])->json('data.id');
    eamInspect($this, $this->itAsset, ['inspection_type' => 'lifting_crane']);

    DB::table('ieam_register_entries')->where('id', $second)->delete();

    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json')->assertOk()->assertJsonPath('data.chain_valid', false);
});

it('keeps the chain valid across entries written by work orders and by hand', function (): void {
    eamClosedBreakdown($this, $this->itAsset, 30);
    eamInspect($this, $this->itAsset, ['inspection_type' => 'grounding']);
    eamFreeze('2027-06-17 08:00:00');
    eamClosedBreakdown($this, $this->itAsset, 30, ['inspection_outcome' => 'CompliantWithNotes']);

    $entries = EamRegisterEntry::query()->withoutGlobalScopes()->orderBy('id')->get();
    expect($entries)->toHaveCount(3)
        ->and($entries[1]->previous_hash)->toBe($entries[0]->entry_hash)
        ->and($entries[2]->previous_hash)->toBe($entries[1]->entry_hash);

    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json')->assertOk()->assertJsonPath('data.chain_valid', true)->assertJsonCount(3, 'data.entries');
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Schedules
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('creates a schedule with the defaults of the strategy', function (): void {
    $response = $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'machine_register'])->assertCreated()
        ->assertJsonPath('data.jurisdiction', 'IT_DLGS81')
        ->assertJsonPath('data.interval_months', 12)
        ->assertJsonPath('data.inspecting_body', 'Datore di lavoro')
        ->assertJsonPath('data.last_inspected_on', null)
        ->assertJsonPath('data.next_due_on', '2027-06-15')
        ->assertJsonPath('data.days_to_due', 0)
        ->assertJsonPath('data.status', 'due_soon')
        ->assertJsonPath('data.is_active', true)
        ->assertJsonPath('data.asset_code', 'SR-IT');
    expect($response->json('data.regulation_reference'))->toContain('Art. 71 c. 8');

    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->chAsset, 'inspection_type' => 'pressure_vessel'])->assertCreated()
        ->assertJsonPath('data.jurisdiction', 'CH_SUVA')
        ->assertJsonPath('data.interval_months', 60)
        ->assertJsonPath('data.inspecting_body', 'SVTI');
});

it('lets the company override the defaults of a schedule', function (): void {
    $this->postJson(EAM_API.'/safety-register/schedules', [
        'asset_id' => $this->itAsset,
        'inspection_type' => 'forklift',
        'interval_months' => 6,
        'inspecting_body' => 'ASL Torino',
        'regulation_reference' => 'Internal rule 12',
        'last_inspected_on' => '2027-03-15',
    ])->assertCreated()
        ->assertJsonPath('data.interval_months', 6)
        ->assertJsonPath('data.inspecting_body', 'ASL Torino')
        ->assertJsonPath('data.regulation_reference', 'Internal rule 12')
        ->assertJsonPath('data.next_due_on', '2027-09-15');
});

it('needs an interval for an inspection type without a default and refuses a duplicate', function (): void {
    $response = $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'electrical_walkthrough']);
    eamAssertProblem($response, 422, 'interval_required');

    $created = $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'electrical_walkthrough', 'interval_months' => 24])->assertCreated();
    expect($created->json('data.regulation_reference'))->toContain('Art. 71');

    $duplicate = $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'electrical_walkthrough', 'interval_months' => 24]);
    eamAssertProblem($duplicate, 409, 'schedule_exists');

    // The same type on another asset is fine.
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->chAsset, 'inspection_type' => 'electrical_walkthrough', 'interval_months' => 24])->assertCreated();
});

it('validates the schedule payload', function (): void {
    $this->postJson(EAM_API.'/safety-register/schedules', ['inspection_type' => 'forklift'])->assertStatus(422)->assertJsonValidationErrors(['asset_id']);
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset])->assertStatus(422)->assertJsonValidationErrors(['inspection_type']);
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'forklift', 'interval_months' => 0])->assertStatus(422)->assertJsonValidationErrors(['interval_months']);
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'forklift', 'last_inspected_on' => '15/03/2027'])->assertStatus(422)->assertJsonValidationErrors(['last_inspected_on']);
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => (string) Str::uuid(), 'inspection_type' => 'forklift'])->assertNotFound();
});

it('classifies the schedules as overdue, due soon or ok against today', function (): void {
    foreach ([['machine_register', '2026-05-15'], ['forklift', '2026-07-15'], ['lifting_crane', '2027-03-15']] as [$type, $last]) {
        $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => $type, 'last_inspected_on' => $last])->assertCreated();
    }

    $rows = collect($this->getJson(EAM_API.'/safety-register/due')->assertOk()->json('data'))->keyBy('inspection_type');

    expect($rows['machine_register']['status'])->toBe('overdue')
        ->and($rows['machine_register']['next_due_on'])->toBe('2027-05-15')
        ->and($rows['machine_register']['days_to_due'])->toBe(-31)
        ->and($rows['forklift']['status'])->toBe('due_soon')
        ->and($rows['forklift']['next_due_on'])->toBe('2027-07-15')
        ->and($rows['forklift']['days_to_due'])->toBe(30)
        ->and($rows['lifting_crane']['status'])->toBe('ok')
        ->and($rows['lifting_crane']['next_due_on'])->toBe('2028-03-15')
        ->and($rows['lifting_crane']['days_to_due'])->toBeGreaterThan(60);

    // The most urgent first.
    expect(array_column($this->getJson(EAM_API.'/safety-register/due')->json('data'), 'inspection_type'))->toBe(['machine_register', 'forklift', 'lifting_crane']);

    // The window of "due soon" is a parameter of the request ...
    $narrow = collect($this->getJson(EAM_API.'/safety-register/due?days=10')->assertOk()->json('data'))->keyBy('inspection_type');
    expect($narrow['forklift']['status'])->toBe('ok')->and($narrow['machine_register']['status'])->toBe('overdue');
    $wide = collect($this->getJson(EAM_API.'/safety-register/due?days=400')->assertOk()->json('data'))->keyBy('inspection_type');
    expect($wide['lifting_crane']['status'])->toBe('due_soon');

    // ... and of the configuration of the company.
    config(['eam.due_soon_days' => 10]);
    $configured = collect($this->getJson(EAM_API.'/safety-register/due')->json('data'))->keyBy('inspection_type');
    expect($configured['forklift']['status'])->toBe('ok');

    // Once the date passes, a due soon schedule becomes overdue.
    eamFreeze('2027-07-16 08:00:00');
    $later = collect($this->getJson(EAM_API.'/safety-register/due')->json('data'))->keyBy('inspection_type');
    expect($later['forklift']['status'])->toBe('overdue')->and($later['forklift']['days_to_due'])->toBe(-1);
});

it('moves the schedule after a compliant inspection', function (string $outcome): void {
    $schedule = (string) $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'machine_register', 'last_inspected_on' => '2026-05-15'])->assertCreated()->json('data.id');

    $entry = eamInspect($this, $this->itAsset, ['outcome' => $outcome])->json('data');
    expect($entry['next_mandatory_inspection_date'])->toBe('2028-06-15');

    $row = collect($this->getJson(EAM_API.'/safety-register/due')->assertOk()->json('data'))->firstWhere('id', $schedule);
    expect($row['last_inspected_on'])->toBe('2027-06-15')
        ->and($row['next_due_on'])->toBe('2028-06-15')
        ->and($row['status'])->toBe('ok');
})->with(['Compliant', 'CompliantWithNotes']);

it('reports the real due status in the list of all schedules', function (): void {
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'machine_register', 'last_inspected_on' => '2027-06-01'])->assertCreated()
        ->assertJsonPath('data.status', 'ok');

    // The list shows every schedule, but a schedule due in a year is not "due soon".
    $this->getJson(EAM_API.'/safety-register/schedules')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.status', 'ok');
});

it('does not move the schedule after a non compliant inspection', function (): void {
    $schedule = (string) $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'machine_register', 'last_inspected_on' => '2026-05-15'])->assertCreated()->json('data.id');

    $entry = eamInspect($this, $this->itAsset, ['outcome' => 'NonCompliantBlocked'])->json('data');
    expect($entry['next_mandatory_inspection_date'])->toBeNull();

    $row = collect($this->getJson(EAM_API.'/safety-register/due')->assertOk()->json('data'))->firstWhere('id', $schedule);
    expect($row['last_inspected_on'])->toBe('2026-05-15')->and($row['next_due_on'])->toBe('2027-05-15')->and($row['status'])->toBe('overdue');
});

it('takes the next inspection date given by the inspector', function (): void {
    $entry = eamInspect($this, $this->itAsset, ['next_mandatory_inspection_date' => '2027-12-01'])->json('data');

    expect($entry['next_mandatory_inspection_date'])->toBe('2027-12-01');
});

it('moves the schedule when a work order of the same inspection type is completed', function (): void {
    $schedule = (string) $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'forklift', 'last_inspected_on' => '2026-05-15'])->assertCreated()->json('data.id');

    $id = eamManualOrder($this, $this->itAsset, ['maintenance_type' => 'SafetyInspection']);
    $this->postJson(EAM_API."/work-orders/{$id}/start")->assertOk();
    eamComplete($this, $id, ['inspection_type' => 'forklift'])->assertOk();

    $row = collect($this->getJson(EAM_API.'/safety-register/due')->assertOk()->json('data'))->firstWhere('id', $schedule);
    expect($row['last_inspected_on'])->toBe('2027-06-15')->and($row['next_due_on'])->toBe('2028-06-15');
    $this->getJson(EAM_API.'/safety-register')->assertOk()->assertJsonPath('data.0.next_mandatory_inspection_date', '2028-06-15');
});

it('updates, deactivates and deletes a schedule', function (): void {
    $schedule = (string) $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'machine_register'])->assertCreated()->json('data.id');

    $this->putJson(EAM_API."/safety-register/schedules/{$schedule}", ['last_inspected_on' => '2027-01-01', 'interval_months' => 6])->assertOk()
        ->assertJsonPath('data.last_inspected_on', '2027-01-01')
        ->assertJsonPath('data.interval_months', 6)
        ->assertJsonPath('data.next_due_on', '2027-07-01')
        ->assertJsonPath('data.status', 'due_soon');

    $this->putJson(EAM_API."/safety-register/schedules/{$schedule}", ['is_active' => false])->assertOk()->assertJsonPath('data.is_active', false);
    $this->getJson(EAM_API.'/safety-register/due')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(EAM_API.'/safety-register/schedules')->assertOk()->assertJsonCount(0, 'data');

    $this->deleteJson(EAM_API."/safety-register/schedules/{$schedule}")->assertOk();
    $this->deleteJson(EAM_API."/safety-register/schedules/{$schedule}")->assertNotFound();
    $this->putJson(EAM_API."/safety-register/schedules/{$schedule}", ['is_active' => true])->assertNotFound();

    // The type is free again.
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'machine_register'])->assertCreated();
});

it('filters the due inspections and the schedules by jurisdiction', function (): void {
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'machine_register'])->assertCreated();
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->chAsset, 'inspection_type' => 'machine_safety'])->assertCreated();

    $this->getJson(EAM_API.'/safety-register/due')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(EAM_API.'/safety-register/due?jurisdiction=CH_SUVA')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.asset_code', 'SR-CH');
    $this->getJson(EAM_API.'/safety-register/schedules?jurisdiction=IT_DLGS81')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.asset_code', 'SR-IT');
    $this->getJson(EAM_API.'/safety-register/due?jurisdiction=FR')->assertStatus(422)->assertJsonValidationErrors(['jurisdiction']);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Register list
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('filters the register by jurisdiction, outcome, asset and period', function (): void {
    eamFreeze('2027-02-10 09:00:00');
    $january = (string) eamInspect($this, $this->itAsset)->json('data.id');
    eamFreeze('2027-03-10 09:00:00');
    $march = (string) eamInspect($this, $this->itAsset, ['inspection_type' => 'forklift', 'outcome' => 'CompliantWithNotes'])->json('data.id');
    eamFreeze('2027-03-20 09:00:00');
    $swiss = (string) eamInspect($this, $this->chAsset, ['inspection_type' => 'machine_safety', 'outcome' => 'NonCompliantBlocked'])->json('data.id');

    $ids = static fn (TestResponse $response): array => array_column($response->json('data'), 'id');

    // Newest first.
    expect($ids($this->getJson(EAM_API.'/safety-register')->assertOk()->assertJsonPath('meta.total', 3)))->toBe([$swiss, $march, $january])
        ->and($ids($this->getJson(EAM_API.'/safety-register?jurisdiction=CH_SUVA')))->toBe([$swiss])
        ->and($ids($this->getJson(EAM_API.'/safety-register?jurisdiction=IT_DLGS81')))->toBe([$march, $january])
        ->and($ids($this->getJson(EAM_API.'/safety-register?outcome=CompliantWithNotes')))->toBe([$march])
        ->and($ids($this->getJson(EAM_API."/safety-register?asset_id={$this->chAsset}")))->toBe([$swiss])
        ->and($ids($this->getJson(EAM_API.'/safety-register?from=2027-03-01')))->toBe([$swiss, $march])
        ->and($ids($this->getJson(EAM_API.'/safety-register?to=2027-02-28')))->toBe([$january])
        ->and($ids($this->getJson(EAM_API.'/safety-register?from=2027-03-05&to=2027-03-15')))->toBe([$march])
        ->and($ids($this->getJson(EAM_API.'/safety-register?from=2027-03-10&to=2027-03-10')))->toBe([$march]);

    $this->getJson(EAM_API.'/safety-register?outcome=Fine')->assertStatus(422)->assertJsonValidationErrors(['outcome']);
    $this->getJson(EAM_API.'/safety-register?per_page=2')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.last_page', 2);
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Export
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('exports the register of a jurisdiction as JSON in the language of the user', function (): void {
    eamInspect($this, $this->itAsset, ['outcome' => 'CompliantWithNotes']);
    eamInspect($this, $this->chAsset, ['inspection_type' => 'machine_safety']);
    $this->postJson(EAM_API.'/safety-register/schedules', ['asset_id' => $this->itAsset, 'inspection_type' => 'forklift', 'last_inspected_on' => '2026-06-30'])->assertCreated();

    $response = $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json')->assertOk()
        ->assertJsonPath('data.jurisdiction', 'IT_DLGS81')
        ->assertJsonPath('data.title', eamText($this, 'EAM.REG.TITLE.IT_DLGS81'))
        ->assertJsonPath('data.authority_bodies', ['INAIL', 'ARPA', 'ASL', 'Organismo notificato'])
        ->assertJsonPath('data.generated_at', '2027-06-15 10:00')
        ->assertJsonPath('data.chain_valid', true)
        ->assertJsonPath('data.period', ['from' => null, 'to' => null])
        ->assertJsonCount(1, 'data.entries')
        ->assertJsonCount(1, 'data.due_inspections')
        ->assertJsonPath('data.entries.0.asset_code', 'SR-IT')
        ->assertJsonPath('data.entries.0.outcome', 'CompliantWithNotes')
        ->assertJsonPath('data.entries.0.outcome_label', eamText($this, 'EAM.ENUM.OUTCOME.CompliantWithNotes'))
        ->assertJsonPath('data.entries.0.inspection_type', eamText($this, 'EAM.REG.TYPE.machine_register'))
        ->assertJsonPath('data.due_inspections.0.inspection_type', eamText($this, 'EAM.REG.TYPE.forklift'))
        ->assertJsonPath('data.due_inspections.0.status', 'due_soon')
        ->assertJsonPath('data.due_inspections.0.status_label', eamText($this, 'EAM.REG.DUE_STATUS.due_soon'));
    expect($response->json('data.regulation'))->toContain('Art. 71');

    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=CH_SUVA&format=json')->assertOk()
        ->assertJsonPath('data.jurisdiction', 'CH_SUVA')
        ->assertJsonPath('data.title', eamText($this, 'EAM.REG.TITLE.CH_SUVA'))
        ->assertJsonPath('data.authority_bodies', ['SUVA', 'CFSL / EKAS', 'SVTI', 'SECO'])
        ->assertJsonCount(1, 'data.entries')
        ->assertJsonPath('data.tax_credit_assets', []);
});

it('limits the exported entries to a period', function (): void {
    eamFreeze('2027-02-10 09:00:00');
    eamInspect($this, $this->itAsset);
    eamFreeze('2027-03-10 09:00:00');
    eamInspect($this, $this->itAsset, ['inspection_type' => 'forklift']);

    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json&from=2027-03-01&to=2027-03-31')->assertOk()
        ->assertJsonCount(1, 'data.entries')
        ->assertJsonPath('data.period', ['from' => '2027-03-01', 'to' => '2027-03-31'])
        ->assertJsonPath('data.chain_valid', true);
    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=json&from=2027-04-01')->assertOk()->assertJsonCount(0, 'data.entries');
});

it('validates the export request', function (): void {
    $this->getJson(EAM_API.'/safety-register/export')->assertStatus(422)->assertJsonValidationErrors(['jurisdiction']);
    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=FR')->assertStatus(422)->assertJsonValidationErrors(['jurisdiction']);
    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&format=xml')->assertStatus(422)->assertJsonValidationErrors(['format']);
    $this->getJson(EAM_API.'/safety-register/export?jurisdiction=IT_DLGS81&from=2027-03-31&to=2027-03-01')->assertStatus(422)->assertJsonValidationErrors(['to']);
});

it('exports the register as a PDF attachment', function (?string $format): void {
    $fake = new class implements PdfGenerator
    {
        public ?string $view = null;

        /** @var array<string, mixed> */
        public array $data = [];

        public function render(string $view, array $data = []): string
        {
            $this->view = $view;
            $this->data = $data;

            return '%PDF-fake';
        }
    };
    $this->app->instance(PdfGenerator::class, $fake);

    eamInspect($this, $this->itAsset);

    $query = 'jurisdiction=IT_DLGS81'.($format !== null ? "&format={$format}" : '');
    $response = $this->get(EAM_API."/safety-register/export?{$query}")->assertOk();

    expect((string) $response->headers->get('Content-Type'))->toContain('application/pdf')
        ->and($response->headers->get('Content-Disposition'))->toBe('attachment; filename="safety-register-it_dlgs81-20270615.pdf"')
        ->and($response->getContent())->toBe('%PDF-fake')
        ->and($fake->view)->toBe('eam::register')
        ->and($fake->data['report']['jurisdiction'])->toBe('IT_DLGS81')
        ->and($fake->data['report']['entries'])->toHaveCount(1)
        ->and($fake->data['report']['chain_valid'])->toBeTrue()
        ->and($fake->data['text']['EAM.REG.TITLE.IT_DLGS81'])->toBe(eamText($this, 'EAM.REG.TITLE.IT_DLGS81'));
})->with([[null], ['pdf']]);

it('names the Swiss PDF after its jurisdiction', function (): void {
    $fake = new class implements PdfGenerator
    {
        public function render(string $view, array $data = []): string
        {
            return '%PDF-fake';
        }
    };
    $this->app->instance(PdfGenerator::class, $fake);

    $this->get(EAM_API.'/safety-register/export?jurisdiction=CH_SUVA&format=pdf')->assertOk()
        ->assertHeader('Content-Disposition', 'attachment; filename="safety-register-ch_suva-20270615.pdf"');
});
