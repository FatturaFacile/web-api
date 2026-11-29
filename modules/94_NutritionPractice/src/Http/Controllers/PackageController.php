<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Services\PackageService;
use Modules\NutritionPractice\Application\Services\RecordService;
use Modules\NutritionPractice\Application\Services\ReminderService;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Http\Requests\SavePackageRequest;
use Modules\NutritionPractice\Http\Requests\ScheduleNextVisitRequest;
use Modules\NutritionPractice\Http\Resources\PackageResource;
use OpenApi\Attributes as OA;

/**
 * Care packages (first visit + N follow-ups), the next appointment and the follow-up reminders.
 */
final class PackageController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/nutrition/records/{id}/packages', operationId: 'nutritionPackagesIndex', summary: 'Care packages of a patient with their visit consumption', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Packages')])]
    public function index(string $id, RecordService $records, PackageService $service): JsonResponse
    {
        Gate::authorize('view', $records->find($id));

        return $this->successResponse(PackageResource::collection($service->forRecord($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/nutrition/records/{id}/packages', operationId: 'nutritionPackagesStore', summary: 'Assign a care package (first visit + N follow-ups) to a patient', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 201, description: 'Package')])]
    public function store(SavePackageRequest $request, string $id, RecordService $records, PackageService $service): JsonResponse
    {
        Gate::authorize('update', $records->find($id));

        return $this->createdResponse(new PackageResource($service->create($id, $request->validated(), $this->userId())), $this->message('package_saved'));
    }

    #[OA\Put(path: '/api/v1/nutrition/packages/{id}', operationId: 'nutritionPackagesUpdate', summary: 'Change the commercial and reminder settings of a package', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Package')])]
    public function update(SavePackageRequest $request, string $id, PackageService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PackageResource($service->update($id, $request->validated())), $this->message('package_saved'));
    }

    #[OA\Post(path: '/api/v1/nutrition/packages/{id}/cancel', operationId: 'nutritionPackagesCancel', summary: 'Cancel a care package', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Package')])]
    public function cancel(string $id, PackageService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PackageResource($service->cancel($id)), $this->message('package_cancelled'));
    }

    #[OA\Post(path: '/api/v1/nutrition/packages/{id}/schedule-next', operationId: 'nutritionPackagesScheduleNext', summary: 'Set the next recommended visit date the reminders aim at', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Package')])]
    public function scheduleNext(ScheduleNextVisitRequest $request, string $id, PackageService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PackageResource($service->scheduleNext($id, (string) $request->validated('next_recommended_visit_date'))), $this->message('package_scheduled'));
    }

    #[OA\Post(path: '/api/v1/nutrition/packages/{id}/remind', operationId: 'nutritionPackagesRemind', summary: 'Send the follow-up reminder now (WhatsApp and/or e-mail of the package)', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Package')])]
    public function remind(string $id, PackageService $packages, ReminderService $service): JsonResponse
    {
        Gate::authorize('update', $packages->find($id));

        return $this->successResponse(new PackageResource($service->remindNow($id)), $this->message('reminder_sent'));
    }
}
