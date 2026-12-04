<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Controllers\Clm;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Contracts\Application\Commands\CreateContractVersionCommand;
use Modules\Contracts\Application\Commands\CreateContractVersionHandler;
use Modules\Contracts\Application\Commands\DraftContractFromTemplateCommand;
use Modules\Contracts\Application\Commands\DraftContractFromTemplateHandler;
use Modules\Contracts\Application\Commands\ExecuteContractRenewalAndIndexationCommand;
use Modules\Contracts\Application\Commands\ExecuteContractRenewalAndIndexationHandler;
use Modules\Contracts\Application\Commands\RecordContractDoubleSignatureArt1341Command;
use Modules\Contracts\Application\Commands\RecordContractDoubleSignatureArt1341Handler;
use Modules\Contracts\Application\Commands\RecordContractTerminationNoticeCommand;
use Modules\Contracts\Application\Commands\RecordContractTerminationNoticeHandler;
use Modules\Contracts\Application\Commands\SendContractForESignatureCommand;
use Modules\Contracts\Application\Commands\SendContractForESignatureHandler;
use Modules\Contracts\Application\Commands\SignContractPrimaryCommand;
use Modules\Contracts\Application\Commands\SignContractPrimaryHandler;
use Modules\Contracts\Application\Commands\UpdateContractAgreementCommand;
use Modules\Contracts\Application\Commands\UpdateContractAgreementHandler;
use Modules\Contracts\Application\Queries\GetContractDetailHandler;
use Modules\Contracts\Application\Queries\GetContractDetailQuery;
use Modules\Contracts\Application\Queries\GetContractsPaginatedHandler;
use Modules\Contracts\Application\Queries\GetContractsPaginatedQuery;
use Modules\Contracts\Application\Queries\GetUpcomingCancellationNoticeDeadlinesHandler;
use Modules\Contracts\Application\Queries\GetUpcomingCancellationNoticeDeadlinesQuery;
use Modules\Contracts\Http\Requests\Clm\DraftClmContractRequest;
use Modules\Contracts\Http\Requests\Clm\RecordClmTerminationNoticeRequest;
use Modules\Contracts\Http\Requests\Clm\RenewAndIndexClmContractRequest;
use Modules\Contracts\Http\Requests\Clm\SendClmSignatureRequest;
use Modules\Contracts\Http\Requests\Clm\SignClmDoubleArt1341Request;
use Modules\Contracts\Http\Requests\Clm\SignClmPrimaryRequest;
use Modules\Contracts\Http\Requests\Clm\StoreClmVersionRequest;
use Modules\Contracts\Http\Requests\Clm\UpdateClmContractRequest;
use Modules\Contracts\Http\Resources\Clm\ClmContractResource;
use Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource;
use Modules\Contracts\Http\Resources\Clm\ClmVersionResource;
use Modules\Contracts\Models\ContractAgreement;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Mod 098 Contract Lifecycle Management (CLM) HTTP API controller.
 */
