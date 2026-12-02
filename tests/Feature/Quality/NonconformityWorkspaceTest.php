<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2027-07-12 09:00:00');
    $this->tenant = wspTenant('Qualita Verdi');
    $this->owner = wspMember($this->tenant, 'owner');
    wspAct($this->owner, $this->tenant);
    $this->withHeader('Accept', 'application/json');
    Storage::fake('local');
});

afterEach(fn () => app(TenantContext::class)->clear());

function wspTenant(string $name): Tenant
{
    return Tenant::create(['name' => $name.' '.Str::random(4), 'legal_name' => $name.' Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
}

function wspMember(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@wsp-test.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'it']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function wspAct(User $user, Tenant $tenant): void
{
    app(TenantContext::class)->setTenant($tenant);
    Sanctum::actingAs($user);
    test()->withHeaders(['X-Tenant-Id' => (string) $tenant->id]);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function wspNcr(array $overrides = []): array
{
    return test()->postJson('/api/v1/quality/nonconformities', [
        'title' => 'Guarnizioni fuori tolleranza',
        'source' => 'supplier',
        'severity' => 'major',
        'priority' => 'high',
        'department' => 'Produzione',
        'due_date' => '2027-07-30',
        'lot_number' => 'L-2027-77',
        'affected_quantity' => 120,
        'containment_type' => 'quarantine',
        'containment_action' => 'Lotto messo in quarantena',
        'non_quality_cost' => 1500.5,
        'cost_currency' => 'EUR',
        ...$overrides,
    ])->assertCreated()->json('data');
}

/**
 * @return array<string, mixed>
 */
function wspFiveWhys(string $ncrId): array
{
    return test()->postJson("/api/v1/quality/nonconformities/{$ncrId}/analyses", [
        'method' => 'five_whys',
        'problem_statement' => 'Le guarnizioni non tengono la pressione',
        'content' => ['whys' => [
            ['question' => 'Perché perdono?', 'answer' => 'Diametro fuori tolleranza'],
            ['answer' => 'Utensile usurato'],
        ]],
    ])->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function wspCapa(string $ncrId, string $ownerId, array $overrides = []): array
{
    return test()->postJson('/api/v1/quality/capa-actions', [
        'nonconformity_id' => $ncrId,
        'title' => 'Sostituire l\'utensile e introdurre la manutenzione',
        'owner_id' => $ownerId,
        'due_date' => '2027-08-10',
        ...$overrides,
    ])->assertCreated()->json('data');
}

test('a non-conformity keeps its links, containment and cost of non-quality and writes the first timeline entry', function (): void {
    $ncr = wspNcr(['due_date' => '2027-07-01']);

    expect($ncr['priority'])->toBe('high')
        ->and($ncr['department'])->toBe('Produzione')
        ->and($ncr['containment_type'])->toBe('quarantine')
        ->and($ncr['non_quality_cost'])->toBe('1500.50')
        ->and($ncr['is_overdue'])->toBeTrue();

    $detail = $this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}")->assertOk()->json('data');
    expect($detail['events'])->toHaveCount(1)
        ->and($detail['events'][0]['event'])->toBe('raised')
        ->and($detail['events'][0]['to_status'])->toBe('open');

    $this->putJson("/api/v1/quality/nonconformities/{$ncr['id']}", ['priority' => 'urgent', 'blocked_quantity' => 80])
        ->assertOk()
        ->assertJsonPath('data.priority', 'urgent')
        ->assertJsonPath('data.blocked_quantity', '80.000');
});

test('links to products and orders must belong to the company and the enums are enforced', function (): void {
    $this->postJson('/api/v1/quality/nonconformities', ['title' => 'x', 'source' => 'internal', 'product_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors('product_id');
    $this->postJson('/api/v1/quality/nonconformities', ['title' => 'x', 'source' => 'internal', 'purchase_order_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors('purchase_order_id');
    $this->postJson('/api/v1/quality/nonconformities', ['title' => 'x', 'source' => 'internal', 'priority' => 'whenever'])->assertUnprocessable()->assertJsonValidationErrors('priority');
    $this->postJson('/api/v1/quality/nonconformities', ['title' => 'x', 'source' => 'internal', 'containment_type' => 'burn'])->assertUnprocessable()->assertJsonValidationErrors('containment_type');
});

test('the workflow moves along the allowed transitions only and records each step', function (): void {
    $ncr = wspNcr();

    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'verification'])->assertUnprocessable()->assertJsonValidationErrors('to');
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'closed'])->assertUnprocessable();

    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'containment', 'notes' => 'Lotto isolato'])->assertOk()->assertJsonPath('data.status', 'containment');
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'rca_in_progress'])->assertOk()->assertJsonPath('data.status', 'rca_in_progress');

    $timeline = $this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}/timeline")->assertOk()->json('data');
    expect(array_column($timeline, 'event'))->toBe(['raised', 'status_changed', 'status_changed'])
        ->and($timeline[2]['from_status'])->toBe('containment')
        ->and($timeline[2]['to_status'])->toBe('rca_in_progress');
});

