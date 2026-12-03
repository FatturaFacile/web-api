<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\ManufacturingCosting\Application\Commands\PostWipMaterialAndTimeConsumptionCommand;
use Modules\ManufacturingCosting\Application\Commands\SettleAndCloseProductionOrderCostingCommand;
use Modules\ManufacturingCosting\Application\Handlers\PostWipMaterialAndTimeConsumptionHandler;
use Modules\ManufacturingCosting\Application\Handlers\SettleAndCloseProductionOrderCostingHandler;
use Modules\ManufacturingCosting\Application\Queries\CostingQueries;
use Modules\ManufacturingCosting\Application\Services\ProductionOrderCostLedgerService;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Http\Controllers\Concerns\InteractsWithManufacturingCosting;
use Modules\ManufacturingCosting\Http\Requests\PostLedgerEntryRequest;
use Modules\ManufacturingCosting\Http\Requests\SettleProductionOrderRequest;
use Modules\ManufacturingCosting\Http\Requests\UpdateLedgerSettingsRequest;
use Modules\ManufacturingCosting\Http\Resources\LedgerEntryResource;
use Modules\ManufacturingCosting\Http\Resources\OrderCostLedgerResource;
use Modules\ManufacturingCosting\Http\Resources\VarianceBreakdownResource;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;
use OpenApi\Attributes as OA;

/**
 * Cost ledgers and cost sheets of the production orders: planned against actual cost, WIP entries, variances, settlement preview and settlement.
 */
final class ProductionOrderCostController extends Controller
{
    use ApiResponse;
    use InteractsWithManufacturingCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/manufacturing/costing/orders', operationId: 'manufacturingCostingOrdersIndex', summary: 'Production order cost ledgers', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Ledgers')])]
    public function index(CostingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ProductionOrderCostLedger::class);

        return $this->paged($queries->ledgers($this->stringQuery('status'), $this->stringQuery('search'), $this->perPage()), OrderCostLedgerResource::class);
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/orders/{orderId}', operationId: 'manufacturingCostingOrdersShow', summary: 'Cost sheet of a production order (planned vs actual, WIP, waterfall)', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Cost sheet')])]
    public function show(string $orderId, CostingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ProductionOrderCostLedger::class);

        return $this->successResponse($queries->costSheet($orderId), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/orders/{orderId}/entries', operationId: 'manufacturingCostingOrdersEntries', summary: 'WIP ledger entries of a production order', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Entries')])]
    public function entries(string $orderId, CostingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ProductionOrderCostLedger::class);

        return $this->successResponse(LedgerEntryResource::collection($queries->entries($orderId, $this->stringQuery('entry_type'))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/costing/orders/{orderId}/entries', operationId: 'manufacturingCostingOrdersPostEntry', summary: 'Post labor, machine, overhead or by-product recovery into the WIP of an open order', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 201, description: 'Entry')])]
    public function postEntry(PostLedgerEntryRequest $request, string $orderId, PostWipMaterialAndTimeConsumptionHandler $handler): JsonResponse
    {
        Gate::authorize('create', ProductionOrderCostLedger::class);
        $data = $request->validated();

        $entry = $handler->handle(new PostWipMaterialAndTimeConsumptionCommand(
            productionOrderId: $orderId,
            entryType: LedgerEntryType::from($data['entry_type']),
            amount: (string) $data['amount'],
            quantity: (string) ($data['quantity'] ?? '0'),
            minutes: isset($data['minutes']) ? (string) $data['minutes'] : null,
            postingDate: $data['posting_date'] ?? null,
            sourceType: 'manual_posting',
            mfgItemId: $data['mfg_item_id'] ?? null,
            workCenterId: $data['work_center_id'] ?? null,
            standardRate: isset($data['standard_rate']) ? (string) $data['standard_rate'] : null,
            description: $data['description'] ?? null,
            postToGl: true,
            actorUserId: $this->userId(),
        ));

        return $this->createdResponse($entry !== null ? new LedgerEntryResource($entry) : null, $this->message('posted'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/orders/{orderId}/variances', operationId: 'manufacturingCostingOrdersVariances', summary: 'Variance decomposition of a settled order', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Variance breakdown')])]
    public function variances(string $orderId, CostingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ProductionOrderCostLedger::class);

        return $this->successResponse(VarianceBreakdownResource::collection($queries->variances($orderId)), $this->message('listed'));
    }

    #[OA\Patch(path: '/api/v1/manufacturing/costing/orders/{orderId}/ledger', operationId: 'manufacturingCostingOrdersUpdateLedger', summary: 'Valuation method and General Ledger posting of an order cost ledger', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Ledger')])]
    public function updateLedger(UpdateLedgerSettingsRequest $request, string $orderId, ProductionOrderCostLedgerService $ledgers): JsonResponse
    {
        Gate::authorize('create', ProductionOrderCostLedger::class);
        $data = $request->validated();

        $ledger = $ledgers->updateSettings($orderId, CostValuationMethod::from($data['valuation_method']), isset($data['post_to_gl']) ? (bool) $data['post_to_gl'] : null);

        return $this->successResponse(new OrderCostLedgerResource($ledger->load('productionOrder.mfgItem')), $this->message('saved'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/costing/orders/{orderId}/settlement/preview', operationId: 'manufacturingCostingOrdersSettlementPreview', summary: 'Preview the settlement of an order (actual or standard valuation) without posting', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Settlement plan')])]
    public function preview(SettleProductionOrderRequest $request, string $orderId, SettleAndCloseProductionOrderCostingHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', ProductionOrderCostLedger::class);
        $data = $request->validated();

        return $this->successResponse($handler->handle(new SettleAndCloseProductionOrderCostingCommand(
            productionOrderId: $orderId,
            valuationMethod: isset($data['valuation_method']) ? CostValuationMethod::from($data['valuation_method']) : null,
            postingDate: $data['posting_date'] ?? null,
            preview: true,
        )), $this->message('previewed'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/costing/orders/{orderId}/settle', operationId: 'manufacturingCostingOrdersSettle', summary: 'Settle and close the costing of a completed production order', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Settlement result')])]
    public function settle(SettleProductionOrderRequest $request, string $orderId, SettleAndCloseProductionOrderCostingHandler $handler): JsonResponse
    {
        $order = MfgProductionOrder::query()->whereKey($orderId)->first() ?? throw ManufacturingCostingException::notFound('order_not_found');
        Gate::authorize('manufacturing-costing.settle', $order);
        $data = $request->validated();

        return $this->successResponse($handler->handle(new SettleAndCloseProductionOrderCostingCommand(
            productionOrderId: $orderId,
            valuationMethod: isset($data['valuation_method']) ? CostValuationMethod::from($data['valuation_method']) : null,
            postingDate: $data['posting_date'] ?? null,
            actorUserId: $this->userId(),
        )), $this->message('settled'));
    }
}
