<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\NutritionPractice\Models\MealPlan;

require_once __DIR__.'/NutritionSupport.php';

uses(RefreshDatabase::class);

/**
 * A plan with the lunch of Monday and Tuesday and the breakfast of Monday, taken from the reference foods.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function nuPlanPayload(array $overrides = []): array
{
    return array_merge([
        'title' => 'Week 1', 'start_date' => '2027-01-18', 'end_date' => '2027-01-24', 'daily_kcal_target' => 1800, 'hydration_target_ml' => 2000, 'daily_water_reminder_interval_min' => 90,
        'items' => [
            ['day_of_week' => 1, 'meal_slot' => 'breakfast', 'food_reference_id' => (string) nuFood('Rolled oats')->id, 'quantity_grams' => 50],
            ['day_of_week' => 1, 'meal_slot' => 'lunch', 'food_reference_id' => (string) nuFood('Chicken breast')->id, 'quantity_grams' => 150],
            ['day_of_week' => 2, 'meal_slot' => 'lunch', 'food_reference_id' => (string) nuFood('Chicken breast')->id, 'quantity_grams' => 150],
            ['day_of_week' => 2, 'meal_slot' => 'dinner', 'food_name' => 'Homemade soup', 'food_category' => 'produce', 'quantity_grams' => 300, 'kcal' => 120, 'proteins_g' => 4, 'carbs_g' => 18, 'fats_g' => 3],
        ],
    ], $overrides);
}

test('a meal plan takes the nutrients of the reference foods and keeps the typed ones of free foods', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', nuPlanPayload())
        ->assertCreated()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.app_sync_version', 0)
        ->assertJsonCount(4, 'data.items')
        ->assertJsonPath('data.items.0.food_name', 'Rolled oats')
        ->assertJsonPath('data.items.0.kcal', 194.5)
        ->assertJsonPath('data.items.1.kcal', 247.5)
        ->assertJsonPath('data.items.1.proteins_g', 46.5)
        ->assertJsonPath('data.items.3.food_name', 'Homemade soup')
        ->assertJsonPath('data.items.3.kcal', 120);
});

test('the meal plan defaults its targets to the ones of the patient record', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', ['title' => 'Empty', 'start_date' => '2027-01-18'])
        ->assertCreated()
        ->assertJsonPath('data.daily_kcal_target', 1800)
        ->assertJsonPath('data.macros_target.proteins_pct', 25);
});

test('the totals give the daily and weekly energy, the macro split and the comparison with the target', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $planId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', nuPlanPayload())->assertCreated()->json('data.id');

    $this->getJson(NU_API.'/meal-plans/'.$planId.'/totals')
        ->assertOk()
        ->assertJsonPath('data.days_with_items', 2)
        ->assertJsonPath('data.days.1.totals.kcal', 442)
        ->assertJsonPath('data.days.2.totals.kcal', 367.5)
        ->assertJsonPath('data.weekly_total.kcal', 809.5)
        ->assertJsonPath('data.daily_average.kcal', 404.8)
        ->assertJsonPath('data.days.1.kcal_vs_target_pct', 24.6)
        ->assertJsonPath('data.daily_kcal_target', 1800);
});

test('the isocaloric preview gives the grams of the alternative food that match the energy, or the dominant macro', function (): void {
    nuSetUp($this);

    $this->postJson(NU_API.'/substitutions/preview', ['candidate_food_reference_id' => (string) nuFood('Tofu')->id, 'food_reference_id' => (string) nuFood('Chicken breast')->id, 'quantity_grams' => 150])
        ->assertOk()
        ->assertJsonPath('data.basis', 'kcal')
        ->assertJsonPath('data.grams', 325.7)
        ->assertJsonPath('data.food.name', 'Tofu')
        ->assertJsonPath('data.nutrients.kcal', 247.5);

    $this->postJson(NU_API.'/substitutions/preview', ['candidate_food_reference_id' => (string) nuFood('Tofu')->id, 'food_reference_id' => (string) nuFood('Chicken breast')->id, 'quantity_grams' => 150, 'basis' => 'macro'])
        ->assertOk()
        ->assertJsonPath('data.basis', 'macro')
        ->assertJsonPath('data.grams', 581.3);

    $this->postJson(NU_API.'/substitutions/preview', ['candidate_food_reference_id' => (string) nuFood('Olive oil')->id, 'food_reference_id' => (string) nuFood('Chicken breast')->id, 'quantity_grams' => 150, 'basis' => 'macro'])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'substitution_impossible');
});

test('an item keeps the substitutions computed from the reference foods', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $payload = nuPlanPayload(['items' => [[
        'day_of_week' => 1, 'meal_slot' => 'lunch', 'food_reference_id' => (string) nuFood('Chicken breast')->id, 'quantity_grams' => 150,
        'allowed_substitutions' => [['food_reference_id' => (string) nuFood('Tofu')->id, 'basis' => 'kcal']],
    ]]]);

    $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', $payload)
        ->assertCreated()
        ->assertJsonPath('data.items.0.allowed_substitutions.0.food_name', 'Tofu')
        ->assertJsonPath('data.items.0.allowed_substitutions.0.grams', 325.7)
        ->assertJsonPath('data.items.0.allowed_substitutions.0.factor', 2.171);
});

test('the shopping list sums the foods of the week by category and leaves out the pantry', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $planId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', nuPlanPayload())->assertCreated()->json('data.id');

    $response = $this->getJson(NU_API.'/meal-plans/'.$planId.'/shopping-list')->assertOk()->assertJsonPath('data.total_weight_grams', 650);
    $chicken = collect($response->json('data.items'))->firstWhere('food_name', 'Chicken breast');
    expect($chicken['grams'])->toBe(300)->and($chicken['category'])->toBe('protein_meat_fish')->and($chicken['checked'])->toBeFalse();

    $this->postJson(NU_API.'/meal-plans/'.$planId.'/shopping-list', ['pantry_exclusions' => ['rolled oats', 'Homemade soup']])
        ->assertOk()
        ->assertJsonCount(1, 'data.items')
        ->assertJsonPath('data.total_weight_grams', 300);
});

test('publishing bumps the sync version, archives the previous plan and generates the shopping list', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $first = (string) $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', nuPlanPayload())->assertCreated()->json('data.id');
    $second = (string) $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', nuPlanPayload(['title' => 'Week 2']))->assertCreated()->json('data.id');

    $this->postJson(NU_API.'/meal-plans/'.$first.'/publish')
        ->assertOk()
        ->assertJsonPath('data.status', 'published')
        ->assertJsonPath('data.app_sync_version', 1)
        ->assertJsonPath('data.out_of_sync', false)
        ->assertJsonPath('data.shopping_list.total_weight_grams', 650);

    $this->postJson(NU_API.'/meal-plans/'.$second.'/publish')->assertOk()->assertJsonPath('data.status', 'published');

    expect(MealPlan::query()->findOrFail($first)->status->value)->toBe('archived')->and(MealPlan::query()->findOrFail($second)->status->value)->toBe('published');
    $this->putJson(NU_API.'/meal-plans/'.$first, ['title' => 'Changed'])->assertUnprocessable()->assertJsonPath('code', 'plan_archived');
});

test('a plan without items cannot be published and changing the items invalidates the shopping list', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);
    $empty = (string) $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', ['title' => 'Empty', 'start_date' => '2027-01-18'])->assertCreated()->json('data.id');
    $this->postJson(NU_API.'/meal-plans/'.$empty.'/publish')->assertUnprocessable()->assertJsonPath('code', 'plan_empty');

    $planId = (string) $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', nuPlanPayload())->assertCreated()->json('data.id');
    $this->getJson(NU_API.'/meal-plans/'.$planId.'/shopping-list')->assertOk();
    $this->putJson(NU_API.'/meal-plans/'.$planId, ['items' => [['day_of_week' => 3, 'meal_slot' => 'lunch', 'food_reference_id' => (string) nuFood('Salmon')->id, 'quantity_grams' => 120]]])
        ->assertOk()
        ->assertJsonCount(1, 'data.items')
        ->assertJsonPath('data.shopping_list', null);
    $this->getJson(NU_API.'/meal-plans/'.$planId.'/shopping-list')->assertOk()->assertJsonPath('data.total_weight_grams', 120);
});

test('the food reference table is searchable and its labels follow the language', function (): void {
    nuSetUp($this);

    $this->getJson(NU_API.'/foods?category=dairy_eggs')->assertOk()->assertJsonPath('data.0.category', 'dairy_eggs');
    $this->withHeader('Accept-Language', 'it')->getJson(NU_API.'/foods?q=chicken')->assertOk()->assertJsonPath('data.0.name', 'Chicken breast')->assertJsonPath('data.0.label', 'Petto di pollo');
});

test('an item needs a reference food or its own name and energy', function (): void {
    nuSetUp($this);
    $record = nuRecord($this);

    $this->postJson(NU_API.'/records/'.$record->id.'/meal-plans', ['title' => 'Bad', 'start_date' => '2027-01-18', 'items' => [['day_of_week' => 9, 'meal_slot' => 'brunch', 'quantity_grams' => 100]]])
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['items.0.day_of_week', 'items.0.meal_slot', 'items.0.food_name', 'items.0.kcal']);
});
