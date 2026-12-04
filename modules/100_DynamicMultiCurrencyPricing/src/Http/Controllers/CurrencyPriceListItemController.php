<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DynamicMultiCurrencyPricing\Application\Services\CurrencyPriceListItemService;
use Modules\DynamicMultiCurrencyPricing\Application\Services\CurrencyPriceListService;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\Concerns\InteractsWithFxPricing;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\EmptyActionRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\GenerateItemsRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\StoreCurrencyPriceListItemRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\UpdateCurrencyPriceListItemRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListItemResource;
use OpenApi\Attributes as OA;

/**
 * Items of a currency price list: generation from the base, inline edit with manual overrides, and the live margin of every item.
 */
final class CurrencyPriceListItemController extends Controller
{
    use ApiResponse;
    use InteractsWithFxPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-pricing/price-lists/{id}/items', operationId: 'fxPricingItemsIndex', summary: 'Items of a currency price list with raw versus rounded price, override flag and live margin', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Items')])]
    public function index(string $id, CurrencyPriceListService $lists, CurrencyPriceListItemService $items): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('view', $list);

        $page = $items->paginate($list, $this->filters(), $this->perPage());
        foreach ($page->items() as $item) {
            $item->setAttribute('margin_preview', $items->margin($list, $item));
        }

        return $this->paged($page, CurrencyPriceListItemResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-pricing/price-lists/{id}/items', operationId: 'fxPricingItemsStore', summary: 'Add a product to a currency price list at a manual price', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 201, description: 'Item')])]
    public function store(StoreCurrencyPriceListItemRequest $request, string $id, CurrencyPriceListService $lists, CurrencyPriceListItemService $items): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('update', $list);

        return $this->createdResponse(new CurrencyPriceListItemResource($items->addManual($list, $request->validated())), $this->message('item_saved'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/price-lists/{id}/items/generate', operationId: 'fxPricingItemsGenerate', summary: 'Price the products of the list from its base price list or cost', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Counts of created, updated and skipped items')])]
    public function generate(GenerateItemsRequest $request, string $id, CurrencyPriceListService $lists, CurrencyPriceListItemService $items): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('update', $list);

        $summary = $items->generate($list, $request->validated('product_ids'), (bool) $request->validated('overwrite_overrides', false));

        return $this->successResponse($summary, $this->message('items_generated'));
    }

    #[OA\Put(path: '/api/v1/fx-pricing/price-lists/{id}/items/{itemId}', operationId: 'fxPricingItemsUpdate', summary: 'Inline edit of an item: a changed price becomes a manual override', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Item')])]
    public function update(UpdateCurrencyPriceListItemRequest $request, string $id, string $itemId, CurrencyPriceListService $lists, CurrencyPriceListItemService $items): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('update', $list);

        return $this->successResponse(new CurrencyPriceListItemResource($items->update($list, $itemId, $request->validated())), $this->message('item_saved'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/price-lists/{id}/items/{itemId}/reset-override', operationId: 'fxPricingItemsResetOverride', summary: 'Drop the manual override of an item: it takes the calculated price again', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Item')])]
    public function resetOverride(EmptyActionRequest $request, string $id, string $itemId, CurrencyPriceListService $lists, CurrencyPriceListItemService $items): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('update', $list);

        return $this->successResponse(new CurrencyPriceListItemResource($items->resetOverride($list, $itemId)), $this->message('override_reset'));
    }

    #[OA\Delete(path: '/api/v1/fx-pricing/price-lists/{id}/items/{itemId}', operationId: 'fxPricingItemsDestroy', summary: 'Remove an item from a currency price list', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, string $itemId, CurrencyPriceListService $lists, CurrencyPriceListItemService $items): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('update', $list);
        $items->delete($list, $itemId);

        return $this->successResponse(null, $this->message('item_deleted'));
    }
}
