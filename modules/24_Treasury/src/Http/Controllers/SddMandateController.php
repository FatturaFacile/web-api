<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Storage;
use Illuminate\Validation\ValidationException;
use Modules\Treasury\Http\Requests\AmendSddMandateRequest;
use Modules\Treasury\Http\Requests\SddMandateDocumentRequest;
use Modules\Treasury\Http\Requests\SddReasonRequest;
use Modules\Treasury\Http\Requests\SddSedaRequest;
use Modules\Treasury\Http\Requests\SddSedaResponseRequest;
use Modules\Treasury\Http\Requests\StoreSddMandateRequest;
use Modules\Treasury\Http\Resources\SddMandateResource;
use Modules\Treasury\Http\Resources\SedaMessageResource;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SedaMessage;
use Modules\Treasury\Services\Sdd\SddMandateService;
use Modules\Treasury\Services\Sdd\SedaAlignmentService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * SEPA Direct Debit mandates (Core and B2B): registry, lifecycle, consent log and SEDA alignment with the debtor bank.
 */
final class SddMandateController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly SddMandateService $mandates, private readonly SedaAlignmentService $seda) {}

    #[OA\Get(
        path: '/api/v1/treasury/sdd/mandates',
        operationId: 'listTreasurySddMandates',
        description: 'SDD mandates of the company, newest signature first.',
        summary: 'List SDD mandates',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [
            new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'scheme', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'customer_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [new OA\Response(response: 200, description: 'Mandates', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function index(Request $request): JsonResponse
    {
        $mandates = $this->mandates->list(
            is_string($request->query('status')) ? $request->query('status') : null,
            is_string($request->query('scheme')) ? $request->query('scheme') : null,
            is_string($request->query('customer_id')) ? $request->query('customer_id') : null,
        );

        return $this->successResponse(SddMandateResource::collection($mandates));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/mandates',
        operationId: 'createTreasurySddMandate',
        description: 'Registers a mandate signed by a customer and writes the consent to the immutable log.',
        summary: 'Create an SDD mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 201, description: 'Mandate', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function store(StoreSddMandateRequest $request): JsonResponse
    {
        $mandate = $this->mandates->create($request->validated(), (string) $request->user()?->id);

        return $this->successResponse(new SddMandateResource($mandate), __('treasury_sdd.messages.mandate_created'), Response::HTTP_CREATED);
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/mandates/{id}',
        operationId: 'showTreasurySddMandate',
        description: 'A mandate with its consent log.',
        summary: 'Show an SDD mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Mandate', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new SddMandateResource(SddMandate::query()->with('events')->findOrFail($id)));
    }

    #[OA\Put(
        path: '/api/v1/treasury/sdd/mandates/{id}',
        operationId: 'amendTreasurySddMandate',
        description: 'Amends the debtor account, name, mandate reference or notice period; the previous values are kept and the SEDA alignment is required again.',
        summary: 'Amend an SDD mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Mandate', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function update(AmendSddMandateRequest $request, string $id): JsonResponse
    {
        $mandate = $this->mandates->amend(SddMandate::query()->findOrFail($id), $request->validated(), (string) $request->user()?->id);

        return $this->successResponse(new SddMandateResource($mandate->load('events')), __('treasury_sdd.messages.mandate_amended'));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/mandates/{id}/suspend',
        operationId: 'suspendTreasurySddMandate',
        description: 'Suspends an active mandate: no collection is made until it is reactivated.',
        summary: 'Suspend an SDD mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Mandate', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function suspend(SddReasonRequest $request, string $id): JsonResponse
    {
        $mandate = $this->mandates->suspend(SddMandate::query()->findOrFail($id), (string) $request->validated('reason'), (string) $request->user()?->id);

        return $this->successResponse(new SddMandateResource($mandate->load('events')));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/mandates/{id}/reactivate',
        operationId: 'reactivateTreasurySddMandate',
        description: 'Reactivates a suspended mandate.',
        summary: 'Reactivate an SDD mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Mandate', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function reactivate(Request $request, string $id): JsonResponse
    {
        $mandate = $this->mandates->reactivate(SddMandate::query()->findOrFail($id), (string) $request->user()?->id);

        return $this->successResponse(new SddMandateResource($mandate->load('events')));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/mandates/{id}/revoke',
        operationId: 'revokeTreasurySddMandate',
        description: 'Revokes a mandate for good; the revocation is written to the consent log.',
        summary: 'Revoke an SDD mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Mandate', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function revoke(SddReasonRequest $request, string $id): JsonResponse
    {
        $mandate = $this->mandates->revoke(SddMandate::query()->findOrFail($id), (string) $request->validated('reason'), (string) $request->user()?->id);

        return $this->successResponse(new SddMandateResource($mandate->load('events')));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/mandates/expire',
        operationId: 'expireTreasurySddMandates',
        description: 'Expires the mandates whose validity ended or that were not used for 36 months.',
        summary: 'Expire stale SDD mandates',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 200, description: 'Number of expired mandates', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function expire(): JsonResponse
    {
        return $this->successResponse(['expired' => $this->mandates->expireStale()]);
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/mandates/{id}/document',
        operationId: 'attachTreasurySddMandateDocument',
        description: 'Attaches the signed mandate document.',
        summary: 'Attach the signed mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object'))),
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Mandate', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function attachDocument(SddMandateDocumentRequest $request, string $id): JsonResponse
    {
        $mandate = $this->mandates->attachDocument(SddMandate::query()->findOrFail($id), $request->file('document'), (string) $request->user()?->id);

        return $this->successResponse(new SddMandateResource($mandate->load('events')));
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/mandates/{id}/document',
        operationId: 'downloadTreasurySddMandateDocument',
        description: 'The signed mandate document.',
        summary: 'Download the signed mandate',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'File')]
    )]
    public function document(string $id): StreamedResponse
    {
        $mandate = SddMandate::query()->findOrFail($id);

        if ($mandate->document_path === null || ! Storage::disk('local')->exists($mandate->document_path)) {
            throw ValidationException::withMessages(['document' => __('treasury_sdd.errors.no_document')]);
        }

        return Storage::disk('local')->download($mandate->document_path, (string) $mandate->document_name);
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/seda-messages',
        operationId: 'listTreasurySedaMessages',
        description: 'SEDA alignment messages, optionally of one mandate.',
        summary: 'List SEDA messages',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'mandate_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Messages', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function sedaMessages(Request $request): JsonResponse
    {
        $mandateId = $request->query('mandate_id');

        return $this->successResponse(SedaMessageResource::collection($this->seda->history(is_string($mandateId) ? $mandateId : null)));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/mandates/{id}/seda',
        operationId: 'requestTreasurySedaAlignment',
        description: 'Creates the SEDA activation, modification or cancellation request for a mandate.',
        summary: 'Request a SEDA alignment',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 201, description: 'Message', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function requestSeda(SddSedaRequest $request, string $id): JsonResponse
    {
        $message = $this->seda->request(SddMandate::query()->findOrFail($id), (string) $request->validated('type'), $request->validated('reason'), (string) $request->user()?->id);

        return $this->successResponse(new SedaMessageResource($message), __('treasury_sdd.messages.seda_requested'), Response::HTTP_CREATED);
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/seda-messages/{id}/download',
        operationId: 'downloadTreasurySedaMessage',
        description: 'The XML of an outgoing SEDA message.',
        summary: 'Download a SEDA message',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'File')]
    )]
    public function downloadSeda(string $id): \Illuminate\Http\Response
    {
        $message = SedaMessage::query()->findOrFail($id);

        return response((string) $message->payload, 200, [
            'Content-Type' => 'application/xml; charset=UTF-8',
            'Content-Disposition' => 'attachment; filename="'.$message->reference.'.xml"',
        ]);
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/seda-responses',
        operationId: 'importTreasurySedaResponse',
        description: 'Imports a mandate acceptance report of the debtor bank, or records one answer by hand.',
        summary: 'Import SEDA responses',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object'))),
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 200, description: 'Result', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function importSedaResponse(SddSedaResponseRequest $request): JsonResponse
    {
        $userId = (string) $request->user()?->id;

        if ($request->hasFile('file')) {
            $result = $this->seda->importResponse((string) file_get_contents((string) $request->file('file')?->getRealPath()), $userId);

            return $this->successResponse($result, __('treasury_sdd.messages.seda_imported'));
        }

        $message = $this->seda->settle(SedaMessage::query()->findOrFail($request->validated('message_id')), (bool) $request->validated('accepted'), $request->validated('code'), null, $userId);

        return $this->successResponse(new SedaMessageResource($message), __('treasury_sdd.messages.seda_imported'));
    }
}
