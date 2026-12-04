<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ConsignmentStock\Application\Commands\DeclareConsignmentConsumptionAndInvoiceCommand;
use Modules\ConsignmentStock\Application\Handlers\DeclareConsumptionHandler;
use Modules\ConsignmentStock\Http\Controllers\Concerns\InteractsWithConsignmentStock;
use Modules\ConsignmentStock\Http\Requests\DeclareConsumptionRequest;
use Modules\ConsignmentStock\Http\Requests\ListFilterRequest;
use Modules\ConsignmentStock\Http\Resources\DeclarationResource;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;
use OpenApi\Attributes as OA;

/**
 * Consumption declarations (direct or by shelf difference): the FIFO preview, the posting with the invoice and the history.
 */
final class ConsumptionController extends Controller
{
    use ApiResponse;
    use InteractsWithConsignmentStock;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/consignment-stock/agreements/{id}/consumption/preview', operationId: 'consignmentConsumptionPreview', summary: 'FIFO allocation of a consumption against the original DDTs, without posting', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Allocation preview')])]
    public function preview(DeclareConsumptionRequest $request, string $id, DeclareConsumptionHandler $handler): JsonResponse
    {
        Gate::authorize('view', ConsignmentAndApprovalStockAgreement::query()->findOrFail($id));

        return $this->successResponse($this->payload($handler->handle($this->command($request, $id, true))), $this->message('previewed'));
    }

    #[OA\Post(path: '/api/v1/consignment-stock/agreements/{id}/consumption', operationId: 'consignmentConsumptionStore', summary: 'Declare the consumption and generate the invoice (or the purchase order of a passive consignment)', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 201, description: 'Declaration')])]
    public function store(DeclareConsumptionRequest $request, string $id, DeclareConsumptionHandler $handler): JsonResponse
    {
        Gate::authorize('update', ConsignmentAndApprovalStockAgreement::query()->findOrFail($id));

        return $this->createdResponse($this->payload($handler->handle($this->command($request, $id, false))), $this->message('consumption_posted'));
    }

    #[OA\Get(path: '/api/v1/consignment-stock/declarations', operationId: 'consignmentDeclarationsIndex', summary: 'History of the consumption declarations', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Declarations')])]
    public function index(ListFilterRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', ConsignmentConsumptionDeclaration::class);
        $filters = $request->validated();

        $page = ConsignmentConsumptionDeclaration::query()
            ->when(! empty($filters['agreement_id']), static fn ($query) => $query->where('agreement_id', $filters['agreement_id']))
            ->when(! empty($filters['declaration_type']), static fn ($query) => $query->where('declaration_type', $filters['declaration_type']))
            ->orderByDesc('period_date')
            ->orderByDesc('created_at')
            ->paginate($this->perPage());

        return $this->paged($page, DeclarationResource::class);
    }

    private function command(DeclareConsumptionRequest $request, string $agreementId, bool $preview): DeclareConsignmentConsumptionAndInvoiceCommand
    {
        $data = $request->validated();

        return new DeclareConsignmentConsumptionAndInvoiceCommand(
            agreementId: $agreementId,
            mode: $data['mode'],
            lines: $data['lines'],
            periodDate: $data['period_date'] ?? null,
            notes: $data['notes'] ?? null,
            reportedByUserId: $this->userId(),
            preview: $preview,
        );
    }

    /**
     * @param  array<string, mixed>  $result
     * @return array<string, mixed>
     */
    private function payload(array $result): array
    {
        $declaration = $result['declaration'];
        unset($result['declaration']);

        return ['declaration_id' => $declaration?->id] + $result;
    }
}