test('containment can be completed only when it was described', function (): void {
    $bare = wspNcr(['containment_type' => null, 'containment_action' => null]);
    $this->postJson("/api/v1/quality/nonconformities/{$bare['id']}/complete-containment")->assertUnprocessable()->assertJsonValidationErrors('containment_action');

    $ncr = wspNcr();
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/complete-containment")->assertOk()->assertJsonPath('data.containment_completed_at', now()->toIso8601String());
});

test('evidence files are stored privately, listed, served inline or as download and removed', function (): void {
    $ncr = wspNcr();

    $photo = $this->post("/api/v1/quality/nonconformities/{$ncr['id']}/evidence", [
        'file' => UploadedFile::fake()->image('guarnizione.jpg', 400, 300),
        'caption' => 'Guarnizione difettosa',
    ])->assertCreated()->assertJsonPath('data.kind', 'photo')->assertJsonPath('data.is_image', true)->json('data');

    $document = $this->post("/api/v1/quality/nonconformities/{$ncr['id']}/evidence", [
        'file' => UploadedFile::fake()->create('rapporto.pdf', 120, 'application/pdf'),
    ])->assertCreated()->assertJsonPath('data.kind', 'document')->json('data');

    expect($this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}/evidence")->assertOk()->json('data'))->toHaveCount(2);

    $file = $this->get("/api/v1/quality/evidence/{$photo['id']}/file");
    $file->assertOk();
    expect((string) $file->headers->get('Content-Disposition'))->toContain('inline');

    $download = $this->get("/api/v1/quality/evidence/{$document['id']}/file");
    $download->assertOk();
    expect((string) $download->headers->get('Content-Disposition'))->toContain('attachment');

    $this->putJson("/api/v1/quality/evidence/{$photo['id']}", ['caption' => 'Dettaglio'])->assertOk()->assertJsonPath('data.caption', 'Dettaglio');
    $this->deleteJson("/api/v1/quality/evidence/{$document['id']}")->assertNoContent();
    expect($this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}/evidence")->json('data'))->toHaveCount(1);

    $events = array_column($this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}/timeline")->json('data'), 'event');
    expect($events)->toContain('evidence_added', 'evidence_removed');
});

test('evidence rejects unsafe or oversized files and a closed non-conformity', function (): void {
    $ncr = wspNcr();

    $this->post("/api/v1/quality/nonconformities/{$ncr['id']}/evidence", ['file' => UploadedFile::fake()->create('virus.exe', 10, 'application/x-msdownload')])->assertUnprocessable()->assertJsonValidationErrors('file');
    $this->post("/api/v1/quality/nonconformities/{$ncr['id']}/evidence", ['file' => UploadedFile::fake()->create('enorme.pdf', 11000, 'application/pdf')])->assertUnprocessable()->assertJsonValidationErrors('file');

    $minor = wspNcr(['severity' => 'minor']);
    $this->postJson("/api/v1/quality/nonconformities/{$minor['id']}/close", [])->assertOk();
    $this->post("/api/v1/quality/nonconformities/{$minor['id']}/evidence", ['file' => UploadedFile::fake()->image('tardi.png')])->assertUnprocessable()->assertJsonValidationErrors('status');
});

