<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FxHedgingTreasury\Application\Commands\AllocateFxForwardToCommercialItemCommand;
use Modules\FxHedgingTreasury\Application\Commands\ComputeFxDerivativeMarkToMarketCommand;
use Modules\FxHedgingTreasury\Application\Commands\SettleFxForwardCommand;
use Modules\FxHedgingTreasury\Application\Handlers\AllocateFxForwardToCommercialItemHandler;
use Modules\FxHedgingTreasury\Application\Handlers\ComputeFxDerivativeMarkToMarketHandler;
use Modules\FxHedgingTreasury\Application\Handlers\SettleFxForwardHandler;
use Modules\FxHedgingTreasury\Application\Services\FxContractService;
use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;
use Modules\FxHedgingTreasury\Domain\ValueObjects\ContractId;
use Modules\FxHedgingTreasury\Http\Controllers\Concerns\InteractsWithFxHedging;
use Modules\FxHedgingTreasury\Http\Requests\AllocateContractRequest;
use Modules\FxHedgingTreasury\Http\Requests\ComputeMtmRequest;
use Modules\FxHedgingTreasury\Http\Requests\SaveFxContractRequest;
use Modules\FxHedgingTreasury\Http\Requests\SettleContractRequest;
use Modules\FxHedgingTreasury\Http\Resources\AccountingEntryResource;
use Modules\FxHedgingTreasury\Http\Resources\AllocationResource;
use Modules\FxHedgingTreasury\Http\Resources\FxContractResource;
use Modules\FxHedgingTreasury\Http\Resources\ValuationResource;
use OpenApi\Attributes as OA;

/**
 * FX derivative contracts: lifecycle, mark-to-market, allocation to invoices and orders, settlement at the locked-in rate and the generated entries.
 */
