<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Services\LedgerService;
use Modules\NotaryVertical\Http\Controllers\Concerns\InteractsWithNotary;
use Modules\NotaryVertical\Http\Requests\InterestRequest;
use Modules\NotaryVertical\Http\Requests\MuiDebitRequest;
use Modules\NotaryVertical\Http\Requests\PaymentRequest;
use Modules\NotaryVertical\Http\Requests\ReleaseEscrowRequest;
use Modules\NotaryVertical\Http\Resources\EscrowResource;
use Modules\NotaryVertical\Http\Resources\MovementResource;
use Modules\NotaryVertical\Models\EscrowDeposit;
use Modules\NotaryVertical\Models\LedgerMovement;
use OpenApi\Attributes as OA;

/**
 * Dedicated account L. 147/2013 (Klientengeldkonto) and price escrow ledger: reconciliation, payment split, MUI debit matching, escrow release and
 * interest to the State.
 */
final class LedgerController extends Controller
{
    use ApiResponse;
    use InteractsWithNotary;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/notary/ledger/reconciliation', operationId: 'notaryLedgerReconciliation', summary: 'Statement of reconciliation (quadratura) per dossier and per client', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Reconciliation')])]
    public function reconciliation(LedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', LedgerMovement::class);

        return $this->successResponse($ledger->reconciliation(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/notary/ledger/movements', operationId: 'notaryLedgerMovements', summary: 'Movements of the accounts (filter by dossier_id, bucket, movement_type, account)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Movements')])]
    public function movements(LedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', LedgerMovement::class);

        return $this->paged($ledger->movements($this->filters(), $this->perPage()), MovementResource::class);
    }

    #[OA\Get(path: '/api/v1/notary/ledger/escrows', operationId: 'notaryLedgerEscrows', summary: 'Price escrow deposits (filter by status)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Escrows')])]
    public function escrows(LedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', EscrowDeposit::class);
        $status = request()->query('status');

        return $this->successResponse(EscrowResource::collection($ledger->escrows($status === null ? null : (string) $status)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/notary/ledger/payments', operationId: 'notaryLedgerPayments', summary: 'Register an incoming payment split between tax advances, price escrow and fees', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Movements')])]
    public function payment(PaymentRequest $request, LedgerService $ledger): JsonResponse
    {
        Gate::authorize('create', LedgerMovement::class);

        return $this->createdResponse(MovementResource::collection($ledger->registerIncomingPayment($request->validated(), $this->userId())), $this->message('payment_registered'));
    }

    #[OA\Post(path: '/api/v1/notary/ledger/mui-debits', operationId: 'notaryLedgerMuiDebits', summary: 'Match the electronic F24 / MUI debit against the tax advances', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Movement')])]
    public function muiDebit(MuiDebitRequest $request, LedgerService $ledger): JsonResponse
    {
        Gate::authorize('create', LedgerMovement::class);

        return $this->createdResponse(new MovementResource($ledger->matchMuiDebit($request->validated(), $this->userId())), $this->message('mui_debit_matched'));
    }

    #[OA\Post(path: '/api/v1/notary/ledger/escrows/{id}/release', operationId: 'notaryLedgerEscrowRelease', summary: 'Release a price deposit (blocked until the transcription is verified clean)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Escrow')])]
    public function release(ReleaseEscrowRequest $request, string $id, LedgerService $ledger): JsonResponse
    {
        Gate::authorize('update', EscrowDeposit::query()->findOrFail($id));

        return $this->successResponse(new EscrowResource($ledger->releaseEscrow($id, $request->validated(), $this->userId())), $this->message('escrow_released'));
    }

    #[OA\Post(path: '/api/v1/notary/ledger/interest', operationId: 'notaryLedgerInterest', summary: 'Register interest accrued on the dedicated account', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Movement')])]
    public function interest(InterestRequest $request, LedgerService $ledger): JsonResponse
    {
        Gate::authorize('create', LedgerMovement::class);

        return $this->createdResponse(new MovementResource($ledger->accrueInterest($request->validated(), $this->userId())), $this->message('interest_accrued'));
    }

    #[OA\Post(path: '/api/v1/notary/ledger/interest/remit', operationId: 'notaryLedgerInterestRemit', summary: 'Remit accrued interest to the State (Fondo PMI)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Movement')])]
    public function remit(InterestRequest $request, LedgerService $ledger): JsonResponse
    {
        Gate::authorize('create', LedgerMovement::class);

        return $this->createdResponse(new MovementResource($ledger->remitInterest($request->validated(), $this->userId())), $this->message('interest_remitted'));
    }
}
