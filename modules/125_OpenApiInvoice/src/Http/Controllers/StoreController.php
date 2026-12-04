<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\OpenApiInvoice\Application\Queries\OpenApiInvoiceQueries;
use Modules\OpenApiInvoice\Application\Services\StoreService;
use Modules\OpenApiInvoice\Http\Controllers\Concerns\InteractsWithOpenApiInvoice;
use Modules\OpenApiInvoice\Http\Requests\ActivateStoreRequest;
use Modules\OpenApiInvoice\Http\Requests\CreateCashierRequest;
use Modules\OpenApiInvoice\Http\Requests\DiscardStoreRequest;
use Modules\OpenApiInvoice\Http\Requests\NoInputRequest;
use Modules\OpenApiInvoice\Http\Requests\StoreActionRequest;
use Modules\OpenApiInvoice\Http\Resources\CashierResource;
use Modules\OpenApiInvoice\Http\Resources\StoreEventResource;
use Modules\OpenApiInvoice\Models\OaiCashier;
use Modules\OpenApiInvoice\Models\OaiStoreEvent;
use OpenApi\Attributes as OA;

/**
 * Cashiers (IT-cashiers), stores (IT-store) and the journal of store actions (IT-store-events) of the e-receipt flow.
 */
final class StoreController extends Controller
{
    use ApiResponse;
    use InteractsWithOpenApiInvoice;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/openapi-invoice/cashiers', operationId: 'openapiInvoiceListCashiers', summary: 'List the cashiers (local mirror)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Cashiers')])]
    public function cashiers(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiCashier::class);

        return $this->paged($queries->cashiers($this->perPage()), CashierResource::class);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/cashiers/sync', operationId: 'openapiInvoiceSyncCashiers', summary: 'Mirror the remote cashiers (GET /IT-cashiers)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Synchronisation result')])]
    public function syncCashiers(NoInputRequest $request, StoreService $service): JsonResponse
    {
        Gate::authorize('create', OaiCashier::class);

        return $this->successResponse($service->syncCashiers(), $this->message('synced'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/cashiers', operationId: 'openapiInvoiceCreateCashier', summary: 'Create a cashier (POST /IT-cashiers)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 201, description: 'Cashier')])]
    public function storeCashier(CreateCashierRequest $request, StoreService $service): JsonResponse
    {
        Gate::authorize('create', OaiCashier::class);

        return $this->successResponse(new CashierResource($service->createCashier($request->cashier())), $this->message('cashier_created'), 201);
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/cashiers/{id}', operationId: 'openapiInvoiceShowCashier', summary: 'Show a cashier', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Cashier')])]
    public function showCashier(string $id, StoreService $service): JsonResponse
    {
        $cashier = $service->findCashier($id);
        Gate::authorize('view', $cashier);

        return $this->successResponse(new CashierResource($cashier), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/cashiers/{id}/refresh', operationId: 'openapiInvoiceRefreshCashier', summary: 'Read the cashier again from the API (GET /IT-cashiers/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Refreshed cashier')])]
    public function refreshCashier(string $id, NoInputRequest $request, StoreService $service): JsonResponse
    {
        $cashier = $service->findCashier($id);
        Gate::authorize('update', $cashier);

        return $this->successResponse(new CashierResource($service->refreshCashier($cashier)), $this->message('refreshed'));
    }

    #[OA\Delete(path: '/api/v1/openapi-invoice/cashiers/{id}', operationId: 'openapiInvoiceDeleteCashier', summary: 'Delete a cashier (DELETE /IT-cashiers/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyCashier(string $id, NoInputRequest $request, StoreService $service): JsonResponse
    {
        $cashier = $service->findCashier($id);
        Gate::authorize('delete', $cashier);
        $service->deleteCashier($cashier);

        return $this->successResponse(null, $this->message('cashier_deleted'));
    }

    #[OA\Delete(path: '/api/v1/openapi-invoice/stores/{storeId}', operationId: 'openapiInvoiceDiscardStore', summary: 'Discard a store and its PEM (DELETE /IT-store/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'storeId', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Discarded store')])]
    public function discard(string $storeId, DiscardStoreRequest $request, StoreService $service): JsonResponse
    {
        Gate::authorize('create', OaiStoreEvent::class);

        return $this->successResponse($service->discard($storeId, $request->validated('reason')), $this->message('store_discarded'));
    }

    #[OA\Patch(path: '/api/v1/openapi-invoice/stores/{storeId}/activate', operationId: 'openapiInvoiceActivateStore', summary: '(Re)activate a store for a number of years (PATCH /IT-store/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'storeId', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Activated store')])]
    public function activate(string $storeId, ActivateStoreRequest $request, StoreService $service): JsonResponse
    {
        Gate::authorize('create', OaiStoreEvent::class);

        return $this->successResponse($service->activate($storeId, $request->validated('years')), $this->message('store_activated'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/stores/{storeId}/actions/{action}', operationId: 'openapiInvoiceStoreAction', summary: 'Close, emergency report, offline or inactivity communication of a store (POST /IT-store/{id}/{action})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'storeId', in: 'path', required: true, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'action', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['close', 'emergency-report', 'offline-communication', 'inactivity-communication']))], responses: [new OA\Response(response: 200, description: 'Journaled action')])]
    public function action(string $storeId, string $action, StoreActionRequest $request, StoreService $service): JsonResponse
    {
        Gate::authorize('create', OaiStoreEvent::class);

        $event = $service->action($storeId, $action, $request->actionPayload(), $request->validated('fiscal_id'));

        return $this->successResponse(new StoreEventResource($event), $this->message('store_action_done'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/store-events', operationId: 'openapiInvoiceListStoreEvents', summary: 'List the store actions (local journal)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Store events')])]
    public function events(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiStoreEvent::class);

        return $this->paged($queries->storeEvents($this->filters(), $this->perPage()), StoreEventResource::class);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/store-events/sync', operationId: 'openapiInvoiceSyncStoreEvents', summary: 'Mirror the remote store events (GET /IT-store-events)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Synchronisation result')])]
    public function syncEvents(NoInputRequest $request, StoreService $service): JsonResponse
    {
        Gate::authorize('create', OaiStoreEvent::class);

        return $this->successResponse($service->syncEvents(array_filter($request->only(['store_id', 'fiscal_id']))), $this->message('synced'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/store-events/{id}', operationId: 'openapiInvoiceShowStoreEvent', summary: 'Show a store event (refreshed from GET /IT-store-events/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Store event')])]
    public function showEvent(string $id, StoreService $service): JsonResponse
    {
        $event = $service->findEvent($id);
        Gate::authorize('view', $event);

        return $this->successResponse(new StoreEventResource($event), $this->message('loaded'));
    }
}
