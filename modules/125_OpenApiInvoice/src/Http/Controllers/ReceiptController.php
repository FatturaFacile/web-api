<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\OpenApiInvoice\Application\Queries\OpenApiInvoiceQueries;
use Modules\OpenApiInvoice\Application\Services\ReceiptService;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;
use Modules\OpenApiInvoice\Domain\Support\ReceiptQueueWindow;
use Modules\OpenApiInvoice\Http\Controllers\Concerns\InteractsWithOpenApiInvoice;
use Modules\OpenApiInvoice\Http\Requests\CreateReceiptRequest;
use Modules\OpenApiInvoice\Http\Requests\NoInputRequest;
use Modules\OpenApiInvoice\Http\Requests\ReturnReceiptItemsRequest;
use Modules\OpenApiInvoice\Http\Resources\ReceiptResource;
use Modules\OpenApiInvoice\Models\OaiReceipt;
use OpenApi\Attributes as OA;

/**
 * Italian electronic receipts (`receipt` = IT-receipts) and e-receipts (`e-receipt` = IT-e-receipts): issue, list, read, return,
 * void and returnable items. Documents issued between 23:55 and 00:00 (Europe/Rome) are flagged: the Agency queues them.
 */
final class ReceiptController extends Controller
{
    use ApiResponse;
    use InteractsWithOpenApiInvoice;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/openapi-invoice/receipts/{kind}', operationId: 'openapiInvoiceListReceipts', summary: 'List the receipts or e-receipts (local mirror)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt']))], responses: [new OA\Response(response: 200, description: 'Receipts')])]
    public function index(string $kind, OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiReceipt::class);

        return $this->paged($queries->receipts(['kind' => ReceiptKind::fromSegment($kind)->value] + $this->filters(), $this->perPage()), ReceiptResource::class);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/receipts/{kind}', operationId: 'openapiInvoiceCreateReceipt', summary: 'Issue a receipt or e-receipt (POST /IT-receipts, /IT-e-receipts)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt']))], responses: [new OA\Response(response: 201, description: 'Issued receipt')])]
    public function store(string $kind, CreateReceiptRequest $request, ReceiptService $service): JsonResponse
    {
        Gate::authorize('create', OaiReceipt::class);

        $receipt = $service->create($request->kind(), $request->receipt());

        return $this->successResponse(new ReceiptResource($receipt), $this->message('receipt_created'), 201, ['queue_window' => ReceiptQueueWindow::describe()]);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/receipts/{kind}/sync', operationId: 'openapiInvoiceSyncReceipts', summary: 'Pull the remote receipt list (GET /IT-receipts, /IT-e-receipts)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt']))], responses: [new OA\Response(response: 200, description: 'Synchronisation result')])]
    public function sync(string $kind, NoInputRequest $request, ReceiptService $service): JsonResponse
    {
        Gate::authorize('create', OaiReceipt::class);

        return $this->successResponse($service->sync(ReceiptKind::fromSegment($kind)), $this->message('synced'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/receipts/{kind}/{id}', operationId: 'openapiInvoiceShowReceipt', summary: 'Show a receipt or e-receipt', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt'])), new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Receipt')])]
    public function show(string $kind, string $id, ReceiptService $service): JsonResponse
    {
        $receipt = $service->find($id);
        Gate::authorize('view', $receipt);

        return $this->successResponse(new ReceiptResource($receipt), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/receipts/{kind}/{id}/refresh', operationId: 'openapiInvoiceRefreshReceipt', summary: 'Read the receipt again from the API (GET /IT-receipts/{id}, /IT-e-receipts/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt'])), new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Refreshed receipt')])]
    public function refresh(string $kind, string $id, NoInputRequest $request, ReceiptService $service): JsonResponse
    {
        $receipt = $service->find($id);
        Gate::authorize('update', $receipt);

        return $this->successResponse(new ReceiptResource($service->refresh($receipt)), $this->message('refreshed'));
    }

    #[OA\Patch(path: '/api/v1/openapi-invoice/receipts/{kind}/{id}/return', operationId: 'openapiInvoiceReturnReceiptItems', summary: 'Return products of a sale, partially or totally (PATCH /IT-receipts/{id}, /IT-e-receipts/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt'])), new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Sale after the return')])]
    public function returnItems(string $kind, string $id, ReturnReceiptItemsRequest $request, ReceiptService $service): JsonResponse
    {
        $receipt = $service->find($id);
        Gate::authorize('update', $receipt);

        return $this->successResponse(new ReceiptResource($service->returnItems($receipt, $request->returnedItems(), $request->origin())), $this->message('receipt_returned'), 200, ['queue_window' => ReceiptQueueWindow::describe()]);
    }

    #[OA\Delete(path: '/api/v1/openapi-invoice/receipts/{kind}/{id}', operationId: 'openapiInvoiceVoidReceipt', summary: 'Cancel (void) a receipt or e-receipt (DELETE /IT-receipts/{id}, /IT-e-receipts/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt'])), new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Voided receipt')])]
    public function void(string $kind, string $id, NoInputRequest $request, ReceiptService $service): JsonResponse
    {
        $receipt = $service->find($id);
        Gate::authorize('delete', $receipt);

        return $this->successResponse(new ReceiptResource($service->void($receipt)), $this->message('receipt_voided'), 200, ['queue_window' => ReceiptQueueWindow::describe()]);
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/receipts/{kind}/{id}/returnable-items', operationId: 'openapiInvoiceReturnableItems', summary: 'Items of an e-receipt that can still be returned (GET /IT-e-receipts/{id}/returnable-items)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'kind', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receipt', 'e-receipt'])), new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Returnable items')])]
    public function returnableItems(string $kind, string $id, ReceiptService $service): JsonResponse
    {
        $receipt = $service->find($id);
        Gate::authorize('view', $receipt);

        return $this->successResponse($service->returnableItems($receipt), $this->message('listed'));
    }
}
