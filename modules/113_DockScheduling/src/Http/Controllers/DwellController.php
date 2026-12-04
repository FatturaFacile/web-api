<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DockScheduling\Application\Services\DwellReportService;
use Modules\DockScheduling\Http\Controllers\Concerns\ResolvesDockContext;
use Modules\DockScheduling\Http\Requests\DwellFilterRequest;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\DwellTimeLog;
use OpenApi\Attributes as OA;

/**
 * Dwell time compliance and demurrage audit.
 */
final class DwellController extends Controller
{
    use ApiResponse;
    use ResolvesDockContext;

    public function __construct(private readonly DwellReportService $reports) {}

    #[OA\Get(path: '/api/v1/dock-scheduling/dwell-records', operationId: 'dockSchedulingDwellRecords', summary: 'Dwell time records with the milestones and the liability classification', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Records')])]
    public function index(DwellFilterRequest $request): JsonResponse
    {
        $paging = $this->paging($request);
        $page = $this->reports->paginate($request->validated(), $paging['page'], $paging['per_page']);
        $records = $page->getCollection()->map(fn (DwellTimeLog $log): array => $this->reports->record($log))->values()->all();

        return $this->successResponse($records, 'OK', 200, ['page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]);
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/dwell-records/kpis', operationId: 'dockSchedulingDwellKpis', summary: 'On-time carrier rate, average dwell, breaches over the grace period and rejected claims', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'KPIs')])]
    public function kpis(DwellFilterRequest $request): JsonResponse
    {
        return $this->successResponse($this->reports->kpis($request->validated()));
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/dwell-records/{appointmentId}/certificate', operationId: 'dockSchedulingDwellCertificate', summary: 'Certified dwell time certificate of an appointment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'appointmentId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Certificate')])]
    public function certificate(string $appointmentId): JsonResponse
    {
        Gate::authorize('viewAny', DockAppointment::class);

        return $this->successResponse($this->reports->certificate(DockAppointment::query()->findOrFail($appointmentId)));
    }
}
