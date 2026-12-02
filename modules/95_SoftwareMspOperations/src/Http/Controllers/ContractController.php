<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\ContractService;
use Modules\SoftwareMspOperations\Application\Services\HourLedgerService;
use Modules\SoftwareMspOperations\Application\Services\KpiService;
use Modules\SoftwareMspOperations\Application\Services\RenewalService;
use Modules\SoftwareMspOperations\Application\Services\TicketLookup;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\ActionRequest;
use Modules\SoftwareMspOperations\Http\Requests\AdjustmentRequest;
use Modules\SoftwareMspOperations\Http\Requests\CancelContractRequest;
use Modules\SoftwareMspOperations\Http\Requests\RenewalProposalRequest;
use Modules\SoftwareMspOperations\Http\Requests\RenewContractRequest;
use Modules\SoftwareMspOperations\Http\Requests\ReverseDeductionRequest;
use Modules\SoftwareMspOperations\Http\Requests\SaveContractRequest;
use Modules\SoftwareMspOperations\Http\Requests\TopUpRequest;
use Modules\SoftwareMspOperations\Http\Resources\ContractResource;
use Modules\SoftwareMspOperations\Http\Resources\DeductionResource;
use Modules\SoftwareMspOperations\Http\Resources\RenewalProposalResource;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;
use OpenApi\Attributes as OA;

/**
 * Prepaid-hours (Monte Ore) service contracts: life cycle, the immutable hours ledger with manual adjustments, top-ups and reversals, the deduction
 * simulator and the renewal quote.
 */
