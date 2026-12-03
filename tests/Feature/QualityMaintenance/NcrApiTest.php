<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Models\NcrDetail;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => qmcSetUp($this));

test('a non-conformity is raised with its details and read back with the effective status', function (): void {
    $ncr = $this->postJson(QMC_API.'/ncrs', [
        'title' => 'Burrs on the housing', 'description' => 'Sharp edges on 7 housings', 'severity' => 'major', 'source' => 'manufacturing', 'lot_number' => 'LOT-1',
        'quantity_affected' => 100, 'quantity_defective' => 7, 'defect_code' => 'BURR', 'estimated_cost' => 350.5, 'due_date' => now()->addDays(14)->toDateString(),
    ])->assertCreated()
        ->assertJsonPath('data.title', 'Burrs on the housing')
        ->assertJsonPath('data.severity', 'major')
        ->assertJsonPath('data.source', 'manufacturing')
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.effective_status', 'open')
        ->assertJsonPath('data.extended_status', 'open')
        ->assertJsonPath('data.lot_number', 'LOT-1')
        ->assertJsonPath('data.defect_code', 'BURR')
        ->assertJsonPath('data.is_overdue', false)
        ->assertJsonPath('data.capa_actions', [])
        ->assertJsonPath('data.eight_d_reports', [])
        ->json('data');

    expect($ncr['number'])->toStartWith('NC-'.now()->format('Y').'-')
        ->and($ncr['quantity_defective'])->toEqual(7.0)
        ->and($ncr['estimated_cost'])->toEqual(350.5)
        ->and($ncr['actual_cost'])->toEqual(0.0);

    $this->getJson(QMC_API.'/ncrs/'.$ncr['id'])->assertOk()->assertJsonPath('data.id', $ncr['id']);
    $this->getJson(QMC_API.'/ncrs/'.Str::uuid())->assertNotFound();
});

test('the non-conformity is validated', function (): void {
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['severity' => 'minor']), 'title');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['title' => 'x', 'severity' => 'catastrophic']), 'severity');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['title' => 'x', 'source' => 'rumour']), 'source');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['title' => 'x', 'quantity_affected' => -5]), 'quantity_affected');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['title' => 'x', 'containment_disposition' => 'burn']), 'containment_disposition');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['title' => 'x', 'extended_status' => 'closed']), 'extended_status');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['title' => 'x', 'product_id' => (string) Str::uuid()]), 'product_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs', ['title' => 'x', 'owner_id' => (string) Str::uuid()]), 'owner_id');

    expect(QmsNonconformity::query()->count())->toBe(0);
});

test('a draft non-conformity can be created and moves to open when it is escalated to 8D', function (): void {
    $draft = qmcNcr($this, ['extended_status' => 'draft']);

    expect($draft['extended_status'])->toBe('draft')->and($draft['effective_status'])->toBe('draft')->and($draft['status'])->toBe('open');

    $this->postJson(QMC_API.'/ncrs/'.$draft['id'].'/escalate-to-8d')->assertCreated();

    $this->getJson(QMC_API.'/ncrs/'.$draft['id'])->assertOk()->assertJsonPath('data.extended_status', 'open');
});

test('the details of an open non-conformity change and its status moves through the allowed steps', function (): void {
    $ncr = qmcNcr($this);

    $this->putJson(QMC_API.'/ncrs/'.$ncr['id'].'/details', ['title' => 'Renamed', 'actual_cost' => 250.5, 'defect_code' => 'BURR-2', 'severity' => 'major', 'root_cause' => 'Worn tool'])->assertOk()
        ->assertJsonPath('data.title', 'Renamed')
        ->assertJsonPath('data.defect_code', 'BURR-2')
        ->assertJsonPath('data.severity', 'major')
        ->assertJsonPath('data.root_cause', 'Worn tool')
        ->assertJsonPath('data.actual_cost', 250.5);

    // Under investigation moves the base status of the quality module to investigating.
    $this->putJson(QMC_API.'/ncrs/'.$ncr['id'].'/details', ['extended_status' => 'under_investigation'])->assertOk()
        ->assertJsonPath('data.status', 'investigating')
        ->assertJsonPath('data.extended_status', 'under_investigation')
        ->assertJsonPath('data.effective_status', 'under_investigation');

    // Verification needs CAPA actions in progress, draft needs a still open non-conformity, closing goes through the quality module.
    qmcAssertInvalid($this->putJson(QMC_API.'/ncrs/'.$ncr['id'].'/details', ['extended_status' => 'verification']), 'extended_status');
    qmcAssertInvalid($this->putJson(QMC_API.'/ncrs/'.$ncr['id'].'/details', ['extended_status' => 'draft']), 'extended_status');
    qmcAssertInvalid($this->putJson(QMC_API.'/ncrs/'.$ncr['id'].'/details', ['extended_status' => 'closed']), 'extended_status');
    qmcAssertInvalid($this->putJson(QMC_API.'/ncrs/'.$ncr['id'].'/details', ['extended_status' => 'cancelled']), 'extended_status');
});

