<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FxHedgingTreasury\Application\Commands\ExecuteDailyCashPoolSweepAndInterestCalcCommand;
use Modules\FxHedgingTreasury\Application\Commands\LiquidateQuarterlyCashPoolInterestCommand;
use Modules\FxHedgingTreasury\Application\Handlers\ExecuteDailyCashPoolSweepAndInterestCalcHandler;
use Modules\FxHedgingTreasury\Application\Handlers\LiquidateQuarterlyCashPoolInterestHandler;
use Modules\FxHedgingTreasury\Application\Services\CashPoolService;
use Modules\FxHedgingTreasury\Application\Services\ScalarStatementService;
use Modules\FxHedgingTreasury\Domain\Enums\PoolStatus;
use Modules\FxHedgingTreasury\Domain\ValueObjects\PoolId;
use Modules\FxHedgingTreasury\Http\Controllers\Concerns\InteractsWithFxHedging;
use Modules\FxHedgingTreasury\Http\Requests\LiquidationRequest;
use Modules\FxHedgingTreasury\Http\Requests\SaveCashPoolRequest;
use Modules\FxHedgingTreasury\Http\Requests\SaveParticipantRequest;
use Modules\FxHedgingTreasury\Http\Requests\ScalarStatementRequest;
use Modules\FxHedgingTreasury\Http\Requests\SweepRequest;
use Modules\FxHedgingTreasury\Http\Resources\CashPoolParticipantResource;
use Modules\FxHedgingTreasury\Http\Resources\CashPoolResource;
use Modules\FxHedgingTreasury\Http\Resources\LiquidationResource;
use Modules\FxHedgingTreasury\Http\Resources\SweepResource;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\CashPoolRepository;
use OpenApi\Attributes as OA;

/**
 * Group cash pooling and intercompany treasury: pool structures and participants, the hierarchy tree with the ESTV safe harbour badges, the daily sweep, the
 * Hamburg scalar statement and the quarterly interest liquidation.
 */