final class ContractController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/contracts', operationId: 'mspContractsIndex', summary: 'Prepaid-hours contracts', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Contracts')])]
    public function index(ContractService $contracts): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);
        $page = $contracts->search($this->filters(), $this->perPage());

        return $this->listed(ContractResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/msp/contracts', operationId: 'mspContractsStore', summary: 'Create a prepaid-hours contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Contract')])]
    public function store(SaveContractRequest $request, ContractService $contracts): JsonResponse
    {
        Gate::authorize('create', MspContract::class);

        return $this->createdResponse(new ContractResource($contracts->create($request->validated(), $this->userId())), $this->message('contract_saved'));
    }

    #[OA\Get(path: '/api/v1/msp/contracts/{id}', operationId: 'mspContractsShow', summary: 'One prepaid-hours contract with its burn rate', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function show(string $id, ContractService $contracts, KpiService $kpis): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);
        $contract = $contracts->find($id);

        foreach ($kpis->contractBurn($contract) as $key => $value) {
            $contract->setAttribute($key, $value);
        }

        return $this->successResponse(new ContractResource($contract), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/msp/contracts/{id}', operationId: 'mspContractsUpdate', summary: 'Change the rules of a contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function update(string $id, SaveContractRequest $request, ContractService $contracts): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));

        return $this->successResponse(new ContractResource($contracts->update($id, $request->validated(), $this->userId())), $this->message('contract_saved'));
    }

    #[OA\Delete(path: '/api/v1/msp/contracts/{id}', operationId: 'mspContractsDestroy', summary: 'Delete a draft contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ContractService $contracts): JsonResponse
    {
        Gate::authorize('delete', $contracts->find($id));
        $contracts->delete($id, $this->userId());

        return $this->successResponse(null, $this->message('contract_deleted'));
    }

    #[OA\Post(path: '/api/v1/msp/contracts/{id}/activate', operationId: 'mspContractsActivate', summary: 'Activate a draft contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function activate(string $id, ActionRequest $request, ContractService $contracts): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));

        return $this->successResponse(new ContractResource($contracts->activate($id, $this->userId())), $this->message('contract_activated'));
    }

    #[OA\Post(path: '/api/v1/msp/contracts/{id}/cancel', operationId: 'mspContractsCancel', summary: 'Cancel a contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function cancel(string $id, CancelContractRequest $request, ContractService $contracts): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));

        return $this->successResponse(new ContractResource($contracts->cancel($id, $request->validated('reason'), $this->userId())), $this->message('contract_cancelled'));
    }

    #[OA\Post(path: '/api/v1/msp/contracts/{id}/renew', operationId: 'mspContractsRenew', summary: 'Renew a contract with rollover of the unused hours', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'New contract')])]
    public function renew(string $id, RenewContractRequest $request, ContractService $contracts): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));

        return $this->createdResponse(new ContractResource($contracts->renew($id, $request->validated(), $this->userId())), $this->message('contract_renewed'));
    }

    #[OA\Get(path: '/api/v1/msp/contracts/{id}/ledger', operationId: 'mspContractsLedger', summary: 'Hours ledger of a contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Ledger entries')])]
    public function ledger(string $id, ContractService $contracts, HourLedgerService $ledger, TicketLookup $tickets): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);
        $contract = $contracts->find($id);
        $page = $ledger->ledgerQuery((string) $contract->id, $this->filters()['kind'] ?? null)->paginate($this->perPage());
        $tickets->preload(array_values(array_filter(array_map(static fn (TicketTimeDeduction $entry): ?string => $entry->ticket_id !== null ? (string) $entry->ticket_id : null, $page->items()))));

        return $this->listed(DeductionResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/msp/contracts/{id}/adjustments', operationId: 'mspContractsAdjust', summary: 'Manual credit or debit of hours', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Ledger entry')])]
    public function adjust(string $id, AdjustmentRequest $request, ContractService $contracts, HourLedgerService $ledger): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));
        $data = $request->validated();
        $entry = $ledger->adjust($contracts->find($id), (string) $data['direction'], (string) $data['hours'], (string) $data['reason'], $this->userId());

        return $this->createdResponse(new DeductionResource($entry), $this->message('adjustment_saved'));
    }

    #[OA\Post(path: '/api/v1/msp/contracts/{id}/top-ups', operationId: 'mspContractsTopUp', summary: 'Purchase more hours on a contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Ledger entry')])]
    public function topUp(string $id, TopUpRequest $request, ContractService $contracts, HourLedgerService $ledger): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));
        $data = $request->validated();
        $entry = $ledger->topUp($contracts->find($id), (string) $data['hours'], $data['reference'] ?? null, $this->userId());

        return $this->createdResponse(new DeductionResource($entry), $this->message('top_up_saved'));
    }

    #[OA\Post(path: '/api/v1/msp/deductions/{id}/reverse', operationId: 'mspDeductionsReverse', summary: 'Reverse a ledger entry', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Reversal entry')])]
    public function reverse(string $id, ReverseDeductionRequest $request, HourLedgerService $ledger): JsonResponse
    {
        Gate::authorize('update', TicketTimeDeduction::query()->findOrFail($id));

        return $this->createdResponse(new DeductionResource($ledger->reverse($id, (string) $request->validated('reason'), $this->userId())), $this->message('deduction_reversed'));
    }

    #[OA\Get(path: '/api/v1/msp/contracts/{id}/deduction-preview', operationId: 'mspContractsDeductionPreview', summary: 'Deduction a time worked would cause', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Deduction preview')])]
    public function preview(string $id, Request $request, ContractService $contracts, HourLedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);
        $minutes = max(0, min(100000, (int) $request->query('minutes', 0)));
        $at = $request->query('at') !== null ? CarbonImmutable::parse((string) $request->query('at')) : CarbonImmutable::now();
        $priority = TicketPriority::tryFrom((string) $request->query('priority', '')) ?? TicketPriority::P3;

        return $this->successResponse($ledger->preview($contracts->find($id), $minutes, $at, $priority), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/msp/contracts/{id}/renewal-preview', operationId: 'mspContractsRenewalPreview', summary: 'Renewal quote preview', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Renewal preview')])]
    public function renewalPreview(string $id, ContractService $contracts, RenewalService $renewals): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);

        return $this->successResponse($renewals->preview($contracts->find($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/msp/contracts/{id}/renewal-proposals', operationId: 'mspContractsRenewalPropose', summary: 'Generate the renewal quote of a contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Renewal proposal')])]
    public function propose(string $id, RenewalProposalRequest $request, ContractService $contracts, RenewalService $renewals): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));
        $data = $request->validated();
        $proposal = $renewals->propose($contracts->find($id), 'manual', isset($data['pack_hours']) ? (string) $data['pack_hours'] : null, isset($data['unit_price']) ? (string) $data['unit_price'] : null, $this->userId());

        return $this->createdResponse(new RenewalProposalResource($proposal), $this->message('renewal_proposed'));
    }

    #[OA\Get(path: '/api/v1/msp/renewal-proposals', operationId: 'mspRenewalProposalsIndex', summary: 'Renewal proposals', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Proposals')])]
    public function proposals(Request $request, RenewalService $renewals): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);

        return $this->listed(RenewalProposalResource::collection($renewals->proposals($request->query('contract_id') !== null ? (string) $request->query('contract_id') : null))->resolve());
    }
}
