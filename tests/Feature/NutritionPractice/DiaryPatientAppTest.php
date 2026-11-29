<?php

declare(strict_types=1);

use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\NutritionPractice\Models\FoodDiaryEntry;

require_once __DIR__.'/NutritionSupport.php';

uses(RefreshDatabase::class);

const NU_APP = '/api/v1/nutrition/patient-app';

/**
 * A record linked to a patient account (role member), with a published plan; the session ends on the practitioner.
 *
 * @return array{record: string, plan: string, patient: User}
 */
function nuPatientWithPlan(object $test): array
{
    $patient = nuUser($test, 'member');
    $record = nuRecord($test, ['patient_user_id' => (string) $patient->id]);
    $plan = (string) $test->postJson(NU_API.'/records/'.$record->id.'/meal-plans', [
        'title' => 'Week 1', 'start_date' => '2027-01-18', 'hydration_target_ml' => 2000, 'daily_water_reminder_interval_min' => 90,
        'items' => [['day_of_week' => 1, 'meal_slot' => 'lunch', 'food_reference_id' => (string) nuFood('Chicken breast')->id, 'quantity_grams' => 150]],
    ])->assertCreated()->json('data.id');
    $test->postJson(NU_API.'/meal-plans/'.$plan.'/publish')->assertOk();

    return ['record' => (string) $record->id, 'plan' => $plan, 'patient' => $patient];
}

test('the patient app receives the published plan with the totals, the shopping list and the hydration target', function (): void {
    nuSetUp($this);
    $data = nuPatientWithPlan($this);
    treasuryActAs($this, $data['patient']);

    $this->getJson(NU_APP.'/records/'.$data['record'].'/meal-plan')
        ->assertOk()
        ->assertJsonPath('data.meal_plan.id', $data['plan'])
        ->assertJsonPath('data.meal_plan.app_sync_version', 1)
        ->assertJsonPath('data.meal_plan.shopping_list.total_units', 0)
        ->assertJsonPath('data.totals.weekly_total.kcal', 247.5)
        ->assertJsonPath('data.hydration.target_ml', 2000)
        ->assertJsonPath('data.hydration.intake_ml', 0)
        ->assertJsonPath('data.hydration.reminder_interval_min', 90);
});

test('a patient only reaches the own record and another patient is refused', function (): void {
    nuSetUp($this);
    $data = nuPatientWithPlan($this);
    $stranger = nuUser($this, 'member');
    treasuryActAs($this, $stranger);

    $this->getJson(NU_APP.'/records/'.$data['record'].'/meal-plan')->assertForbidden();
    $this->postJson(NU_APP.'/records/'.$data['record'].'/diary', ['meal_slot' => 'lunch'])->assertForbidden();
    $this->getJson(NU_APP.'/records/'.$data['record'].'/diary')->assertForbidden();
});

test('a practitioner reaches the patient app endpoints of every patient', function (): void {
    nuSetUp($this);
    $data = nuPatientWithPlan($this);

    $this->getJson(NU_APP.'/records/'.$data['record'].'/meal-plan')->assertOk()->assertJsonPath('data.meal_plan.id', $data['plan']);
});

test('the patient logs a meal with a photo, the water drunk and the hunger and satiety levels', function (): void {
    Storage::fake('local');
    nuSetUp($this);
    $data = nuPatientWithPlan($this);
    treasuryActAs($this, $data['patient']);

    $id = (string) $this->post(NU_APP.'/records/'.$data['record'].'/diary', [
        'meal_slot' => 'lunch', 'adherence_status' => 'substituted', 'water_intake_ml' => 500, 'hunger_level_1_5' => 4, 'satiety_level_1_5' => 3, 'mood_energy_tag' => 'energetic',
        'patient_comment' => 'Swapped chicken for tofu', 'actual_foods' => [['name' => 'Tofu', 'grams' => 300, 'kcal' => 228]], 'photos' => [UploadedFile::fake()->image('lunch.jpg')],
    ], ['Accept' => 'application/json'])
        ->assertCreated()
        ->assertJsonPath('data.adherence_status', 'substituted')
        ->assertJsonPath('data.estimated_kcal', 228)
        ->assertJsonPath('data.photo_count', 1)
        ->assertJsonPath('data.reviewed_at', null)
        ->json('data.id');

    $entry = FoodDiaryEntry::query()->findOrFail($id);
    expect($entry->meal_plan_id)->not->toBeNull()->and($entry->photo_storage_paths)->toHaveCount(1);
    Storage::disk('local')->assertExists($entry->photo_storage_paths[0]);

    $this->getJson(NU_APP.'/records/'.$data['record'].'/meal-plan')->assertOk()->assertJsonPath('data.hydration.intake_ml', 500);
    $this->get(NU_APP.'/diary/'.$id.'/photos/0')->assertOk();
});

