<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\CryoStraw;

require_once __DIR__.'/EquineSupport.php';

uses(RefreshDatabase::class);

// --- Farrier -------------------------------------------------------------------------------------------------------------------------------

test('a farrier session sets the next visit of the cycle on the dossier and queues the fee', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->postJson(EQ_API.'/farrier-logs', ['dossier_id' => (string) $horse->id, 'performed_on' => '2027-01-18', 'service_type' => 'FULL_4_SHOEING', 'fee_net' => 120])
        ->assertCreated()
        ->assertJsonPath('data.interval_weeks', 5)
        ->assertJsonPath('data.next_due_date', '2027-02-22');

    expect($horse->refresh()->next_farrier_due_date->toDateString())->toBe('2027-02-22')
        ->and(BillableExpense::query()->where('dossier_id', $horse->id)->where('source', 'FARRIER')->count())->toBe(1);
});

test('trimming defaults to a 6 week cycle and the interval can be chosen', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->postJson(EQ_API.'/farrier-logs', ['dossier_id' => (string) $horse->id, 'performed_on' => '2027-01-18', 'service_type' => 'TRIMMING'])->assertCreated()->assertJsonPath('data.next_due_date', '2027-03-01');
    $this->postJson(EQ_API.'/farrier-logs', ['dossier_id' => (string) $horse->id, 'performed_on' => '2027-01-18', 'service_type' => 'ORTHOPEDIC_HEART_BAR', 'interval_weeks' => 8])->assertCreated()->assertJsonPath('data.next_due_date', '2027-03-15');
    $this->postJson(EQ_API.'/farrier-logs', ['dossier_id' => (string) $horse->id, 'performed_on' => '2027-01-18', 'service_type' => 'TRIMMING', 'interval_weeks' => 20])->assertUnprocessable();
});

test('a back-dated farrier entry never moves the cycle backwards and the schedule lists every horse', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $this->postJson(EQ_API.'/farrier-logs', ['dossier_id' => (string) $horse->id, 'performed_on' => '2027-01-18', 'service_type' => 'TRIMMING'])->assertCreated();
    $this->postJson(EQ_API.'/farrier-logs', ['dossier_id' => (string) $horse->id, 'performed_on' => '2026-11-01', 'service_type' => 'TRIMMING'])->assertCreated();

    expect($horse->refresh()->next_farrier_due_date->toDateString())->toBe('2027-03-01');
    $this->getJson(EQ_API.'/farrier/schedule')->assertOk()->assertJsonPath('data.0.dossier_name', 'Stella di Monte')->assertJsonPath('data.0.status', 'OK')->assertJsonPath('data.0.last_service_type', 'TRIMMING');
});

// --- Reproduction --------------------------------------------------------------------------------------------------------------------------

test('only a mare can have a breeding cycle', function (): void {
    eqSetUp($this);
    $stallion = eqHorse($this, ['sex' => 'STALLION']);

    $this->postJson(EQ_API.'/reproduction/cycles', ['mare_dossier_id' => (string) $stallion->id, 'contract_type' => 'PER_DOSE', 'season_year' => 2027])->assertUnprocessable()->assertJsonPath('code', 'dossier_not_mare');
});

test('an insemination plans the pregnancy checks at 14, 28 and 45 days and a check records the twin alert', function (): void {
    eqSetUp($this);
    $mare = eqHorse($this);
    $cycle = $this->postJson(EQ_API.'/reproduction/cycles', ['mare_dossier_id' => (string) $mare->id, 'stallion_name' => 'Nero del Lago', 'contract_type' => 'LIVE_FOAL_GUARANTEE_LFG_48H', 'season_year' => 2027, 'contract_fee_net' => 1500])
        ->assertCreated()
        ->assertJsonPath('data.lfg_status', 'PENDING');
    $cycleId = (string) $cycle->json('data.id');

    $exam = $this->postJson(EQ_API.'/reproduction/cycles/'.$cycleId.'/exams', [
        'examined_on' => '2027-03-01', 'left_ovary_follicle_mm' => 38.5, 'right_ovary_follicle_mm' => 22, 'uterine_edema_grade' => 3,
        'ovulation_induction_drug' => 'hCG', 'inseminated' => true, 'ai_type' => 'FRESH', 'insemination_at' => '2027-03-01 12:00:00',
    ])->assertOk()->assertJsonCount(1, 'data.exams');

    expect(collect($exam->json('data.pregnancy_checks'))->pluck('day')->all())->toBe([14, 28, 45])
        ->and($exam->json('data.pregnancy_checks.0.due_on'))->toBe('2027-03-15');

    $this->postJson(EQ_API.'/reproduction/cycles/'.$cycleId.'/exams', ['examined_on' => '2027-03-15', 'pregnancy_check' => ['day' => 14, 'positive' => true, 'twins' => true, 'twin_reduction' => false]])
        ->assertOk()
        ->assertJsonPath('data.pregnancy_checks.0.twins', true)
        ->assertJsonPath('data.pregnancy_checks.0.performed_on', '2027-03-15')
        ->assertJsonPath('data.pregnancy_checks.1.positive', null);
});

