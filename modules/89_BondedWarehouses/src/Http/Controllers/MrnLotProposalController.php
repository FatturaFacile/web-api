<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BondedWarehouses\Application\Services\MrnLotProposalService;
use Modules\BondedWarehouses\Http\Controllers\Concerns\InteractsWithBondedWarehouses;
use Modules\BondedWarehouses\Http\Requests\ConfirmMrnLotProposalRequest;
use Modules\BondedWarehouses\Http\Requests\RejectMrnLotProposalRequest;
use Modules\BondedWarehouses\Http\Resources\MrnLotProposalResource;
use Modules\BondedWarehouses\Models\BondedMrnLot;
use Modules\BondedWarehouses\Models\BondedMrnLotProposal;
use OpenApi\Attributes as OA;

/**
 * MRN lot proposals created from accepted customs import declarations: list, confirm into a warehouse authorization, reject.
 */
final class MrnLotProposalController extends Controller
{
    use ApiResponse;
    use InteractsWithBondedWarehouses;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/bonded-warehouses/mrn-proposals', operationId: 'bondedWarehousesMrnProposalsIndex', summary: 'MRN lot proposals from accepted customs import declarations (filter by status or MRN)', security: self::SECURITY, tags: ['Bonded warehouses'], responses: [new OA\Response(response: 200, description: 'Proposals')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', BondedMrnLotProposal::class);

        $query = BondedMrnLotProposal::query()->orderByDesc('created_at');

        if (is_string(request()->query('status')) && request()->query('status') !== '') {
            $query->where('status', request()->query('status'));
        }

        if (is_string(request()->query('mrn')) && request()->query('mrn') !== '') {
            $query->where('mrn', strtoupper((string) request()->query('mrn')));
        }

        return $this->paged($query->paginate($this->perPage()), MrnLotProposalResource::class);
    }

    #[OA\Post(path: '/api/v1/bonded-warehouses/mrn-proposals/{id}/confirm', operationId: 'bondedWarehousesMrnProposalsConfirm', summary: 'Confirm a proposal: register the MRN lot in the chosen warehouse authorization and engage the CGU', security: self::SECURITY, tags: ['Bonded warehouses'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'MRN lot registered'), new OA\Response(response: 409, description: 'Proposal no longer pending')])]
    public function confirm(string $id, ConfirmMrnLotProposalRequest $request, MrnLotProposalService $proposals): JsonResponse
    {
        Gate::authorize('create', BondedMrnLot::class);

        $lot = $proposals->confirm($id, $request->validated(), $this->userId());

        return $this->createdResponse(['mrn_lot_id' => (string) $lot->id, 'mrn_number' => $lot->mrn_number, 'mrn_item_number' => $lot->mrn_item_number], $this->message('mrn_registered'));
    }

    #[OA\Post(path: '/api/v1/bonded-warehouses/mrn-proposals/{id}/reject', operationId: 'bondedWarehousesMrnProposalsReject', summary: 'Reject a proposal (the goods are not entering a bonded warehouse)', security: self::SECURITY, tags: ['Bonded warehouses'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Proposal rejected')])]
    public function reject(string $id, RejectMrnLotProposalRequest $request, MrnLotProposalService $proposals): JsonResponse
    {
        Gate::authorize('create', BondedMrnLot::class);

        $reason = $request->validated('reason');

        return $this->successResponse(new MrnLotProposalResource($proposals->reject($id, is_string($reason) ? $reason : null)), $this->message('mrn_proposal_rejected'));
    }
}
