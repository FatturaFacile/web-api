<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Commands\CheckInTireSetToHotelCommand;
use Modules\WorkshopTireShop\Application\Commands\CheckOutTireSetFromHotelCommand;
use Modules\WorkshopTireShop\Application\Commands\MarkTireSetPreparedForBayCommand;
use Modules\WorkshopTireShop\Application\Commands\RequestTirePickingCommand;
use Modules\WorkshopTireShop\Application\Handlers\CheckInTireSetToHotelHandler;
use Modules\WorkshopTireShop\Application\Handlers\CheckOutTireSetFromHotelHandler;
use Modules\WorkshopTireShop\Application\Handlers\MarkTireSetPreparedForBayHandler;
use Modules\WorkshopTireShop\Application\Handlers\PickingQueueHandler;
use Modules\WorkshopTireShop\Application\Handlers\RequestTirePickingHandler;
use Modules\WorkshopTireShop\Application\Handlers\WarehouseMapHandler;
use Modules\WorkshopTireShop\Application\Queries\PickingQueueQuery;
use Modules\WorkshopTireShop\Application\Queries\WarehouseMapQuery;
use Modules\WorkshopTireShop\Application\Services\DepositDocuments;
use Modules\WorkshopTireShop\Application\Services\TireDepositService;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\ActionRequest;
use Modules\WorkshopTireShop\Http\Requests\CheckInTireSetRequest;
use Modules\WorkshopTireShop\Http\Requests\CheckOutTireSetRequest;
use Modules\WorkshopTireShop\Http\Requests\RequestTirePickingRequest;
use Modules\WorkshopTireShop\Http\Resources\TireDepositResource;
use Modules\WorkshopTireShop\Models\TireDeposit;
use OpenApi\Attributes as OA;

/**
 * The tire hotel: check-in with labels and receipt, picking, check-out, the warehouse map and the picking queue.
 */
final class TireDepositController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tire-deposits', operationId: 'workshopTireShopDepositsIndex', summary: 'Tire deposits (filter by q, status, season_type, vehicle_id, customer_id, active)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Deposits')])]
    public function index(TireDepositService $service): JsonResponse
    {
        Gate::authorize('viewAny', TireDeposit::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), TireDepositResource::class);
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/tire-deposits', operationId: 'workshopTireShopDepositsCheckIn', summary: 'Check a tire set into the hotel: code, bin, tread warnings, four ZPL labels and the HTML receipt', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 201, description: 'Deposit with warnings, labels and receipt')])]
    public function checkIn(CheckInTireSetRequest $request, CheckInTireSetToHotelHandler $handler): JsonResponse
    {
        Gate::authorize('create', TireDeposit::class);

        $result = $handler->handle(CheckInTireSetToHotelCommand::fromValidated($request->validated(), $this->userId(), (string) app()->getLocale()));

        return $this->createdResponse([
            'deposit' => new TireDepositResource($result['deposit']),
            'warnings' => $result['warnings'],
            'labels' => $result['labels'],
            'receipt_html' => $result['receipt_html'],
        ], $this->message('deposit_checked_in'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tire-deposits/picking-queue', operationId: 'workshopTireShopPickingQueue', summary: 'Picking queue by appointment time (filter by status)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Queue')])]
    public function pickingQueue(PickingQueueHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TireDeposit::class);

        return $this->successResponse($handler->handle(new PickingQueueQuery(request()->query('status') !== null ? (string) request()->query('status') : null)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tire-deposits/warehouse-map', operationId: 'workshopTireShopWarehouseMap', summary: 'Warehouse map: zones, aisles, racks, bins with occupancy and the deposits (filter by q, customer_id, season_type)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Map')])]
    public function warehouseMap(WarehouseMapHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TireDeposit::class);

        $query = request()->query();

        return $this->successResponse($handler->handle(new WarehouseMapQuery(
            filled($query['q'] ?? null) ? (string) $query['q'] : null,
            filled($query['customer_id'] ?? null) ? (string) $query['customer_id'] : null,
            filled($query['season_type'] ?? null) ? (string) $query['season_type'] : null,
        )), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}', operationId: 'workshopTireShopDepositsShow', summary: 'A tire deposit', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Deposit')])]
    public function show(string $id, TireDepositService $service): JsonResponse
    {
        $deposit = $service->find($id);
        Gate::authorize('view', $deposit);

        return $this->successResponse(new TireDepositResource($deposit), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}/labels', operationId: 'workshopTireShopDepositsLabels', summary: 'The four ZPL storage labels of a deposit (reprint)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Labels')])]
    public function labels(string $id, TireDepositService $service, DepositDocuments $documents): JsonResponse
    {
        $deposit = $service->find($id);
        Gate::authorize('view', $deposit);

        return $this->successResponse(['labels' => $documents->labels($deposit, (string) app()->getLocale())], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}/receipt', operationId: 'workshopTireShopDepositsReceipt', summary: 'The HTML deposit receipt of a deposit (reprint)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Receipt')])]
    public function receipt(string $id, TireDepositService $service, DepositDocuments $documents): JsonResponse
    {
        $deposit = $service->find($id);
        Gate::authorize('view', $deposit);

        return $this->successResponse(['receipt_html' => $documents->receipt($deposit, (string) app()->getLocale())], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}/request-picking', operationId: 'workshopTireShopDepositsRequestPicking', summary: 'Request the picking of a stored set', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Deposit')])]
    public function requestPicking(RequestTirePickingRequest $request, string $id, RequestTirePickingHandler $handler, TireDepositService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        $deposit = $handler->handle(new RequestTirePickingCommand($id, $data['work_order_id'] ?? null, isset($data['due_at']) ? CarbonImmutable::parse((string) $data['due_at']) : null, $this->userId()));

        return $this->successResponse(new TireDepositResource($deposit->load(['vehicle', 'customer'])), $this->message('picking_requested'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}/prepare', operationId: 'workshopTireShopDepositsPrepare', summary: 'Mark the picked set as prepared for the bay', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Deposit')])]
    public function prepare(ActionRequest $request, string $id, MarkTireSetPreparedForBayHandler $handler, TireDepositService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new TireDepositResource($handler->handle(new MarkTireSetPreparedForBayCommand($id, $this->userId()))->load(['vehicle', 'customer'])), $this->message('deposit_prepared'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}/check-out', operationId: 'workshopTireShopDepositsCheckOut', summary: 'Check a prepared set out of the hotel', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Deposit')])]
    public function checkOut(CheckOutTireSetRequest $request, string $id, CheckOutTireSetFromHotelHandler $handler, TireDepositService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $notes = $request->validated()['notes'] ?? null;

        return $this->successResponse(new TireDepositResource($handler->handle(new CheckOutTireSetFromHotelCommand($id, $notes, $this->userId()))->load(['vehicle', 'customer'])), $this->message('deposit_checked_out'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}/return-to-rack', operationId: 'workshopTireShopDepositsReturnToRack', summary: 'Cancel a picking: the set goes back to the rack', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Deposit')])]
    public function returnToRack(ActionRequest $request, string $id, TireDepositService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new TireDepositResource($service->returnToRack($id)->load(['vehicle', 'customer'])), $this->message('deposit_returned'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/tire-deposits/{id}/dispose', operationId: 'workshopTireShopDepositsDispose', summary: 'Dispose of a set that is not collected', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Deposit')])]
    public function dispose(ActionRequest $request, string $id, TireDepositService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new TireDepositResource($service->dispose($id)->load(['vehicle', 'customer'])), $this->message('deposit_disposed'));
    }
}
