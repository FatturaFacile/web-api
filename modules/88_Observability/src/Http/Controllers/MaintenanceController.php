<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Observability\Application\Commands\DeleteMaintenanceWindowCommand;
use Modules\Observability\Application\Commands\DeleteMaintenanceWindowHandler;
use Modules\Observability\Application\Commands\SaveMaintenanceWindowCommand;
use Modules\Observability\Application\Commands\SaveMaintenanceWindowHandler;
use Modules\Observability\Application\Queries\AlertingQueries;
use Modules\Observability\Http\Requests\NoInputRequest;
use Modules\Observability\Http\Requests\SaveMaintenanceWindowRequest;
use Modules\Observability\Http\Resources\PayloadResource;
use OpenApi\Attributes as OA;

/**
 * Scheduled maintenance announced on the public status page.
 */
final class MaintenanceController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => []]];

    #[OA\Get(path: '/api/v1/admin/observability/maintenance-windows', operationId: 'observabilityMaintenanceIndex', summary: 'Scheduled maintenance windows', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Windows')])]
    public function index(NoInputRequest $request, AlertingQueries $queries): JsonResponse
    {
        return $this->successResponse(PayloadResource::collection($queries->maintenanceWindows()), __('observability.messages.listed'));
    }

    #[OA\Post(path: '/api/v1/admin/observability/maintenance-windows', operationId: 'observabilityMaintenanceStore', summary: 'Schedules a maintenance window', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 201, description: 'Created'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(SaveMaintenanceWindowRequest $request, SaveMaintenanceWindowHandler $handler, AlertingQueries $queries): JsonResponse
    {
        $id = (string) $handler->handle(new SaveMaintenanceWindowCommand(null, $request->validated()));

        return $this->createdResponse(new PayloadResource(collect($queries->maintenanceWindows())->firstWhere('id', $id)), __('observability.messages.created'));
    }

    #[OA\Put(path: '/api/v1/admin/observability/maintenance-windows/{id}', operationId: 'observabilityMaintenanceUpdate', summary: 'Changes a maintenance window', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Updated'), new OA\Response(response: 404, description: 'Not found')])]
    public function update(string $id, SaveMaintenanceWindowRequest $request, SaveMaintenanceWindowHandler $handler, AlertingQueries $queries): JsonResponse
    {
        if ($handler->handle(new SaveMaintenanceWindowCommand($id, $request->validated())) === null) {
            return $this->notFound();
        }

        return $this->successResponse(new PayloadResource(collect($queries->maintenanceWindows())->firstWhere('id', $id)), __('observability.messages.saved'));
    }

    #[OA\Delete(path: '/api/v1/admin/observability/maintenance-windows/{id}', operationId: 'observabilityMaintenanceDestroy', summary: 'Cancels a maintenance window', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Deleted'), new OA\Response(response: 404, description: 'Not found')])]
    public function destroy(string $id, NoInputRequest $request, DeleteMaintenanceWindowHandler $handler): JsonResponse
    {
        return $handler->handle(new DeleteMaintenanceWindowCommand($id)) ? $this->successResponse(null, __('observability.messages.deleted')) : $this->notFound();
    }

    private function notFound(): JsonResponse
    {
        return $this->problemDetailsResponse(__('observability.errors.not_found_title'), __('observability.errors.not_found'), 404);
    }
}
