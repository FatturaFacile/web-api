<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\EquineVertical\Events\EquineMedicationAdministered;
use Modules\EquineVertical\Models\BillableExpense;

require_once __DIR__.'/EquineSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function eqDose(string $dossierId, string $substance, array $overrides = []): array
{
    return array_merge(['dossier_id' => $dossierId, 'substance_code' => $substance, 'route' => 'INTRAVENOUS', 'dose_ml' => 12.5, 'administered_at' => '2027-01-18 09:00:00'], $overrides);
}

test('the catalogue lists the substances with their detection times and the DPA flags', function (): void {
    eqSetUp($this);

    $substances = collect($this->getJson(EQ_API.'/substances')->assertOk()->json('data'))->keyBy('code');

    expect($substances['phenylbutazone']['banned_for_dpa'])->toBeTrue()
        ->and($substances['triamcinolone_acetonide']['essential_substance'])->toBeTrue()
        ->and($substances['triamcinolone_acetonide']['ia_detection_hours'])->toBe(504);
    $this->getJson(EQ_API.'/substances?category=SEDATIVE')->assertOk()->assertJsonCount(3, 'data');
});

test('a molecule banned for a DPA horse is blocked in the preview and refused, leaving the lot untouched', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $lot = eqLot($this, ['substance_code' => 'phenylbutazone', 'product_name' => 'Bute', 'lot_code' => 'BUTE-1']);

    $this->postJson(EQ_API.'/medications/preview', eqDose((string) $horse->id, 'phenylbutazone'))
        ->assertOk()
        ->assertJsonPath('data.allowed', false)
        ->assertJsonPath('data.blocked_reason_code', 'substance_banned_for_dpa');

    $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'phenylbutazone', ['lot_id' => (string) $lot->id]))
        ->assertUnprocessable()
        ->assertJsonPath('code', 'substance_banned_for_dpa');

    expect((string) $lot->refresh()->ml_remaining)->toBe('100.000');
});

test('the same molecule is allowed for a NON_DPA horse with the FEI clearance date and the exact milliliters deducted', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['food_chain_status' => 'NON_DPA']);
    $lot = eqLot($this, ['substance_code' => 'phenylbutazone', 'product_name' => 'Bute', 'lot_code' => 'BUTE-1']);
    Event::fake([EquineMedicationAdministered::class]);

    $response = $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'phenylbutazone', ['lot_id' => (string) $lot->id]))
        ->assertCreated()
        ->assertJsonPath('data.detection_time_hours', 96)
        ->assertJsonPath('data.dose_ml', '12.500')
        ->assertJsonPath('data.rev_channel', 'REV')
        ->assertJsonPath('data.rev_status', 'PENDING')
        ->assertJsonPath('data.passport_endorsed', false);

    expect(eqHoursBetween($response->json('data.administered_at'), $response->json('data.fei_antidoping_clearance_at')))->toBe(96)
        ->and((string) $lot->refresh()->ml_remaining)->toBe('87.500')
        ->and($horse->refresh()->antidoping_clearance_at)->not->toBeNull();
    Event::assertDispatched(EquineMedicationAdministered::class);
});

test('an intra-articular corticosteroid uses the longer intra-articular detection time', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['food_chain_status' => 'NON_DPA']);

    $iv = $this->postJson(EQ_API.'/medications/preview', eqDose((string) $horse->id, 'triamcinolone_acetonide'))->assertOk();
    $ia = $this->postJson(EQ_API.'/medications/preview', eqDose((string) $horse->id, 'triamcinolone_acetonide', ['route' => 'INTRA_ARTICULAR']))->assertOk();

    expect($iv->json('data.detection_time_hours'))->toBe(168)
        ->and($ia->json('data.detection_time_hours'))->toBe(504)
        ->and(eqHoursBetween('2027-01-18 09:00:00', $ia->json('data.fei_antidoping_clearance_at')))->toBe(504);
});

