<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Services\MealPlanService;
use Modules\NutritionPractice\Application\Services\RecordService;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Http\Requests\PantryRequest;
use Modules\NutritionPractice\Http\Requests\SaveMealPlanRequest;
use Modules\NutritionPractice\Http\Requests\SubstitutionPreviewRequest;
use Modules\NutritionPractice\Http\Resources\FoodReferenceResource;
use Modules\NutritionPractice\Http\Resources\MealPlanResource;
use Modules\NutritionPractice\Http\Resources\ShoppingListResource;
use Modules\NutritionPractice\Models\FoodReference;
use OpenApi\Attributes as OA;

/**
 * Weekly meal plans: items per day and meal slot, totals against the targets, isocaloric substitutions, shopping list and publication to the patient app.
 */
final class MealPlanController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/nutrition/foods', operationId: 'nutritionFoodsIndex', summary: 'Food reference table for the planner (filter by category, q)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Foods')])]
    public function foods(MealPlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', FoodReference::class);

        return $this->paged($service->foods($this->filters(), $this->perPage(50)), FoodReferenceResource::class);
    }

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/meal-plans', operationId: 'nutritionMealPlansIndex', summary: 'Meal plans of a patient (filter by status)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Meal plans')])]
    public function index(string $id, RecordService $records, MealPlanService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->paged($service->paginate($id, $this->filters(), $this->perPage()), MealPlanResource::class);
    }

    #[OA\Post(path: '/api/v1/nutrition/records/{id}/meal-plans', operationId: 'nutritionMealPlansStore', summary: 'Create a weekly meal plan with its items', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 201, description: 'Meal plan')])]
    public function store(SaveMealPlanRequest $request, string $id, RecordService $records, MealPlanService $service): JsonResponse
    {
        Gate::authorize('update', $records->find($id));

        return $this->createdResponse(new MealPlanResource($service->create($id, $request->validated(), $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Get(path: '/api/v1/nutrition/meal-plans/{id}', operationId: 'nutritionMealPlansShow', summary: 'Meal plan with items and shopping list', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Meal plan')])]
    public function show(string $id, MealPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('view', $plan);

        return $this->successResponse(new MealPlanResource($plan), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/nutrition/meal-plans/{id}', operationId: 'nutritionMealPlansUpdate', summary: 'Change a meal plan; the given items replace the existing ones', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Meal plan')])]
    public function update(SaveMealPlanRequest $request, string $id, MealPlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MealPlanResource($service->update($id, $request->validated())), $this->message('plan_saved'));
    }

    #[OA\Get(path: '/api/v1/nutrition/meal-plans/{id}/totals', operationId: 'nutritionMealPlansTotals', summary: 'Daily and weekly calories and macros with the energy distribution against the targets', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Totals')])]
    public function totals(string $id, MealPlanService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($service->totals($id), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/nutrition/meal-plans/{id}/publish', operationId: 'nutritionMealPlansPublish', summary: 'Publish the plan to the patient app (new sync version, shopping list regenerated, previous plan archived)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Meal plan')])]
    public function publish(string $id, MealPlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MealPlanResource($service->publish($id)), $this->message('plan_published'));
    }

    #[OA\Post(path: '/api/v1/nutrition/meal-plans/{id}/archive', operationId: 'nutritionMealPlansArchive', summary: 'Archive a meal plan', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Meal plan')])]
    public function archive(string $id, MealPlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MealPlanResource($service->archive($id)), $this->message('plan_archived'));
    }

    #[OA\Get(path: '/api/v1/nutrition/meal-plans/{id}/shopping-list', operationId: 'nutritionShoppingListShow', summary: 'Weekly shopping list grouped by food category', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Shopping list')])]
    public function shoppingList(string $id, MealPlanService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse(new ShoppingListResource($service->shoppingList($id)), $this->message('shopping_list_loaded'));
    }

    #[OA\Post(path: '/api/v1/nutrition/meal-plans/{id}/shopping-list', operationId: 'nutritionShoppingListRegenerate', summary: 'Regenerate the shopping list without the pantry foods', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Shopping list')])]
    public function regenerateShoppingList(PantryRequest $request, string $id, MealPlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ShoppingListResource($service->shoppingList($id, array_values((array) $request->validated('pantry_exclusions')))), $this->message('shopping_list_loaded'));
    }

    #[OA\Post(path: '/api/v1/nutrition/substitutions/preview', operationId: 'nutritionSubstitutionsPreview', summary: 'Isocaloric substitution preview: equivalent grams of an alternative food (nothing is saved)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Substitution')])]
    public function substitutionPreview(SubstitutionPreviewRequest $request, MealPlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', FoodReference::class);

        return $this->successResponse($service->previewSubstitution($request->validated()), $this->message('substitution_calculated'));
    }
}
