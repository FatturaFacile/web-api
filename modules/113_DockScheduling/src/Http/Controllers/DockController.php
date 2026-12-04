<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DockScheduling\Application\Services\AvailabilityService;
use Modules\DockScheduling\Application\Services\DockService;
use Modules\DockScheduling\Http\Controllers\Concerns\ResolvesDockContext;
use Modules\DockScheduling\Http\Requests\AvailabilityRequest;
use Modules\DockScheduling\Http\Requests\DockListRequest;
use Modules\DockScheduling\Http\Requests\SaveDockRequest;
use Modules\DockScheduling\Http\Requests\SlotEstimateRequest;
use Modules\DockScheduling\Http\Resources\LoadingDockResource;
use Modules\DockScheduling\Models\LoadingDock;
use OpenApi\Attributes as OA;

/**
 * Loading docks, the slot duration calculator and the availability matrix of the calendar.
 */
final class DockController extends Controller
{
    use ApiResponse;
    use ResolvesDockContext;

    public function __construct(private readonly DockService $docks, private readonly AvailabilityService $availability) {}

    #[OA\Get(path: '/api/v1/dock-scheduling/docks', operationId: 'dockSchedulingDocksList', summary: 'List the loading docks', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Docks')])]
    public function index(DockListRequest $request): JsonResponse
    {
        $filters = $request->validated();

        return $this->successResponse(LoadingDockResource::collection($this->docks->all($filters)));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/docks', operationId: 'dockSchedulingDocksCreate', summary: 'Create a loading dock', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 201, description: 'Dock created'), new OA\Response(response: 422, description: 'Validation or dock_code_taken')])]
    public function store(SaveDockRequest $request): JsonResponse
    {
        return $this->createdResponse(new LoadingDockResource($this->docks->create($request->validated(), $this->userId($request))), $this->message('SAVED'));
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/docks/{id}', operationId: 'dockSchedulingDocksShow', summary: 'A loading dock', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Dock')])]
    public function show(string $id): JsonResponse
    {
        Gate::authorize('viewAny', LoadingDock::class);

        return $this->successResponse(new LoadingDockResource($this->docks->find($id)));
    }

    #[OA\Put(path: '/api/v1/dock-scheduling/docks/{id}', operationId: 'dockSchedulingDocksUpdate', summary: 'Change a loading dock', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Dock saved')])]
    public function update(SaveDockRequest $request, string $id): JsonResponse
    {
        return $this->successResponse(new LoadingDockResource($this->docks->update(LoadingDock::query()->findOrFail($id), $request->validated(), $this->userId($request))), $this->message('SAVED'));
    }

    #[OA\Delete(path: '/api/v1/dock-scheduling/docks/{id}', operationId: 'dockSchedulingDocksDelete', summary: 'Delete a dock without open appointments', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Dock deleted'), new OA\Response(response: 409, description: 'dock_has_open_appointments')])]
    public function destroy(Request $request, string $id): JsonResponse
    {
        Gate::authorize('manage', LoadingDock::class);
        $this->docks->delete(LoadingDock::query()->findOrFail($id), $this->userId($request));

        return $this->successResponse(null, $this->message('DELETED'));
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/slot-estimate', operationId: 'dockSchedulingSlotEstimate', summary: 'Minutes a load needs on a dock (base + pallets + parcels, rounded to the grid)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Estimate')])]
    public function estimate(SlotEstimateRequest $request): JsonResponse
    {
        $data = $request->validated();
        $dock = ! empty($data['loading_dock_id']) ? $this->docks->find((string) $data['loading_dock_id']) : null;

        return $this->successResponse($this->availability->estimate($dock, (int) ($data['pallet_count'] ?? 0), (int) ($data['parcel_count'] ?? 0)));
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/availability', operationId: 'dockSchedulingAvailability', summary: 'Open windows, free slots and bookings per dock for a day', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Availability matrix')])]
    public function availability(AvailabilityRequest $request): JsonResponse
    {
        return $this->successResponse($this->availability->matrix($request->validated()));
    }
}
