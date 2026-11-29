<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use Modules\NutritionPractice\Domain\Enums\FoodCategory;
use Modules\NutritionPractice\Domain\Enums\PlanStatus;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Domain\Services\MealPlanMath;
use Modules\NutritionPractice\Models\FoodReference;
use Modules\NutritionPractice\Models\MealPlan;
use Modules\NutritionPractice\Models\MealPlanItem;
use Modules\NutritionPractice\Models\NutritionRecord;
use Modules\NutritionPractice\Models\ShoppingList;

/**
 * Weekly meal plans: items per day (1 = Monday ... 7 = Sunday) and meal slot with their nutrients, daily and weekly totals against the targets, isocaloric
 * substitutions, the weekly shopping list and the publication to the patient app (a new sync version, the previous published plan is archived).
 */
final class MealPlanService
{
    private const array PLAN_FIELDS = ['title', 'start_date', 'end_date', 'daily_kcal_target', 'macros_target', 'hydration_target_ml', 'daily_water_reminder_interval_min'];

    private const array ITEM_FIELDS = ['food_reference_id', 'day_of_week', 'meal_slot', 'food_name', 'food_category', 'quantity_grams', 'kcal', 'proteins_g', 'carbs_g', 'fats_g', 'fiber_g', 'preparation_notes', 'allowed_substitutions'];

    public function __construct(private readonly RecordService $records, private readonly MealPlanMath $math) {}

    /**
     * The food reference table of the planner (own rows and the global ones).
     *
     * @param  array<string, mixed>  $filters  category, q
     * @return LengthAwarePaginator<int, FoodReference>
     */
    public function foods(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = FoodReference::query()->orderBy('category')->orderBy('name');

        if (! empty($filters['category'])) {
            $query->where('category', (string) $filters['category']);
        }

        if (! empty($filters['q'])) {
            $query->whereRaw('LOWER(name) LIKE ?', ['%'.mb_strtolower((string) $filters['q']).'%']);
        }

        return $query->paginate($perPage);
    }

    /**
     * Substitution preview of the request: the planned item is described by typed nutrients or by its own reference food and quantity.
     *
     * @param  array<string, mixed>  $data  candidate_food_reference_id, basis, quantity_grams and kcal / food_reference_id
     * @return array{basis: string, grams: float, factor: float, nutrients: array<string, float>, food: array<string, mixed>}
     *
     * @throws NutritionException food_not_found, substitution_impossible
     */
    public function previewSubstitution(array $data): array
    {
        $item = $data;

        if (! isset($item['kcal'])) {
            $food = $this->food((string) $data['food_reference_id']);
            $item += $this->math->nutrients($this->per100($food), (float) $data['quantity_grams']);
        }

        return $this->substitutionPreview($item, (string) $data['candidate_food_reference_id'], (string) ($data['basis'] ?? 'kcal'));
    }

