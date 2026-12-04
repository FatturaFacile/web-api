<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Validation\ValidationException;
use Modules\Treasury\Http\Requests\GenerateSddPreNotificationsRequest;
use Modules\Treasury\Http\Requests\SddCandidatesRequest;
use Modules\Treasury\Http\Requests\SddReturnImportRequest;
use Modules\Treasury\Http\Requests\SddSettleRequest;
use Modules\Treasury\Http\Requests\StoreSddBatchRequest;
use Modules\Treasury\Http\Requests\StoreSddPreNotificationRequest;
use Modules\Treasury\Http\Requests\StoreSddReturnRequest;
use Modules\Treasury\Http\Resources\SddCollectionBatchResource;
use Modules\Treasury\Http\Resources\SddPreNotificationResource;
use Modules\Treasury\Http\Resources\SddReturnEventResource;
use Modules\Treasury\Models\SddCollectionBatch;
use Modules\Treasury\Models\SddCollectionItem;
use Modules\Treasury\Models\SddPreNotification;
use Modules\Treasury\Models\SddReturnEvent;
use Modules\Treasury\Services\Sdd\SddCollectionBatchService;
use Modules\Treasury\Services\Sdd\SddPreNotificationService;
use Modules\Treasury\Services\Sdd\SddReturnProcessor;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * SEPA Direct Debit collections: receivables to collect, advance notices, collection batches (pain.008) and the returns
 * (pain.002 and unpaid notices).
 */
