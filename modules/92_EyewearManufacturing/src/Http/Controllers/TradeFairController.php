<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Commands\SubmitB2BEyewearTradeFairOrderCommand;
use Modules\EyewearManufacturing\Application\Handlers\CatalogHandler;
use Modules\EyewearManufacturing\Application\Handlers\TradeFairHandler;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Application\Queries\GetEyewearMatrixCatalogQuery;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Http\Requests\PreviewTradeOrderRequest;
use Modules\EyewearManufacturing\Http\Requests\SavePopRuleRequest;
use Modules\EyewearManufacturing\Http\Requests\SubmitTradeOrderRequest;
use Modules\EyewearManufacturing\Http\Resources\PopRuleResource;
use Modules\EyewearManufacturing\Http\Resources\TradeOrderResource;
use Modules\EyewearManufacturing\Http\Resources\VariantResource;
use Modules\EyewearManufacturing\Models\PopDisplayRule;
use Modules\EyewearManufacturing\Models\TradeOrder;
use OpenApi\Attributes as OA;

/**
 * Showroom and trade fair: the matrix catalogue, the hang tag barcode lookup, the rapid B2B order and the POP display rules.
 */
final class TradeFairController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/trade-fair/catalog', operationId: 'eyewearTradeFairCatalog', summary: 'Matrix catalogue: colorways, caliber pills, ready stock against the next lot ETA', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Catalogue')])]
    public function catalog(Request $request, TradeFairHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TradeOrder::class);

        return $this->successResponse($handler->catalog(GetEyewearMatrixCatalogQuery::fromArray($request->query())), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eyewear/trade-fair/lookup', operationId: 'eyewearTradeFairLookup', summary: 'Variant by hang tag barcode, EAN-13 or SKU (barcode scanner input)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Variant')])]
    public function lookup(Request $request, TradeFairHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TradeOrder::class);

        return $this->successResponse(new VariantResource($handler->lookup((string) $request->query('barcode', ''))->loadMissing(['colorway', 'caliber'])), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eyewear/trade-fair/preview', operationId: 'eyewearTradeFairPreview', summary: 'Ready / next lot split, totals and POP display eligibility of an order being typed', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(PreviewTradeOrderRequest $request, TradeFairHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TradeOrder::class);

        return $this->successResponse($handler->preview((array) $request->validated('lines')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eyewear/trade-fair/orders', operationId: 'eyewearTradeFairOrdersIndex', summary: 'B2B orders (filter by campaign, search)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Orders')])]
    public function orders(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', TradeOrder::class);

        return $this->paged($queries->orders($this->filters(), $this->perPage()), TradeOrderResource::class);
    }

    #[OA\Post(path: '/api/v1/eyewear/trade-fair/orders', operationId: 'eyewearTradeFairOrdersStore', summary: 'Submit a B2B order: stock reserved, production split with ETA, free POP display lines', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Order')])]
    public function submit(SubmitTradeOrderRequest $request, TradeFairHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('create', TradeOrder::class);
        $order = $handler->submit(SubmitB2BEyewearTradeFairOrderCommand::fromArray($request->validated(), $this->userId()));

        return $this->createdResponse(new TradeOrderResource($queries->order((string) $order->id)), $this->message('order_submitted'));
    }

    #[OA\Get(path: '/api/v1/eyewear/trade-fair/orders/{id}', operationId: 'eyewearTradeFairOrdersShow', summary: 'One order with its lines', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Order')])]
    public function showOrder(string $id, EyewearQueries $queries): JsonResponse
    {
        $order = $queries->order($id);
        Gate::authorize('view', $order);

        return $this->successResponse(new TradeOrderResource($order), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eyewear/pop-rules', operationId: 'eyewearPopRulesIndex', summary: 'POP display rules (standard and company rules)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function popRules(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PopDisplayRule::class);

        return $this->successResponse(PopRuleResource::collection($queries->popRules()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/eyewear/pop-rules', operationId: 'eyewearPopRulesStore', summary: 'Add a POP display rule of the company', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function storePopRule(SavePopRuleRequest $request, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('create', PopDisplayRule::class);

        return $this->createdResponse(new PopRuleResource($handler->savePopRule($request->validated(), null)), $this->message('pop_rule_saved'));
    }

    #[OA\Put(path: '/api/v1/eyewear/pop-rules/{id}', operationId: 'eyewearPopRulesUpdate', summary: 'Change a POP display rule of the company', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function updatePopRule(SavePopRuleRequest $request, string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('update', PopDisplayRule::query()->findOrFail($id));

        return $this->successResponse(new PopRuleResource($handler->savePopRule($request->validated(), $id)), $this->message('pop_rule_saved'));
    }

    #[OA\Delete(path: '/api/v1/eyewear/pop-rules/{id}', operationId: 'eyewearPopRulesDestroy', summary: 'Remove a POP display rule of the company', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroyPopRule(string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('delete', PopDisplayRule::query()->findOrFail($id));
        $handler->deletePopRule($id);

        return $this->successResponse(null, $this->message('pop_rule_deleted'));
    }
}
