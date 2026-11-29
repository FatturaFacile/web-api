<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Services\DiaryService;
use Modules\NutritionPractice\Application\Services\RecordService;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Http\Requests\ReviewDiaryRequest;
use Modules\NutritionPractice\Http\Resources\DiaryEntryResource;
use OpenApi\Attributes as OA;

/**
 * The practitioner side of the patient food diary: the feed, the adherence summary, the review with feedback and the meal photos.
 */
final class DiaryController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/diary', operationId: 'nutritionDiaryIndex', summary: 'Diary entries of a patient, newest first (filter by unreviewed, from, to, meal_slot, adherence_status)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Diary entries')])]
    public function index(string $id, RecordService $records, DiaryService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->paged($service->paginate($id, $this->filters(), $this->perPage()), DiaryEntryResource::class);
    }

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/diary/summary', operationId: 'nutritionDiarySummary', summary: 'Adherence, water, hunger and satiety summary of a period (from, to)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function summary(string $id, RecordService $records, DiaryService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));
        $from = request()->query('from');
        $to = request()->query('to');

        return $this->successResponse($service->summary($id, is_string($from) && $from !== '' ? $from : null, is_string($to) && $to !== '' ? $to : null), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/nutrition/diary/{id}/review', operationId: 'nutritionDiaryReview', summary: 'Mark a diary entry as reviewed, with optional feedback for the patient', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Diary entry')])]
    public function review(ReviewDiaryRequest $request, string $id, DiaryService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $feedback = $request->validated('practitioner_feedback');

        return $this->successResponse(new DiaryEntryResource($service->review($id, is_string($feedback) ? $feedback : null)), $this->message('diary_reviewed'));
    }

    #[OA\Get(path: '/api/v1/nutrition/diary/{id}/photos/{index}', operationId: 'nutritionDiaryPhoto', summary: 'A photo of a diary entry (served through the authorised endpoint only)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Image')])]
    public function photo(string $id, int $index, DiaryService $service): Response
    {
        Gate::authorize('view', $service->find($id));
        $photo = $service->photo($id, $index);

        return response($photo['content'], 200, ['Content-Type' => $photo['mime'], 'Content-Disposition' => 'inline; filename="'.$photo['name'].'"', 'Cache-Control' => 'private, max-age=300']);
    }
}
