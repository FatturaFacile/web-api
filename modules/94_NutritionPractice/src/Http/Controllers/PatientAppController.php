<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Services\DiaryService;
use Modules\NutritionPractice\Application\Services\MealPlanService;
use Modules\NutritionPractice\Application\Services\RecordService;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Http\Requests\CheckShoppingItemRequest;
use Modules\NutritionPractice\Http\Requests\LogDiaryRequest;
use Modules\NutritionPractice\Http\Resources\DiaryEntryResource;
use Modules\NutritionPractice\Http\Resources\MealPlanResource;
use Modules\NutritionPractice\Http\Resources\ShoppingListResource;
use OpenApi\Attributes as OA;

/**
 * Endpoints of the patient app (mobile sync): the published meal plan with its shopping list and hydration target, the meal log with photos and the
 * own diary. A patient only reaches the record linked to the own user; practitioners reach every patient.
 */
final class PatientAppController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/nutrition/patient-app/records/{id}/meal-plan', operationId: 'nutritionPatientAppMealPlan', summary: 'Published meal plan of the patient with totals, shopping list, sync version and hydration target', security: self::SECURITY, tags: ['Nutrition patient app'], responses: [new OA\Response(response: 200, description: 'Published plan')])]
    public function mealPlan(string $id, RecordService $records, MealPlanService $plans, DiaryService $diary): JsonResponse
    {
        Gate::authorize('patientApp', $records->find($id));
        $plan = $plans->published($id);

        return $this->successResponse([
            'meal_plan' => $plan === null ? null : new MealPlanResource($plan),
            'totals' => $plan === null ? null : $plans->totals((string) $plan->id),
            'hydration' => $diary->hydrationToday($id),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/nutrition/patient-app/records/{id}/diary', operationId: 'nutritionPatientAppDiary', summary: 'Own diary entries with the practitioner feedback', security: self::SECURITY, tags: ['Nutrition patient app'], responses: [new OA\Response(response: 200, description: 'Diary entries')])]
    public function diary(string $id, RecordService $records, DiaryService $service): JsonResponse
    {
        Gate::authorize('patientApp', $records->find($id));

        return $this->paged($service->paginate($id, $this->filters(), $this->perPage()), DiaryEntryResource::class);
    }

    #[OA\Post(path: '/api/v1/nutrition/patient-app/records/{id}/diary', operationId: 'nutritionPatientAppLogMeal', summary: 'Log a meal with adherence, foods, water, hunger, satiety, mood and photos (multipart)', security: self::SECURITY, tags: ['Nutrition patient app'], responses: [new OA\Response(response: 201, description: 'Diary entry')])]
    public function logMeal(LogDiaryRequest $request, string $id, RecordService $records, DiaryService $service): JsonResponse
    {
        Gate::authorize('patientApp', $records->find($id));
        $photos = array_values(array_filter((array) $request->file('photos', []), static fn (mixed $file): bool => $file instanceof UploadedFile));

        return $this->createdResponse(new DiaryEntryResource($service->log($id, $request->safe()->except('photos'), $photos)), $this->message('diary_logged'));
    }

    #[OA\Put(path: '/api/v1/nutrition/patient-app/meal-plans/{id}/shopping-list/check', operationId: 'nutritionPatientAppCheckShoppingItem', summary: 'Check or uncheck a line of the shopping list', security: self::SECURITY, tags: ['Nutrition patient app'], responses: [new OA\Response(response: 200, description: 'Shopping list')])]
    public function checkShoppingItem(CheckShoppingItemRequest $request, string $id, MealPlanService $plans, RecordService $records): JsonResponse
    {
        $plan = $plans->find($id);
        Gate::authorize('patientApp', $records->find((string) $plan->nutrition_record_id));

        return $this->successResponse(new ShoppingListResource($plans->checkShoppingItem($id, (string) $request->validated('food_name'), (bool) $request->validated('checked'))), $this->message('shopping_item_checked'));
    }

    #[OA\Get(path: '/api/v1/nutrition/patient-app/diary/{id}/photos/{index}', operationId: 'nutritionPatientAppDiaryPhoto', summary: 'A photo of an own diary entry', security: self::SECURITY, tags: ['Nutrition patient app'], responses: [new OA\Response(response: 200, description: 'Image')])]
    public function photo(string $id, int $index, DiaryService $service, RecordService $records): Response
    {
        $entry = $service->find($id);
        Gate::authorize('patientApp', $records->find((string) $entry->nutrition_record_id));
        $photo = $service->photo($id, $index);

        return response($photo['content'], 200, ['Content-Type' => $photo['mime'], 'Content-Disposition' => 'inline; filename="'.$photo['name'].'"', 'Cache-Control' => 'private, max-age=300']);
    }
}
