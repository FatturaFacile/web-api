<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierCatalog\Application\Services\PriceComparisonService;
use Modules\SupplierCatalog\Application\Services\PurchaseOrderGenerator;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\CreatePurchaseOrdersRequest;
use Modules\SupplierCatalog\Http\Requests\EvaluateComparisonRequest;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;
use OpenApi\Attributes as OA;

/**
 * Multi-supplier best-buy matrix and the draft purchase orders generated from a chosen allocation.
 */
final class PriceComparisonController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    #[OA\Post(path: '/api/v1/supplier-catalog/price-comparison/evaluate', operationId: 'supplierCatalogPriceComparisonEvaluate', summary: 'Best-buy matrix of material lines (manual, quote_id, bom_id or purchase_request_id) with the lowest cost, fastest and single supplier strategies', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function evaluate(EvaluateComparisonRequest $request, PriceComparisonService $comparison): JsonResponse
    {
        Gate::authorize('viewAny', ExternalCatalogItem::class);

        return $this->successResponse($comparison->evaluate($this->tenantId(), $request->validated()), $this->message('comparison_ready'));
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/price-comparison/create-purchase-orders', operationId: 'supplierCatalogPriceComparisonCreatePurchaseOrders', summary: 'Create draft purchase orders (one per supplier and currency) from the chosen allocation and promote the articles to products', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 201, description: 'Purchase orders')])]
    public function createPurchaseOrders(CreatePurchaseOrdersRequest $request, PurchaseOrderGenerator $generator): JsonResponse
    {
        Gate::authorize('create', ExternalCatalogItem::class);

        $orders = $generator->create($this->tenantId(), $this->userId(), $request->validated('allocations'), $request->safe()->only(['order_date', 'notes']));

        return $this->createdResponse(['purchase_orders' => $orders], $this->message('purchase_orders_created'));
    }
}