test('the edema grade goes from 0 to 5 and an insemination needs its type', function (): void {
    eqSetUp($this);
    $mare = eqHorse($this);
    $cycleId = (string) $this->postJson(EQ_API.'/reproduction/cycles', ['mare_dossier_id' => (string) $mare->id, 'contract_type' => 'PER_DOSE', 'season_year' => 2027])->assertCreated()->json('data.id');

    $this->postJson(EQ_API.'/reproduction/cycles/'.$cycleId.'/exams', ['examined_on' => '2027-03-01', 'uterine_edema_grade' => 6])->assertUnprocessable()->assertJsonValidationErrors(['uterine_edema_grade']);
    $this->postJson(EQ_API.'/reproduction/cycles/'.$cycleId.'/exams', ['examined_on' => '2027-03-01', 'inseminated' => true])->assertUnprocessable()->assertJsonValidationErrors(['ai_type']);
    $this->postJson(EQ_API.'/reproduction/cycles/'.$cycleId.'/exams', ['examined_on' => '2027-03-15', 'pregnancy_check' => ['day' => 14, 'positive' => true]])->assertUnprocessable()->assertJsonPath('code', 'insemination_required');
});

test('frozen semen takes a straw out of the cryo tank and a per dose contract is billed at the insemination', function (): void {
    eqSetUp($this);
    $mare = eqHorse($this);
    $straw = $this->postJson(EQ_API.'/cryo/straws', ['action' => 'ADD', 'quantity' => 5, 'tank_code' => 'T1', 'canister_number' => '2', 'goblet_color_code' => 'RED', 'stallion_name' => 'Nero del Lago', 'batch_code' => 'B27'])->assertOk();
    $strawId = (string) $straw->json('data.id');
    $cycleId = (string) $this->postJson(EQ_API.'/reproduction/cycles', ['mare_dossier_id' => (string) $mare->id, 'contract_type' => 'PER_DOSE', 'season_year' => 2027, 'contract_fee_net' => 300])->assertCreated()->json('data.id');

    $this->postJson(EQ_API.'/reproduction/cycles/'.$cycleId.'/exams', ['examined_on' => '2027-03-01', 'inseminated' => true, 'ai_type' => 'FROZEN'])->assertUnprocessable()->assertJsonPath('code', 'frozen_straw_required');

    $this->postJson(EQ_API.'/reproduction/cycles/'.$cycleId.'/exams', ['examined_on' => '2027-03-01', 'inseminated' => true, 'ai_type' => 'FROZEN', 'straw_id' => $strawId])->assertOk();

    expect(CryoStraw::query()->findOrFail($strawId)->straws_available)->toBe(4)
        ->and(BillableExpense::query()->where('dossier_id', $mare->id)->where('source', 'REPRODUCTION')->count())->toBe(1);
});

test('the live foal guarantee fee is billable only when the foal is alive 48 hours after the birth', function (): void {
    eqSetUp($this);
    $mare = eqHorse($this);
    $alive = (string) $this->postJson(EQ_API.'/reproduction/cycles', ['mare_dossier_id' => (string) $mare->id, 'contract_type' => 'LIVE_FOAL_GUARANTEE_LFG_48H', 'season_year' => 2027, 'contract_fee_net' => 1500])->json('data.id');
    $lost = (string) $this->postJson(EQ_API.'/reproduction/cycles', ['mare_dossier_id' => (string) $mare->id, 'contract_type' => 'LIVE_FOAL_GUARANTEE_LFG_48H', 'season_year' => 2028, 'contract_fee_net' => 1500])->json('data.id');

    $this->postJson(EQ_API.'/reproduction/cycles/'.$alive.'/foaling', ['foaled_at' => '2028-02-01 03:00:00', 'live_foal' => true])->assertOk()->assertJsonPath('data.lfg_status', 'PENDING');
    expect(BillableExpense::query()->count())->toBe(0);

    $this->postJson(EQ_API.'/reproduction/cycles/'.$alive.'/foaling', ['foaled_at' => '2028-02-01 03:00:00', 'live_foal' => true, 'alive_at_48h' => true])->assertOk()->assertJsonPath('data.lfg_status', 'LIVE_FOAL_48H');
    expect(BillableExpense::query()->where('source', 'REPRODUCTION')->count())->toBe(1);

    $this->postJson(EQ_API.'/reproduction/cycles/'.$lost.'/foaling', ['foaled_at' => '2028-02-01 03:00:00', 'live_foal' => true, 'alive_at_48h' => false])->assertOk()->assertJsonPath('data.lfg_status', 'FAILED');
    expect(BillableExpense::query()->where('source', 'REPRODUCTION')->count())->toBe(1);
});

