<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\EquineVertical\Models\CoOwnershipShare;

require_once __DIR__.'/EquineSupport.php';

uses(RefreshDatabase::class);

test('a dossier is created with the identifiers, the DPA status and the deadlines derived from the last vaccinations', function (): void {
    eqSetUp($this);

    $this->postJson(EQ_API.'/dossiers', eqHorsePayload(['last_fei_flu_vaccination_date' => '2026-12-01', 'last_coggins_test_date' => '2026-06-01']))
        ->assertCreated()
        ->assertJsonPath('data.ueln_code', '380A00123456789')
        ->assertJsonPath('data.food_chain_status', 'DPA')
        ->assertJsonPath('data.food_chain_locked', false)
        // 1 December 2026 + 6 months + the 7 day buffer
        ->assertJsonPath('data.next_fei_flu_due_date', '2027-06-08')
        ->assertJsonPath('data.next_coggins_due_date', '2027-06-01');
});

test('the UELN has 15 characters and the microchip 15 digits', function (): void {
    eqSetUp($this);

    $this->postJson(EQ_API.'/dossiers', eqHorsePayload(['ueln_code' => '380123']))->assertUnprocessable()->assertJsonValidationErrors(['ueln_code']);
    $this->postJson(EQ_API.'/dossiers', eqHorsePayload(['microchip_code' => '38026000012345A']))->assertUnprocessable()->assertJsonValidationErrors(['microchip_code']);
});

test('a UELN belongs to one horse only', function (): void {
    eqSetUp($this);
    eqHorse($this);

    $this->postJson(EQ_API.'/dossiers', eqHorsePayload(['name' => 'Copy']))->assertUnprocessable()->assertJsonPath('code', 'ueln_in_use');
});

test('the dossiers are found by name, UELN or microchip', function (): void {
    eqSetUp($this);
    eqHorse($this);
    eqHorse($this, ['name' => 'Nero del Lago', 'ueln_code' => '756B00987654321', 'microchip_code' => '756098000987654', 'sex' => 'STALLION']);

    $this->getJson(EQ_API.'/dossiers?q=nero')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Nero del Lago');
    $this->getJson(EQ_API.'/dossiers?q=380A001')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Stella di Monte');
    $this->getJson(EQ_API.'/dossiers?q=756098')->assertOk()->assertJsonCount(1, 'data');
});

test('NON_DPA is an irreversible legal lock', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->postJson(EQ_API.'/dossiers/'.$horse->id.'/food-chain', ['food_chain_status' => 'NON_DPA'])
        ->assertOk()
        ->assertJsonPath('data.food_chain_status', 'NON_DPA')
        ->assertJsonPath('data.food_chain_locked', true);

    $this->postJson(EQ_API.'/dossiers/'.$horse->id.'/food-chain', ['food_chain_status' => 'DPA'])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'food_chain_locked');

    // the generic update cannot change it either
    $this->putJson(EQ_API.'/dossiers/'.$horse->id, ['food_chain_status' => 'DPA'])->assertUnprocessable();
    expect($horse->refresh()->food_chain_status->value)->toBe('NON_DPA');
});

test('the syndicate shares must total exactly 100.0000 percent', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    [$a, $b, $c] = [eqOwner($this, 'Owner A'), eqOwner($this, 'Owner B'), eqOwner($this, 'Owner C')];

    $this->putJson(EQ_API.'/dossiers/'.$horse->id.'/shares', ['shares' => [
        ['owner_customer_id' => (string) $a->id, 'ownership_percentage' => 50],
        ['owner_customer_id' => (string) $b->id, 'ownership_percentage' => 30],
        ['owner_customer_id' => (string) $c->id, 'ownership_percentage' => 10],
    ]])->assertUnprocessable()->assertJsonPath('code', 'shares_must_total_100');

    $this->putJson(EQ_API.'/dossiers/'.$horse->id.'/shares', ['shares' => [
        ['owner_customer_id' => (string) $a->id, 'ownership_percentage' => '33.3333'],
        ['owner_customer_id' => (string) $b->id, 'ownership_percentage' => '33.3333'],
        ['owner_customer_id' => (string) $c->id, 'ownership_percentage' => '33.3334'],
    ]])->assertOk()->assertJsonCount(3, 'data.shares');
});

