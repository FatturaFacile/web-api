<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PagoPaEbillHub\Application\Commands\IngestPagoPaRtReceiptCommand;
use Modules\PagoPaEbillHub\Application\Commands\IngestPagoPaRtReceiptHandler;
use Modules\PagoPaEbillHub\Application\Commands\ReconcilePagoPaFdrFlowWithBankStatementCommand;
use Modules\PagoPaEbillHub\Application\Commands\ReconcilePagoPaFdrFlowWithBankStatementHandler;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\PagoPaEbillHub\Http\Requests\IngestPayloadRequest;
use Modules\PagoPaEbillHub\Http\Requests\ManualReconcileRequest;
use Modules\PagoPaEbillHub\Http\Resources\FdrFlowResource;
use Modules\PagoPaEbillHub\Http\Resources\RtReceiptResource;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlow;
use Modules\PagoPaEbillHub\Models\PagoPaRtReceipt;
use OpenApi\Attributes as OA;

/**
 * Telematic receipts (RT) and PSP reporting flows (FDR): upload and listing, and the reconciliation of a flow with the bank statement.
 */
final class ReceiptAndFlowController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fiscal/pagopa/rt-receipts', operationId: 'pagopaRtReceiptsIndex', summary: 'Telematic receipts (filter by config_id, reconciliation_status, debt_position_id, iuv)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Receipts')])]
    public function receipts(): JsonResponse
    {
        Gate::authorize('viewAny', PagoPaRtReceipt::class);
        $query = PagoPaRtReceipt::query()->orderByDesc('payment_timestamp');

        foreach (['config_id', 'reconciliation_status', 'debt_position_id', 'iuv'] as $field) {
            if (! empty($this->filters()[$field])) {
                $query->where($field, (string) $this->filters()[$field]);
            }
        }

        return $this->paged($query->paginate($this->perPage()), RtReceiptResource::class);
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/rt-receipts', operationId: 'pagopaRtReceiptsIngest', summary: 'Ingest a telematic receipt (XML or JSON, body or file): matches the position and books the collection', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 201, description: 'Receipt')])]
    public function ingestReceipt(IngestPayloadRequest $request, IngestPagoPaRtReceiptHandler $handler): JsonResponse
    {
        Gate::authorize('create', PagoPaRtReceipt::class);

        $receipt = $handler->handle(new IngestPagoPaRtReceiptCommand($request->payloadText(), $request->payloadFormat(), (string) $request->validated('config_id'), $this->userId()));

        return $this->createdResponse(new RtReceiptResource($receipt), $this->message('receipt_ingested'));
    }

    #[OA\Get(path: '/api/v1/fiscal/pagopa/fdr-flows', operationId: 'pagopaFdrFlowsIndex', summary: 'PSP reporting flows (filter by config_id, reconciliation_status, from, to)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Flows')])]
    public function flows(): JsonResponse
    {
        Gate::authorize('viewAny', PagoPaFdrFlow::class);
        $filters = $this->filters();
        $query = PagoPaFdrFlow::query()->orderByDesc('flow_date');

        foreach (['config_id', 'reconciliation_status'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['from'])) {
            $query->whereDate('flow_date', '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('flow_date', '<=', (string) $filters['to']);
        }

        return $this->paged($query->paginate($this->perPage()), FdrFlowResource::class);
    }

    #[OA\Get(path: '/api/v1/fiscal/pagopa/fdr-flows/{id}', operationId: 'pagopaFdrFlowsShow', summary: 'A reporting flow with its payment lines', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Flow')])]
    public function showFlow(string $id): JsonResponse
    {
        $flow = PagoPaFdrFlow::query()->with('items')->findOrFail($id);
        Gate::authorize('view', $flow);

        return $this->successResponse(new FdrFlowResource($flow), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/fdr-flows/import', operationId: 'pagopaFdrFlowsImport', summary: 'Import a reporting flow (XML or JSON, body or file) and reconcile it with the receipts and the bank statement', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 201, description: 'Flow')])]
    public function importFlow(IngestPayloadRequest $request, ReconcilePagoPaFdrFlowWithBankStatementHandler $handler): JsonResponse
    {
        Gate::authorize('create', PagoPaFdrFlow::class);

        $flow = $handler->handle(new ReconcilePagoPaFdrFlowWithBankStatementCommand($request->payloadText(), $request->payloadFormat(), (string) $request->validated('config_id'), null, null, $this->userId()));

        return $this->createdResponse(new FdrFlowResource($flow), $this->message('flow_imported'));
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/fdr-flows/{id}/reconcile', operationId: 'pagopaFdrFlowsReconcile', summary: 'Run (or override with a chosen bank credit) the reconciliation of a flow', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Flow')])]
    public function reconcileFlow(string $id, ManualReconcileRequest $request, ReconcilePagoPaFdrFlowWithBankStatementHandler $handler): JsonResponse
    {
        Gate::authorize('update', PagoPaFdrFlow::query()->findOrFail($id));

        $flow = $handler->handle(new ReconcilePagoPaFdrFlowWithBankStatementCommand(null, 'xml', null, $id, $request->validated('bank_statement_line_id'), $this->userId()));

        return $this->successResponse(new FdrFlowResource($flow), $this->message('flow_reconciled'));
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/reconciliation/manual', operationId: 'pagopaReconciliationManual', summary: 'Manual override of the cockpit: link a reporting flow to a bank credit', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Flow')])]
    public function manual(ManualReconcileRequest $request, ReconcilePagoPaFdrFlowWithBankStatementHandler $handler): JsonResponse
    {
        $flowId = (string) $request->validated('fdr_flow_id');

        if ($flowId === '') {
            throw HubException::because('flow_not_found', [], 404);
        }

        Gate::authorize('update', PagoPaFdrFlow::query()->findOrFail($flowId));

        $flow = $handler->handle(new ReconcilePagoPaFdrFlowWithBankStatementCommand(null, 'xml', null, $flowId, $request->validated('bank_statement_line_id'), $this->userId()));

        return $this->successResponse(new FdrFlowResource($flow), $this->message('flow_reconciled'));
    }
}
