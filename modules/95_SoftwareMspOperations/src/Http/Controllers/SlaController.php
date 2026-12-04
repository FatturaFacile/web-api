<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\SlaService;
use Modules\SoftwareMspOperations\Application\Services\TicketLookup;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\ActionRequest;
use Modules\SoftwareMspOperations\Http\Requests\ComputeCreditRequest;
use Modules\SoftwareMspOperations\Http\Requests\SaveSlaMatrixRequest;
use Modules\SoftwareMspOperations\Http\Resources\SlaCreditResource;
use Modules\SoftwareMspOperations\Http\Resources\SlaMatrixResource;
use Modules\SoftwareMspOperations\Http\Resources\TicketSlaResource;
use Modules\SoftwareMspOperations\Models\MspSlaCredit;
use Modules\SoftwareMspOperations\Models\MspTicketSla;
use Modules\SoftwareMspOperations\Models\SlaPolicyMatrix;
use OpenApi\Attributes as OA;

/**
 * SLA matrices (first response and resolution per priority P1-P4, business hours, pause statuses, penalties), the live timers of the tickets and the
 * service credits computed at the end of a period.
 */
final class SlaController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/sla-matrices', operationId: 'mspSlaMatricesIndex', summary: 'SLA matrices', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Matrices')])]
    public function matrices(SlaService $sla): JsonResponse
    {
        Gate::authorize('viewAny', SlaPolicyMatrix::class);

        return $this->listed(SlaMatrixResource::collection($sla->matrices())->resolve());
    }

    #[OA\Post(path: '/api/v1/msp/sla-matrices', operationId: 'mspSlaMatricesStore', summary: 'Create an SLA matrix', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Matrix')])]
    public function storeMatrix(SaveSlaMatrixRequest $request, SlaService $sla): JsonResponse
    {
        Gate::authorize('create', SlaPolicyMatrix::class);

        return $this->createdResponse(new SlaMatrixResource($sla->saveMatrix($request->validated(), null, $this->userId())), $this->message('matrix_saved'));
    }

    #[OA\Get(path: '/api/v1/msp/sla-matrices/{id}', operationId: 'mspSlaMatricesShow', summary: 'One SLA matrix', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function showMatrix(string $id, SlaService $sla): JsonResponse
    {
        Gate::authorize('viewAny', SlaPolicyMatrix::class);

        return $this->successResponse(new SlaMatrixResource($sla->findMatrix($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/msp/sla-matrices/{id}', operationId: 'mspSlaMatricesUpdate', summary: 'Replace an SLA matrix', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function updateMatrix(string $id, SaveSlaMatrixRequest $request, SlaService $sla): JsonResponse
    {
        Gate::authorize('update', $sla->findMatrix($id));

        return $this->successResponse(new SlaMatrixResource($sla->saveMatrix($request->validated(), $id, $this->userId())), $this->message('matrix_saved'));
    }

    #[OA\Delete(path: '/api/v1/msp/sla-matrices/{id}', operationId: 'mspSlaMatricesDestroy', summary: 'Delete an SLA matrix not used by a contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyMatrix(string $id, SlaService $sla): JsonResponse
    {
        Gate::authorize('delete', $sla->findMatrix($id));
        $sla->deleteMatrix($id, $this->userId());

        return $this->successResponse(null, $this->message('matrix_deleted'));
    }

    #[OA\Get(path: '/api/v1/msp/sla/tickets', operationId: 'mspSlaTicketsIndex', summary: 'SLA timers of the tickets', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Timers')])]
    public function timers(SlaService $sla, TicketLookup $tickets): JsonResponse
    {
        Gate::authorize('viewAny', MspTicketSla::class);
        $page = $sla->searchTimers($this->filters(), $this->perPage());
        $tickets->preload(array_map(static fn (MspTicketSla $timer): string => (string) $timer->ticket_id, $page->items()));

        return $this->listed(TicketSlaResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Get(path: '/api/v1/msp/sla/tickets/by-ticket/{ticketId}', operationId: 'mspSlaTicketShow', summary: 'SLA timers of one ticket', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Timer')])]
    public function timerOfTicket(string $ticketId, SlaService $sla): JsonResponse
    {
        Gate::authorize('viewAny', MspTicketSla::class);

        return $this->successResponse(new TicketSlaResource($sla->forTicket($ticketId)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/msp/sla/scan', operationId: 'mspSlaScan', summary: 'Run the SLA warning and breach scan now', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Counts')])]
    public function scan(ActionRequest $request, SlaService $sla): JsonResponse
    {
        Gate::authorize('create', MspTicketSla::class);

        return $this->successResponse($sla->scan(), $this->message('scan_done'));
    }

    #[OA\Get(path: '/api/v1/msp/sla/credits', operationId: 'mspSlaCreditsIndex', summary: 'Service credits', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Credits')])]
    public function credits(Request $request, SlaService $sla): JsonResponse
    {
        Gate::authorize('viewAny', MspSlaCredit::class);

        return $this->listed(SlaCreditResource::collection($sla->credits($request->query('contract_id') !== null ? (string) $request->query('contract_id') : null))->resolve());
    }

    #[OA\Post(path: '/api/v1/msp/sla/credits/compute', operationId: 'mspSlaCreditsCompute', summary: 'Compute the service credit of a contract for a period', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Credit')])]
    public function computeCredit(ComputeCreditRequest $request, SlaService $sla): JsonResponse
    {
        Gate::authorize('create', MspSlaCredit::class);
        $data = $request->validated();

        return $this->createdResponse(new SlaCreditResource($sla->computeCredit((string) $data['contract_id'], CarbonImmutable::parse((string) $data['period_start']), CarbonImmutable::parse((string) $data['period_end']), $this->userId())), $this->message('credit_computed'));
    }

    #[OA\Post(path: '/api/v1/msp/sla/credits/{id}/apply', operationId: 'mspSlaCreditsApply', summary: 'Stage a service credit on the next invoice', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Credit')])]
    public function applyCredit(string $id, ActionRequest $request, SlaService $sla): JsonResponse
    {
        Gate::authorize('update', MspSlaCredit::query()->findOrFail($id));

        return $this->successResponse(new SlaCreditResource($sla->applyCredit($id, $this->userId())), $this->message('credit_applied'));
    }

    #[OA\Post(path: '/api/v1/msp/sla/credits/{id}/waive', operationId: 'mspSlaCreditsWaive', summary: 'Waive a service credit', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Credit')])]
    public function waiveCredit(string $id, ActionRequest $request, SlaService $sla): JsonResponse
    {
        Gate::authorize('update', MspSlaCredit::query()->findOrFail($id));

        return $this->successResponse(new SlaCreditResource($sla->waiveCredit($id, $this->userId())), $this->message('credit_waived'));
    }
}