final class ClmContractController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly GetContractsPaginatedHandler $listHandler,
        private readonly GetContractDetailHandler $detailHandler,
        private readonly GetUpcomingCancellationNoticeDeadlinesHandler $radarHandler,
        private readonly DraftContractFromTemplateHandler $draftHandler,
        private readonly UpdateContractAgreementHandler $updateHandler,
        private readonly CreateContractVersionHandler $versionHandler,
        private readonly SendContractForESignatureHandler $sendSignatureHandler,
        private readonly SignContractPrimaryHandler $primarySignHandler,
        private readonly RecordContractDoubleSignatureArt1341Handler $doubleSignHandler,
        private readonly RecordContractTerminationNoticeHandler $noticeHandler,
        private readonly ExecuteContractRenewalAndIndexationHandler $renewIndexHandler,
    ) {}

    #[OA\Get(
        path: '/api/v1/clm/contracts',
        operationId: 'listClmContracts',
        summary: 'List CLM contract agreements',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'CLM contracts')]
    )]
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', ContractAgreement::class);

        $paginator = $this->listHandler->handle(new GetContractsPaginatedQuery(
            status: $request->query('status') ? (string) $request->query('status') : null,
            category: $request->query('category') ? (string) $request->query('category') : null,
            counterpartyType: $request->query('counterparty_type') ? (string) $request->query('counterparty_type') : null,
            counterpartyId: $request->query('counterparty_id') ? (string) $request->query('counterparty_id') : null,
            legalEntityId: $request->query('legal_entity_id') ? (string) $request->query('legal_entity_id') : null,
            currency: $request->query('currency') ? (string) $request->query('currency') : null,
            indexationRule: $request->query('indexation_rule') ? (string) $request->query('indexation_rule') : null,
            governingLaw: $request->query('governing_law') ? (string) $request->query('governing_law') : null,
            radarBucket: $request->query('radar_bucket') ? (string) $request->query('radar_bucket') : null,
            deadlineWithinDays: $request->query('deadline_within_days') !== null ? (int) $request->query('deadline_within_days') : null,
            requiresDoubleSignatureArt1341: $request->query('requires_double_signature_art_1341') !== null
                ? filter_var($request->query('requires_double_signature_art_1341'), FILTER_VALIDATE_BOOLEAN)
                : null,
            search: $request->query('search') ? (string) $request->query('search') : null,
            perPage: (int) $request->query('per_page', 25),
        ));

        return $this->successResponse(
            ClmContractResource::collection(collect($paginator->items())),
            'CLM Contracts',
            meta: [
                'current_page' => $paginator->currentPage(),
                'last_page' => $paginator->lastPage(),
                'per_page' => $paginator->perPage(),
                'total' => $paginator->total(),
            ],
        );
    }

    #[OA\Get(
        path: '/api/v1/clm/contracts/cancellation-radar',
        operationId: 'getClmCancellationRadar',
        summary: 'Cancellation notice deadline radar (30/60/90 days + overdue)',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Cancellation radar buckets')]
    )]
    public function cancellationRadar(Request $request): JsonResponse
    {
        $this->authorize('viewAny', ContractAgreement::class);

        $asOf = $request->query('as_of') ? CarbonImmutable::parse((string) $request->query('as_of')) : null;
        $legalEntityId = $request->query('legal_entity_id') ? (string) $request->query('legal_entity_id') : null;

        $radar = $this->radarHandler->handle(new GetUpcomingCancellationNoticeDeadlinesQuery($asOf, $legalEntityId));

        return $this->successResponse($radar, 'Cancellation Radar');
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts',
        operationId: 'draftClmContract',
        summary: 'Draft a new CLM contract from templates',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 201, description: 'Draft created')]
    )]
    public function store(DraftClmContractRequest $request): JsonResponse
    {
        $this->authorize('create', ContractAgreement::class);
        $data = $request->validated();

        $contract = $this->draftHandler->handle(new DraftContractFromTemplateCommand(
            tenantId: (string) $this->tenantContext->getTenantId(),
            legalEntityId: $data['legal_entity_id'] ?? null,
            contractNumber: $data['contract_number'] ?? null,
            title: (string) $data['title'],
            description: $data['description'] ?? null,
            counterpartyType: (string) $data['counterparty_type'],
            counterpartyId: $data['counterparty_id'] ?? null,
            counterpartyName: $data['counterparty_name'] ?? null,
            category: (string) $data['category'],
            effectiveDate: (string) $data['effective_date'],
            initialEndDate: $data['initial_end_date'] ?? null,
            renewalType: (string) $data['renewal_type'],
            renewalTermMonths: isset($data['renewal_term_months']) ? (int) $data['renewal_term_months'] : null,
            terminationNoticeDays: (int) $data['termination_notice_days'],
            totalContractValue: (string) $data['total_contract_value'],
            currency: (string) $data['currency'],
            indexationRule: (string) $data['indexation_rule'],
            indexationPercentage: isset($data['indexation_percentage']) ? (string) $data['indexation_percentage'] : null,
            nextIndexationDate: $data['next_indexation_date'] ?? null,
            governingLaw: (string) $data['governing_law'],
            ownerUserId: $data['owner_user_id'] ?? null,
            requiresDoubleSignatureArt1341: (bool) ($data['requires_double_signature_art_1341'] ?? false),
            clauseTemplateIds: array_values($data['clause_template_ids'] ?? []),
            customClauses: array_values($data['custom_clauses'] ?? []),
            metadata: $data['metadata'] ?? null,
            actorUserId: (string) $request->user()?->id,
            locale: app()->getLocale(),
        ));

        return $this->successResponse(new ClmContractResource($contract), 'Contract drafted', Response::HTTP_CREATED);
    }

    #[OA\Get(
        path: '/api/v1/clm/contracts/{id}',
        operationId: 'showClmContract',
        summary: 'Get 360° detail of a CLM contract agreement',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Contract 360 detail')]
    )]
    public function show(string $id): JsonResponse
    {
        $detail = $this->detailHandler->handle(new GetContractDetailQuery($id));
        $this->authorize('view', $detail['contract']);

        return $this->successResponse([
            'contract' => new ClmContractResource($detail['contract']),
            'days_until_cancellation_deadline' => $detail['days_until_cancellation_deadline'],
            'radar_bucket' => $detail['radar_bucket'],
            'financial_summary' => $detail['financial_summary'],
        ], 'Contract detail');
    }

    #[OA\Put(
        path: '/api/v1/clm/contracts/{id}',
        operationId: 'updateClmContract',
        summary: 'Update CLM contract terms or clauses and snapshot a new version',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Contract updated')]
    )]
    public function update(UpdateClmContractRequest $request, string $id): JsonResponse
    {
        $model = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $model);

        $data = $request->validated();
        $clauses = $data['clauses'] ?? null;
        $summary = $data['change_summary'] ?? null;
        unset($data['clauses'], $data['change_summary']);

        $contract = $this->updateHandler->handle(new UpdateContractAgreementCommand(
            contractId: $id,
            attributes: $data,
            clauses: $clauses,
            changeSummary: $summary,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmContractResource($contract), 'Contract updated');
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/versions',
        operationId: 'storeClmContractVersion',
        summary: 'Create a manual version snapshot (Mod 007)',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 201, description: 'Version recorded')]
    )]
    public function storeVersion(StoreClmVersionRequest $request, string $id): JsonResponse
    {
        $model = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $model);
        $data = $request->validated();

        $version = $this->versionHandler->handle(new CreateContractVersionCommand(
            contractId: $id,
            changeSummary: (string) $data['change_summary'],
            diffPayload: $data['diff_payload'] ?? null,
            documentFileId: $data['document_file_id'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmVersionResource($version), 'Version recorded', Response::HTTP_CREATED);
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/send-signature',
        operationId: 'sendClmContractForSignature',
        summary: 'Send CLM contract for e-signature (Mod 036)',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Sent for e-signature')]
    )]
    public function sendForSignature(SendClmSignatureRequest $request, string $id): JsonResponse
    {
        $model = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $model);
        $data = $request->validated();

        $workflow = $this->sendSignatureHandler->handle(new SendContractForESignatureCommand(
            contractId: $id,
            signerName: (string) $data['signer_name'],
            signerEmail: (string) $data['signer_email'],
            jurisdictionOverride: $data['jurisdiction'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmSignatureWorkflowResource($workflow), 'Sent for e-signature');
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/signatures/primary',
        operationId: 'signClmContractPrimary',
        summary: 'Record primary electronic signature',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Primary signature recorded')]
    )]
    public function signPrimary(SignClmPrimaryRequest $request, string $id): JsonResponse
    {
        $model = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $model);
        $data = $request->validated();

        $workflow = $this->primarySignHandler->handle(new SignContractPrimaryCommand(
            contractId: $id,
            signerName: $data['signer_name'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmSignatureWorkflowResource($workflow), 'Primary signature recorded');
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/signatures/double-art-1341',
        operationId: 'signClmContractDoubleArt1341',
        summary: 'Record distinct second signature for Art. 1341-1342 c.c. onerous clauses',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Double signature Art. 1341 recorded')]
    )]
    public function signDoubleArt1341(SignClmDoubleArt1341Request $request, string $id): JsonResponse
    {
        $model = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $model);
        $data = $request->validated();

        $workflow = $this->doubleSignHandler->handle(new RecordContractDoubleSignatureArt1341Command(
            contractId: $id,
            acknowledgedClauseIds: array_values($data['acknowledged_clause_ids']),
            acknowledgmentConfirmed: (bool) $data['acknowledgment_confirmed'],
            acknowledgmentText: $data['acknowledgment_text'] ?? null,
            signerName: $data['signer_name'] ?? null,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmSignatureWorkflowResource($workflow), 'Art. 1341 double signature recorded');
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/termination-notice',
        operationId: 'recordClmTerminationNotice',
        summary: 'Record formal contract termination notice (Disdetta)',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Termination notice recorded')]
    )]
    public function recordTerminationNotice(RecordClmTerminationNoticeRequest $request, string $id): JsonResponse
    {
        $model = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $model);
        $data = $request->validated();

        $contract = $this->noticeHandler->handle(new RecordContractTerminationNoticeCommand(
            contractId: $id,
            noticeSentDate: (string) $data['notice_sent_date'],
            noticeMethod: (string) $data['notice_method'],
            protocolReference: $data['protocol_reference'] ?? null,
            attachmentId: $data['attachment_id'] ?? null,
            strictDeadlineCheck: (bool) ($data['strict_deadline_check'] ?? false),
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmContractResource($contract), 'Termination notice recorded');
    }

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/renew-index',
        operationId: 'renewAndIndexClmContract',
        summary: 'Execute contract renewal and CH_LIK / IT_ISTAT_FOI indexation',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'Contract renewed and indexed')]
    )]
    public function renewAndIndex(RenewAndIndexClmContractRequest $request, string $id): JsonResponse
    {
        $model = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $model);
        $data = $request->validated();

        $contract = $this->renewIndexHandler->handle(new ExecuteContractRenewalAndIndexationCommand(
            contractId: $id,
            newEndDate: $data['new_end_date'] ?? null,
            explicitIndexationPercentage: isset($data['indexation_percentage']) ? (string) $data['indexation_percentage'] : null,
            isAutomatic: false,
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmContractResource($contract), 'Contract renewed and indexed');
    }
}
