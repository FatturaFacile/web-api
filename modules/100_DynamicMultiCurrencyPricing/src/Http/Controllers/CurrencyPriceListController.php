<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DynamicMultiCurrencyPricing\Application\Services\CurrencyPriceListService;
use Modules\DynamicMultiCurrencyPricing\Application\Services\QuoteFxClauseResolver;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\Concerns\InteractsWithFxPricing;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\ClausePreviewRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveCurrencyPriceListRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListResource;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use OpenApi\Attributes as OA;

/**
 * Currency price lists pegged to a base price list or to the cost, with the FX clause preview of the quote PDF.
 */
final class CurrencyPriceListController extends Controller
{
    use ApiResponse;
    use InteractsWithFxPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-pricing/price-lists', operationId: 'fxPricingPriceListsIndex', summary: 'Currency price lists with their corridor status', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Price lists')])]
    public function index(CurrencyPriceListService $service): JsonResponse
    {
        Gate::authorize('viewAny', CurrencyPriceList::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), CurrencyPriceListResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-pricing/price-lists', operationId: 'fxPricingPriceListsStore', summary: 'Create a currency price list (with its FX corridor)', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 201, description: 'Price list')])]
    public function store(SaveCurrencyPriceListRequest $request, CurrencyPriceListService $service): JsonResponse
    {
        Gate::authorize('create', CurrencyPriceList::class);

        return $this->createdResponse(new CurrencyPriceListResource($service->create($request->validated(), $this->userId())), $this->message('price_list_saved'));
    }

    #[OA\Get(path: '/api/v1/fx-pricing/price-lists/{id}', operationId: 'fxPricingPriceListsShow', summary: 'One currency price list', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Price list')])]
    public function show(string $id, CurrencyPriceListService $service): JsonResponse
    {
        $list = $service->find($id);
        Gate::authorize('view', $list);

        return $this->successResponse(new CurrencyPriceListResource($list), $this->message('shown'));
    }

    #[OA\Put(path: '/api/v1/fx-pricing/price-lists/{id}', operationId: 'fxPricingPriceListsUpdate', summary: 'Replace a currency price list', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Price list')])]
    public function update(SaveCurrencyPriceListRequest $request, string $id, CurrencyPriceListService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new CurrencyPriceListResource($service->update($id, $request->validated())), $this->message('price_list_saved'));
    }

    #[OA\Delete(path: '/api/v1/fx-pricing/price-lists/{id}', operationId: 'fxPricingPriceListsDestroy', summary: 'Delete a currency price list with its items and corridor', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, CurrencyPriceListService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('price_list_deleted'));
    }

    #[OA\Get(path: '/api/v1/fx-pricing/price-lists/{id}/clause-preview', operationId: 'fxPricingPriceListsClausePreview', summary: 'The FX adjustment clause of the price list as the quote PDF prints it, in one of the PDF languages', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Clause')])]
    public function clausePreview(ClausePreviewRequest $request, string $id, CurrencyPriceListService $service, QuoteFxClauseResolver $clauses): JsonResponse
    {
        $list = $service->find($id);
        Gate::authorize('view', $list);

        return $this->successResponse($clauses->previewFor($list, (string) ($request->validated('locale') ?? app()->getLocale())), $this->message('shown'));
    }
}
