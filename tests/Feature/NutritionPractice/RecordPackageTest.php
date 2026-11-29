<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\NutritionPractice\Models\BiaMeasurement;
use Modules\NutritionPractice\Models\CarePackage;

require_once __DIR__.'/NutritionSupport.php';

uses(RefreshDatabase::class);

test('a patient record is opened with its clinical data and the clinical notes are encrypted at rest', function (): void {
    nuSetUp($this);

    $id = (string) $this->postJson(NU_API.'/records', nuRecordPayload())
        ->assertCreated()
        ->assertJsonPath('data.patient_name', 'Giulia Rossi')
        ->assertJsonPath('data.biological_sex', 'female')
        ->assertJsonPath('data.age', 36)
        ->assertJsonPath('data.status', 'active')
        ->assertJsonPath('data.practitioner_category', 'biologist_nutritionist')
        ->assertJsonPath('data.sistema_ts_opt_out', false)
        ->json('data.id');

    expect(DB::table('nutrition_records')->where('id', $id)->value('clinical_notes'))->not->toBe('Lactose intolerance, reflux');
    $this->getJson(NU_API.'/records/'.$id)->assertOk()->assertJsonPath('data.clinical_notes', 'Lactose intolerance, reflux');
});

test('the macronutrient split must add up to one hundred percent and the birth date cannot be in the future', function (): void {
    nuSetUp($this);

    $this->postJson(NU_API.'/records', nuRecordPayload(['macro_split_target' => ['proteins_pct' => 30, 'carbs_pct' => 45, 'fats_pct' => 30]]))
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['macro_split_target']);

    $this->postJson(NU_API.'/records', nuRecordPayload(['birth_date' => '2027-02-01']))->assertUnprocessable()->assertJsonValidationErrors(['birth_date']);
});

test('a record can be changed, filtered and archived, and an archived record is read only', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    nuRecord($this, ['patient_name' => 'Marco Bianchi', 'biological_sex' => 'male']);

    $this->putJson(NU_API.'/records/'.$record->id, ['target_kcal' => 1700, 'sistema_ts_opt_out' => true])->assertOk()->assertJsonPath('data.target_kcal', 1700)->assertJsonPath('data.sistema_ts_opt_out', true);
    $this->getJson(NU_API.'/records?q=bianchi')->assertOk()->assertJsonCount(1, 'data');

    $this->postJson(NU_API.'/records/'.$record->id.'/archive')->assertOk()->assertJsonPath('data.status', 'archived');
    $this->putJson(NU_API.'/records/'.$record->id, ['target_kcal' => 1500])->assertUnprocessable()->assertJsonPath('code', 'record_archived');
    $this->getJson(NU_API.'/records?status=active')->assertOk()->assertJsonCount(1, 'data');
});

test('a company never sees the records of another company', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $other = treasuryActor($this, 'accountant', $this->otherTenant);
    treasuryActAs($this, $other, $this->otherTenant);

    $this->getJson(NU_API.'/records/'.$record->id)->assertNotFound()->assertJsonPath('code', 'record_not_found');
    $this->getJson(NU_API.'/records')->assertOk()->assertJsonCount(0, 'data');
});

test('a patient account cannot reach the practitioner endpoints', function (): void {
    nuSetUp($this);
    nuRecord($this);
    $member = nuUser($this, 'member');
    treasuryActAs($this, $member);

    $this->getJson(NU_API.'/records')->assertForbidden();
    $this->postJson(NU_API.'/records', nuRecordPayload())->assertForbidden();
});

test('a care package is one first visit plus the follow-ups and every recorded visit consumes one', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $packageId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Weight loss 3+1', 'follow_up_visits_included' => 3, 'total_price' => 400, 'reminder_channel' => 'both', 'reminder_days_before' => 3])
        ->assertCreated()
        ->assertJsonPath('data.total_visits_count', 4)
        ->assertJsonPath('data.remaining_visits_count', 4)
        ->assertJsonPath('data.used_visits_count', 0)
        ->assertJsonPath('data.reminder_channel', 'both')
        ->json('data.id');

    nuVisit($this, (string) $record->id, ['care_package_id' => $packageId]);

    $this->getJson(NU_API.'/records/'.$record->id.'/packages')
        ->assertOk()
        ->assertJsonPath('data.0.used_visits_count', 1)
        ->assertJsonPath('data.0.remaining_visits_count', 3)
        ->assertJsonPath('data.0.next_recommended_visit_date', '2027-02-17');

    $this->getJson(NU_API.'/records/'.$record->id)->assertOk()->assertJsonPath('data.active_package.id', $packageId)->assertJsonPath('data.latest_measurement.visit_type', 'initial');
});

