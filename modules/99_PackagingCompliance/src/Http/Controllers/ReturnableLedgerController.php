<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Commands\ReconcileAndBillUnreturnedContainersCommand;
use Modules\PackagingCompliance\Application\Commands\ReconcileAndBillUnreturnedContainersHandler;
use Modules\PackagingCompliance\Application\Commands\RecordReturnableMovementCommand;
use Modules\PackagingCompliance\Application\Queries\GetPartnerReturnableLedgerHandler;
use Modules\PackagingCompliance\Application\Queries\GetPartnerReturnableLedgerQuery;
use Modules\PackagingCompliance\Application\Queries\ListReturnableBalancesHandler;
use Modules\PackagingCompliance\Application\Queries\ListReturnableBalancesQuery;
use Modules\PackagingCompliance\Application\Services\ReturnableLedgerService;
use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Enums\PartnerRole;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Http\Requests\LedgerFilterRequest;
use Modules\PackagingCompliance\Http\Requests\ReconcileContainersRequest;
use Modules\PackagingCompliance\Http\Requests\RecordMovementRequest;
use Modules\PackagingCompliance\Http\Resources\LedgerEntryResource;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;
use OpenApi\Attributes as OA;

/**
 * Returnable packaging accounting (vuoti a rendere / Leergut): ledger, balances, partner statement, manual movements and the billing of the unreturned containers.
 */
final class ReturnableLedgerController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/packaging/returnables/ledger', operationId: 'packagingReturnablesLedger', summary: 'Movements of the returnable packaging ledger', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Ledger')])]
    public function ledger(LedgerFilterRequest $request, ReturnableLedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', ReturnablePackagingLedgerEntry::class);

        return $this->paged($ledger->ledgerPage($request->validated(), $this->perPage()), LedgerEntryResource::class);
    }

    #[OA\Get(path: '/api/v1/packaging/returnables/balances', operationId: 'packagingReturnablesBalances', summary: 'Balances of the returnable containers by partner and container type', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Balances')])]
    public function balances(LedgerFilterRequest $request, ListReturnableBalancesHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', ReturnablePackagingLedgerEntry::class);
        $result = $handler->handle(new ListReturnableBalancesQuery($request->validated()));

        return $this->successResponse($result['balances'], $this->message('listed'), 200, ['total_deposit_held' => $result['total_deposit_held'], 'overdue_partners' => $result['overdue_partners']]);
    }

    #[OA\Get(path: '/api/v1/packaging/returnables/partners/{id}/statement', operationId: 'packagingReturnablesStatement', summary: 'Returnable container statement of a partner', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function statement(string $id, GetPartnerReturnableLedgerHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', ReturnablePackagingLedgerEntry::class);
        $statement = $handler->handle(new GetPartnerReturnableLedgerQuery($id));
        $statement['entries'] = LedgerEntryResource::collection($statement['entries']);

        return $this->successResponse($statement, $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/packaging/returnables/movements', operationId: 'packagingReturnablesRecord', summary: 'Record a delivery, return, carrier transfer or adjustment of returnable containers', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 201, description: 'Movement')])]
    public function record(RecordMovementRequest $request, ReturnableLedgerService $ledger): JsonResponse
    {
        Gate::authorize('create', ReturnablePackagingLedgerEntry::class);
        $data = $request->validated();

        $entry = $ledger->record(new RecordReturnableMovementCommand(
            (string) $data['partner_id'],
            PartnerRole::from((string) $data['partner_role']),
            (string) $data['container_type_id'],
            MovementType::from((string) $data['movement_type']),
            (string) $data['quantity'],
            (string) ($data['document_date'] ?? CarbonImmutable::now()->toDateString()),
            (string) ($data['document_type'] ?? 'manual'),
            $data['document_id'] ?? null,
            $data['notes'] ?? null,
            $this->userId(),
        ));

        return $this->createdResponse(new LedgerEntryResource($entry->load(['partner', 'containerTypeModel'])), $this->message('movement_recorded'));
    }

    #[OA\Post(path: '/api/v1/packaging/returnables/reconcile', operationId: 'packagingReturnablesReconcile', summary: 'Bill the containers not returned by their due date as a taxable sale', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Billed containers')])]
    public function reconcile(ReconcileContainersRequest $request, ReconcileAndBillUnreturnedContainersHandler $handler): JsonResponse
    {
        Gate::authorize('create', ReturnablePackagingLedgerEntry::class);
        $data = $request->validated();

        $result = $handler->handle(new ReconcileAndBillUnreturnedContainersCommand(
            (string) ($data['reference_date'] ?? CarbonImmutable::now()->toDateString()),
            $data['partner_id'] ?? null,
            (bool) ($data['emit'] ?? false),
            $this->userId(),
        ));

        return $this->successResponse($result, $this->message($result['invoices'] === [] ? 'nothing_to_bill' : 'containers_billed'));
    }
}