test('a 5 whys analysis is validated, moves the non-conformity to root cause analysis and concluding it copies the root cause', function (): void {
    $ncr = wspNcr();

    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/analyses", ['method' => 'five_whys', 'problem_statement' => 'x', 'content' => ['whys' => []]])->assertUnprocessable()->assertJsonValidationErrors('content.whys');
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/analyses", ['method' => 'five_whys', 'problem_statement' => 'x', 'content' => ['whys' => [['answer' => '']]]])->assertUnprocessable();

    $analysis = wspFiveWhys($ncr['id']);
    expect($analysis['status'])->toBe('draft')
        ->and($analysis['content']['whys'])->toHaveCount(2)
        ->and($this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}")->json('data.status'))->toBe('rca_in_progress');

    $this->postJson("/api/v1/quality/analyses/{$analysis['id']}/conclude", [])->assertUnprocessable()->assertJsonValidationErrors('root_cause');
    $this->postJson("/api/v1/quality/analyses/{$analysis['id']}/conclude", ['root_cause' => 'Utensile non sottoposto a manutenzione'])->assertOk()->assertJsonPath('data.status', 'concluded');

    $this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}")->assertJsonPath('data.root_cause', 'Utensile non sottoposto a manutenzione');
});

test('an Ishikawa analysis keeps the six categories and refuses unknown ones', function (): void {
    $ncr = wspNcr();

    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/analyses", [
        'method' => 'ishikawa',
        'problem_statement' => 'Perdite',
        'content' => ['categories' => ['luck' => [['text' => 'Sfortuna']]]],
    ])->assertUnprocessable()->assertJsonValidationErrors('content.categories');

    $analysis = $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/analyses", [
        'method' => 'ishikawa',
        'problem_statement' => 'Perdite',
        'content' => ['categories' => [
            'man' => [['text' => 'Operatore non formato', 'sub_causes' => ['Nessun affiancamento']]],
            'machine' => [['text' => 'Utensile usurato']],
        ]],
    ])->assertCreated()->json('data');

    expect(array_keys($analysis['content']['categories']))->toBe(['man', 'machine', 'method', 'material', 'measurement', 'environment'])
        ->and($analysis['content']['categories']['man'][0]['sub_causes'])->toBe(['Nessun affiancamento'])
        ->and($analysis['content']['categories']['machine'][0]['sub_causes'])->toBe([]);
});

test('an 8D report stores the eight disciplines and can be edited', function (): void {
    $ncr = wspNcr();
    $whys = wspFiveWhys($ncr['id']);

    $report = $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/analyses", [
        'method' => 'eight_d',
        'problem_statement' => 'Reclamo cliente guarnizioni',
        'content' => [
            'd1' => ['leader' => 'Rossi', 'sponsor' => 'Bianchi', 'members' => [['name' => 'Verdi', 'role' => 'Qualità']]],
            'd2' => ['who' => 'Cliente Alfa', 'what' => 'Perdite', 'how_many' => '120 pz', 'ignored' => 'x'],
            'd3' => ['actions' => [['description' => 'Selezione al 100%', 'owner' => 'Verdi', 'verified' => true]]],
            'd4' => ['root_cause' => 'Utensile usurato', 'escape_point' => 'Collaudo finale', 'analysis_ids' => [$whys['id']]],
            'd7' => ['measures' => [['type' => 'sop', 'description' => 'Manutenzione utensili']]],
        ],
    ])->assertCreated()->json('data');

    expect(array_keys($report['content']))->toBe(['d1', 'd2', 'd3', 'd4', 'd5', 'd6', 'd7', 'd8'])
        ->and($report['content']['d2'])->not->toHaveKey('ignored')
        ->and($report['content']['d1']['members'][0]['name'])->toBe('Verdi')
        ->and($report['content']['d8']['closed'])->toBeFalse();

    $this->putJson("/api/v1/quality/analyses/{$report['id']}", ['content' => ['d8' => ['recognition' => 'Team premiato', 'closed' => true]]])
        ->assertOk()
        ->assertJsonPath('data.content.d8.closed', true);

    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/analyses", ['method' => 'eight_d', 'problem_statement' => 'x', 'content' => ['d7' => ['measures' => [['type' => 'magic', 'description' => 'x']]]]])->assertUnprocessable();
});

