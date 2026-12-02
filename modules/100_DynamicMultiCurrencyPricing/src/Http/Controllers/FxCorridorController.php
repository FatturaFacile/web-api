<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DynamicMultiCurrencyPricing\Application\Services\BulkPriceListRecalculator;
use Modules\DynamicMultiCurrencyPricing\Application\Services\CurrencyPriceListService;
use Modules\DynamicMultiCurrencyPricing\Application\Services\FxCorridorMonitorService;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\Concerns\InteractsWithFxPricing;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\EmptyActionRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\RepriceRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveCorridorRuleRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Resources\BreachProposalResource;
use Modules\DynamicMultiCurrencyPricing\Http\Resources\CorridorRuleResource;
use Modules\DynamicMultiCurrencyPricing\Http\Resources\CurrencyPriceListResource;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;
use OpenApi\Attributes as OA;

/**
 * The FX pegging corridor of a currency price list, the repricing proposals it raises and the guided bulk repricing (preview and apply).
 */
final class FxCorridorController extends Controller
{
    use ApiResponse;
    use InteractsWithFxPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-pricing/price-lists/{id}/corridor', operationId: 'fxPricingCorridorShow', summary: 'The FX corridor of a price list with its bounds and breach streak', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Corridor')])]
    public function show(string $id, CurrencyPriceListService $lists): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('view', $list);

        return $this->successResponse($list->corridorRule === null ? null : new CorridorRuleResource($list->corridorRule), $this->message('shown'));
    }

    #[OA\Put(path: '/api/v1/fx-pricing/price-lists/{id}/corridor', operationId: 'fxPricingCorridorUpdate', summary: 'Replace the FX corridor of a price list', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Corridor')])]
    public function update(SaveCorridorRuleRequest $request, string $id, CurrencyPriceListService $lists): JsonResponse
    {
        Gate::authorize('update', $lists->find($id));

        return $this->successResponse(new CorridorRuleResource($lists->saveCorridor($id, $request->validated())), $this->message('corridor_saved'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/price-lists/{id}/corridor/evaluate', operationId: 'fxPricingCorridorEvaluate', summary: 'Evaluate the corridor against the latest spot rate now', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Evaluation')])]
    public function evaluate(EmptyActionRequest $request, string $id, CurrencyPriceListService $lists, FxCorridorMonitorService $monitor): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('update', $list);

        if ($list->corridorRule === null) {
            return $this->successResponse(null, $this->message('no_corridor'));
        }

        return $this->successResponse($monitor->evaluate($list->corridorRule), $this->message('corridor_evaluated'));
    }

    #[OA\Get(path: '/api/v1/fx-pricing/corridor-proposals', operationId: 'fxPricingProposalsIndex', summary: 'Repricing proposals raised by FX corridor breaches', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Proposals')])]
    public function proposals(): JsonResponse
    {
        Gate::authorize('viewAny', FxCorridorBreachProposal::class);

        $query = FxCorridorBreachProposal::query()->with('priceList')->latest();

        if (request()->filled('status')) {
            $query->where('status', (string) request()->query('status'));
        }

        if (request()->filled('price_list_id')) {
            $query->where('currency_price_list_id', (string) request()->query('price_list_id'));
        }

        return $this->paged($query->paginate($this->perPage()), BreachProposalResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-pricing/corridor-proposals/{id}/dismiss', operationId: 'fxPricingProposalsDismiss', summary: 'Dismiss a repricing proposal', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Proposal')])]
    public function dismiss(EmptyActionRequest $request, string $id, FxCorridorMonitorService $monitor): JsonResponse
    {
        Gate::authorize('update', FxCorridorBreachProposal::query()->findOrFail($id));

        return $this->successResponse(new BreachProposalResource($monitor->dismiss($id, $this->userId())), $this->message('proposal_dismissed'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/price-lists/{id}/reprice/preview', operationId: 'fxPricingRepricePreview', summary: 'Impact of repricing a list on a new FX rate: old price, new raw and rounded price, change and margin per item', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function previewReprice(RepriceRequest $request, string $id, CurrencyPriceListService $lists, BulkPriceListRecalculator $recalculator): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('view', $list);

        $preview = $recalculator->preview($list, $request->validated('new_fx_rate'), (bool) $request->validated('preserve_manual_overrides', true));

        return $this->successResponse($preview, $this->message('reprice_previewed'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/price-lists/{id}/reprice', operationId: 'fxPricingRepriceApply', summary: 'Apply the guided bulk repricing: new prices, new pegged and reference rate, breach streak reset, audit entry', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Price list')])]
    public function reprice(RepriceRequest $request, string $id, CurrencyPriceListService $lists, BulkPriceListRecalculator $recalculator): JsonResponse
    {
        $list = $lists->find($id);
        Gate::authorize('update', $list);

        $result = $recalculator->apply(
            $list,
            $request->validated('new_fx_rate'),
            (bool) $request->validated('preserve_manual_overrides', true),
            $request->validated('proposal_id'),
            $this->userId(),
        );

        return $this->successResponse(['price_list' => new CurrencyPriceListResource($lists->find($id))] + $result, $this->message('repriced'));
    }
}