test('the containment records what is done with the goods and moves the non-conformity to under investigation', function (): void {
    $ncr = qmcNcr($this);

    $this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/containment', ['disposition' => 'quarantine', 'action' => 'Block the lot in the quarantine warehouse', 'quantity_defective' => 9])->assertOk()
        ->assertJsonPath('data.containment_disposition', 'quarantine')
        ->assertJsonPath('data.containment_action', 'Block the lot in the quarantine warehouse')
        ->assertJsonPath('data.extended_status', 'containment_applied')
        ->assertJsonPath('data.effective_status', 'containment_applied')
        ->assertJsonPath('data.status', 'investigating')
        ->assertJsonPath('data.quantity_defective', 9.0);

    expect(NcrDetail::query()->where('ncr_id', $ncr['id'])->value('containment_applied_at'))->not->toBeNull();

    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/containment', ['disposition' => 'burn', 'action' => 'x']), 'disposition');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/containment', ['disposition' => 'scrap']), 'action');
});

test('a non-conformity raised through the quality module is listed and gets its details on first use', function (): void {
    $raw = $this->postJson('/api/v1/quality/nonconformities', ['title' => 'Raised by the quality module', 'source' => 'internal', 'severity' => 'minor'])->assertCreated()->json('data');

    $this->getJson(QMC_API.'/ncrs')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $raw['id'])->assertJsonPath('data.0.extended_status', null)->assertJsonPath('data.0.effective_status', 'open');
    $this->getJson(QMC_API.'/ncrs/'.$raw['id'])->assertOk()->assertJsonPath('data.effective_status', 'open')->assertJsonPath('data.extended_status', null);

    $this->postJson(QMC_API.'/ncrs/'.$raw['id'].'/containment', ['disposition' => 'rework', 'action' => 'Rework the parts'])->assertOk()
        ->assertJsonPath('data.extended_status', 'containment_applied')
        ->assertJsonPath('data.containment_disposition', 'rework');

    expect(NcrDetail::query()->where('ncr_id', $raw['id'])->count())->toBe(1);
});

test('a non-conformity is escalated to an 8D report once: the active report is returned the second time', function (): void {
    $ncr = qmcNcr($this, ['title' => 'Cracked weld']);

    $report = $this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/escalate-to-8d', ['target_date' => now()->addDays(30)->toDateString()])->assertCreated()
        ->assertJsonPath('data.origin', 'ncr')
        ->assertJsonPath('data.status', 'open')
        ->assertJsonPath('data.current_discipline', 1)
        ->assertJsonPath('data.ncrs.0.id', $ncr['id'])
        ->assertJsonPath('data.d2_problem.what', 'Cracked weld')
        ->assertJsonPath('data.d1_team.leader_id', (string) $this->actor->id)
        ->assertJsonPath('data.leader_id', (string) $this->actor->id)
        ->json('data');

    expect($report['number'])->toStartWith('8D-'.now()->format('Y').'-');

    $this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/escalate-to-8d')->assertCreated()->assertJsonPath('data.id', $report['id']);
    expect(EightDReport::query()->count())->toBe(1);

    $this->getJson(QMC_API.'/ncrs/'.$ncr['id'])->assertOk()->assertJsonCount(1, 'data.eight_d_reports')->assertJsonPath('data.eight_d_reports.0.id', $report['id'])->assertJsonPath('data.eight_d_reports.0.current_discipline', 1);
});

test('non-conformities are listed with filters and the overdue ones are flagged', function (): void {
    $overdue = qmcNcr($this, ['title' => 'Late one', 'severity' => 'major', 'lot_number' => 'LOT-OLD', 'due_date' => now()->subDays(3)->toDateString()]);
    qmcNcr($this, ['title' => 'On time', 'severity' => 'minor', 'lot_number' => 'LOT-NEW', 'due_date' => now()->addDays(10)->toDateString(), 'extended_status' => 'draft']);

    $this->getJson(QMC_API.'/ncrs')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 2);
    $this->getJson(QMC_API.'/ncrs?overdue=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $overdue['id'])->assertJsonPath('data.0.is_overdue', true);
    $this->getJson(QMC_API.'/ncrs?severity=major')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $overdue['id']);
    $this->getJson(QMC_API.'/ncrs?extended_status=draft')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.title', 'On time');
    $this->getJson(QMC_API.'/ncrs?lot_number=LOT-OLD')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/ncrs?q=late')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/ncrs?status=closed')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/ncrs?source=customer_complaint')->assertOk()->assertJsonCount(0, 'data');
});

test('a closed non-conformity takes no more changes', function (): void {
    $ncr = qmcNcr($this);

    // Closing goes through the quality module; a minor non-conformity without CAPA actions can be closed.
    $this->postJson('/api/v1/quality/nonconformities/'.$ncr['id'].'/close', ['closure_notes' => 'Done'])->assertOk();
    app(TenantContext::class)->setTenant($this->tenant);

    $this->getJson(QMC_API.'/ncrs/'.$ncr['id'])->assertOk()->assertJsonPath('data.status', 'closed')->assertJsonPath('data.effective_status', 'closed');
    qmcAssertInvalid($this->putJson(QMC_API.'/ncrs/'.$ncr['id'].'/details', ['title' => 'Too late']), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/containment', ['disposition' => 'scrap', 'action' => 'x']), 'status');
    qmcAssertInvalid($this->postJson(QMC_API.'/ncrs/'.$ncr['id'].'/escalate-to-8d'), 'status');
});
