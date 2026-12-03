<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ConsignmentStock\Application\Handlers\ForceInvoiceLotHandler;
use Modules\ConsignmentStock\Application\Queries\LotPositionsQuery;
use Modules\ConsignmentStock\Http\Controllers\Concerns\InteractsWithConsignmentStock;
use Modules\ConsignmentStock\Http\Requests\ListFilterRequest;
use Modules\ConsignmentStock\Http\Resources\LotPositionResource;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use OpenApi\Attributes as OA;

/**
 * The lot positions with the 365-day traffic light, and the forced invoice of a lot.
 */
final class LotPositionController extends Controller
{
    use ApiResponse;
    use InteractsWithConsignmentStock;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/consignment-stock/lots', operationId: 'consignmentLotsIndex', summary: 'Lot positions with the 365-day traffic light (filter by agreement, direction, status, traffic light, product)', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Lot positions')])]
    public function index(ListFilterRequest $request, LotPositionsQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', ConsignmentStockLotPosition::class);

        return $this->paged($query->paginate($request->validated(), $this->perPage()), LotPositionResource::class);
    }

    #[OA\Post(path: '/api/v1/consignment-stock/lots/{id}/force-invoice', operationId: 'consignmentLotsForceInvoice', summary: 'Invoice at once what is still open on a lot position', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 201, description: 'Document generated')])]
    public function forceInvoice(string $id, ForceInvoiceLotHandler $handler): JsonResponse
    {
        Gate::authorize('update', ConsignmentStockLotPosition::query()->findOrFail($id));
        $declaration = $handler->handle($id, $this->userId());
        $lot = ConsignmentStockLotPosition::query()->with(['agreement.partner', 'product'])->findOrFail($id);

        return $this->createdResponse([
            'generated_document_type' => $declaration->generated_document_type,
            'generated_document_id' => $declaration->generated_invoice_or_self_invoice_id,
            'lot' => new LotPositionResource($lot),
        ], $this->message('invoiced'));
    }
}
