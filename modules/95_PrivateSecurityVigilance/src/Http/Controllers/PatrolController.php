<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Services\PatrolService;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Http\Requests\RecordScansRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\SavePatrolTourRequest;
use Modules\PrivateSecurityVigilance\Http\Resources\ScanResource;
use Modules\PrivateSecurityVigilance\Http\Resources\TourResource;
use Modules\PrivateSecurityVigilance\Models\NfcCheckpointScan;
use Modules\PrivateSecurityVigilance\Models\PatrolTour;
use OpenApi\Attributes as OA;

/**
 * Patrol tours with NFC checkpoints, the scan log (single and offline batch sync) and the missed checkpoint evaluation.
 */
final class PatrolController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/private-security/patrol-tours', operationId: 'privateSecurityToursIndex', summary: 'Patrol tours with their checkpoints', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Tours')])]
    public function index(PatrolService $patrols): JsonResponse
    {
        Gate::authorize('viewAny', PatrolTour::class);

        return $this->paged($patrols->listTours($this->filters(), $this->perPage()), TourResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/patrol-tours', operationId: 'privateSecurityToursStore', summary: 'Create a tour with its ordered NFC checkpoints', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Tour')])]
    public function store(SavePatrolTourRequest $request, PatrolService $patrols): JsonResponse
    {
        Gate::authorize('create', PatrolTour::class);

        return $this->createdResponse(new TourResource($patrols->createTour($request->validated())), $this->message('tour_saved'));
    }

    #[OA\Get(path: '/api/v1/private-security/patrol-tours/{id}', operationId: 'privateSecurityToursShow', summary: 'Tour', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Tour')])]
    public function show(string $id, PatrolService $patrols): JsonResponse
    {
        $tour = $patrols->findTour($id);
        Gate::authorize('view', $tour);

        return $this->successResponse(new TourResource($tour), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/private-security/patrol-tours/{id}', operationId: 'privateSecurityToursUpdate', summary: 'Change a tour; the checkpoints sent replace the stored ones', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Tour')])]
    public function update(SavePatrolTourRequest $request, string $id, PatrolService $patrols): JsonResponse
    {
        Gate::authorize('update', $patrols->findTour($id));

        return $this->successResponse(new TourResource($patrols->updateTour($id, $request->validated())), $this->message('tour_saved'));
    }

    #[OA\Delete(path: '/api/v1/private-security/patrol-tours/{id}', operationId: 'privateSecurityToursDestroy', summary: 'Remove a tour that no open shift uses', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, PatrolService $patrols): JsonResponse
    {
        Gate::authorize('delete', $patrols->findTour($id));
        $patrols->deleteTour($id);

        return $this->successResponse(null, $this->message('tour_deleted'));
    }

    #[OA\Get(path: '/api/v1/private-security/patrol-scans', operationId: 'privateSecurityScansIndex', summary: 'Scan log (filters: guard_shift_schedule_id, patrol_tour_id, security_guard_id, scan_status, from, to)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Scans')])]
    public function scans(PatrolService $patrols): JsonResponse
    {
        Gate::authorize('viewAny', NfcCheckpointScan::class);

        return $this->paged($patrols->scanLog($this->filters(), $this->perPage(50)), ScanResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/patrol-scans', operationId: 'privateSecurityScansStore', summary: 'Record one scan or a batch captured offline; stored scans are returned, rejected ones listed in meta.errors', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Scans')])]
    public function recordScans(RecordScansRequest $request, PatrolService $patrols): JsonResponse
    {
        Gate::authorize('create', NfcCheckpointScan::class);
        $result = $patrols->recordScans($request->validated('scans'), $this->userId());

        return $this->createdResponse(ScanResource::collection($result['scans']), $this->message('scans_recorded'), ['errors' => $result['errors'], 'stored' => count($result['scans'])]);
    }

    #[OA\Post(path: '/api/v1/private-security/patrol-tours/evaluate-missed', operationId: 'privateSecurityToursEvaluateMissed', summary: 'Detect the overdue checkpoints and alert the operations room', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Missed checkpoints')])]
    public function evaluateMissed(PatrolService $patrols): JsonResponse
    {
        Gate::authorize('create', NfcCheckpointScan::class);
        $missed = $patrols->evaluateMissed();

        return $this->successResponse(ScanResource::collection($missed), $this->message('missed_evaluated'), 200, ['missed' => count($missed)]);
    }
}