final class SddCollectionController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly SddPreNotificationService $notifications,
        private readonly SddCollectionBatchService $batches,
        private readonly SddReturnProcessor $returns,
    ) {}

    #[OA\Get(
        path: '/api/v1/treasury/sdd/candidates',
        operationId: 'listTreasurySddCandidates',
        description: 'Open receivables of customers with an active mandate of the scheme, due by the collection date, with the state of their advance notice.',
        summary: 'List receivables to collect by direct debit',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [
            new OA\Parameter(name: 'collection_date', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'date')),
            new OA\Parameter(name: 'scheme', in: 'query', required: true, schema: new OA\Schema(type: 'string', enum: ['CORE', 'B2B'])),
        ],
        responses: [new OA\Response(response: 200, description: 'Receivables', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function candidates(SddCandidatesRequest $request): JsonResponse
    {
        $rows = $this->notifications->candidates(CarbonImmutable::parse((string) $request->validated('collection_date'))->startOfDay(), (string) $request->validated('scheme'), $request->validated('customer_id'));

        return $this->successResponse(array_map(static fn (array $row): array => [
            'receivable_item_id' => $row['receivable']->id,
            'customer_id' => $row['receivable']->customer_id,
            'document_number' => $row['receivable']->document_number,
            'due_date' => $row['receivable']->due_date->toDateString(),
            'amount' => $row['amount'],
            'currency' => $row['receivable']->currency,
            'mandate_id' => $row['mandate']->id,
            'mandate_reference' => $row['mandate']->mandate_reference,
            'debtor_name' => $row['mandate']->debtor_name,
            'notice_days' => $row['mandate']->notice_days,
            'notice_valid' => $row['notice_valid'],
            'notified_at' => $row['notification']?->notified_at->toIso8601String(),
        ], $rows));
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/prenotifications',
        operationId: 'listTreasurySddPreNotifications',
        description: 'The advance notices sent to debtors.',
        summary: 'List SDD pre-notifications',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'mandate_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Notices', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function prenotifications(Request $request): JsonResponse
    {
        $mandateId = $request->query('mandate_id');

        return $this->successResponse(SddPreNotificationResource::collection($this->notifications->history(is_string($mandateId) ? $mandateId : null)));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/prenotifications',
        operationId: 'createTreasurySddPreNotification',
        description: 'Sends and records the advance notice of one direct debit.',
        summary: 'Send an SDD pre-notification',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 201, description: 'Notice', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function notify(StoreSddPreNotificationRequest $request): JsonResponse
    {
        $notice = $this->notifications->notifyReceivable((string) $request->validated('receivable_item_id'), CarbonImmutable::parse((string) $request->validated('collection_date')), (string) ($request->validated('channel') ?? SddPreNotification::CHANNEL_EMAIL), (string) $request->user()?->id);

        return $this->successResponse(new SddPreNotificationResource($notice), __('treasury_sdd.messages.prenotification_sent'), Response::HTTP_CREATED);
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/prenotifications/generate',
        operationId: 'generateTreasurySddPreNotifications',
        description: 'Sends the advance notices still missing for the receivables collectable on a date.',
        summary: 'Generate the SDD pre-notifications',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 200, description: 'Counts', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function generateNotifications(GenerateSddPreNotificationsRequest $request): JsonResponse
    {
        $result = $this->notifications->notifyAll(CarbonImmutable::parse((string) $request->validated('collection_date'))->startOfDay(), (string) $request->validated('scheme'), (string) ($request->validated('channel') ?? SddPreNotification::CHANNEL_EMAIL), (string) $request->user()?->id);

        return $this->successResponse($result, __('treasury_sdd.messages.prenotifications_generated'));
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/batches',
        operationId: 'listTreasurySddBatches',
        description: 'SDD collection batches, newest collection date first.',
        summary: 'List SDD batches',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string'))],
        responses: [new OA\Response(response: 200, description: 'Batches', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function listBatches(Request $request): JsonResponse
    {
        $status = $request->query('status');

        return $this->successResponse(SddCollectionBatchResource::collection($this->batches->list(is_string($status) ? $status : null)));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/batches',
        operationId: 'createTreasurySddBatch',
        description: 'Builds a draft collection batch from open receivables of one scheme and collection date; every debit needs a valid advance notice unless the batch is released from it.',
        summary: 'Create an SDD batch',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        responses: [
            new OA\Response(response: 201, description: 'Batch', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'A receivable cannot be collected', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function storeBatch(StoreSddBatchRequest $request): JsonResponse
    {
        $batch = $this->batches->create($request->validated(), (string) $request->user()?->id);

        return $this->successResponse(new SddCollectionBatchResource($batch), __('treasury_sdd.messages.batch_created'), Response::HTTP_CREATED);
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/batches/{id}',
        operationId: 'showTreasurySddBatch',
        description: 'A batch with its debits.',
        summary: 'Show an SDD batch',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Batch', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function showBatch(string $id): JsonResponse
    {
        return $this->successResponse(new SddCollectionBatchResource(SddCollectionBatch::query()->with('items')->findOrFail($id)));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/batches/{id}/export',
        operationId: 'exportTreasurySddBatch',
        description: 'Builds the pain.008.001.02 file, validates it against the schema and moves the mandates from FRST to RCUR.',
        summary: 'Export an SDD batch',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Batch', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function exportBatch(string $id): JsonResponse
    {
        return $this->successResponse(new SddCollectionBatchResource($this->batches->export(SddCollectionBatch::query()->findOrFail($id))), __('treasury_sdd.messages.batch_exported'));
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/batches/{id}/download',
        operationId: 'downloadTreasurySddBatch',
        description: 'The exported pain.008 file.',
        summary: 'Download an SDD batch file',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'File')]
    )]
    public function downloadBatch(string $id): \Illuminate\Http\Response
    {
        $batch = SddCollectionBatch::query()->findOrFail($id)->makeVisible('xml_content');

        if ($batch->xml_content === null) {
            throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.batch_not_exported')]);
        }

        return response((string) $batch->xml_content, 200, [
            'Content-Type' => 'application/xml; charset=UTF-8',
            'Content-Disposition' => 'attachment; filename="'.$batch->batch_reference.'.xml"',
            'X-Content-SHA256' => (string) $batch->xml_sha256,
        ]);
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/batches/{id}/submit',
        operationId: 'submitTreasurySddBatch',
        description: 'Records that the exported file was sent to the bank.',
        summary: 'Mark an SDD batch as submitted',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Batch', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function submitBatch(string $id): JsonResponse
    {
        return $this->successResponse(new SddCollectionBatchResource($this->batches->submit(SddCollectionBatch::query()->findOrFail($id))));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/batches/{id}/cancel',
        operationId: 'cancelTreasurySddBatch',
        description: 'Cancels a batch that was not sent to the bank.',
        summary: 'Cancel an SDD batch',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Batch', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function cancelBatch(string $id): JsonResponse
    {
        return $this->successResponse(new SddCollectionBatchResource($this->batches->cancel(SddCollectionBatch::query()->findOrFail($id))));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/batches/{id}/settle',
        operationId: 'settleTreasurySddBatch',
        description: 'Books the credit of the batch: bank account against customers, and the payment on every receivable.',
        summary: 'Settle an SDD batch',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Batch', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function settleBatch(SddSettleRequest $request, string $id): JsonResponse
    {
        $batch = $this->batches->settle(SddCollectionBatch::query()->findOrFail($id), $request->validated('value_date'), (string) $request->user()?->id);

        return $this->successResponse(new SddCollectionBatchResource($batch), __('treasury_sdd.messages.batch_settled'));
    }

    #[OA\Get(
        path: '/api/v1/treasury/sdd/returns',
        operationId: 'listTreasurySddReturns',
        description: 'The unpaid, rejected and refunded direct debits already processed.',
        summary: 'List SDD returns',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 200, description: 'Returns', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function listReturns(): JsonResponse
    {
        return $this->successResponse(SddReturnEventResource::collection(SddReturnEvent::query()->latest('processed_at')->limit(500)->get()));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/returns/import',
        operationId: 'importTreasurySddReturns',
        description: 'Reads a pain.002 file and processes every rejected direct debit: the receivable is reopened, the ledger reversed and the mandate updated.',
        summary: 'Import SDD returns',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object'))),
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 200, description: 'Result', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function importReturns(SddReturnImportRequest $request): JsonResponse
    {
        $file = $request->file('file');
        $result = $this->returns->import((string) file_get_contents((string) $file?->getRealPath()), $file?->getClientOriginalName(), (string) ($request->validated('bank_fee') ?? '0'), $request->validated('value_date'), (string) $request->user()?->id);

        return $this->successResponse([
            'processed' => $result['processed'],
            'already_processed' => $result['already_processed'],
            'unmatched' => $result['unmatched'],
            'events' => SddReturnEventResource::collection($result['events']),
        ], __('treasury_sdd.messages.returns_imported'));
    }

    #[OA\Post(
        path: '/api/v1/treasury/sdd/returns',
        operationId: 'createTreasurySddReturn',
        description: 'Records one returned direct debit from an unpaid notice of the bank.',
        summary: 'Record an SDD return',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury SDD'],
        responses: [new OA\Response(response: 201, description: 'Return', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function storeReturn(StoreSddReturnRequest $request): JsonResponse
    {
        $item = SddCollectionItem::query()->findOrFail($request->validated('collection_item_id'));
        $event = $this->returns->record($item, (string) $request->validated('reason_code'), $request->validated('description'), (string) ($request->validated('bank_fee') ?? '0'), (string) ($request->validated('value_date') ?? CarbonImmutable::today()->toDateString()), null, (string) $request->user()?->id);

        return $this->successResponse(new SddReturnEventResource($event), __('treasury_sdd.messages.return_recorded'), Response::HTTP_CREATED);
    }
}