test('an analysis that a CAPA refers to cannot be deleted and a CAPA only refers to analyses of its own non-conformity', function (): void {
    $ncr = wspNcr();
    $other = wspNcr(['title' => 'Altra non conformità']);
    $analysis = wspFiveWhys($ncr['id']);
    $foreign = wspFiveWhys($other['id']);

    $this->postJson('/api/v1/quality/capa-actions', ['nonconformity_id' => $ncr['id'], 'title' => 'x', 'owner_id' => $this->owner->id, 'due_date' => '2027-08-10', 'root_cause_analysis_id' => $foreign['id']])
        ->assertUnprocessable()->assertJsonValidationErrors('root_cause_analysis_id');

    $capa = wspCapa($ncr['id'], $this->owner->id, ['root_cause_analysis_id' => $analysis['id']]);
    expect($capa['root_cause_analysis_id'])->toBe($analysis['id']);

    $this->deleteJson("/api/v1/quality/analyses/{$analysis['id']}")->assertUnprocessable();
    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/cancel")->assertOk();
    $this->deleteJson("/api/v1/quality/analyses/{$foreign['id']}")->assertNoContent();
});

test('the delayed effectiveness check is planned by delay, falls due after the completion and a not effective result raises a follow-up', function (): void {
    $ncr = wspNcr();
    $capa = wspCapa($ncr['id'], $this->owner->id, ['verification_delay_days' => 60, 'verification_criteria' => 'Nessun reso nei prossimi due lotti']);

    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/schedule-verification", [])->assertUnprocessable();
    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/start")->assertOk();

    $completed = $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/complete", ['implementation_notes' => 'Utensile sostituito'])->assertOk()->json('data');
    expect($completed['status'])->toBe('completed')
        ->and($completed['effectiveness_check_due_date'])->toBe('2027-09-10')
        ->and($completed['implementation_notes'])->toBe('Utensile sostituito')
        ->and($completed['verification_criteria'])->toBe('Nessun reso nei prossimi due lotti');

    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/schedule-verification", ['verification_delay_days' => 30])->assertOk()->assertJsonPath('data.effectiveness_check_due_date', '2027-08-11');

    $this->travelTo('2027-08-20 09:00:00');
    $kpis = $this->getJson('/api/v1/quality/kpis')->assertOk()->json('data');
    expect($kpis['effectiveness']['pending'])->toBe(1)
        ->and($kpis['effectiveness']['overdue'])->toBe(1);
    expect($this->getJson('/api/v1/quality/capa-actions?verification_overdue=1')->json('data'))->toHaveCount(1)
        ->and($this->getJson('/api/v1/quality/capa-actions?verification_overdue=1')->json('data.0.is_verification_overdue'))->toBeTrue();

    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/verify-effectiveness", ['result' => 'not_effective', 'notes' => 'Due resi', 'raise_follow_up' => true])
        ->assertOk()
        ->assertJsonPath('data.status', 'ineffective');

    $actions = $this->getJson("/api/v1/quality/capa-actions?nonconformity_id={$ncr['id']}")->json('data');
    $followUp = collect($actions)->firstWhere('follow_up_of_id', $capa['id']);
    expect($actions)->toHaveCount(2)
        ->and($followUp)->not->toBeNull()
        ->and($followUp['status'])->toBe('open')
        ->and($followUp['title'])->toContain($capa['title'])
        ->and($followUp['verification_delay_days'])->toBe(60);
});

test('an effective check closes the loop and the non-conformity can move to verification only with every action implemented', function (): void {
    $ncr = wspNcr();
    $capa = wspCapa($ncr['id'], $this->owner->id);

    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'verification'])->assertUnprocessable()->assertJsonValidationErrors('to');

    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/complete", ['effectiveness_check_due_date' => '2027-09-01'])->assertOk();
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'verification'])->assertOk()->assertJsonPath('data.status', 'verification');
    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/verify-effectiveness", ['result' => 'effective', 'notes' => 'Nessun reso'])->assertOk()->assertJsonPath('data.status', 'verified');

    $this->putJson("/api/v1/quality/nonconformities/{$ncr['id']}", ['root_cause' => 'Utensile usurato'])->assertOk();
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/close", ['closure_notes' => 'Efficacia verificata'])->assertOk()->assertJsonPath('data.status', 'closed');

    $events = array_column($this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}/timeline")->json('data'), 'event');
    expect($events)->toContain('capa_raised', 'capa_completed', 'capa_verified', 'closed');
});

