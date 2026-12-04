<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Commands\ConvertWorkOrderToInvoiceCommand;
use Modules\WorkshopTireShop\Application\Commands\CreateOrUpdateWorkshopWorkOrderCommand;
use Modules\WorkshopTireShop\Application\Handlers\ConvertWorkOrderToInvoiceHandler;
use Modules\WorkshopTireShop\Application\Handlers\CreateOrUpdateWorkshopWorkOrderHandler;
use Modules\WorkshopTireShop\Application\Services\WorkOrderService;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\InvoiceWorkOrderRequest;
use Modules\WorkshopTireShop\Http\Requests\SaveWorkOrderRequest;
use Modules\WorkshopTireShop\Http\Requests\TransitionWorkOrderRequest;
use Modules\WorkshopTireShop\Http\Resources\WorkOrderResource;
use Modules\WorkshopTireShop\Models\WorkOrder;
use OpenApi\Attributes as OA;

/**
 * Work orders: intake, lines, status machine and the conversion to an invoice.
 */
final class WorkOrderController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/work-orders', operationId: 'workshopTireShopWorkOrdersIndex', summary: 'Work orders (filter by q, status, vehicle_id, customer_id, bay_id, from, to)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Work orders')])]
    public function index(WorkOrderService $service): JsonResponse
    {
        Gate::authorize('viewAny', WorkOrder::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), WorkOrderResource::class);
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/work-orders', operationId: 'workshopTireShopWorkOrdersStore', summary: 'Create a work order (bay and courtesy car overlap checks, stock reservation, tire readiness)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 201, description: 'Work order with tire_readiness')])]
    public function store(SaveWorkOrderRequest $request, CreateOrUpdateWorkshopWorkOrderHandler $handler): JsonResponse
    {
        Gate::authorize('create', WorkOrder::class);

        return $this->createdResponse($this->outcome($handler->handle(new CreateOrUpdateWorkshopWorkOrderCommand(null, $request->validated(), $this->userId()))), $this->message('work_order_saved'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/work-orders/{id}', operationId: 'workshopTireShopWorkOrdersShow', summary: 'A work order with its lines', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function show(string $id, WorkOrderService $service): JsonResponse
    {
        $order = $service->find($id);
        Gate::authorize('view', $order);

        return $this->successResponse(new WorkOrderResource($order), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/workshop-tire-shop/work-orders/{id}', operationId: 'workshopTireShopWorkOrdersUpdate', summary: 'Change an editable work order', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Work order with tire_readiness')])]
    public function update(SaveWorkOrderRequest $request, string $id, CreateOrUpdateWorkshopWorkOrderHandler $handler, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse($this->outcome($handler->handle(new CreateOrUpdateWorkshopWorkOrderCommand($id, $request->validated(), $this->userId()))), $this->message('work_order_saved'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/work-orders/{id}/transition', operationId: 'workshopTireShopWorkOrdersTransition', summary: 'Move a work order to another status; a tire change checked in without its set prepared answers with a warning', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Work order with warnings')])]
    public function transition(TransitionWorkOrderRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        $result = $service->transition($id, WorkOrderStatus::from((string) $request->validated()['status']));

        return $this->successResponse(['order' => new WorkOrderResource($result['order']), 'warnings' => $result['warnings']], $this->message('work_order_saved'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/work-orders/{id}/invoice-preview', operationId: 'workshopTireShopWorkOrdersInvoicePreview', summary: 'Preview the invoice of a work order with the PFU (IT) or vRG (CH) lines, writing nothing', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Invoice preview')])]
    public function invoicePreview(InvoiceWorkOrderRequest $request, string $id, ConvertWorkOrderToInvoiceHandler $handler, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($this->invoiceResult($handler->handle(new ConvertWorkOrderToInvoiceCommand($id, true, $request->validated()['invoice_date'] ?? null, $this->userId(), (string) app()->getLocale()))), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/work-orders/{id}/invoice', operationId: 'workshopTireShopWorkOrdersInvoice', summary: 'Convert a completed work order to an invoice (idempotent), with a service book entry', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Invoice')])]
    public function invoice(InvoiceWorkOrderRequest $request, string $id, ConvertWorkOrderToInvoiceHandler $handler, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse($this->invoiceResult($handler->handle(new ConvertWorkOrderToInvoiceCommand($id, false, $request->validated()['invoice_date'] ?? null, $this->userId(), (string) app()->getLocale()))), $this->message('work_order_invoiced'));
    }

    /**
     * @param  array{order: WorkOrder, tire_readiness: array<string, mixed>, warnings: list<array<string, mixed>>}  $outcome
     * @return array<string, mixed>
     */
    private function outcome(array $outcome): array
    {
        return ['order' => new WorkOrderResource($outcome['order']), 'tire_readiness' => $outcome['tire_readiness'], 'warnings' => $outcome['warnings']];
    }

    /**
     * @param  array<string, mixed>  $result
     * @return array<string, mixed>
     */
    private function invoiceResult(array $result): array
    {
        $result['order'] = new WorkOrderResource($result['order']);

        return $result;
    }
}