// --- Cryo tank -----------------------------------------------------------------------------------------------------------------------------

test('the cryo inventory adds, reserves, releases and consumes straws without ever reserving more than is available', function (): void {
    eqSetUp($this);
    $location = ['tank_code' => 'T1', 'canister_number' => '1', 'goblet_color_code' => 'BLUE', 'stallion_name' => 'Nero del Lago', 'stallion_ueln' => '756B00987654321', 'batch_code' => 'B27-01'];
    $id = (string) $this->postJson(EQ_API.'/cryo/straws', ['action' => 'ADD', 'quantity' => 10] + $location)->assertOk()->assertJsonPath('data.straws_available', 10)->json('data.id');

    // the same batch adds up
    $this->postJson(EQ_API.'/cryo/straws', ['action' => 'ADD', 'quantity' => 5] + $location)->assertOk()->assertJsonPath('data.id', $id)->assertJsonPath('data.straws_available', 15);

    $this->postJson(EQ_API.'/cryo/straws', ['action' => 'RESERVE', 'quantity' => 4, 'straw_id' => $id])->assertOk()->assertJsonPath('data.straws_reserved', 4);
    $this->postJson(EQ_API.'/cryo/straws', ['action' => 'RESERVE', 'quantity' => 12, 'straw_id' => $id])->assertUnprocessable()->assertJsonPath('code', 'insufficient_straws');
    $this->postJson(EQ_API.'/cryo/straws', ['action' => 'ADJUST', 'quantity' => 3, 'straw_id' => $id])->assertUnprocessable()->assertJsonPath('code', 'quantity_below_reserved');
    $this->postJson(EQ_API.'/cryo/straws', ['action' => 'RELEASE', 'quantity' => 1, 'straw_id' => $id])->assertOk()->assertJsonPath('data.straws_reserved', 3);

    // consuming free straws leaves the reservation alone, consuming past them takes from it
    $this->postJson(EQ_API.'/cryo/straws', ['action' => 'CONSUME', 'quantity' => 10, 'straw_id' => $id])->assertOk()->assertJsonPath('data.straws_available', 5)->assertJsonPath('data.straws_reserved', 3);
    $this->postJson(EQ_API.'/cryo/straws', ['action' => 'CONSUME', 'quantity' => 4, 'straw_id' => $id])->assertOk()->assertJsonPath('data.straws_available', 1)->assertJsonPath('data.straws_reserved', 1);
});

test('the tank map groups the straws by tank, canister and goblet colour', function (): void {
    eqSetUp($this);
    foreach ([['T1', '1', 'BLUE'], ['T1', '1', 'RED'], ['T1', '2', 'BLUE'], ['T2', '1', 'BLUE']] as [$tank, $canister, $goblet]) {
        $this->postJson(EQ_API.'/cryo/straws', ['action' => 'ADD', 'quantity' => 2, 'tank_code' => $tank, 'canister_number' => $canister, 'goblet_color_code' => $goblet, 'stallion_name' => 'Nero', 'batch_code' => 'B1'])->assertOk();
    }

    $map = $this->getJson(EQ_API.'/cryo/map')->assertOk()->assertJsonCount(2, 'data.tanks')->json('data.tanks');

    expect($map[0]['tank_code'])->toBe('T1')
        ->and($map[0]['canisters'])->toHaveCount(2)
        ->and($map[0]['canisters'][0]['goblets'])->toHaveCount(2)
        ->and($map[0]['canisters'][0]['goblets'][0]['straws'][0]['straws_available'])->toBe(2);
});

