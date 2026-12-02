<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FxHedgingTreasury\Application\Commands\RecordSecurityTransactionCommand;
use Modules\FxHedgingTreasury\Application\Commands\RevalueSecuritiesPortfolioCommand;
use Modules\FxHedgingTreasury\Application\Handlers\RecordSecurityTransactionHandler;
use Modules\FxHedgingTreasury\Application\Handlers\RevalueSecuritiesPortfolioHandler;
use Modules\FxHedgingTreasury\Application\Services\SecuritiesService;
use Modules\FxHedgingTreasury\Domain\Enums\SecurityTransactionType;
use Modules\FxHedgingTreasury\Domain\ValueObjects\HoldingId;
use Modules\FxHedgingTreasury\Http\Controllers\Concerns\InteractsWithFxHedging;
use Modules\FxHedgingTreasury\Http\Requests\RecordTransactionRequest;
use Modules\FxHedgingTreasury\Http\Requests\RevaluePortfolioRequest;
use Modules\FxHedgingTreasury\Http\Requests\SaveHoldingRequest;
use Modules\FxHedgingTreasury\Http\Resources\SecuritiesHoldingResource;
use Modules\FxHedgingTreasury\Http\Resources\SecuritiesTransactionResource;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\SecuritiesRepository;
use OpenApi\Attributes as OA;

/**
 * Securities and liquidity investment portfolio (dossier titoli): positions, ledger movements, revaluation with the accrued coupon (rateo) and the KPIs.
 */
final class SecuritiesController extends Controller
{
    use ApiResponse;
    use InteractsWithFxHedging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-hedging/securities/overview', operationId: 'fxHedgingSecuritiesOverview', summary: 'Portfolio KPIs: market value, accrued coupon (rateo), unrealised result, yield', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Overview')])]
    public function overview(Request $request, SecuritiesService $service): JsonResponse
    {
        return $this->successResponse($service->overview($this->day($request->query('as_of'))), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/securities/holdings', operationId: 'fxHedgingSecuritiesIndex', summary: 'Securities positions', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Holdings')])]
    public function index(Request $request, SecuritiesService $service): JsonResponse
    {
        return $this->paged($service->paginate($request->query(), $this->perPage()), SecuritiesHoldingResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-hedging/securities/holdings', operationId: 'fxHedgingSecuritiesStore', summary: 'Register a security (ISIN) of the portfolio', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Holding')])]
    public function store(SaveHoldingRequest $request, SecuritiesService $service): JsonResponse
    {
        return $this->createdResponse(new SecuritiesHoldingResource($service->create($request->validated(), $this->userId())), $this->message('holding_saved'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/securities/holdings/{id}', operationId: 'fxHedgingSecuritiesShow', summary: 'A securities position', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Holding')])]
    public function show(string $id, SecuritiesService $service): JsonResponse
    {
        return $this->successResponse(new SecuritiesHoldingResource($service->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/fx-hedging/securities/holdings/{id}', operationId: 'fxHedgingSecuritiesUpdate', summary: 'Change the master data of a position', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Holding')])]
    public function update(SaveHoldingRequest $request, string $id, SecuritiesService $service): JsonResponse
    {
        return $this->successResponse(new SecuritiesHoldingResource($service->update($id, $request->validated())), $this->message('holding_saved'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/securities/holdings/{id}/transactions', operationId: 'fxHedgingSecuritiesTransactions', summary: 'Ledger of a position (buy, sell, coupon, redemption, year-end valuation)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Transactions')])]
    public function transactions(string $id, SecuritiesRepository $repository): JsonResponse
    {
        $holding = $repository->find($id);

        return $this->successResponse(SecuritiesTransactionResource::collection($repository->transactions((string) $holding->getKey())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/securities/holdings/{id}/transactions', operationId: 'fxHedgingSecuritiesRecord', summary: 'Record a movement of the securities ledger', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Transaction')])]
    public function record(RecordTransactionRequest $request, string $id, RecordSecurityTransactionHandler $handler): JsonResponse
    {
        $result = $handler->handle(new RecordSecurityTransactionCommand(
            HoldingId::fromString($id),
            SecurityTransactionType::from((string) $request->validated('transaction_type')),
            $this->day($request->validated('trade_date')),
            $this->nullableString($request->validated('quantity')),
            $this->nullableString($request->validated('price')),
            $this->nullableString($request->validated('amount')),
            (string) ($request->validated('fees') ?? '0'),
            (string) ($request->validated('accrued_interest') ?? '0'),
            $this->nullableString($request->validated('withholding_tax')),
            $this->nullableString($request->validated('notes')),
            $this->userId(),
        ));

        return $this->createdResponse([
            'transaction' => new SecuritiesTransactionResource($result['transaction']),
            'holding' => new SecuritiesHoldingResource($result['holding']),
        ], $this->message('transaction_recorded'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/securities/revalue', operationId: 'fxHedgingSecuritiesRevalue', summary: 'Batch revaluation of the portfolio (market prices, accrued coupon, unrealised result)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Overview')])]
    public function revalue(RevaluePortfolioRequest $request, RevalueSecuritiesPortfolioHandler $handler): JsonResponse
    {
        $prices = [];

        foreach ((array) ($request->validated('prices') ?? []) as $id => $price) {
            $prices[(string) $id] = (string) $price;
        }

        $result = $handler->handle(new RevalueSecuritiesPortfolioCommand(
            $this->day($request->validated('as_of')),
            $prices,
            (bool) $request->validated('record_year_end', false),
            $this->userId(),
        ));

        return $this->successResponse($result, $this->message('portfolio_revalued'));
    }

    private function nullableString(mixed $value): ?string
    {
        return $value === null || $value === '' ? null : (string) $value;
    }
}
