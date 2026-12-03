<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\TransferPricing\Application\Services\InternalTransferService;
use Modules\TransferPricing\Application\Services\ResponsibilityCenterLedgerService;
use Modules\TransferPricing\Application\Services\ResponsibilityCenterService;
use Modules\TransferPricing\Http\Controllers\Concerns\InteractsWithTransferPricing;
use Modules\TransferPricing\Http\Requests\ActionRequest;
use Modules\TransferPricing\Http\Requests\SaveInternalTransferRequest;
use Modules\TransferPricing\Http\Requests\SaveResponsibilityCenterRequest;
use Modules\TransferPricing\Http\Resources\CenterResource;
use Modules\TransferPricing\Http\Resources\TransferResource;
use Modules\TransferPricing\Models\ResponsibilityCenter;
use OpenApi\Attributes as OA;

/**
 * Responsibility center hierarchy, P&L scorecards (ROCE / ROI) and internal transfers.
 */
final class ResponsibilityCenterController extends Controller
{
    use ApiResponse;
    use InteractsWithTransferPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/responsibility-centers', operationId: 'responsibilityCentersIndex', summary: 'List the responsibility centers', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Centers')])]
    public function index(ResponsibilityCenterService $service): JsonResponse
    {
        Gate::authorize('viewAny', ResponsibilityCenter::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage(100)), CenterResource::class);
    }

    #[OA\Get(path: '/api/v1/responsibility-centers/tree', operationId: 'responsibilityCentersTree', summary: 'The responsibility center tree', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Tree')])]
    public function tree(ResponsibilityCenterService $service): JsonResponse
    {
        Gate::authorize('viewAny', ResponsibilityCenter::class);

        return $this->successResponse($this->nest($service->tree()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/responsibility-centers', operationId: 'responsibilityCentersStore', summary: 'Create a responsibility center', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 201, description: 'Center')])]
    public function store(SaveResponsibilityCenterRequest $request, ResponsibilityCenterService $service): JsonResponse
    {
        Gate::authorize('create', ResponsibilityCenter::class);

        return $this->createdResponse(new CenterResource($service->create($request->validated(), $this->userId())), $this->message('center_saved'));
    }

    #[OA\Get(path: '/api/v1/responsibility-centers/{id}', operationId: 'responsibilityCentersShow', summary: 'A responsibility center', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Center')])]
    public function show(string $id, ResponsibilityCenterService $service): JsonResponse
    {
        $center = $service->find($id);
        Gate::authorize('view', $center);

        return $this->successResponse(new CenterResource($center), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/responsibility-centers/{id}', operationId: 'responsibilityCentersUpdate', summary: 'Change a responsibility center', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Center')])]
    public function update(SaveResponsibilityCenterRequest $request, string $id, ResponsibilityCenterService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new CenterResource($service->update($id, $request->validated(), $this->userId())), $this->message('center_saved'));
    }

    #[OA\Delete(path: '/api/v1/responsibility-centers/{id}', operationId: 'responsibilityCentersDestroy', summary: 'Delete a responsibility center without children or transfers', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(ActionRequest $request, string $id, ResponsibilityCenterService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('center_deleted'));
    }

    #[OA\Get(path: '/api/v1/responsibility-centers/{id}/pnl', operationId: 'responsibilityCentersPnl', summary: 'P&L, ROCE and ROI scorecard of a center (rolled up over its children)', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Scorecard')])]
    public function pnl(Request $request, string $id, ResponsibilityCenterService $centers, ResponsibilityCenterLedgerService $ledger): JsonResponse
    {
        Gate::authorize('view', $centers->find($id));
        [$from, $to] = $ledger->period($request->query('from'), $request->query('to'));

        return $this->successResponse($ledger->pnl($id, $from, $to), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/responsibility-centers/pnl-overview', operationId: 'responsibilityCentersPnlOverview', summary: 'Scorecard of every active responsibility center', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Scorecards')])]
    public function overview(Request $request, ResponsibilityCenterLedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', ResponsibilityCenter::class);
        [$from, $to] = $ledger->period($request->query('from'), $request->query('to'));

        return $this->successResponse($ledger->overview($from, $to), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/responsibility-centers/internal-transfers', operationId: 'responsibilityCentersTransfersIndex', summary: 'List the internal transfers between centers', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Transfers')])]
    public function transfers(InternalTransferService $service): JsonResponse
    {
        Gate::authorize('viewAny', ResponsibilityCenter::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), TransferResource::class);
    }

    #[OA\Post(path: '/api/v1/responsibility-centers/internal-transfers', operationId: 'responsibilityCentersTransfersStore', summary: 'Record an internal transfer priced at standard cost, transfer price or cost plus', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 201, description: 'Transfer')])]
    public function storeTransfer(SaveInternalTransferRequest $request, InternalTransferService $service): JsonResponse
    {
        Gate::authorize('create', ResponsibilityCenter::class);

        return $this->createdResponse(new TransferResource($service->create($request->validated(), $this->userId())), $this->message('transfer_saved'));
    }

    #[OA\Delete(path: '/api/v1/responsibility-centers/internal-transfers/{id}', operationId: 'responsibilityCentersTransfersDestroy', summary: 'Delete an internal transfer', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyTransfer(ActionRequest $request, string $id, InternalTransferService $service): JsonResponse
    {
        Gate::authorize('create', ResponsibilityCenter::class);
        $service->delete($id);

        return $this->successResponse(null, $this->message('transfer_deleted'));
    }

    /**
     * @param  list<array{model: ResponsibilityCenter, children: list<mixed>}>  $nodes
     * @return list<array<string, mixed>>
     */
    private function nest(array $nodes): array
    {
        return array_map(fn (array $node): array => (new CenterResource($node['model']))->resolve() + ['children' => $this->nest($node['children'])], $nodes);
    }
}
