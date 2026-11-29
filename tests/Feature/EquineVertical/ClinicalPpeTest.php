<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\EquineVertical\Domain\Services\PpeProtocol;
use Modules\EquineVertical\Models\BillableExpense;

require_once __DIR__.'/EquineSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function eqVisit(object $test, string $dossierId, array $overrides = []): array
{
    return $test->postJson(EQ_API.'/visits', array_merge(['dossier_id' => $dossierId, 'visit_type' => 'AMBULATORY_VISIT', 'visited_at' => '2027-01-18 10:00:00', 'veterinarian_name' => 'Dr. Rossi'], $overrides))
        ->assertCreated()
        ->json('data');
}

/**
 * The five stages of a complete pre-purchase examination.
 *
 * @return array<string, mixed>
 */
function eqPpeStages(): array
{
    $flexion = [];

    foreach (['LF', 'RF', 'LH', 'RH'] as $limb) {
        $flexion[] = ['limb' => $limb, 'test' => 'DIGITAL', 'baseline_aaep' => 0, 'post_flexion_aaep' => 1];
    }

    return [
        'buyer_name' => 'Mario Buyer',
        'insurance_notes' => 'Insured for 40,000 EUR',
        'stage_1_rest' => ['cardiovascular' => 'No murmur', 'respiratory' => 'Clear', 'ophthalmic' => 'Normal', 'musculoskeletal' => 'No heat or swelling'],
        'stage_2_movement' => ['hard_ground' => ['walk' => 'sound', 'trot' => 'sound'], 'soft_ground' => ['circles' => 'sound']],
        'stage_3_flexion' => ['tests' => $flexion],
        'stage_4_exercise' => ['mode' => 'LUNGE', 'respiratory_noise' => false, 'recovery_heart_rate_bpm' => 44],
        'stage_5_radiography' => [
            'projections' => array_map(static fn (string $code): array => ['code' => $code, 'done' => true, 'finding' => 'No findings'], app(PpeProtocol::class)->coreProjectionCodes()),
            'endoscopy' => ['laryngeal_grade' => 'I', 'notes' => 'Symmetric'],
        ],
    ];
}

test('a visit is recorded with the AAEP lameness grade of each limb and queues its fee as an unbilled expense', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $visit = eqVisit($this, (string) $horse->id, ['visit_type' => 'LAMENESS_EXAM', 'lameness' => ['LF' => 3, 'RF' => 0, 'LH' => 1, 'RH' => 0], 'fee_net' => 150]);

    expect($visit['lameness'])->toBe(['LF' => 3, 'RF' => 0, 'LH' => 1, 'RH' => 0]);
    expect((string) BillableExpense::query()->where('dossier_id', $horse->id)->firstOrFail()->amount_net)->toBe('150.00');
    $this->getJson(EQ_API.'/visits?dossier_id='.$horse->id.'&visit_type=LAMENESS_EXAM')->assertOk()->assertJsonCount(1, 'data');
});

test('the AAEP grade goes from 0 to 5 only', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->postJson(EQ_API.'/visits', ['dossier_id' => (string) $horse->id, 'visit_type' => 'LAMENESS_EXAM', 'visited_at' => '2027-01-18 10:00:00', 'lameness' => ['LF' => 6]])
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['lameness.LF']);
});

test('a hospitalization needs consistent admission and discharge dates', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->postJson(EQ_API.'/visits', ['dossier_id' => (string) $horse->id, 'visit_type' => 'HOSPITALIZATION_COLIC_SURGERY', 'visited_at' => '2027-01-18 10:00:00', 'hospitalization_status' => 'ADMITTED'])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'hospitalization_dates_required');

    $this->postJson(EQ_API.'/visits', [
        'dossier_id' => (string) $horse->id, 'visit_type' => 'HOSPITALIZATION_COLIC_SURGERY', 'visited_at' => '2027-01-18 10:00:00', 'hospitalization_status' => 'DISCHARGED',
        'admitted_at' => '2027-01-18 10:00:00', 'discharged_at' => '2027-01-21 09:00:00', 'discharge_summary' => 'Colic resolved without surgery.',
    ])->assertCreated()->assertJsonPath('data.hospitalization_status', 'DISCHARGED');
});

