<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Gate;
use Modules\ReturnableTransportItems\Application\Queries\BalanceQuery;
use Modules\ReturnableTransportItems\Application\Services\CustodyService;
use Modules\ReturnableTransportItems\Application\Services\DemurrageBillingService;
use Modules\ReturnableTransportItems\Application\Services\StatementService;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Http\Controllers\Concerns\InteractsWithRti;
use Modules\ReturnableTransportItems\Http\Requests\AdjustPoolRequest;
use Modules\ReturnableTransportItems\Http\Requests\DispatchRequest;
use Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest;
use Modules\ReturnableTransportItems\Http\Requests\LostRequest;
use Modules\ReturnableTransportItems\Http\Requests\ReturnRequest;
use Modules\ReturnableTransportItems\Http\Requests\TransferRequest;
use Modules\ReturnableTransportItems\Http\Resources\BalanceResource;
use Modules\ReturnableTransportItems\Http\Resources\BillingResource;
use Modules\ReturnableTransportItems\Http\Resources\MovementResource;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use OpenApi\Attributes as OA;

/**
 * Custody ledger: dispatch, return, loss, internal transfer and pool reconciliation; balances per counterparty and the custody statement.
 */
final class CustodyController extends Controller
{
    use ApiResponse;
    use InteractsWithRti;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/rti/movements', operationId: 'rtiMovementsIndex', summary: 'Custody movements (ledger)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Movements')])]
    public function index(ListFilterRequest $request, CustodyService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiCustodyMovement::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), MovementResource::class);
    }

    #[OA\Get(path: '/api/v1/rti/movements/{id}', operationId: 'rtiMovementsShow', summary: 'A custody movement', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Movement')])]
    public function show(string $id, CustodyService $service): JsonResponse
    {
        $movement = $service->find($id);
        Gate::authorize('view', $movement);
        $this->named([$movement]);

        return $this->successResponse(new MovementResource($movement), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/rti/movements/dispatch', operationId: 'rtiMovementsDispatch', summary: 'Dispatch returnable items (serialized by scanned code, pool by quantity); a blocked unit is refused with the exact compliance reason', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Movements'), new OA\Response(response: 422, description: 'Compliance block')])]
    public function dispatch(DispatchRequest $request, CustodyService $service): JsonResponse
    {
        Gate::authorize('create', RtiCustodyMovement::class);

        return $this->createdResponse($this->movements($service->dispatch($request->validated(), $this->userId())), $this->message('dispatched'));
    }

    #[OA\Post(path: '/api/v1/rti/movements/return', operationId: 'rtiMovementsReturn', summary: 'Receive returnable items back (pool returns close the oldest outbound movements first, FIFO)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Movements')])]
    public function receive(ReturnRequest $request, CustodyService $service): JsonResponse
    {
        Gate::authorize('create', RtiCustodyMovement::class);

        return $this->createdResponse($this->movements($service->receiveReturn($request->validated(), $this->userId())), $this->message('returned'));
    }

    #[OA\Post(path: '/api/v1/rti/movements/transfer', operationId: 'rtiMovementsTransfer', summary: 'Move items between warehouses of the company', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Movements')])]
    public function transfer(TransferRequest $request, CustodyService $service): JsonResponse
    {
        Gate::authorize('create', RtiCustodyMovement::class);

        return $this->createdResponse($this->movements($service->transfer($request->validated(), $this->userId())), $this->message('transferred'));
    }

    #[OA\Post(path: '/api/v1/rti/movements/adjust', operationId: 'rtiMovementsAdjust', summary: 'Reconcile a pool balance with a positive or negative adjustment', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Movement')])]
    public function adjust(AdjustPoolRequest $request, CustodyService $service): JsonResponse
    {
        Gate::authorize('create', RtiCustodyMovement::class);

        return $this->createdResponse($this->movements([$service->adjustPool($request->validated(), $this->userId())]), $this->message('adjusted'));
    }

    #[OA\Post(path: '/api/v1/rti/movements/lost', operationId: 'rtiMovementsLost', summary: 'Declare items lost: custody closed, units lost_billed and a buyout billing draft prepared', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Buyout billings')])]
    public function lost(LostRequest $request, DemurrageBillingService $billing): JsonResponse
    {
        Gate::authorize('create', RtiCustodyMovement::class);
        $billings = $billing->buyout($request->validated(), $this->userId());
        $this->named($billings);

        return $this->createdResponse(BillingResource::collection($billings), $this->message('buyout_prepared'));
    }

    #[OA\Get(path: '/api/v1/rti/balances', operationId: 'rtiBalancesIndex', summary: 'Custody balances per counterparty and container type', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Balances')])]
    public function balances(ListFilterRequest $request, BalanceQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', RtiCustodyBalance::class);
        $page = $query->paginate($request->validated(), $this->perPage());

        return $this->successResponse(BalanceResource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }

    #[OA\Get(path: '/api/v1/rti/statements/{counterpartyType}/{counterpartyId}', operationId: 'rtiStatementsShow', summary: 'Custody statement of a counterparty: items out, free period left or overdue, FIFO aging, accrued demurrage', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function statement(ListFilterRequest $request, string $counterpartyType, string $counterpartyId, StatementService $service): JsonResponse|Response
    {
        Gate::authorize('viewAny', RtiCustodyBalance::class);
        $type = CounterpartyType::from($counterpartyType);
        $asOf = isset($request->validated()['as_of']) ? Carbon::parse((string) $request->validated()['as_of']) : null;

        if (($request->validated()['format'] ?? 'json') === 'pdf') {
            $file = $service->pdf($type, $counterpartyId, $request->user()?->locale, $asOf);

            return response($file['content'], 200, ['Content-Type' => $file['mime'], 'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"']);
        }

        return $this->successResponse($service->statement($type, $counterpartyId, $asOf), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/rti/statements/{counterpartyType}/{counterpartyId}/send', operationId: 'rtiStatementsSend', summary: 'E-mail the custody statement (PDF and portal link) to the counterparty', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Sent')])]
    public function sendStatement(string $counterpartyType, string $counterpartyId, StatementService $service): JsonResponse
    {
        Gate::authorize('create', RtiCustodyMovement::class);

        return $this->successResponse($service->send(CounterpartyType::from($counterpartyType), $counterpartyId, request()->user()?->locale), $this->message('statement_sent'));
    }

    /**
     * @param  list<RtiCustodyMovement>  $movements
     */
    private function movements(array $movements): mixed
    {
        $this->named($movements);

        return MovementResource::collection(collect($movements)->each->loadMissing(['type', 'unit']));
    }
}
