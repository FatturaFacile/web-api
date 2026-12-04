<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ReturnableTransportItems\Application\Services\SanitationComplianceService;
use Modules\ReturnableTransportItems\Http\Controllers\Concerns\InteractsWithRti;
use Modules\ReturnableTransportItems\Http\Requests\CompleteCycleRequest;
use Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest;
use Modules\ReturnableTransportItems\Http\Requests\OpenCycleRequest;
use Modules\ReturnableTransportItems\Http\Resources\CycleResource;
use Modules\ReturnableTransportItems\Http\Resources\UnitResource;
use Modules\ReturnableTransportItems\Models\RtiSanitationCycle;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;
use OpenApi\Attributes as OA;

/**
 * Sanitation, allergen decontamination and ADR periodic inspection: the queue of the units and the cycles with their certificates.
 */
final class SanitationController extends Controller
{
    use ApiResponse;
    use InteractsWithRti;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/rti/sanitation/queue', operationId: 'rtiSanitationQueue', summary: 'Units waiting for a wash or an inspection, or whose ADR inspection falls due soon', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Queue')])]
    public function queue(ListFilterRequest $request, SanitationComplianceService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiSanitationCycle::class);

        return $this->paged($service->queue($request->validated(), $this->perPage()), UnitResource::class);
    }

    #[OA\Get(path: '/api/v1/rti/sanitation/cycles', operationId: 'rtiSanitationCyclesIndex', summary: 'Sanitation and inspection cycles', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Cycles')])]
    public function cycles(ListFilterRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', RtiSanitationCycle::class);
        $filters = $request->validated();

        $page = RtiSanitationCycle::query()
            ->with('unit')
            ->when($filters['status'] ?? null, fn ($query, $value) => $query->where('status', $value))
            ->when($filters['rti_serialized_unit_id'] ?? null, fn ($query, $value) => $query->where('rti_serialized_unit_id', $value))
            ->orderByDesc('created_at')
            ->paginate($this->perPage());

        return $this->paged($page, CycleResource::class);
    }

    #[OA\Post(path: '/api/v1/rti/sanitation/cycles', operationId: 'rtiSanitationCyclesOpen', summary: 'Open a wash, decontamination or ADR inspection cycle for a unit', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Cycle')])]
    public function open(OpenCycleRequest $request, SanitationComplianceService $service): JsonResponse
    {
        Gate::authorize('create', RtiSanitationCycle::class);
        $data = $request->validated();
        $cycle = $service->open(RtiSerializedUnit::query()->findOrFail($data['rti_serialized_unit_id']), $data);

        return $this->createdResponse(new CycleResource($cycle->load('unit')), $this->message('cycle_opened'));
    }

    #[OA\Post(path: '/api/v1/rti/sanitation/cycles/{id}/start', operationId: 'rtiSanitationCyclesStart', summary: 'Start a scheduled cycle (the unit moves to in_sanitation)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Cycle')])]
    public function start(string $id, SanitationComplianceService $service): JsonResponse
    {
        $cycle = RtiSanitationCycle::query()->findOrFail($id);
        Gate::authorize('update', $cycle);

        return $this->successResponse(new CycleResource($service->start($cycle)->load('unit')), $this->message('cycle_started'));
    }

    #[OA\Post(path: '/api/v1/rti/sanitation/cycles/{id}/complete', operationId: 'rtiSanitationCyclesComplete', summary: 'Complete a cycle: a passed cycle resets the use counter, stamps the dates and releases the unit; a failed one quarantines it', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Cycle')])]
    public function complete(CompleteCycleRequest $request, string $id, SanitationComplianceService $service): JsonResponse
    {
        $cycle = RtiSanitationCycle::query()->findOrFail($id);
        Gate::authorize('update', $cycle);

        return $this->successResponse(new CycleResource($service->complete($cycle, $request->validated())->load('unit.type')), $this->message('cycle_completed'));
    }
}
