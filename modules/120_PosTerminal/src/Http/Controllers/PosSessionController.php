<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\PosSession;
use Illuminate\Http\JsonResponse;
use Modules\PosTerminal\Application\Commands\ClosePosSessionAndPostGlCommand;
use Modules\PosTerminal\Application\Commands\OpenPosSessionCommand;
use Modules\PosTerminal\Application\Commands\RecordCashInOutDropCommand;
use Modules\PosTerminal\Application\Handlers\ClosePosSessionAndPostGlHandler;
use Modules\PosTerminal\Application\Handlers\GetPosSessionXReportHandler;
use Modules\PosTerminal\Application\Handlers\OpenPosSessionHandler;
use Modules\PosTerminal\Application\Handlers\RecordCashInOutDropHandler;
use Modules\PosTerminal\Application\Queries\GetPosSessionXReportQuery;
use Modules\PosTerminal\Application\Services\PosSessionService;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Http\Controllers\Concerns\InteractsWithPos;
use Modules\PosTerminal\Http\Requests\ClosePosSessionRequest;
use Modules\PosTerminal\Http\Requests\OpenPosSessionRequest;
use Modules\PosTerminal\Http\Requests\RecordCashMovementRequest;
use Modules\PosTerminal\Http\Resources\PosCashMovementResource;
use Modules\PosTerminal\Http\Resources\PosSessionResource;
use Modules\PosTerminal\Http\Resources\PosZReportResource;
use Modules\PosTerminal\Models\PosCashMovement;
use OpenApi\Attributes as OA;

/**
 * Cashier sessions: opening, mid-shift cash movements, the X report and the blind Z closure.
 */
final class PosSessionController extends Controller
{
    use ApiResponse;
    use InteractsWithPos;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/pos-terminal/sessions', operationId: 'posTerminalSessionsIndex', summary: 'List the cashier sessions (filter by terminal and status)', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Sessions')])]
    public function index(): JsonResponse
    {
        $query = PosSession::query()->orderByDesc('opened_at');

        if (request()->filled('pos_terminal_id')) {
            $query->where('pos_terminal_id', (string) request()->query('pos_terminal_id'));
        }

        if (request()->filled('status')) {
            $query->where('status', (string) request()->query('status'));
        }

        return $this->paged($query->paginate($this->perPage()), PosSessionResource::class);
    }

    #[OA\Get(path: '/api/v1/pos-terminal/sessions/current', operationId: 'posTerminalSessionsCurrent', summary: 'The open session of a terminal, if any', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Session or null')])]
    public function current(): JsonResponse
    {
        $session = PosSession::query()
            ->where('pos_terminal_id', (string) request()->query('pos_terminal_id'))
            ->whereIn('status', [SessionStatus::OPEN->value, SessionStatus::CLOSING_CONTROL->value])
            ->latest('opened_at')
            ->first();

        return $this->successResponse($session === null ? null : new PosSessionResource($session), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/pos-terminal/sessions/{id}', operationId: 'posTerminalSessionsShow', summary: 'Show a cashier session', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Session')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new PosSessionResource(PosSession::query()->findOrFail($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/sessions', operationId: 'posTerminalSessionsOpen', summary: 'Open a cashier session with the opening cash float', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 201, description: 'Session opened')])]
    public function store(OpenPosSessionRequest $request, OpenPosSessionHandler $handler): JsonResponse
    {
        $session = $handler->handle(new OpenPosSessionCommand(
            (string) $request->validated('pos_terminal_id'),
            (string) $request->validated('opening_cash_float'),
            $request->validated('client_offline_uuid'),
            (string) $this->userId(),
        ));

        return $this->createdResponse(new PosSessionResource($session), $this->message('session_opened'));
    }

    #[OA\Get(path: '/api/v1/pos-terminal/sessions/{id}/cash-movements', operationId: 'posTerminalCashMovementsIndex', summary: 'Cash in, cash out and safe drops of a session', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Movements')])]
    public function cashMovements(string $id): JsonResponse
    {
        $session = PosSession::query()->findOrFail($id);

        return $this->successResponse(PosCashMovementResource::collection(PosCashMovement::query()->where('pos_session_id', $session->id)->orderBy('occurred_at')->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/sessions/{id}/cash-movements', operationId: 'posTerminalCashMovementsStore', summary: 'Record a cash in, cash out or safe drop (idempotent)', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 201, description: 'Movement recorded')])]
    public function recordCashMovement(RecordCashMovementRequest $request, string $id, RecordCashInOutDropHandler $handler): JsonResponse
    {
        $outcome = $handler->handle(new RecordCashInOutDropCommand($id, $request->validated(), $this->userId()));
        $resource = new PosCashMovementResource($outcome['movement']);

        return $outcome['created']
            ? $this->createdResponse($resource, $this->message('cash_movement_saved'))
            : $this->successResponse($resource, $this->message('cash_movement_saved'));
    }

    #[OA\Get(path: '/api/v1/pos-terminal/sessions/{id}/x-report', operationId: 'posTerminalSessionsXReport', summary: 'Real-time X report of a session, without closing it', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'X report')])]
    public function xReport(string $id, GetPosSessionXReportHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->handle(new GetPosSessionXReportQuery($id, request()->boolean('blind'))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/sessions/{id}/begin-closing', operationId: 'posTerminalSessionsBeginClosing', summary: 'Start the blind closure of a session', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Session in closing control')])]
    public function beginClosing(string $id, PosSessionService $sessions): JsonResponse
    {
        return $this->successResponse(new PosSessionResource($sessions->beginClosing(PosSession::query()->findOrFail($id))), $this->message('closing_started'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/sessions/{id}/close', operationId: 'posTerminalSessionsClose', summary: 'Blind Z closure: counted cash, Z report and General Ledger posting', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Session closed and posted')])]
    public function close(ClosePosSessionRequest $request, string $id, ClosePosSessionAndPostGlHandler $handler): JsonResponse
    {
        $denominations = $request->validated('denominations');
        $result = $handler->handle(new ClosePosSessionAndPostGlCommand(
            $id,
            (string) $request->validated('counted_closing_cash'),
            $denominations === null ? null : array_map(static fn (array $row): array => ['value' => (string) $row['value'], 'count' => (int) $row['count']], $denominations),
            $request->validated('notes'),
            $this->userId(),
        ));

        return $this->successResponse([
            'session' => new PosSessionResource($result['session']),
            'cash_difference_amount' => $result['cash_difference_amount'],
            'expected_closing_cash' => $result['expected_closing_cash'],
            'counted_closing_cash' => $result['counted_closing_cash'],
            'z_report' => new PosZReportResource($result['report']),
            'journal_entry_id' => $result['journal_entry_id'],
        ], $this->message('session_closed'));
    }
}