test('a dentistry visit schedules the next dental check a year later', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    eqVisit($this, (string) $horse->id, ['visit_type' => 'DENTISTRY']);

    expect($horse->refresh()->next_dentistry_due_date->toDateString())->toBe('2028-01-18');
});

test('a pre-purchase examination is saved stage by stage and cannot be signed until the five stages are complete', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $visit = eqVisit($this, (string) $horse->id, ['visit_type' => 'PRE_PURCHASE_EXAM_PPE']);
    $stages = eqPpeStages();

    $ppe = $this->postJson(EQ_API.'/visits/'.$visit['id'].'/ppe', ['buyer_name' => $stages['buyer_name'], 'stage_1_rest' => $stages['stage_1_rest']])
        ->assertOk()
        ->assertJsonPath('data.status', 'DRAFT')
        ->assertJsonPath('data.stages_completed', ['stage_1_rest']);
    $ppeId = (string) $ppe->json('data.id');

    $this->postJson(EQ_API.'/ppe/'.$ppeId.'/complete', ['suitability' => 'SUITABLE', 'final_assessment' => 'Sound.', 'signed_by' => 'Dr. Rossi'])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'ppe_stages_incomplete');

    $this->getJson(EQ_API.'/ppe/'.$ppeId.'/report')->assertOk()->assertJsonPath('data.status', 'DRAFT')->assertJsonPath('data.sha256', null);
});

test('a complete examination is signed with a hash and then can no longer be changed', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $visit = eqVisit($this, (string) $horse->id, ['visit_type' => 'PRE_PURCHASE_EXAM_PPE']);

    $ppeId = (string) $this->postJson(EQ_API.'/visits/'.$visit['id'].'/ppe', eqPpeStages())->assertOk()->json('data.id');

    $this->postJson(EQ_API.'/ppe/'.$ppeId.'/complete', ['suitability' => 'SUITABLE_WITH_RESERVATIONS', 'final_assessment' => 'Minor findings on the left fore fetlock.', 'signed_by' => 'Dr. Rossi'])
        ->assertOk()
        ->assertJsonPath('data.status', 'COMPLETED')
        ->assertJsonPath('data.suitability', 'SUITABLE_WITH_RESERVATIONS');

    $report = $this->getJson(EQ_API.'/ppe/'.$ppeId.'/report')->assertOk()
        ->assertJsonPath('data.horse.ueln_code', '380A00123456789')
        ->assertJsonPath('data.buyer.name', 'Mario Buyer')
        ->assertJsonPath('data.signed_by', 'Dr. Rossi');
    expect($report->json('data.sha256'))->toMatch('/^[a-f0-9]{64}$/');

    $this->postJson(EQ_API.'/visits/'.$visit['id'].'/ppe', ['buyer_name' => 'Someone else'])->assertUnprocessable()->assertJsonPath('code', 'ppe_already_signed');
    $this->postJson(EQ_API.'/ppe/'.$ppeId.'/complete', ['suitability' => 'SUITABLE', 'final_assessment' => 'Again.', 'signed_by' => 'Dr. Rossi'])->assertUnprocessable()->assertJsonPath('code', 'ppe_already_signed');
});

test('only a pre-purchase visit can carry the examination', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $visit = eqVisit($this, (string) $horse->id);

    $this->postJson(EQ_API.'/visits/'.$visit['id'].'/ppe', ['buyer_name' => 'Mario'])->assertUnprocessable()->assertJsonPath('code', 'visit_not_ppe');
});

test('the radiographic stage needs the 24 projections of the core protocol and a laryngeal grade', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $visit = eqVisit($this, (string) $horse->id, ['visit_type' => 'PRE_PURCHASE_EXAM_PPE']);
    $stages = eqPpeStages();
    $stages['stage_5_radiography']['projections'] = array_slice($stages['stage_5_radiography']['projections'], 0, 20);

    $ppeId = (string) $this->postJson(EQ_API.'/visits/'.$visit['id'].'/ppe', $stages)->assertOk()->json('data.id');

    $this->postJson(EQ_API.'/ppe/'.$ppeId.'/complete', ['suitability' => 'SUITABLE', 'final_assessment' => 'Sound.', 'signed_by' => 'Dr. Rossi'])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'ppe_stages_incomplete')
        ->assertJsonPath('context.missing', 'stage_5_radiography');
});