test('a semen shipment takes the straws out of the tank and follows its state', function (): void {
    eqSetUp($this);
    $id = (string) $this->postJson(EQ_API.'/cryo/straws', ['action' => 'ADD', 'quantity' => 6, 'tank_code' => 'T1', 'canister_number' => '1', 'goblet_color_code' => 'BLUE', 'stallion_name' => 'Nero', 'batch_code' => 'B1'])->json('data.id');

    $shipment = $this->postJson(EQ_API.'/cryo/shipments', ['straw_id' => $id, 'quantity' => 2, 'recipient_name' => 'Stud Farm GmbH', 'carrier' => 'DHL', 'tracking_code' => 'TRK1', 'cooled' => true])
        ->assertCreated()
        ->assertJsonPath('data.status', 'DISPATCHED');

    expect(CryoStraw::query()->findOrFail($id)->straws_available)->toBe(4);
    $this->putJson(EQ_API.'/cryo/shipments/'.$shipment->json('data.id'), ['status' => 'DELIVERED'])->assertOk()->assertJsonPath('data.status', 'DELIVERED');
    $this->postJson(EQ_API.'/cryo/shipments', ['straw_id' => $id, 'quantity' => 9, 'recipient_name' => 'Too many'])->assertUnprocessable()->assertJsonPath('code', 'insufficient_straws');
});

// --- Stable --------------------------------------------------------------------------------------------------------------------------------

test('a box holds one horse, a paddock several, and the box status follows its occupant', function (): void {
    eqSetUp($this);
    $first = eqHorse($this);
    $second = eqHorse($this, ['name' => 'Nero', 'ueln_code' => '380B00111222333', 'microchip_code' => '380260000111222']);
    $box = $this->postJson(EQ_API.'/stable/boxes', ['box_code' => 'A1', 'zone' => 'MAIN_BARN'])->assertCreated()->assertJsonPath('data.status', 'AVAILABLE')->json('data.id');
    $paddock = $this->postJson(EQ_API.'/stable/boxes', ['box_code' => 'PAD1', 'zone' => 'PADDOCK'])->assertCreated()->json('data.id');

    $this->postJson(EQ_API.'/stable/boxes', ['box_code' => 'A1', 'zone' => 'MAIN_BARN'])->assertUnprocessable()->assertJsonPath('code', 'box_code_in_use');

    $this->postJson(EQ_API.'/stable/boxes/'.$box.'/assign', ['dossier_id' => (string) $first->id])->assertOk()->assertJsonPath('data.status', 'OCCUPIED');
    $this->postJson(EQ_API.'/stable/boxes/'.$box.'/assign', ['dossier_id' => (string) $second->id])->assertUnprocessable()->assertJsonPath('code', 'box_occupied');

    $this->postJson(EQ_API.'/stable/boxes/'.$paddock.'/assign', ['dossier_id' => (string) $first->id])->assertOk();
    $this->postJson(EQ_API.'/stable/boxes/'.$paddock.'/assign', ['dossier_id' => (string) $second->id])->assertOk();

    $this->postJson(EQ_API.'/stable/boxes/'.$box.'/assign', ['dossier_id' => null])->assertOk()->assertJsonPath('data.status', 'AVAILABLE');
    expect($first->refresh()->stall_box_id)->toBeNull();
});

test('the feeding sheet lists the occupied boxes with the DPA status and the feeding plan', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['feeding_plan' => ['hay_kg' => 8, 'oats_kg' => 2, 'schedule' => ['morning' => [['feed' => 'hay', 'quantity' => '4 kg']]]]]);
    $box = $this->postJson(EQ_API.'/stable/boxes', ['box_code' => 'ISO1', 'zone' => 'ISOLATION'])->json('data.id');
    $this->postJson(EQ_API.'/stable/boxes', ['box_code' => 'A2', 'zone' => 'MAIN_BARN'])->assertCreated();
    $this->postJson(EQ_API.'/stable/boxes/'.$box.'/assign', ['dossier_id' => (string) $horse->id])->assertOk();

    $this->getJson(EQ_API.'/stable/feeding-sheet')
        ->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.box_code', 'ISO1')
        ->assertJsonPath('data.0.food_chain_status', 'DPA')
        ->assertJsonPath('data.0.feeding_plan.hay_kg', 8);
    $this->getJson(EQ_API.'/stable/boxes')->assertOk()->assertJsonCount(2, 'data');
});

test('a box under maintenance takes no horse and the diary keeps the daily entries', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $box = $this->postJson(EQ_API.'/stable/boxes', ['box_code' => 'A3', 'zone' => 'MAIN_BARN', 'status' => 'MAINTENANCE'])->assertCreated()->json('data.id');

    $this->postJson(EQ_API.'/stable/boxes/'.$box.'/assign', ['dossier_id' => (string) $horse->id])->assertUnprocessable()->assertJsonPath('code', 'box_unavailable');

    $this->postJson(EQ_API.'/stable/diary', ['box_id' => $box, 'dossier_id' => (string) $horse->id, 'entry_date' => '2027-01-18', 'entry' => 'Bedding replaced.'])->assertCreated();
    $this->getJson(EQ_API.'/stable/diary?box_id='.$box.'&date=2027-01-18')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.entry', 'Bedding replaced.');
});