final class FxContractController extends Controller
{
    use ApiResponse;
    use InteractsWithFxHedging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-hedging/contracts', operationId: 'fxHedgingContractsIndex', summary: 'FX derivative contracts', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Contracts')])]
    public function index(Request $request, FxContractService $service): JsonResponse
    {
        return $this->paged($service->paginate($request->query(), $this->perPage()), FxContractResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts', operationId: 'fxHedgingContractsStore', summary: 'Create an FX derivative contract (forward outright, swap, option collar)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Contract')])]
    public function store(SaveFxContractRequest $request, FxContractService $service): JsonResponse
    {
        return $this->createdResponse(new FxContractResource($service->create($request->validated(), $this->userId())), $this->message('contract_saved'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/contracts/{id}', operationId: 'fxHedgingContractsShow', summary: 'An FX derivative contract', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function show(string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(new FxContractResource($service->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/fx-hedging/contracts/{id}', operationId: 'fxHedgingContractsUpdate', summary: 'Change a draft contract', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function update(SaveFxContractRequest $request, string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(new FxContractResource($service->update($id, $request->validated())), $this->message('contract_saved'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts/{id}/activate', operationId: 'fxHedgingContractsActivate', summary: 'Activate a draft contract (a hedge needs its documentation)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function activate(string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(new FxContractResource($service->activate($id)), $this->message('contract_activated'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts/{id}/cancel', operationId: 'fxHedgingContractsCancel', summary: 'Cancel a contract without settlements', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function cancel(string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(new FxContractResource($service->cancel($id)), $this->message('contract_cancelled'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts/{id}/expire', operationId: 'fxHedgingContractsExpire', summary: 'Mark a matured contract as expired', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function expire(string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(new FxContractResource($service->expire($id)), $this->message('contract_expired'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts/{id}/mtm', operationId: 'fxHedgingContractsMtm', summary: 'Mark-to-market valuation with the effective / ineffective split and the accounting entry', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Valuation')])]
    public function mtm(ComputeMtmRequest $request, string $id, ComputeFxDerivativeMarkToMarketHandler $handler): JsonResponse
    {
        $result = $handler->handle(new ComputeFxDerivativeMarkToMarketCommand(
            ContractId::fromString($id),
            $this->day($request->validated('valuation_date')),
            (bool) $request->validated('post_to_ledger', false),
            $this->userId(),
        ));

        return $this->successResponse([
            'contract' => new FxContractResource($result['contract']),
            'valuation' => new ValuationResource($result['valuation']),
            'entry' => $result['entry'] === null ? null : new AccountingEntryResource($result['entry']),
            'effectiveness' => $result['effectiveness'],
        ], $this->message('mtm_computed'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/contracts/{id}/valuations', operationId: 'fxHedgingContractsValuations', summary: 'Valuation history of a contract', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Valuations')])]
    public function valuations(string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(ValuationResource::collection($service->valuations($id)), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/contracts/{id}/allocations', operationId: 'fxHedgingContractsAllocations', summary: 'Allocations of a contract to invoices and orders', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Allocations')])]
    public function allocations(string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(AllocationResource::collection($service->allocations($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts/{id}/allocations', operationId: 'fxHedgingContractsAllocate', summary: 'Allocate the contract (all or part of the notional) to a customer / supplier invoice or an order', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Allocation')])]
    public function allocate(AllocateContractRequest $request, string $id, AllocateFxForwardToCommercialItemHandler $handler): JsonResponse
    {
        $allocation = $handler->handle(new AllocateFxForwardToCommercialItemCommand(
            ContractId::fromString($id),
            CommercialItemType::from((string) $request->validated('item_type')),
            (string) $request->validated('item_id'),
            (string) $request->validated('allocated_amount'),
            $this->userId(),
        ));

        return $this->createdResponse(new AllocationResource($allocation), $this->message('allocation_saved'));
    }

    #[OA\Delete(path: '/api/v1/fx-hedging/allocations/{id}', operationId: 'fxHedgingAllocationsCancel', summary: 'Cancel an open allocation and free its notional', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Allocation')])]
    public function cancelAllocation(string $id, AllocateFxForwardToCommercialItemHandler $handler): JsonResponse
    {
        return $this->successResponse(new AllocationResource($handler->cancel($id)), $this->message('allocation_cancelled'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts/{id}/settle', operationId: 'fxHedgingContractsSettle', summary: 'Settle the contract at the locked-in rate (an allocation, or directly at maturity) and compute the realised FX result', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Settlement')])]
    public function settle(SettleContractRequest $request, string $id, SettleFxForwardHandler $handler): JsonResponse
    {
        $result = $handler->handle(new SettleFxForwardCommand(
            ContractId::fromString($id),
            $this->day($request->validated('settlement_date')),
            $request->validated('allocation_id'),
            $request->validated('amount') === null ? null : (string) $request->validated('amount'),
            $request->validated('spot_rate') === null ? null : (string) $request->validated('spot_rate'),
            (bool) $request->validated('post_to_ledger', false),
            $this->userId(),
        ));

        return $this->successResponse([
            'contract' => new FxContractResource($result['contract']),
            'allocation' => $result['allocation'] === null ? null : new AllocationResource($result['allocation']),
            'result' => $result['result'],
            'entries' => AccountingEntryResource::collection(collect($result['entries'])),
        ], $this->message('settled'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/contracts/{id}/accounting-entries', operationId: 'fxHedgingContractsEntries', summary: 'Accounting entries generated for a contract (OIC 32 / FER 27)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Entries')])]
    public function entries(string $id, FxContractService $service): JsonResponse
    {
        return $this->successResponse(AccountingEntryResource::collection($service->entries($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/contracts/{id}/accounting-entries/{entryId}/post', operationId: 'fxHedgingContractsEntryPost', summary: 'Post a proposed entry to the general ledger', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Entry')])]
    public function postEntry(string $id, string $entryId, FxContractService $service): JsonResponse
    {
        return $this->successResponse(new AccountingEntryResource($service->postEntry($id, $entryId, $this->userId())), $this->message('entry_posted'));
    }
}
