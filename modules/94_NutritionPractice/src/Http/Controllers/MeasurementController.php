<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Services\MeasurementService;
use Modules\NutritionPractice\Application\Services\RecordService;
use Modules\NutritionPractice\Application\Services\ReportService;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Http\Requests\MeasurementRequest;
use Modules\NutritionPractice\Http\Resources\MeasurementResource;
use OpenApi\Attributes as OA;

/**
 * Anthropometry and bioelectrical impedance: visits with the derived clinical values, live preview, trend analytics, visit comparison and the PDF report.
 */
final class MeasurementController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/measurements', operationId: 'nutritionMeasurementsIndex', summary: 'Visits of a patient, newest first (filter by visit_type, from, to)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Measurements')])]
    public function index(string $id, RecordService $records, MeasurementService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->paged($service->paginate($id, $this->filters(), $this->perPage()), MeasurementResource::class);
    }

    #[OA\Post(path: '/api/v1/nutrition/records/{id}/measurements', operationId: 'nutritionMeasurementsStore', summary: 'Record a visit; a visit linked to a care package consumes one of its visits', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 201, description: 'Measurement')])]
    public function store(MeasurementRequest $request, string $id, RecordService $records, MeasurementService $service): JsonResponse
    {
        Gate::authorize('update', $records->find($id));

        return $this->createdResponse(new MeasurementResource($service->create($id, $request->validated(), $this->userId())), $this->message('measurement_saved'));
    }

    #[OA\Post(path: '/api/v1/nutrition/records/{id}/measurements/preview', operationId: 'nutritionMeasurementsPreview', summary: 'Live calculation of BMI, ratios, skinfold body fat, BMR (three equations), TDEE, hydration and phase angle (nothing is saved)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Calculated values')])]
    public function preview(MeasurementRequest $request, string $id, RecordService $records, MeasurementService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->successResponse($service->preview($id, $request->validated()), $this->message('measurement_previewed'));
    }

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/measurements/trend', operationId: 'nutritionMeasurementsTrend', summary: 'Time series of weight, BMI, body composition, hydration and phase angle', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Trend')])]
    public function trend(string $id, RecordService $records, MeasurementService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->successResponse($service->trend($id), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/measurements/compare', operationId: 'nutritionMeasurementsCompare', summary: 'Visit-to-visit comparison (latest against the previous one, or the given current and previous visit ids)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Comparison')])]
    public function compare(string $id, RecordService $records, MeasurementService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));
        $current = request()->query('current');
        $previous = request()->query('previous');

        return $this->successResponse($service->compare($id, is_string($current) ? $current : null, is_string($previous) ? $previous : null), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/nutrition/measurements/{id}', operationId: 'nutritionMeasurementsShow', summary: 'A visit with every measured and derived value', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Measurement')])]
    public function show(string $id, MeasurementService $service): JsonResponse
    {
        $measurement = $service->find($id);
        Gate::authorize('view', $measurement);

        return $this->successResponse(new MeasurementResource($measurement), $this->message('loaded'));
    }

    #[OA\Delete(path: '/api/v1/nutrition/measurements/{id}', operationId: 'nutritionMeasurementsDestroy', summary: 'Delete a visit (the package visit it consumed is given back)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, MeasurementService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('measurement_deleted'));
    }

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/report', operationId: 'nutritionRecordsReport', summary: 'Patient PDF report: visit comparison, trend charts, recommendations, active meal plan and shopping list', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'PDF document')])]
    public function report(string $id, RecordService $records, ReportService $service): Response
    {
        Gate::authorize('view', $records->find($id));
        $report = $service->patientReport($id, (string) app()->getLocale());

        return response($report['content'], 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'attachment; filename="'.$report['filename'].'"',
        ]);
    }
}
