<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Controllers\Clm;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Contracts\Application\Commands\ManageContractObligationCommand;
use Modules\Contracts\Application\Commands\ManageContractObligationHandler;
use Modules\Contracts\Application\Queries\GetContractObligationComplianceHandler;
use Modules\Contracts\Application\Queries\GetContractObligationComplianceQuery;
use Modules\Contracts\Http\Requests\Clm\CompleteClmObligationRequest;
use Modules\Contracts\Http\Requests\Clm\SaveClmObligationRequest;
use Modules\Contracts\Http\Resources\Clm\ClmObligationResource;
use Modules\Contracts\Models\ClmContractObligation;
use Modules\Contracts\Models\ContractAgreement;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

final class ClmObligationController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly GetContractObligationComplianceHandler $complianceHandler,
        private readonly ManageContractObligationHandler $manageHandler,
    ) {}

    #[OA\Get(
        path: '/api/v1/clm/obligations/compliance',
        operationId: 'getClmObligationCompliance',
        summary: 'Contract obligation compliance dashboard & filterable list',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Obligation compliance summary')]
    )]
    public function compliance(Request $request): JsonResponse
    {
        $this->authorize('viewAny', ClmContractObligation::class);

        $result = $this->complianceHandler->handle(new GetContractObligationComplianceQuery(
            contractId: $request->query('contract_id') ? (string) $request->query('contract_id') : null,
            ownerUserId: $request->query('owner_user_id') ? (string) $request->query('owner_user_id') : null,
            status: $request->query('status') ? (string) $request->query('status') : null,
            obligationType: $request->query('obligation_type') ? (string) $request->query('obligation_type') : null,
            dueWithinDays: $request->query('due_within_days') !== null ? (int) $request->query('due_within_days') : null,
            perPage: (int) $request->query('per_page', 25),
        ));

        $paginator = $result['obligations'];

        return $this->successResponse([
            'summary' => $result['summary'],
            'items' => ClmObligationResource::collection(collect($paginator->items())),
        ], 'Obligation compliance', meta: [
            'current_page' => $paginator->currentPage(),
            'last_page' => $paginator->lastPage(),
            'per_page' => $paginator->perPage(),
            'total' => $paginator->total(),
        ]);
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/obligations',
        operationId: 'storeClmObligation',
        summary: 'Create a contract obligation',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 201, description: 'Obligation created')]
    )]
    public function store(SaveClmObligationRequest $request, string $id): JsonResponse
    {
        $contract = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $contract);
        $data = $request->validated();

        $obligation = $this->manageHandler->handle(new ManageContractObligationCommand(
            action: ManageContractObligationCommand::ACTION_CREATE,
            tenantId: (string) $this->tenantContext->getTenantId(),
            contractId: $id,
            title: (string) $data['title'],
            description: $data['description'] ?? null,
            obligationType: (string) $data['obligation_type'],
            ownerUserId: $data['owner_user_id'] ?? null,
            dueDate: (string) $data['due_date'],
            recurrenceRule: $data['recurrence_rule'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmObligationResource($obligation), 'Obligation created', Response::HTTP_CREATED);
    }

    #[OA\Put(
        path: '/api/v1/clm/obligations/{obligationId}',
        operationId: 'updateClmObligation',
        summary: 'Update a contract obligation',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Obligation updated')]
    )]
    public function update(SaveClmObligationRequest $request, string $obligationId): JsonResponse
    {
        $model = ClmContractObligation::query()->findOrFail($obligationId);
        $this->authorize('update', $model);
        $data = $request->validated();

        $obligation = $this->manageHandler->handle(new ManageContractObligationCommand(
            action: ManageContractObligationCommand::ACTION_UPDATE,
            tenantId: (string) $this->tenantContext->getTenantId(),
            obligationId: $obligationId,
            title: $data['title'] ?? null,
            description: $data['description'] ?? null,
            obligationType: $data['obligation_type'] ?? null,
            ownerUserId: $data['owner_user_id'] ?? null,
            dueDate: $data['due_date'] ?? null,
            recurrenceRule: $data['recurrence_rule'] ?? null,
            status: $data['status'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmObligationResource($obligation), 'Obligation updated');
    }

    #[OA\Post(
        path: '/api/v1/clm/obligations/{obligationId}/complete',
        operationId: 'completeClmObligation',
        summary: 'Complete a contract obligation (auto-spawns next RRULE occurrence if configured)',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Obligation completed')]
    )]
    public function complete(CompleteClmObligationRequest $request, string $obligationId): JsonResponse
    {
        $model = ClmContractObligation::query()->findOrFail($obligationId);
        $this->authorize('update', $model);
        $data = $request->validated();

        $obligation = $this->manageHandler->handle(new ManageContractObligationCommand(
            action: ManageContractObligationCommand::ACTION_COMPLETE,
            tenantId: (string) $this->tenantContext->getTenantId(),
            obligationId: $obligationId,
            evidenceDocumentId: $data['evidence_document_id'] ?? null,
            completionNotes: $data['completion_notes'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmObligationResource($obligation), 'Obligation completed');
    }

    #[OA\Post(
        path: '/api/v1/clm/obligations/{obligationId}/waive',
        operationId: 'waiveClmObligation',
        summary: 'Waive a contract obligation',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Obligation waived')]
    )]
    public function waive(CompleteClmObligationRequest $request, string $obligationId): JsonResponse
    {
        $model = ClmContractObligation::query()->findOrFail($obligationId);
        $this->authorize('update', $model);
        $data = $request->validated();

        $obligation = $this->manageHandler->handle(new ManageContractObligationCommand(
            action: ManageContractObligationCommand::ACTION_WAIVE,
            tenantId: (string) $this->tenantContext->getTenantId(),
            obligationId: $obligationId,
            completionNotes: $data['completion_notes'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmObligationResource($obligation), 'Obligation waived');
    }
}
