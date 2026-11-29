<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Actions\CompletePoolServiceVisitAndDeductChemicalsAction;
use Modules\PoolWellness\Application\Commands\CompleteServiceVisitCommand;
use Modules\PoolWellness\Application\Handlers\VisitHandler;
use Modules\PoolWellness\Application\Queries\VisitQueries;
use Modules\PoolWellness\Application\Services\VisitReportBuilder;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Http\Requests\CompleteVisitRequest;
use Modules\PoolWellness\Http\Requests\UpdateVisitRequest;
use Modules\PoolWellness\Http\Resources\VisitResource;
use Modules\PoolWellness\Models\ServiceVisit;
use OpenApi\Attributes as OA;

/**
 * Service visits: listing, rescheduling, execution with van stock deduction and the customer visit report.
 */
final class VisitController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/visits', operationId: 'poolWellnessVisitsIndex', summary: 'Service visits filtered by status, type, installation, zone and dates', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Visits')])]
    public function index(VisitQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ServiceVisit::class);
        $page = $queries->search($this->filters(), $this->perPage());
        $names = $queries->technicians($page->items());

        return $this->listed(array_map(static fn (ServiceVisit $visit): array => (new VisitResource($visit, $names))->resolve(), $page->items()), $this->pageMeta($page));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/visits/{id}', operationId: 'poolWellnessVisitsShow', summary: 'One visit with consumables and water log', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Visit')])]
    public function show(string $id, VisitQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ServiceVisit::class);
        $visit = $queries->find($id);

        return $this->successResponse((new VisitResource($visit, $queries->technicians([$visit])))->resolve(), $this->message('loaded'));
    }

    #[OA\Patch(path: '/api/v1/verticals/pool-wellness/visits/{id}', operationId: 'poolWellnessVisitsUpdate', summary: 'Reschedule, reassign or cancel a planned visit', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Visit')])]
    public function update(string $id, UpdateVisitRequest $request, VisitHandler $handler, VisitQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $handler->update($id, $request->validated());
        $visit = $queries->find($id);

        return $this->successResponse((new VisitResource($visit, $queries->technicians([$visit])))->resolve(), $this->message('visit_updated'));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/visits/{id}/complete', operationId: 'poolWellnessVisitsComplete', summary: 'Complete a visit: water log, checklist, photos, van stock deduction and billable lines', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Completed visit')])]
    public function complete(string $id, CompleteVisitRequest $request, CompletePoolServiceVisitAndDeductChemicalsAction $action, VisitQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $data = $request->validated();
        $result = $action->execute(new CompleteServiceVisitCommand(
            $id,
            $data['completed_at'] ?? null,
            $data['readings'] ?? null,
            array_values((array) ($data['checklist'] ?? [])),
            array_values((array) ($data['consumables'] ?? [])),
            $data['van_warehouse_id'] ?? null,
            array_values((array) ($data['photos'] ?? [])),
            $data['technician_notes'] ?? null,
            isset($data['backwash_performed']) ? (bool) $data['backwash_performed'] : null,
            isset($data['water_makeup_m3']) ? (float) $data['water_makeup_m3'] : null,
            $this->userId(),
        ));

        return $this->successResponse([
            'visit' => (new VisitResource($result['visit'], $queries->technicians([$result['visit']])))->resolve(),
            'billable_lines' => $result['billable_lines'],
            'stock_movements' => $result['stock_movements'],
        ], $this->message('visit_completed'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/visits/{id}/report', operationId: 'poolWellnessVisitsReport', summary: 'Customer visit report (JSON)', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Report')])]
    public function report(string $id, VisitQueries $queries, VisitReportBuilder $reports): JsonResponse
    {
        Gate::authorize('viewAny', ServiceVisit::class);

        return $this->successResponse($reports->build($queries->find($id)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/visits/{id}/report/print', operationId: 'poolWellnessVisitsReportPrint', summary: 'Customer visit report as printable, PDF-ready HTML', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'HTML report')])]
    public function print(string $id, VisitQueries $queries, VisitReportBuilder $reports): Response
    {
        Gate::authorize('viewAny', ServiceVisit::class);

        return response($reports->html($reports->build($queries->find($id))), 200, ['Content-Type' => 'text/html; charset=UTF-8']);
    }
}