test('a not effective check sends a non-conformity waiting for verification back to the CAPA phase', function (): void {
    $ncr = wspNcr();
    $capa = wspCapa($ncr['id'], $this->owner->id);
    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/complete", [])->assertOk();
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'verification'])->assertOk();

    $this->postJson("/api/v1/quality/capa-actions/{$capa['id']}/verify-effectiveness", ['result' => 'not_effective'])->assertOk();

    $this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}")->assertJsonPath('data.status', 'capa_in_progress');
});

test('CAPA implementation evidence is attached to the action and shown with it', function (): void {
    $ncr = wspNcr();
    $capa = wspCapa($ncr['id'], $this->owner->id);

    $this->post("/api/v1/quality/capa-actions/{$capa['id']}/evidence", ['file' => UploadedFile::fake()->image('utensile.png'), 'caption' => 'Utensile nuovo'])
        ->assertCreated()
        ->assertJsonPath('data.capa_action_id', $capa['id']);

    $row = collect($this->getJson('/api/v1/quality/capa-actions')->json('data'))->firstWhere('id', $capa['id']);
    expect($row['evidence'])->toHaveCount(1);
});

test('the list is searchable and filterable by priority, date range and overdue', function (): void {
    wspNcr(['title' => 'Cuscinetti rumorosi', 'lot_number' => 'CU-1', 'priority' => 'low', 'due_date' => '2027-07-01']);
    wspNcr(['title' => 'Guarnizioni', 'lot_number' => 'GU-9', 'priority' => 'urgent', 'due_date' => '2027-12-01']);

    expect($this->getJson('/api/v1/quality/nonconformities?q=cuscin')->json('data'))->toHaveCount(1)
        ->and($this->getJson('/api/v1/quality/nonconformities?q=gu-9')->json('data'))->toHaveCount(1)
        ->and($this->getJson('/api/v1/quality/nonconformities?priority=urgent')->json('data'))->toHaveCount(1)
        ->and($this->getJson('/api/v1/quality/nonconformities?overdue=1')->json('data'))->toHaveCount(1)
        ->and($this->getJson('/api/v1/quality/nonconformities?from=2027-07-13')->json('data'))->toHaveCount(0)
        ->and($this->getJson('/api/v1/quality/nonconformities?per_page=1')->json('meta.total'))->toBe(2);
});

test('the printable report is a PDF with the analyses and the actions', function (): void {
    $ncr = wspNcr();
    wspFiveWhys($ncr['id']);
    wspCapa($ncr['id'], $this->owner->id);

    $response = $this->get("/api/v1/quality/nonconformities/{$ncr['id']}/report");
    $response->assertOk();
    expect((string) $response->headers->get('Content-Type'))->toContain('application/pdf')
        ->and(substr($response->getContent(), 0, 4))->toBe('%PDF');
});

test('another company can neither read nor change the analyses, the evidence or the actions', function (): void {
    $ncr = wspNcr();
    $analysis = wspFiveWhys($ncr['id']);
    $evidence = $this->post("/api/v1/quality/nonconformities/{$ncr['id']}/evidence", ['file' => UploadedFile::fake()->image('a.jpg')])->assertCreated()->json('data');

    $stranger = wspTenant('Altra Azienda');
    $outsider = wspMember($stranger, 'owner');
    wspAct($outsider, $stranger);

    $this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}/analyses")->assertNotFound();
    $this->getJson("/api/v1/quality/analyses/{$analysis['id']}")->assertNotFound();
    $this->putJson("/api/v1/quality/analyses/{$analysis['id']}", ['problem_statement' => 'hack'])->assertNotFound();
    $this->get("/api/v1/quality/evidence/{$evidence['id']}/file")->assertNotFound();
    $this->deleteJson("/api/v1/quality/evidence/{$evidence['id']}")->assertNotFound();
    $this->getJson("/api/v1/quality/nonconformities/{$ncr['id']}/timeline")->assertNotFound();
    $this->postJson("/api/v1/quality/nonconformities/{$ncr['id']}/transition", ['to' => 'containment'])->assertNotFound();
});