final class CashPoolController extends Controller
{
    use ApiResponse;
    use InteractsWithFxHedging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-hedging/cash-pools', operationId: 'fxHedgingCashPoolsIndex', summary: 'Group cash pool structures', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Pools')])]
    public function index(Request $request, CashPoolService $service): JsonResponse
    {
        return $this->paged($service->paginate($request->query(), $this->perPage()), CashPoolResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-hedging/cash-pools', operationId: 'fxHedgingCashPoolsStore', summary: 'Create a group cash pool structure', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Pool')])]
    public function store(SaveCashPoolRequest $request, CashPoolService $service): JsonResponse
    {
        return $this->createdResponse(new CashPoolResource($service->create($request->validated(), $this->userId())), $this->message('pool_saved'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/cash-pools/{id}', operationId: 'fxHedgingCashPoolsShow', summary: 'A cash pool with its participants', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function show(string $id, CashPoolService $service, CashPoolRepository $repository): JsonResponse
    {
        $pool = $service->find($id);

        return $this->successResponse([
            'pool' => new CashPoolResource($pool),
            'participants' => CashPoolParticipantResource::collection($repository->participants((string) $pool->getKey())),
        ], $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/fx-hedging/cash-pools/{id}', operationId: 'fxHedgingCashPoolsUpdate', summary: 'Change a cash pool structure', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function update(SaveCashPoolRequest $request, string $id, CashPoolService $service): JsonResponse
    {
        return $this->successResponse(new CashPoolResource($service->update($id, $request->validated())), $this->message('pool_saved'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/cash-pools/{id}/activate', operationId: 'fxHedgingCashPoolsActivate', summary: 'Activate a pool after validating every participant rate against the ESTV safe harbour', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function activate(string $id, CashPoolService $service): JsonResponse
    {
        $result = $service->activate($id, $this->userId());

        return $this->successResponse(['pool' => new CashPoolResource($result['pool']), 'compliance' => $result['compliance']], $this->message('pool_activated'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/cash-pools/{id}/suspend', operationId: 'fxHedgingCashPoolsSuspend', summary: 'Suspend a pool', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function suspend(string $id, CashPoolService $service): JsonResponse
    {
        return $this->successResponse(new CashPoolResource($service->setStatus($id, PoolStatus::Suspended)), $this->message('pool_status_changed'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/cash-pools/{id}/close', operationId: 'fxHedgingCashPoolsClose', summary: 'Close a pool', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function close(string $id, CashPoolService $service): JsonResponse
    {
        return $this->successResponse(new CashPoolResource($service->setStatus($id, PoolStatus::Closed)), $this->message('pool_status_changed'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/cash-pools/{id}/participants', operationId: 'fxHedgingCashPoolParticipantsStore', summary: 'Add a participant to the pool', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Participant')])]
    public function addParticipant(SaveParticipantRequest $request, string $id, CashPoolService $service): JsonResponse
    {
        return $this->createdResponse(new CashPoolParticipantResource($service->addParticipant($id, $request->validated(), $this->userId())), $this->message('participant_saved'));
    }

    #[OA\Put(path: '/api/v1/fx-hedging/cash-pools/{id}/participants/{participantId}', operationId: 'fxHedgingCashPoolParticipantsUpdate', summary: 'Change a participant (targets, intercompany account, active flag)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Participant')])]
    public function updateParticipant(SaveParticipantRequest $request, string $id, string $participantId, CashPoolService $service): JsonResponse
    {
        return $this->successResponse(new CashPoolParticipantResource($service->updateParticipant($id, $participantId, $request->validated())), $this->message('participant_saved'));
    }

    #[OA\Delete(path: '/api/v1/fx-hedging/cash-pools/{id}/participants/{participantId}', operationId: 'fxHedgingCashPoolParticipantsDestroy', summary: 'Remove a participant without history', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function removeParticipant(string $id, string $participantId, CashPoolService $service): JsonResponse
    {
        $service->removeParticipant($id, $participantId);

        return $this->successResponse(null, $this->message('participant_removed'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/cash-pools/{id}/tree', operationId: 'fxHedgingCashPoolsTree', summary: 'Hierarchy of the pool: master account, participants, balances, pooling mode and safe harbour badges', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Tree')])]
    public function tree(Request $request, string $id, CashPoolService $service): JsonResponse
    {
        return $this->successResponse($service->tree($id, $this->day($request->query('as_of'))), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/cash-pools/{id}/sweeps', operationId: 'fxHedgingCashPoolsSweep', summary: 'Execute (or simulate) the daily sweep with the intercompany interest accrual', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Sweep')])]
    public function sweep(SweepRequest $request, string $id, ExecuteDailyCashPoolSweepAndInterestCalcHandler $handler): JsonResponse
    {
        $simulate = (bool) $request->validated('simulate', false);
        $result = $handler->handle(new ExecuteDailyCashPoolSweepAndInterestCalcCommand(PoolId::fromString($id), $this->day($request->validated('sweep_date')), $simulate, $this->userId()));

        return $this->successResponse($result, $this->message($simulate ? 'sweep_simulated' : 'sweep_executed'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/cash-pools/{id}/sweeps', operationId: 'fxHedgingCashPoolsSweeps', summary: 'Daily sweep journal of the pool', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Sweeps')])]
    public function sweeps(Request $request, string $id, CashPoolRepository $repository): JsonResponse
    {
        $pool = $repository->find($id);
        $date = $request->query('date');

        return $this->paged($repository->sweeps((string) $pool->getKey(), $date === null ? null : (string) $date, $this->perPage(50)), SweepResource::class);
    }

    #[OA\Get(path: '/api/v1/fx-hedging/cash-pools/{id}/scalar-statement', operationId: 'fxHedgingCashPoolsScalarStatement', summary: 'Hamburg scalar statement (credit / debit numbers and interest) of the intercompany current accounts', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Statements')])]
    public function scalarStatement(ScalarStatementRequest $request, string $id, CashPoolRepository $repository, ScalarStatementService $statements): JsonResponse
    {
        $pool = $repository->find($id);
        $from = $this->day($request->validated('from'));
        $to = $this->day($request->validated('to'));
        $participantId = $request->validated('participant_id');
        $participants = $participantId === null ? $repository->participants((string) $pool->getKey()) : collect([$repository->findParticipant((string) $pool->getKey(), (string) $participantId)]);

        return $this->successResponse($participants->map(static fn ($participant): array => $statements->statement($pool, $participant, $from, $to))->values()->all(), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/cash-pools/{id}/liquidations', operationId: 'fxHedgingCashPoolsLiquidate', summary: 'Liquidate (or simulate) the intercompany interest of a quarter: debit / credit notes and ledger entry', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Liquidation')])]
    public function liquidate(LiquidationRequest $request, string $id, LiquidateQuarterlyCashPoolInterestHandler $handler): JsonResponse
    {
        $simulate = (bool) $request->validated('simulate', false);
        $block = $request->validated('block_on_breach');
        $result = $handler->handle(new LiquidateQuarterlyCashPoolInterestCommand(
            PoolId::fromString($id), (int) $request->validated('year'), (int) $request->validated('quarter'), $simulate, $block === null ? null : (bool) $block, $this->userId(),
        ));

        return $this->successResponse($result, $this->message($simulate ? 'liquidation_simulated' : 'liquidation_posted'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/cash-pools/{id}/liquidations', operationId: 'fxHedgingCashPoolsLiquidations', summary: 'Posted quarterly liquidations of the pool with their notes', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Liquidations')])]
    public function liquidations(string $id, CashPoolRepository $repository): JsonResponse
    {
        $pool = $repository->find($id);

        return $this->successResponse(LiquidationResource::collection($repository->liquidations((string) $pool->getKey())), $this->message('listed'));
    }
}
