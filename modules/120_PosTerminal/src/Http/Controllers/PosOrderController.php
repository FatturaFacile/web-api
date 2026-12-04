<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\PosSession;
use Illuminate\Http\JsonResponse;
use Modules\PosTerminal\Application\Commands\CompletePosOrderCommand;
use Modules\PosTerminal\Application\Commands\ParkPosOrderCommand;
use Modules\PosTerminal\Application\Commands\SyncOfflinePosOrdersBatchCommand;
use Modules\PosTerminal\Application\Handlers\CompletePosOrderHandler;
use Modules\PosTerminal\Application\Handlers\ParkPosOrderHandler;
use Modules\PosTerminal\Application\Handlers\SyncOfflinePosOrdersBatchHandler;
use Modules\PosTerminal\Application\Services\PosReceiptBuilder;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Enums\SyncStatus;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Http\Controllers\Concerns\InteractsWithPos;
use Modules\PosTerminal\Http\Requests\CompletePosOrderRequest;
use Modules\PosTerminal\Http\Requests\ParkPosOrderRequest;
use Modules\PosTerminal\Http\Requests\SyncOfflinePosOrdersRequest;
use Modules\PosTerminal\Http\Resources\PosOrderResource;
use Modules\PosTerminal\Models\PosOrder;
use OpenApi\Attributes as OA;

/**
 * Checkout, parked carts, the offline synchronisation batch and the receipt of an order.
 */
final class PosOrderController extends Controller
{
    use ApiResponse;
    use InteractsWithPos;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/pos-terminal/orders', operationId: 'posTerminalOrdersIndex', summary: 'List the POS orders (filter by session and status)', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Orders')])]
    public function index(): JsonResponse
    {
        $query = PosOrder::query()->with(['lines', 'payments'])->orderByDesc('issued_at');

        if (request()->filled('pos_session_id')) {
            $query->where('pos_session_id', (string) request()->query('pos_session_id'));
        }

        if (request()->filled('status')) {
            $query->where('status', (string) request()->query('status'));
        }

        return $this->paged($query->paginate($this->perPage()), PosOrderResource::class);
    }

    #[OA\Get(path: '/api/v1/pos-terminal/orders/{id}', operationId: 'posTerminalOrdersShow', summary: 'Show an order with its lines and payments', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Order')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new PosOrderResource($this->find($id)), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/pos-terminal/orders/{id}/receipt', operationId: 'posTerminalOrdersReceipt', summary: 'Print payload of the receipt of an order', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Receipt')])]
    public function receipt(string $id, PosReceiptBuilder $receipts): JsonResponse
    {
        return $this->successResponse($receipts->build($this->find($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/orders/complete', operationId: 'posTerminalOrdersComplete', summary: 'Complete an order: split payments, stock, instant invoice (idempotent)', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 201, description: 'Order completed'), new OA\Response(response: 200, description: 'Order already completed')])]
    public function complete(CompletePosOrderRequest $request, CompletePosOrderHandler $handler): JsonResponse
    {
        $outcome = $handler->handle(new CompletePosOrderCommand($request->validated(), $this->userId()));
        $resource = new PosOrderResource($outcome->order);

        return $outcome->created
            ? $this->createdResponse($resource, $this->message('order_completed'))
            : $this->successResponse($resource, $this->message('order_already_completed'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/orders/sync', operationId: 'posTerminalOrdersSync', summary: 'Replay the orders and cash movements queued while offline', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Per-uuid results')])]
    public function sync(SyncOfflinePosOrdersRequest $request, SyncOfflinePosOrdersBatchHandler $handler): JsonResponse
    {
        $result = $handler->handle(new SyncOfflinePosOrdersBatchCommand(
            array_values($request->validated('orders') ?? []),
            array_values($request->validated('cash_movements') ?? []),
            $this->userId(),
        ));

        $synced = count(array_filter($result['results'], static fn (array $row): bool => in_array($row['status'], [SyncStatus::SYNCED->value, SyncStatus::ALREADY_SYNCED->value], true)));

        return $this->successResponse($result, $this->message('sync_completed'), 200, ['orders_total' => count($result['results']), 'orders_synced' => $synced]);
    }

    #[OA\Post(path: '/api/v1/pos-terminal/orders/park', operationId: 'posTerminalOrdersPark', summary: 'Park (suspend) a cart', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 201, description: 'Order parked')])]
    public function park(ParkPosOrderRequest $request, ParkPosOrderHandler $handler): JsonResponse
    {
        $order = $handler->handle(new ParkPosOrderCommand($request->validated(), $this->userId()));

        return $this->createdResponse(new PosOrderResource($order), $this->message('order_parked'));
    }

    #[OA\Get(path: '/api/v1/pos-terminal/sessions/{id}/parked-orders', operationId: 'posTerminalSessionsParkedOrders', summary: 'Parked carts of a session', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Parked orders')])]
    public function parked(string $id): JsonResponse
    {
        $session = PosSession::query()->findOrFail($id);
        $orders = PosOrder::query()->with(['lines', 'payments'])->where('pos_session_id', $session->id)->where('status', OrderStatus::PARKED->value)->orderBy('created_at')->get();

        return $this->successResponse(PosOrderResource::collection($orders), $this->message('listed'));
    }

    #[OA\Delete(path: '/api/v1/pos-terminal/orders/{id}', operationId: 'posTerminalOrdersDiscard', summary: 'Discard a parked or draft cart', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Discarded')])]
    public function discard(string $id): JsonResponse
    {
        $order = $this->find($id);

        if (! $order->status->isOpenCart()) {
            throw PosException::because('order_already_completed', ['number' => (string) $order->order_number], 409);
        }

        $order->lines()->delete();
        $order->delete();

        return $this->successResponse(null, $this->message('order_discarded'));
    }

    private function find(string $id): PosOrder
    {
        return PosOrder::query()->with(['lines', 'payments'])->findOrFail($id);
    }
}