test('an essential substance on a DPA horse imposes the 6 month withdrawal and the passport endorsement', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $lot = eqLot($this, ['substance_code' => 'triamcinolone_acetonide', 'product_name' => 'Kenalog', 'lot_code' => 'TRI-1']);

    $this->postJson(EQ_API.'/medications/preview', eqDose((string) $horse->id, 'triamcinolone_acetonide', ['route' => 'INTRA_ARTICULAR']))
        ->assertOk()
        ->assertJsonPath('data.allowed', true)
        ->assertJsonPath('data.requires_passport_endorsement', true)
        ->assertJsonPath('data.essential_withdrawal_days', 180)
        ->assertJsonPath('data.meat_withdrawal_until', '2027-07-17')
        ->assertJsonPath('data.warnings.0', 'passport_endorsement_required');

    $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'triamcinolone_acetonide', ['route' => 'INTRA_ARTICULAR', 'lot_id' => (string) $lot->id, 'dose_ml' => 2]))
        ->assertCreated()
        ->assertJsonPath('data.passport_endorsed', true)
        ->assertJsonPath('data.meat_withdrawal_until', '2027-07-17');

    expect($horse->refresh()->passport_endorsements)->toHaveCount(1)
        ->and($horse->passport_endorsements[0]['substance_code'])->toBe('triamcinolone_acetonide');
});

test('a NON_DPA horse has no food withdrawal and no passport endorsement', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['food_chain_status' => 'NON_DPA']);

    $this->postJson(EQ_API.'/medications/preview', eqDose((string) $horse->id, 'triamcinolone_acetonide'))
        ->assertOk()
        ->assertJsonPath('data.requires_passport_endorsement', false)
        ->assertJsonPath('data.meat_withdrawal_until', null);
});

test('a Swiss horse reports to OMedV / Agate instead of the REV', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['jurisdiction' => 'CH', 'ueln_code' => '756B00987654321', 'food_chain_status' => 'NON_DPA']);

    $this->postJson(EQ_API.'/medications/preview', eqDose((string) $horse->id, 'flunixin_meglumine'))->assertOk()->assertJsonPath('data.rev_channel', 'OMEDV');
});

test('the dose cannot exceed the volume left in the lot nor use an expired or foreign lot', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['food_chain_status' => 'NON_DPA']);
    $small = eqLot($this, ['ml_total' => 10, 'lot_code' => 'SMALL']);
    $expired = eqLot($this, ['expires_on' => '2026-12-31', 'lot_code' => 'OLD']);
    $other = eqLot($this, ['substance_code' => 'detomidine', 'product_name' => 'Domosedan', 'lot_code' => 'DET']);

    $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'flunixin_meglumine', ['lot_id' => (string) $small->id, 'dose_ml' => 10.5]))->assertUnprocessable()->assertJsonPath('code', 'insufficient_lot_volume');
    $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'flunixin_meglumine', ['lot_id' => (string) $expired->id]))->assertUnprocessable()->assertJsonPath('code', 'lot_expired');
    $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'flunixin_meglumine', ['lot_id' => (string) $other->id]))->assertUnprocessable()->assertJsonPath('code', 'lot_substance_mismatch');
});

test('without a nominated lot the lot that expires first and holds the dose is used, van lots included', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['food_chain_status' => 'NON_DPA']);
    $later = eqLot($this, ['lot_code' => 'LATER', 'expires_on' => '2028-06-01']);
    $van = eqLot($this, ['lot_code' => 'VAN', 'location_type' => 'VAN', 'location_label' => 'Van 1', 'expires_on' => '2027-06-01']);

    $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'flunixin_meglumine', ['dose_ml' => 3.25]))
        ->assertCreated()
        ->assertJsonPath('data.lot_code', 'VAN');

    expect((string) $van->refresh()->ml_remaining)->toBe('96.750')->and((string) $later->refresh()->ml_remaining)->toBe('100.000');
    $this->getJson(EQ_API.'/medication-lots?location_type=VAN')->assertOk()->assertJsonCount(1, 'data');
});

test('every administration queues the medication as an unbilled expense of the horse', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['food_chain_status' => 'NON_DPA']);
    eqLot($this);

    $this->postJson(EQ_API.'/medications', eqDose((string) $horse->id, 'flunixin_meglumine', ['dose_ml' => 10]))->assertCreated();

    $expense = BillableExpense::query()->where('dossier_id', $horse->id)->firstOrFail();
    expect($expense->source->value)->toBe('MEDICATION')->and((string) $expense->amount_net)->toBe('5.00')->and($expense->billed_at)->toBeNull();
    $this->getJson(EQ_API.'/medications?dossier_id='.$horse->id)->assertOk()->assertJsonCount(1, 'data');
});

test('an unknown substance is refused', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->postJson(EQ_API.'/medications/preview', eqDose((string) $horse->id, 'unobtainium'))->assertNotFound()->assertJsonPath('code', 'substance_not_found');
});