test('the same owner cannot appear twice among the shares', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $a = eqOwner($this, 'Owner A');

    $this->putJson(EQ_API.'/dossiers/'.$horse->id.'/shares', ['shares' => [
        ['owner_customer_id' => (string) $a->id, 'ownership_percentage' => 50],
        ['owner_customer_id' => (string) $a->id, 'ownership_percentage' => 50],
    ]])->assertUnprocessable()->assertJsonPath('code', 'duplicate_owner');
});

test('replacing the shares ends the previous ones and keeps the history', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    [$a, $b] = [eqOwner($this, 'Owner A'), eqOwner($this, 'Owner B')];
    eqShares($this, $horse, [[$a, 100]]);

    $this->travelTo('2027-02-01 09:00:00');
    eqShares($this, $horse, [[$a, 60], [$b, 40]]);

    expect(CoOwnershipShare::query()->where('equine_patient_dossier_id', $horse->id)->count())->toBe(3)
        ->and(CoOwnershipShare::query()->where('equine_patient_dossier_id', $horse->id)->whereNull('valid_to')->count())->toBe(2);
    $this->getJson(EQ_API.'/dossiers/'.$horse->id)->assertOk()->assertJsonCount(2, 'data.shares');
});

test('the 360 view carries the compliance status of every deadline', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['next_fei_flu_due_date' => '2027-01-10', 'next_ehv_due_date' => '2027-02-01', 'next_coggins_due_date' => '2027-12-01']);

    $response = $this->getJson(EQ_API.'/dossiers/'.$horse->id)->assertOk();
    $byKey = collect($response->json('data.compliance'))->keyBy('key');

    expect($byKey['FEI_FLU']['status'])->toBe('OVERDUE')
        ->and($byKey['EHV']['status'])->toBe('DUE_SOON')
        ->and($byKey['COGGINS']['status'])->toBe('OK')
        ->and($byKey['FARRIER']['status'])->toBe('MISSING');
});

test('the compliance dashboard counts the deadlines by status', function (): void {
    eqSetUp($this);
    eqHorse($this, ['next_fei_flu_due_date' => '2027-01-10']);

    $this->getJson(EQ_API.'/compliance')
        ->assertOk()
        ->assertJsonPath('data.counts.OVERDUE', 1)
        ->assertJsonPath('data.counts.MISSING', 5);
});

test('a company never sees the horses of another company', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(EQ_API.'/dossiers/'.$horse->id)->assertNotFound();
    $this->getJson(EQ_API.'/dossiers')->assertOk()->assertJsonCount(0, 'data');
});

test('the dictionary serves the texts of the language of the request and the catalogues', function (): void {
    eqSetUp($this);

    $this->getJson('/api/v1/verticals/equine/dictionary')
        ->assertOk()
        ->assertJsonStructure(['data' => ['locale', 'texts', 'catalogs' => ['substances', 'ppe_stages', 'radiographic_projections', 'flexion_tests', 'lameness_grades', 'uterine_edema_grades', 'laryngeal_grades', 'shoeing_types', 'pregnancy_check_days']]]);

    $texts = $this->getJson('/api/v1/equine/dictionary')->assertOk()->json('data.texts');
    expect(isset($texts['EQUINE.V.NON_DPA']))->toBeTrue()
        ->and(isset($texts['EQUINE.PPE.STAGE_5']))->toBeTrue()
        ->and(isset($texts['NAV.EQUINE']))->toBeFalse();

    $projections = $this->getJson('/api/v1/equine/dictionary')->json('data.catalogs.radiographic_projections');
    expect(count($projections))->toBeBetween(24, 42);
});
