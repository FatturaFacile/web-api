<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ElectronicsRepair\Application\Handlers\PartsHandler;
use Modules\ElectronicsRepair\Application\Queries\RepairQueries;
use Modules\ElectronicsRepair\Http\Controllers\Concerns\InteractsWithRepair;
use Modules\ElectronicsRepair\Http\Requests\AdjustStockRequest;
use Modules\ElectronicsRepair\Http\Requests\EmptyActionRequest;
use Modules\ElectronicsRepair\Http\Requests\FitPartRequest;
use Modules\ElectronicsRepair\Http\Requests\FlagDefectiveRequest;
use Modules\ElectronicsRepair\Http\Requests\SaveVariantRequest;
use Modules\ElectronicsRepair\Http\Requests\UpdateClaimRequest;
use Modules\ElectronicsRepair\Http\Resources\RmaResource;
use Modules\ElectronicsRepair\Http\Resources\TicketPartResource;
use Modules\ElectronicsRepair\Http\Resources\VariantResource;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\RmaClaim;
use Modules\ElectronicsRepair\Models\TicketPart;
use OpenApi\Attributes as OA;

/**
 * Spare parts by quality tier with the drawer stock, the parts fitted on a ticket and the supplier RMA claims of the defective ones.
 */
final class PartsController extends Controller
{
    use ApiResponse;
    use InteractsWithRepair;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/erepair/parts', operationId: 'erepairPartsIndex', summary: 'Part variants (filter by model, quality tier, low stock, search)', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Variants')])]
    public function index(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PartVariant::class);

        return $this->paged($queries->variants($this->filters(), $this->perPage()), VariantResource::class);
    }

    #[OA\Post(path: '/api/v1/erepair/parts', operationId: 'erepairPartsStore', summary: 'Register a part variant of a device model', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Variant')])]
    public function store(SaveVariantRequest $request, PartsHandler $handler): JsonResponse
    {
        Gate::authorize('create', PartVariant::class);

        return $this->createdResponse(new VariantResource($handler->saveVariant($request->validated())), $this->message('part_saved'));
    }

    #[OA\Put(path: '/api/v1/erepair/parts/{id}', operationId: 'erepairPartsUpdate', summary: 'Change a part variant', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Variant')])]
    public function update(SaveVariantRequest $request, string $id, PartsHandler $handler): JsonResponse
    {
        Gate::authorize('update', PartVariant::query()->findOrFail($id));

        return $this->successResponse(new VariantResource($handler->saveVariant($request->validated(), $id)), $this->message('part_saved'));
    }

    #[OA\Post(path: '/api/v1/erepair/parts/{id}/stock', operationId: 'erepairPartsStock', summary: 'Receive or correct the stock of a drawer', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Variant')])]
    public function adjustStock(AdjustStockRequest $request, string $id, PartsHandler $handler): JsonResponse
    {
        Gate::authorize('update', PartVariant::query()->findOrFail($id));

        return $this->successResponse(new VariantResource($handler->adjustStock($id, (int) $request->validated('delta'))), $this->message('stock_adjusted'));
    }

    #[OA\Post(path: '/api/v1/erepair/tickets/{id}/parts', operationId: 'erepairTicketPartsStore', summary: 'Fit a scanned spare part on the ticket', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Ticket part')])]
    public function fit(FitPartRequest $request, string $id, PartsHandler $handler): JsonResponse
    {
        Gate::authorize('update', RepairTicket::query()->findOrFail($id));

        return $this->createdResponse(new TicketPartResource($handler->fit($id, $request->validated())), $this->message('part_fitted'));
    }

    #[OA\Delete(path: '/api/v1/erepair/ticket-parts/{id}', operationId: 'erepairTicketPartsDestroy', summary: 'Remove a fitted part whose stock was not deducted yet', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function remove(string $id, PartsHandler $handler): JsonResponse
    {
        Gate::authorize('delete', TicketPart::query()->findOrFail($id));
        $handler->removePart($id);

        return $this->successResponse(null, $this->message('part_removed'));
    }

    #[OA\Post(path: '/api/v1/erepair/ticket-parts/{id}/defective', operationId: 'erepairTicketPartsDefective', summary: 'Flag a fitted part as defective and open the supplier RMA', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'RMA claim')])]
    public function flagDefective(FlagDefectiveRequest $request, string $id, PartsHandler $handler): JsonResponse
    {
        Gate::authorize('update', TicketPart::query()->findOrFail($id));

        return $this->createdResponse(new RmaResource($handler->flagDefective($id, $request->validated('note'))), $this->message('rma_opened'));
    }

    #[OA\Get(path: '/api/v1/erepair/rma-claims', operationId: 'erepairRmaIndex', summary: 'Supplier RMA claims', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Claims')])]
    public function claims(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', RmaClaim::class);

        return $this->paged($queries->claims($this->filters(), $this->perPage()), RmaResource::class);
    }

    #[OA\Put(path: '/api/v1/erepair/rma-claims/{id}', operationId: 'erepairRmaUpdate', summary: 'Move an RMA claim forward (shipped, credited, rejected)', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function updateClaim(UpdateClaimRequest $request, string $id, PartsHandler $handler): JsonResponse
    {
        Gate::authorize('update', RmaClaim::query()->findOrFail($id));

        return $this->successResponse(new RmaResource($handler->updateClaim($id, $request->validated())), $this->message('rma_saved'));
    }
}
