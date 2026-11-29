<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Services\RecordService;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Http\Requests\SaveRecordRequest;
use Modules\NutritionPractice\Http\Resources\RecordResource;
use Modules\NutritionPractice\Models\NutritionRecord;
use OpenApi\Attributes as OA;

/**
 * Patient clinical and nutritional records.
 */
final class RecordController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/nutrition/records', operationId: 'nutritionRecordsIndex', summary: 'Patient records (filter by status, practitioner_category, q)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Records')])]
    public function index(RecordService $service): JsonResponse
    {
        Gate::authorize('viewAny', NutritionRecord::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), RecordResource::class);
    }

    #[OA\Post(path: '/api/v1/nutrition/records', operationId: 'nutritionRecordsStore', summary: 'Open a patient record', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 201, description: 'Record')])]
    public function store(SaveRecordRequest $request, RecordService $service): JsonResponse
    {
        Gate::authorize('create', NutritionRecord::class);

        return $this->createdResponse(new RecordResource($service->create($request->validated(), $this->userId())), $this->message('record_saved'));
    }

    #[OA\Get(path: '/api/v1/nutrition/records/{id}', operationId: 'nutritionRecordsShow', summary: 'Patient record with the active care package and the latest measurement', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function show(string $id, RecordService $service): JsonResponse
    {
        $record = $service->find($id);
        Gate::authorize('view', $record);
        $record->load(['customer', 'activePackage', 'latestMeasurement']);

        return $this->successResponse(new RecordResource($record), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/nutrition/records/{id}', operationId: 'nutritionRecordsUpdate', summary: 'Change a patient record (clinical data, targets, consent, Sistema TS opposition)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function update(SaveRecordRequest $request, string $id, RecordService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new RecordResource($service->update($id, $request->validated())), $this->message('record_saved'));
    }

    #[OA\Post(path: '/api/v1/nutrition/records/{id}/archive', operationId: 'nutritionRecordsArchive', summary: 'Archive a patient record', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function archive(string $id, RecordService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));

        return $this->successResponse(new RecordResource($service->archive($id)), $this->message('record_archived'));
    }
}
