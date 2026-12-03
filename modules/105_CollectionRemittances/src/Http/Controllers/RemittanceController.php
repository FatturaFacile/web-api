<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\CollectionRemittances\Application\Commands\CreateInvoiceAdvanceOrFactoringBatchHandler;
use Modules\CollectionRemittances\Application\Commands\GenerateCollectionRemittanceFileHandler;
use Modules\CollectionRemittances\Application\Commands\SettleMaturedRemittanceItemsCommand;
use Modules\CollectionRemittances\Application\Commands\SettleMaturedRemittanceItemsHandler;
use Modules\CollectionRemittances\Application\Queries\GetCollectionRemittanceBatchDetailQuery;
use Modules\CollectionRemittances\Application\Queries\GetCollectionRemittanceBatchesQuery;
use Modules\CollectionRemittances\Application\Queries\GetRemittanceEligibleInstallmentsQuery;
use Modules\CollectionRemittances\Application\Services\BatchService;
use Modules\CollectionRemittances\Application\Services\RemittancePlanner;
use Modules\CollectionRemittances\Http\Controllers\Concerns\InteractsWithCollections;
use Modules\CollectionRemittances\Http\Requests\SettleMaturedRequest;
use Modules\CollectionRemittances\Http\Requests\StoreFinancingBatchRequest;
use Modules\CollectionRemittances\Http\Requests\StoreRemittanceRequest;
use Modules\CollectionRemittances\Http\Resources\RemittanceBatchResource;
use Modules\CollectionRemittances\Http\Resources\RemittanceItemResource;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Remittance batches (distinte di incasso e smobilizzo): the eligible receivables, the simulation, the creation with the bank file and the Prima Nota,
 * the invoice advance and factoring batches, the file download, the submission, the recall of a receivable and the maturity settlement.
 */
final class RemittanceController extends Controller
{
    use ApiResponse;
    use InteractsWithCollections;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/collection-remittances/eligible-installments', operationId: 'collectionEligibleInstallments', summary: 'Open receivables a remittance can take, with the mandate / ABI-CAB validation', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Eligible installments')])]
    public function eligible(Request $request, GetRemittanceEligibleInstallmentsQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', CollectionRemittanceBatch::class);

        return $this->successResponse($query($request->query()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/remittances/simulate', operationId: 'collectionRemittanceSimulate', summary: 'Totals, advance, interest and credit line impact of a remittance, without writing', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function simulate(StoreRemittanceRequest $request, RemittancePlanner $planner): JsonResponse
    {
        Gate::authorize('create', CollectionRemittanceBatch::class);

        return $this->successResponse($planner->simulate($request->toCommand($this->userId())), $this->message('simulated'));
    }

    #[OA\Get(path: '/api/v1/collection-remittances/remittances', operationId: 'collectionRemittancesIndex', summary: 'Remittance batches', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Batches')])]
    public function index(Request $request, GetCollectionRemittanceBatchesQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', CollectionRemittanceBatch::class);

        return $this->paged($query($request->query(), $this->perPage()), RemittanceBatchResource::class);
    }

    #[OA\Post(path: '/api/v1/collection-remittances/remittances', operationId: 'collectionRemittancesStore', summary: 'Create a remittance: validate, draw the credit line, post the Prima Nota and generate the bank file', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 201, description: 'Batch created')])]
    public function store(StoreRemittanceRequest $request, GenerateCollectionRemittanceFileHandler $handler): JsonResponse
    {
        Gate::authorize('create', CollectionRemittanceBatch::class);

        return $this->successResponse(new RemittanceBatchResource($handler->handle($request->toCommand($this->userId()))), $this->message('batch_created'), Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/collection-remittances/remittances/advance-factoring', operationId: 'collectionAdvanceFactoringStore', summary: 'Create an invoice advance (SBF) or factoring batch', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 201, description: 'Batch created')])]
    public function storeFinancing(StoreFinancingBatchRequest $request, CreateInvoiceAdvanceOrFactoringBatchHandler $handler): JsonResponse
    {
        Gate::authorize('create', CollectionRemittanceBatch::class);

        return $this->successResponse(new RemittanceBatchResource($handler->handle($request->toCommand($this->userId()))), $this->message('batch_created'), Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/collection-remittances/remittances/settle-matured', operationId: 'collectionRemittancesSettleMatured', summary: 'Settle the matured items of the batches', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Settlement summary')])]
    public function settleMatured(SettleMaturedRequest $request, SettleMaturedRemittanceItemsHandler $handler): JsonResponse
    {
        Gate::authorize('create', CollectionRemittanceBatch::class);

        $summary = $handler->handle(new SettleMaturedRemittanceItemsCommand(
            asOf: (string) ($request->validated('as_of') ?? now()->toDateString()),
            batchId: $request->validated('batch_id'),
            userId: $this->userId(),
        ));

        return $this->successResponse($summary, $this->message('settled'));
    }

    #[OA\Get(path: '/api/v1/collection-remittances/remittances/{id}', operationId: 'collectionRemittancesShow', summary: 'A batch with its items', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Batch')])]
    public function show(string $id, GetCollectionRemittanceBatchDetailQuery $query): JsonResponse
    {
        $batch = $query($id);
        Gate::authorize('view', $batch);

        return $this->successResponse(new RemittanceBatchResource($batch), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/remittances/{id}/generate-file', operationId: 'collectionRemittancesGenerateFile', summary: 'Generate the bank file of a batch again', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Batch')])]
    public function generateFile(string $id, BatchService $batches, GenerateCollectionRemittanceFileHandler $handler): JsonResponse
    {
        Gate::authorize('update', $batches->find($id));

        return $this->successResponse(new RemittanceBatchResource($handler->regenerate($id)), $this->message('file_generated'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/remittances/{id}/submit', operationId: 'collectionRemittancesSubmit', summary: 'Mark the batch as submitted to the bank', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Batch')])]
    public function submit(string $id, BatchService $batches): JsonResponse
    {
        Gate::authorize('update', $batches->find($id));

        return $this->successResponse(new RemittanceBatchResource($batches->submit($id, $this->userId())), $this->message('batch_submitted'));
    }

    #[OA\Get(path: '/api/v1/collection-remittances/remittances/{id}/download', operationId: 'collectionRemittancesDownload', summary: 'Download a generated file of the batch (kind: main, assifact, fatturapa_cession, cession_bordereau)', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'The file')])]
    public function download(Request $request, string $id, BatchService $batches): Response
    {
        Gate::authorize('view', $batches->find($id));
        $file = $batches->file($id, (string) $request->query('kind', 'main'));

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['name'].'"',
            'X-Content-Type-Options' => 'nosniff',
        ]);
    }

    #[OA\Post(path: '/api/v1/collection-remittances/remittance-items/{id}/recall', operationId: 'collectionRemittanceItemsRecall', summary: 'Recall a receivable before the bank collects it', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Item')])]
    public function recall(string $id, BatchService $batches): JsonResponse
    {
        Gate::authorize('create', CollectionRemittanceBatch::class);

        return $this->successResponse(new RemittanceItemResource($batches->recallItem($id, $this->userId())), $this->message('item_recalled'));
    }
}
