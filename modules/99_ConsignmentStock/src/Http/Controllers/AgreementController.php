<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ConsignmentStock\Application\Commands\DispatchGoodsToConsignmentOrApprovalWarehouseCommand;
use Modules\ConsignmentStock\Application\Commands\ReturnConsignmentGoodsCommand;
use Modules\ConsignmentStock\Application\Handlers\DispatchGoodsHandler;
use Modules\ConsignmentStock\Application\Handlers\ReplenishHandler;
use Modules\ConsignmentStock\Application\Handlers\ReturnGoodsHandler;
use Modules\ConsignmentStock\Application\Services\AgreementService;
use Modules\ConsignmentStock\Http\Controllers\Concerns\InteractsWithConsignmentStock;
use Modules\ConsignmentStock\Http\Requests\DispatchGoodsRequest;
use Modules\ConsignmentStock\Http\Requests\ListFilterRequest;
use Modules\ConsignmentStock\Http\Requests\ReplenishRequest;
use Modules\ConsignmentStock\Http\Requests\ReturnGoodsRequest;
use Modules\ConsignmentStock\Http\Requests\SaveAgreementRequest;
use Modules\ConsignmentStock\Http\Resources\AgreementResource;
use Modules\ConsignmentStock\Http\Resources\LotPositionResource;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use OpenApi\Attributes as OA;

/**
 * Consignment / approval agreements and the goods movements under them: dispatch, return and Min-Max replenishment.
 */
final class AgreementController extends Controller
{
    use ApiResponse;
    use InteractsWithConsignmentStock;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/consignment-stock/agreements', operationId: 'consignmentAgreementsIndex', summary: 'Consignment, approval and loan agreements', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Agreements')])]
    public function index(ListFilterRequest $request, AgreementService $service): JsonResponse
    {
        Gate::authorize('viewAny', ConsignmentAndApprovalStockAgreement::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), AgreementResource::class);
    }

    #[OA\Post(path: '/api/v1/consignment-stock/agreements', operationId: 'consignmentAgreementsStore', summary: 'Create an agreement', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 201, description: 'Agreement')])]
    public function store(SaveAgreementRequest $request, AgreementService $service): JsonResponse
    {
        Gate::authorize('create', ConsignmentAndApprovalStockAgreement::class);

        return $this->createdResponse(new AgreementResource($service->create($request->validated(), $this->userId())), $this->message('agreement_saved'));
    }

    #[OA\Get(path: '/api/v1/consignment-stock/agreements/{id}', operationId: 'consignmentAgreementsShow', summary: 'An agreement', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function show(string $id, AgreementService $service): JsonResponse
    {
        $agreement = $service->find($id);
        Gate::authorize('view', $agreement);

        return $this->successResponse(new AgreementResource($agreement), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/consignment-stock/agreements/{id}', operationId: 'consignmentAgreementsUpdate', summary: 'Change an agreement', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function update(SaveAgreementRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->update($id, $request->validated())), $this->message('agreement_saved'));
    }

    #[OA\Delete(path: '/api/v1/consignment-stock/agreements/{id}', operationId: 'consignmentAgreementsDestroy', summary: 'Delete an agreement that has no lot positions', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('agreement_deleted'));
    }

    #[OA\Post(path: '/api/v1/consignment-stock/agreements/{id}/dispatch', operationId: 'consignmentAgreementsDispatch', summary: 'Dispatch goods to the consignment warehouse of the partner (DDT without transfer of ownership)', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 201, description: 'Delivery note and lot positions')])]
    public function dispatch(DispatchGoodsRequest $request, string $id, DispatchGoodsHandler $handler): JsonResponse
    {
        Gate::authorize('update', ConsignmentAndApprovalStockAgreement::query()->findOrFail($id));
        $data = $request->validated();

        $result = $handler->handle(new DispatchGoodsToConsignmentOrApprovalWarehouseCommand(
            agreementId: $id,
            lines: $data['lines'],
            originWarehouseId: $data['origin_warehouse_id'] ?? null,
            deliveryDate: $data['delivery_date'] ?? null,
            supplierDdtNumber: $data['supplier_ddt_number'] ?? null,
            notes: $data['notes'] ?? null,
            userId: $this->userId(),
        ));

        return $this->createdResponse([
            'delivery_note_id' => $result['delivery_note_id'],
            'ddt_number' => $result['ddt_number'],
            'lots' => LotPositionResource::collection($result['lots']),
        ], $this->message('dispatched'));
    }

    #[OA\Post(path: '/api/v1/consignment-stock/agreements/{id}/returns', operationId: 'consignmentAgreementsReturns', summary: 'Return unsold or unapproved goods with a return DDT', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 201, description: 'Return delivery note and lot positions')])]
    public function returns(ReturnGoodsRequest $request, string $id, ReturnGoodsHandler $handler): JsonResponse
    {
        Gate::authorize('update', ConsignmentAndApprovalStockAgreement::query()->findOrFail($id));
        $data = $request->validated();

        $result = $handler->handle(new ReturnConsignmentGoodsCommand(
            agreementId: $id,
            lines: $data['lines'],
            destinationWarehouseId: $data['destination_warehouse_id'] ?? null,
            notes: $data['notes'] ?? null,
            userId: $this->userId(),
        ));

        return $this->createdResponse([
            'delivery_note_id' => $result['delivery_note_id'],
            'ddt_number' => $result['ddt_number'],
            'lots' => LotPositionResource::collection($result['lots']),
        ], $this->message('returned'));
    }

    #[OA\Post(path: '/api/v1/consignment-stock/agreements/{id}/replenish', operationId: 'consignmentAgreementsReplenish', summary: 'One-click Min-Max restock (new dispatch, or a purchase order for a passive consignment)', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 201, description: 'Delivery note or purchase order')])]
    public function replenish(ReplenishRequest $request, string $id, ReplenishHandler $handler): JsonResponse
    {
        Gate::authorize('update', ConsignmentAndApprovalStockAgreement::query()->findOrFail($id));
        $data = $request->validated();

        return $this->createdResponse($handler->handle($id, $data['lines'], $data['origin_warehouse_id'] ?? null, $this->userId()), $this->message('replenished'));
    }
}