test('the package completes when the last visit is consumed and then refuses more visits', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $packageId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Single', 'follow_up_visits_included' => 0, 'total_price' => 90])->assertCreated()->json('data.id');

    nuVisit($this, (string) $record->id, ['care_package_id' => $packageId]);

    $package = CarePackage::query()->findOrFail($packageId);
    expect($package->status->value)->toBe('completed')->and($package->remaining_visits_count)->toBe(0)->and($package->next_recommended_visit_date)->toBeNull();

    $this->postJson(NU_API.'/records/'.$record->id.'/measurements', nuVisitPayload(['care_package_id' => $packageId]))->assertUnprocessable()->assertJsonPath('code', 'package_closed');
});

test('an expired package and a package of another patient cannot be used', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $other = nuRecord($this, ['patient_name' => 'Marco Bianchi', 'biological_sex' => 'male']);

    $expired = (string) $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Old', 'follow_up_visits_included' => 2, 'total_price' => 100, 'validity_expires_at' => '2027-01-10'])->assertCreated()->json('data.id');
    $this->postJson(NU_API.'/records/'.$record->id.'/measurements', nuVisitPayload(['care_package_id' => $expired]))->assertUnprocessable()->assertJsonPath('code', 'package_expired');

    $valid = (string) $this->postJson(NU_API.'/records/'.$other->id.'/packages', ['name' => 'Mine', 'follow_up_visits_included' => 2, 'total_price' => 100])->assertCreated()->json('data.id');
    $this->postJson(NU_API.'/records/'.$record->id.'/measurements', nuVisitPayload(['care_package_id' => $valid]))->assertUnprocessable()->assertJsonPath('code', 'package_other_patient');
    expect(BiaMeasurement::query()->count())->toBe(0);
});

test('deleting a visit gives its package visit back', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $packageId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Pack', 'follow_up_visits_included' => 2, 'total_price' => 200])->assertCreated()->json('data.id');
    $visitId = nuVisit($this, (string) $record->id, ['care_package_id' => $packageId]);

    $this->deleteJson(NU_API.'/measurements/'.$visitId)->assertOk();

    $package = CarePackage::query()->findOrFail($packageId);
    expect($package->used_visits_count)->toBe(0)->and($package->remaining_visits_count)->toBe(3);
});

test('the next visit can be scheduled and a package can be cancelled', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $packageId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Pack', 'follow_up_visits_included' => 2, 'total_price' => 200])->assertCreated()->json('data.id');

    $this->postJson(NU_API.'/packages/'.$packageId.'/schedule-next', ['next_recommended_visit_date' => '2027-02-01'])->assertOk()->assertJsonPath('data.next_recommended_visit_date', '2027-02-01');
    $this->postJson(NU_API.'/packages/'.$packageId.'/schedule-next', ['next_recommended_visit_date' => '2026-12-01'])->assertUnprocessable();

    $this->postJson(NU_API.'/packages/'.$packageId.'/cancel')->assertOk()->assertJsonPath('data.status', 'cancelled')->assertJsonPath('data.next_recommended_visit_date', null);
    $this->putJson(NU_API.'/packages/'.$packageId, ['name' => 'Renamed'])->assertUnprocessable()->assertJsonPath('code', 'package_closed');
});

test('the dashboard counts the patients, the follow-ups due, the unreviewed diary and the packages about to run out', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $this->postJson(NU_API.'/records/'.$record->id.'/packages', ['name' => 'Pack', 'follow_up_visits_included' => 0, 'total_price' => 90, 'next_recommended_visit_date' => '2027-01-20'])->assertCreated();

    $this->getJson(NU_API.'/dashboard')
        ->assertOk()
        ->assertJsonPath('data.active_patients', 1)
        ->assertJsonPath('data.active_packages', 1)
        ->assertJsonPath('data.follow_ups_due.0.patient_name', 'Giulia Rossi')
        ->assertJsonPath('data.follow_ups_due.0.overdue', false)
        ->assertJsonPath('data.expiring_packages.0.remaining_visits', 1);
});
