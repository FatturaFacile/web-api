<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DockScheduling\Application\Services\DwellLedger;
use Modules\DockScheduling\Application\Services\YardService;
use Modules\DockScheduling\Http\Controllers\Concerns\ResolvesDockContext;
use Modules\DockScheduling\Http\Requests\CallToDockRequest;
use Modules\DockScheduling\Http\Requests\ForceMajeureRequest;
use Modules\DockScheduling\Models\DockAppointment;
use OpenApi\Attributes as OA;

/**
 * Live yard board, call to dock, milestones (start / completion of the operations, gate exit) and the feed of the yard display.
 */
final class YardController extends Controller
{
    use ApiResponse;
    use ResolvesDockContext;

    public function __construct(private readonly YardService $yard, private readonly DwellLedger $ledger) {}

    #[OA\Get(path: '/api/v1/dock-scheduling/yard/board', operationId: 'dockSchedulingYardBoard', summary: 'Trucks waiting, at the docks, expected and late, with the grace period countdown', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Yard board')])]
    public function board(): JsonResponse
    {
        Gate::authorize('viewAny', DockAppointment::class);

        return $this->successResponse($this->yard->board());
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/yard-display', operationId: 'dockSchedulingYardDisplay', summary: 'Feed of the yard LED / TV display: plate and dock of the trucks called', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Calls')])]
    public function display(): JsonResponse
    {
        Gate::authorize('viewAny', DockAppointment::class);

        return $this->successResponse($this->yard->display());
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/yard/{appointmentId}/call-to-dock', operationId: 'dockSchedulingYardCallToDock', summary: 'Call a waiting truck to a dock and notify the driver', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'appointmentId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Yard card'), new OA\Response(response: 409, description: 'dock_busy or not_waiting_in_yard')])]
    public function callToDock(CallToDockRequest $request, string $appointmentId): JsonResponse
    {
        $data = $request->validated();
        $card = $this->yard->callToDock(DockAppointment::query()->findOrFail($appointmentId), $data['dock_id'] ?? null, array_values((array) ($data['channels'] ?? [])), $this->userId($request));

        return $this->successResponse($card, $this->message('CALLED'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/yard/{appointmentId}/start-operations', operationId: 'dockSchedulingYardStartOperations', summary: 'Start loading / unloading (OPERATIONS_STARTED)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'appointmentId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Yard card')])]
    public function startOperations(Request $request, string $appointmentId): JsonResponse
    {
        Gate::authorize('operate', DockAppointment::class);

        return $this->successResponse($this->yard->startOperations(DockAppointment::query()->findOrFail($appointmentId), $this->userId($request)), $this->message('OPERATIONS_STARTED'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/yard/{appointmentId}/complete-operations', operationId: 'dockSchedulingYardCompleteOperations', summary: 'Complete loading / unloading (OPERATIONS_COMPLETED)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'appointmentId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Yard card')])]
    public function completeOperations(Request $request, string $appointmentId): JsonResponse
    {
        Gate::authorize('operate', DockAppointment::class);

        return $this->successResponse($this->yard->completeOperations(DockAppointment::query()->findOrFail($appointmentId), $this->userId($request)), $this->message('OPERATIONS_COMPLETED'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/yard/{appointmentId}/gate-exit', operationId: 'dockSchedulingYardGateExit', summary: 'Confirm the gate exit of the truck (EXITED_GATE)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'appointmentId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Yard card')])]
    public function gateExit(Request $request, string $appointmentId): JsonResponse
    {
        Gate::authorize('operate', DockAppointment::class);

        return $this->successResponse($this->yard->gateExit(DockAppointment::query()->findOrFail($appointmentId), $this->userId($request)), $this->message('GATE_EXIT'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/yard/{appointmentId}/force-majeure', operationId: 'dockSchedulingYardForceMajeure', summary: 'Flag the stay as force majeure: the demurrage is not claimable', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'appointmentId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Yard card')])]
    public function forceMajeure(ForceMajeureRequest $request, string $appointmentId): JsonResponse
    {
        $appointment = DockAppointment::query()->findOrFail($appointmentId);
        $this->ledger->markForceMajeure($appointment, (string) $request->validated()['reason']);

        return $this->successResponse($this->yard->card($this->yard->reload($appointment)), $this->message('SAVED'));
    }
}
