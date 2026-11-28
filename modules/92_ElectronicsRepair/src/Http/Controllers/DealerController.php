<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Validator;
use Modules\ElectronicsRepair\Application\Handlers\DealerHandler;
use Modules\ElectronicsRepair\Application\Queries\RepairQueries;
use Modules\ElectronicsRepair\Domain\Enums\DealerOrderStatus;
use Modules\ElectronicsRepair\Http\Controllers\Concerns\InteractsWithRepair;
use Modules\ElectronicsRepair\Http\Requests\DealerOrderStatusRequest;
use Modules\ElectronicsRepair\Http\Requests\MarkBilledRequest;
use Modules\ElectronicsRepair\Http\Requests\SaveDealerRequest;
use Modules\ElectronicsRepair\Http\Requests\SubmitDealerOrderRequest;
use Modules\ElectronicsRepair\Http\Resources\DealerOrderResource;
use Modules\ElectronicsRepair\Http\Resources\DealerResource;
use Modules\ElectronicsRepair\Models\DealerAccount;
use Modules\ElectronicsRepair\Models\DealerOrder;
use OpenApi\Attributes as OA;

/**
 * B2B partner shops: accounts with their price tier, Level 3 board repair orders and the monthly cumulative billing export.
 */
final class DealerController extends Controller
{
    use ApiResponse;
    use InteractsWithRepair;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/erepair/dealers', operationId: 'erepairDealersIndex', summary: 'Partner shops', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Dealers')])]
    public function index(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', DealerAccount::class);

        return $this->paged($queries->dealers($this->filters(), $this->perPage()), DealerResource::class);
    }

    #[OA\Post(path: '/api/v1/erepair/dealers', operationId: 'erepairDealersStore', summary: 'Register a partner shop', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Dealer')])]
    public function store(SaveDealerRequest $request, DealerHandler $handler): JsonResponse
    {
        Gate::authorize('create', DealerAccount::class);

        return $this->createdResponse(new DealerResource($handler->saveAccount($request->validated())), $this->message('dealer_saved'));
    }

    #[OA\Put(path: '/api/v1/erepair/dealers/{id}', operationId: 'erepairDealersUpdate', summary: 'Change a partner shop (price tier, discount)', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Dealer')])]
    public function update(SaveDealerRequest $request, string $id, DealerHandler $handler): JsonResponse
    {
        Gate::authorize('update', DealerAccount::query()->findOrFail($id));

        return $this->successResponse(new DealerResource($handler->saveAccount($request->validated(), $id)), $this->message('dealer_saved'));
    }

    #[OA\Delete(path: '/api/v1/erepair/dealers/{id}', operationId: 'erepairDealersDestroy', summary: 'Remove a partner shop without open orders', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, DealerHandler $handler): JsonResponse
    {
        Gate::authorize('delete', DealerAccount::query()->findOrFail($id));
        $handler->deleteAccount($id);

        return $this->successResponse(null, $this->message('dealer_deleted'));
    }

    #[OA\Get(path: '/api/v1/erepair/dealer-orders', operationId: 'erepairDealerOrdersIndex', summary: 'Board repair orders of the partner shops', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Orders')])]
    public function orders(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', DealerOrder::class);

        return $this->paged($queries->dealerOrders($this->filters(), $this->perPage()), DealerOrderResource::class);
    }

    #[OA\Post(path: '/api/v1/erepair/dealers/{id}/orders', operationId: 'erepairDealerOrdersStore', summary: 'Submit a Level 3 board repair priced from the B2B list of the tier', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Order')])]
    public function submit(SubmitDealerOrderRequest $request, string $id, DealerHandler $handler): JsonResponse
    {
        Gate::authorize('create', DealerOrder::class);

        return $this->createdResponse(new DealerOrderResource($handler->submitOrder($id, $request->validated())), $this->message('dealer_order_submitted'));
    }

    #[OA\Put(path: '/api/v1/erepair/dealer-orders/{id}/status', operationId: 'erepairDealerOrdersStatus', summary: 'Move a dealer order forward', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Order')])]
    public function setStatus(DealerOrderStatusRequest $request, string $id, DealerHandler $handler): JsonResponse
    {
        Gate::authorize('update', DealerOrder::query()->findOrFail($id));

        return $this->successResponse(new DealerOrderResource($handler->setOrderStatus($id, DealerOrderStatus::from((string) $request->validated('status')))), $this->message('dealer_order_saved'));
    }

    #[OA\Get(path: '/api/v1/erepair/dealer-billing', operationId: 'erepairDealerBilling', summary: 'Cumulative monthly billing export of the completed dealer orders', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Billing export')])]
    public function billing(Request $request, DealerHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', DealerOrder::class);
        $data = Validator::make($request->query(), ['month' => ['required', 'date_format:Y-m'], 'dealer_id' => ['nullable', 'uuid']])->validate();

        return $this->successResponse(['month' => $data['month'], 'dealers' => $handler->billingExport((string) $data['month'], $data['dealer_id'] ?? null)], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/erepair/dealer-billing/close', operationId: 'erepairDealerBillingClose', summary: 'Close the orders of a dealer and month once the cumulative invoice is out', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Orders closed')])]
    public function markBilled(MarkBilledRequest $request, DealerHandler $handler): JsonResponse
    {
        Gate::authorize('create', DealerOrder::class);

        return $this->successResponse(['closed' => $handler->markBilled((string) $request->validated('dealer_id'), (string) $request->validated('month'))], $this->message('dealer_billed'));
    }
}
