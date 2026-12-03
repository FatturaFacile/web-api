<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierCatalog\Application\Services\CurrencyRates;
use Modules\SupplierCatalog\Application\Services\ItemSearchService;
use Modules\SupplierCatalog\Application\Services\JitPromotionService;
use Modules\SupplierCatalog\Application\Services\OfferFinder;
use Modules\SupplierCatalog\Domain\Enums\ComparisonStrategy;
use Modules\SupplierCatalog\Domain\Enums\DiscountRuleType;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Domain\Enums\ImportStatus;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\PromoteItemRequest;
use Modules\SupplierCatalog\Http\Resources\ItemDetailResource;
use Modules\SupplierCatalog\Http\Resources\ItemResource;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;
use OpenApi\Attributes as OA;

/**
 * Search of the virtual catalogue, article detail with the competing offers, and just-in-time promotion to a product.
 */
final class ItemController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    #[OA\Get(path: '/api/v1/supplier-catalog/items', operationId: 'supplierCatalogItemsIndex', summary: 'Search the virtual catalogue (q, ean_gtin, manufacturer_code, supplier_id[], etim_class, merchandise_group, promoted, price_min, price_max, availability_status)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Items')])]
    public function index(ItemSearchService $search): JsonResponse
    {
        Gate::authorize('viewAny', ExternalCatalogItem::class);

        $result = $search->search($this->tenantId(), $this->filters(), (int) request()->query('page', 1), $this->perPage());

        return $this->successResponse(ItemResource::collection($result['items']), $this->message('listed'), 200, [
            'current_page' => $result['page'], 'per_page' => $result['per_page'], 'total' => $result['total'], 'total_capped' => $result['total_capped'], 'has_more' => $result['has_more'],
        ]);
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/items/facets', operationId: 'supplierCatalogItemsFacets', summary: 'ETIM class, merchandise group and supplier facets of the current search', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Facets')])]
    public function facets(ItemSearchService $search): JsonResponse
    {
        Gate::authorize('viewAny', ExternalCatalogItem::class);

        return $this->successResponse($search->facets($this->tenantId(), $this->filters()), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/items/{id}', operationId: 'supplierCatalogItemsShow', summary: 'Full article with ETIM features, media and the offers of every supplier for the same EAN / part number', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Item')])]
    public function show(string $id, OfferFinder $finder, CurrencyRates $rates): JsonResponse
    {
        $item = ExternalCatalogItem::query()->findOrFail($id);
        Gate::authorize('view', $item);

        $found = $finder->find($this->tenantId(), ['item_id' => (string) $item->id], $rates->baseCurrency($this->tenantId()), $rates);
        $supplier = Supplier::query()->whereKey($item->supplier_id)->value('company_name');

        return $this->successResponse(new ItemDetailResource($item, $found['offers'], is_string($supplier) ? $supplier : null), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/items/{id}/promote', operationId: 'supplierCatalogItemsPromote', summary: 'Promote a catalogue article to an operational product just in time (links an existing product with the same EAN or part number)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Product')])]
    public function promote(string $id, PromoteItemRequest $request, JitPromotionService $promotion): JsonResponse
    {
        $item = ExternalCatalogItem::query()->findOrFail($id);
        Gate::authorize('update', $item);

        $result = $promotion->promote($item, $request->validated());

        return $this->successResponse([
            'product_id' => (string) $result['product']->id,
            'sku' => $result['product']->sku,
            'name' => $result['product']->name,
            'barcode' => $result['product']->barcode,
            'unit_measure' => $result['product']->unit_measure,
            'tax_rate' => (float) $result['product']->tax_rate,
            'cost_price' => (float) $result['product']->cost_price,
            'sale_price' => (float) $result['product']->sale_price,
            'created' => $result['created'],
        ], $this->message($result['created'] ? 'item_promoted' : 'item_linked'));
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/catalogs', operationId: 'supplierCatalogCatalogs', summary: 'Enumerations of the module (import formats and statuses, discount rule types, comparison strategies, price units)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Catalogs')])]
    public function catalogs(): JsonResponse
    {
        Gate::authorize('viewAny', ExternalCatalogItem::class);

        return $this->successResponse([
            'import_formats' => ImportFormat::values(),
            'import_statuses' => ImportStatus::values(),
            'discount_rule_types' => DiscountRuleType::values(),
            'comparison_strategies' => ComparisonStrategy::values(),
            'price_units' => [1, 10, 100, 1000],
            'default_diff_threshold' => (float) config('supplier_catalog.default_diff_threshold', 5.0),
        ], $this->message('loaded'));
    }
}