    /**
     * @param  array<string, mixed>  $filters  status
     * @return LengthAwarePaginator<int, MealPlan>
     */
    public function paginate(string $recordId, array $filters, int $perPage): LengthAwarePaginator
    {
        $this->records->find($recordId);
        $query = MealPlan::query()->where('nutrition_record_id', $recordId)->orderByDesc('start_date');

        if (! empty($filters['status'])) {
            $query->where('status', (string) $filters['status']);
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws NutritionException plan_not_found
     */
    public function find(string $id): MealPlan
    {
        return MealPlan::query()->with(['items', 'shoppingList'])->find($id) ?? throw NutritionException::because('plan_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data  plan fields and `items`
     *
     * @throws NutritionException record_not_found, food_not_found, substitution_impossible
     */
    public function create(string $recordId, array $data, ?string $userId): MealPlan
    {
        return DB::transaction(function () use ($recordId, $data, $userId): MealPlan {
            $record = $this->records->find($recordId);
            $plan = MealPlan::query()->create(Arr::only($data, self::PLAN_FIELDS) + $this->targetsOf($record, $data) + [
                'tenant_id' => (string) $record->tenant_id,
                'nutrition_record_id' => (string) $record->id,
                'status' => PlanStatus::DRAFT->value,
                'app_sync_version' => 0,
                'created_by' => $userId,
            ]);

            $this->replaceItems($plan, (array) ($data['items'] ?? []));

            return $this->find((string) $plan->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data  plan fields and, when present, the full list of `items`
     *
     * @throws NutritionException plan_not_found, plan_archived, food_not_found, substitution_impossible
     */
    public function update(string $id, array $data): MealPlan
    {
        return DB::transaction(function () use ($id, $data): MealPlan {
            $plan = MealPlan::query()->whereKey($id)->lockForUpdate()->first() ?? throw NutritionException::because('plan_not_found', [], 404);

            if ($plan->status === PlanStatus::ARCHIVED) {
                throw NutritionException::because('plan_archived');
            }

            $plan->update(Arr::only($data, self::PLAN_FIELDS));

            if (array_key_exists('items', $data)) {
                $this->replaceItems($plan, (array) $data['items']);
                ShoppingList::query()->where('meal_plan_id', $plan->id)->get()->each->delete();
            }

            return $this->find((string) $plan->id);
        });
    }

    /**
     * @throws NutritionException plan_not_found
     */
    public function archive(string $id): MealPlan
    {
        $plan = $this->find($id);
        $plan->update(['status' => PlanStatus::ARCHIVED->value]);

        return $this->find($id);
    }

    /**
     * Publishes the plan to the patient app: the previously published plan of the patient is archived, the sync version grows and the shopping list is
     * regenerated.
     *
     * @throws NutritionException plan_not_found, plan_archived, plan_empty
     */
    public function publish(string $id): MealPlan
    {
        return DB::transaction(function () use ($id): MealPlan {
            $plan = MealPlan::query()->whereKey($id)->lockForUpdate()->first() ?? throw NutritionException::because('plan_not_found', [], 404);

            if ($plan->status === PlanStatus::ARCHIVED) {
                throw NutritionException::because('plan_archived');
            }

            if (! MealPlanItem::query()->where('meal_plan_id', $plan->id)->exists()) {
                throw NutritionException::because('plan_empty');
            }

            MealPlan::query()->where('nutrition_record_id', $plan->nutrition_record_id)->where('status', PlanStatus::PUBLISHED->value)->whereKeyNot($plan->id)
                ->get()->each(static fn (MealPlan $other) => $other->update(['status' => PlanStatus::ARCHIVED->value]));

            $plan->update(['status' => PlanStatus::PUBLISHED->value, 'published_to_app_at' => now(), 'app_sync_version' => $plan->app_sync_version + 1]);
            $this->generateShoppingList($plan, null);

            return $this->find((string) $plan->id);
        });
    }

    /**
     * Daily and weekly totals of the plan with the energy distribution and the comparison against the targets.
     *
     * @return array<string, mixed>
     *
     * @throws NutritionException plan_not_found
     */
    public function totals(string $id): array
    {
        $plan = $this->find($id);
        $items = $plan->items->map(static fn (MealPlanItem $item): array => [
            'day_of_week' => $item->day_of_week, 'meal_slot' => $item->meal_slot->value, 'kcal' => (float) $item->kcal, 'proteins_g' => (float) $item->proteins_g,
            'carbs_g' => (float) $item->carbs_g, 'fats_g' => (float) $item->fats_g, 'fiber_g' => (float) $item->fiber_g,
        ])->all();

        $aggregate = $this->math->aggregate($items);
        $target = $plan->daily_kcal_target;

        foreach ($aggregate['days'] as $day => $values) {
            $aggregate['days'][$day]['macro_split'] = $this->math->macroSplit($values['totals']);
            $aggregate['days'][$day]['kcal_vs_target_pct'] = $target ? round($values['totals']['kcal'] / $target * 100, 1) : null;
        }

        return $aggregate + [
            'macro_split' => $this->math->macroSplit($aggregate['daily_average']),
            'daily_kcal_target' => $target,
            'macros_target' => $plan->macros_target,
            'average_kcal_vs_target_pct' => $target ? round($aggregate['daily_average']['kcal'] / $target * 100, 1) : null,
        ];
    }

    /**
     * Equivalent quantity of an alternative food for a planned item (nothing is saved).
     *
     * @param  array<string, mixed>  $item  quantity_grams and the nutrients of the planned item
     * @return array{basis: string, grams: float, factor: float, nutrients: array<string, float>, food: array<string, mixed>}
     *
     * @throws NutritionException food_not_found, substitution_impossible
     */
    public function substitutionPreview(array $item, string $candidateFoodId, string $basis): array
    {
        $food = $this->food($candidateFoodId);

        try {
            $result = $this->math->substitution($item, $this->per100($food), $basis);
        } catch (InvalidArgumentException) {
            throw NutritionException::because('substitution_impossible', ['food' => $food->name]);
        }

        return $result + ['food' => ['id' => (string) $food->id, 'name' => $food->name, 'category' => $food->category->value]];
    }

    /**
     * The weekly shopping list; it is generated on first request and again whenever pantry exclusions are given.
     *
     * @param  list<string>|null  $pantryExclusions
     *
     * @throws NutritionException plan_not_found
     */
    public function shoppingList(string $id, ?array $pantryExclusions = null): ShoppingList
    {
        $plan = $this->find($id);

        if ($pantryExclusions !== null || $plan->shoppingList === null) {
            return $this->generateShoppingList($plan, $pantryExclusions);
        }

        return $plan->shoppingList;
    }

    /**
     * The patient checks (or unchecks) a shopping list line.
     *
     * @throws NutritionException plan_not_found, shopping_item_not_found
     */
    public function checkShoppingItem(string $id, string $foodName, bool $checked): ShoppingList
    {
        $list = $this->shoppingList($id);
        $found = false;
        $items = array_map(static function (array $line) use ($foodName, $checked, &$found): array {
            if (mb_strtolower((string) $line['food_name']) === mb_strtolower($foodName)) {
                $line['checked'] = $checked;
                $found = true;
            }

            return $line;
        }, $list->items);

        if (! $found) {
            throw NutritionException::because('shopping_item_not_found');
        }

        $list->update(['items' => $items]);

        return $list->refresh();
    }

    /**
     * The plan published to the patient app, if any.
     */
    public function published(string $recordId): ?MealPlan
    {
        return MealPlan::query()->with(['items', 'shoppingList'])->where('nutrition_record_id', $recordId)->where('status', PlanStatus::PUBLISHED->value)->first();
    }

    /**
     * @param  list<string>|null  $pantryExclusions
     */
    private function generateShoppingList(MealPlan $plan, ?array $pantryExclusions): ShoppingList
    {
        $plan->loadMissing('items');
        $units = FoodReference::query()->whereIn('id', $plan->items->pluck('food_reference_id')->filter()->unique()->all())->pluck('unit_grams', 'id');

        $list = $this->math->shoppingList($plan->items->map(static fn (MealPlanItem $item): array => [
            'food_name' => $item->food_name,
            'food_category' => $item->food_category->value,
            'quantity_grams' => (float) $item->quantity_grams,
            'unit_grams' => $item->food_reference_id === null ? null : $units[$item->food_reference_id] ?? null,
        ])->all(), $pantryExclusions ?? []);

        ShoppingList::query()->where('meal_plan_id', $plan->id)->get()->each->delete();

        return ShoppingList::query()->create([
            'tenant_id' => (string) $plan->tenant_id,
            'meal_plan_id' => (string) $plan->id,
            'pantry_exclusions' => $pantryExclusions ?? [],
            'items' => $list['items'],
            'total_weight_grams' => $list['total_weight_grams'],
            'total_units' => $list['total_units'],
            'generated_at' => now(),
        ]);
    }

    /**
     * Daily targets default to the ones of the record.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function targetsOf(NutritionRecord $record, array $data): array
    {
        return [
            'daily_kcal_target' => $data['daily_kcal_target'] ?? $record->target_kcal,
            'macros_target' => $data['macros_target'] ?? $record->macro_split_target,
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $items
     */
    private function replaceItems(MealPlan $plan, array $items): void
    {
        MealPlanItem::query()->where('meal_plan_id', $plan->id)->get()->each->delete();

        foreach ($items as $index => $item) {
            $row = $this->normalizeItem(Arr::only($item, self::ITEM_FIELDS));
            MealPlanItem::query()->create($row + [
                'tenant_id' => (string) $plan->tenant_id,
                'meal_plan_id' => (string) $plan->id,
                'sort_order' => $index,
            ]);
        }
    }

    /**
     * A food of the reference table fills the name, the category and the nutrients of the quantity; substitutions with a reference food and no grams are
     * computed from the planned item.
     *
     * @param  array<string, mixed>  $item
     * @return array<string, mixed>
     *
     * @throws NutritionException food_not_found, substitution_impossible
     */
    private function normalizeItem(array $item): array
    {
        $grams = (float) $item['quantity_grams'];

        if (! empty($item['food_reference_id'])) {
            $food = $this->food((string) $item['food_reference_id']);
            $item['food_name'] ??= $food->name;
            $item['food_category'] ??= $food->category->value;

            if (! isset($item['kcal'])) {
                $item = array_merge($item, $this->math->nutrients($this->per100($food), $grams));
            }
        }

        $item['food_category'] ??= FoodCategory::BEVERAGES_OTHER->value;
        $substitutions = [];

        foreach ((array) ($item['allowed_substitutions'] ?? []) as $substitution) {
            if (! empty($substitution['food_reference_id']) && ! isset($substitution['grams'])) {
                $calculated = $this->substitutionPreview(['quantity_grams' => $grams] + $item, (string) $substitution['food_reference_id'], (string) ($substitution['basis'] ?? 'kcal'));
                $substitution = [
                    'food_reference_id' => $calculated['food']['id'], 'food_name' => $calculated['food']['name'], 'basis' => $calculated['basis'],
                    'grams' => $calculated['grams'], 'factor' => $calculated['factor'],
                ];
            }

            $substitutions[] = Arr::only($substitution, ['food_reference_id', 'food_name', 'basis', 'grams', 'factor']);
        }

        $item['allowed_substitutions'] = $substitutions;

        return $item;
    }

    /**
     * @throws NutritionException food_not_found
     */
    private function food(string $id): FoodReference
    {
        return FoodReference::query()->find($id) ?? throw NutritionException::because('food_not_found', [], 404);
    }

    /**
     * @return array{kcal_per_100g: string, proteins_per_100g: string, carbs_per_100g: string, fats_per_100g: string, fiber_per_100g: string}
     */
    private function per100(FoodReference $food): array
    {
        return [
            'kcal_per_100g' => $food->kcal_per_100g, 'proteins_per_100g' => $food->proteins_per_100g, 'carbs_per_100g' => $food->carbs_per_100g,
            'fats_per_100g' => $food->fats_per_100g, 'fiber_per_100g' => $food->fiber_per_100g,
        ];
    }
}