test('a diary entry is validated: meal slot, levels and image files', function (): void {
    nuSetUp($this);
    $data = nuPatientWithPlan($this);
    treasuryActAs($this, $data['patient']);

    $this->postJson(NU_APP.'/records/'.$data['record'].'/diary', ['meal_slot' => 'brunch', 'hunger_level_1_5' => 9])->assertUnprocessable()->assertJsonValidationErrors(['meal_slot', 'hunger_level_1_5']);
    $this->post(NU_APP.'/records/'.$data['record'].'/diary', ['meal_slot' => 'lunch', 'photos' => [UploadedFile::fake()->create('notes.pdf', 10, 'application/pdf')]], ['Accept' => 'application/json'])
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['photos.0']);
});

test('the patient checks the shopping list items off', function (): void {
    nuSetUp($this);
    $data = nuPatientWithPlan($this);
    treasuryActAs($this, $data['patient']);

    $this->putJson(NU_APP.'/meal-plans/'.$data['plan'].'/shopping-list/check', ['food_name' => 'chicken breast', 'checked' => true])
        ->assertOk()
        ->assertJsonPath('data.items.0.checked', true);

    $this->putJson(NU_APP.'/meal-plans/'.$data['plan'].'/shopping-list/check', ['food_name' => 'Caviar', 'checked' => true])->assertUnprocessable()->assertJsonPath('code', 'shopping_item_not_found');
});

test('the practitioner sees the unreviewed entries, reviews one with feedback and reads the adherence summary', function (): void {
    Storage::fake('local');
    nuSetUp($this);
    $data = nuPatientWithPlan($this);
    treasuryActAs($this, $data['patient']);
    $first = (string) $this->postJson(NU_APP.'/records/'.$data['record'].'/diary', ['meal_slot' => 'breakfast', 'adherence_status' => 'followed', 'water_intake_ml' => 300, 'hunger_level_1_5' => 2, 'satiety_level_1_5' => 4])->assertCreated()->json('data.id');
    $this->postJson(NU_APP.'/records/'.$data['record'].'/diary', ['meal_slot' => 'dinner', 'adherence_status' => 'off_plan', 'water_intake_ml' => 200, 'hunger_level_1_5' => 4, 'satiety_level_1_5' => 2])->assertCreated();
    treasuryActAs($this, $this->actor);

    $this->getJson(NU_API.'/records/'.$data['record'].'/diary?unreviewed=1')->assertOk()->assertJsonCount(2, 'data');
    $this->postJson(NU_API.'/diary/'.$first.'/review', ['practitioner_feedback' => 'Great start, keep drinking water'])
        ->assertOk()
        ->assertJsonPath('data.practitioner_feedback', 'Great start, keep drinking water')
        ->assertJsonPath('data.reviewed_at', static fn (mixed $value): bool => $value !== null);

    $this->getJson(NU_API.'/records/'.$data['record'].'/diary?unreviewed=1')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(NU_API.'/records/'.$data['record'].'/diary/summary')
        ->assertOk()
        ->assertJsonPath('data.entries', 2)
        ->assertJsonPath('data.adherence_pct', 50)
        ->assertJsonPath('data.by_status.followed', 1)
        ->assertJsonPath('data.by_status.off_plan', 1)
        ->assertJsonPath('data.avg_daily_water_ml', 500)
        ->assertJsonPath('data.avg_hunger', 3)
        ->assertJsonPath('data.unreviewed', 1);
});
