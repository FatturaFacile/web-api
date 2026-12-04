<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Services\PatrolService;
use Modules\PrivateSecurityVigilance\Application\Services\ShiftService;
use Modules\PrivateSecurityVigilance\Domain\Enums\ShiftStatus;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Http\Requests\AcknowledgeRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\SaveShiftRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\ShiftStatusRequest;
use Modules\PrivateSecurityVigilance\Http\Resources\ShiftResource;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use OpenApi\Attributes as OA;

/**
 * H24 shift planning, shift lifecycle and the man-down alert. A guard whose mandatory credentials are missing or expired is refused with a 422 problem that
 * lists every violation.
 */
final class ShiftController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/private-security/guard-shifts', operationId: 'privateSecurityShiftsIndex', summary: 'Shifts (filters: from, to, guard_id, site_id, service_type, shift_status)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Shifts')])]
    public function index(ShiftService $shifts): JsonResponse
    {
        Gate::authorize('viewAny', GuardShiftSchedule::class);

        return $this->paged($shifts->list($this->filters(), $this->perPage(50)), ShiftResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/guard-shifts', operationId: 'privateSecurityShiftsStore', summary: 'Plan a shift (blocked with 422 when the guard credentials are missing or expired)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Shift'), new OA\Response(response: 422, description: 'Compliance block')])]
    public function store(SaveShiftRequest $request, ShiftService $shifts): JsonResponse
    {
        Gate::authorize('create', GuardShiftSchedule::class);

        return $this->createdResponse(new ShiftResource($shifts->create($request->validated())->load(['securityGuard', 'site', 'tour'])), $this->message('shift_saved'));
    }

    #[OA\Get(path: '/api/v1/private-security/guard-shifts/{id}', operationId: 'privateSecurityShiftsShow', summary: 'Shift', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Shift')])]
    public function show(string $id, ShiftService $shifts): JsonResponse
    {
        $shift = $shifts->find($id);
        Gate::authorize('view', $shift);

        return $this->successResponse(new ShiftResource($shift), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/private-security/guard-shifts/{id}', operationId: 'privateSecurityShiftsUpdate', summary: 'Change or reassign a shift (the credential check runs again)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Shift'), new OA\Response(response: 422, description: 'Compliance block')])]
    public function update(SaveShiftRequest $request, string $id, ShiftService $shifts): JsonResponse
    {
        Gate::authorize('update', $shifts->find($id));

        return $this->successResponse(new ShiftResource($shifts->update($id, $request->validated())), $this->message('shift_saved'));
    }

    #[OA\Delete(path: '/api/v1/private-security/guard-shifts/{id}', operationId: 'privateSecurityShiftsDestroy', summary: 'Remove a planned or cancelled shift', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, ShiftService $shifts): JsonResponse
    {
        Gate::authorize('delete', $shifts->find($id));
        $shifts->delete($id);

        return $this->successResponse(null, $this->message('shift_deleted'));
    }

    #[OA\Post(path: '/api/v1/private-security/guard-shifts/{id}/status', operationId: 'privateSecurityShiftsStatus', summary: 'Confirm, start, complete, miss or cancel a shift', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Shift')])]
    public function status(ShiftStatusRequest $request, string $id, ShiftService $shifts): JsonResponse
    {
        Gate::authorize('update', $shifts->find($id));
        $data = $request->validated();

        return $this->successResponse(new ShiftResource($shifts->transition($id, ShiftStatus::from($data['status']), $data['handover_notes'] ?? null)), $this->message('shift_status_changed'));
    }

    #[OA\Post(path: '/api/v1/private-security/guard-shifts/{id}/man-down', operationId: 'privateSecurityShiftsManDown', summary: 'Man-down panic: raises the critical alert of the operations room', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Shift')])]
    public function manDown(string $id, ShiftService $shifts): JsonResponse
    {
        Gate::authorize('update', $shifts->find($id));

        return $this->successResponse(new ShiftResource($shifts->triggerManDown($id, $this->userId())), $this->message('man_down_triggered'));
    }

    #[OA\Post(path: '/api/v1/private-security/guard-shifts/{id}/man-down/acknowledge', operationId: 'privateSecurityShiftsManDownAcknowledge', summary: 'The operations room acknowledges the man-down emergency', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Shift')])]
    public function acknowledgeManDown(AcknowledgeRequest $request, string $id, ShiftService $shifts): JsonResponse
    {
        Gate::authorize('update', $shifts->find($id));

        return $this->successResponse(new ShiftResource($shifts->acknowledgeManDown($id, $this->userId(), $request->validated('resolution_notes'))), $this->message('man_down_acknowledged'));
    }

    #[OA\Get(path: '/api/v1/private-security/guard-shifts/{id}/patrol-progress', operationId: 'privateSecurityShiftsPatrolProgress', summary: 'Live progress of the patrol of a shift: every checkpoint with its latest scan', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Progress')])]
    public function patrolProgress(string $id, ShiftService $shifts, PatrolService $patrols): JsonResponse
    {
        $shift = $shifts->find($id);
        Gate::authorize('view', $shift);

        return $this->successResponse($patrols->progress($shift), $this->message('loaded'));
    }
}
