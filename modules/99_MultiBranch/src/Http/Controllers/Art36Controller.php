<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\MultiBranch\Application\Commands\ConsolidateArt36SeparateVatActivitiesCommand;
use Modules\MultiBranch\Application\Commands\IssueArt36InternalTransferInvoiceCommand;
use Modules\MultiBranch\Application\Handlers\ConsolidateArt36SeparateVatActivitiesHandler;
use Modules\MultiBranch\Application\Handlers\IssueArt36InternalTransferInvoiceHandler;
use Modules\MultiBranch\Application\Services\VatActivityService;
use Modules\MultiBranch\Http\Controllers\Concerns\InteractsWithMultiBranch;
use Modules\MultiBranch\Http\Requests\InternalTransferRequest;
use Modules\MultiBranch\Http\Requests\ListFilterRequest;
use Modules\MultiBranch\Http\Requests\SaveVatActivityRequest;
use Modules\MultiBranch\Http\Requests\SettlementRequest;
use Modules\MultiBranch\Http\Resources\InternalTransferResource;
use Modules\MultiBranch\Http\Resources\VatActivityResource;
use Modules\MultiBranch\Models\Art36InternalTransfer;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;
use OpenApi\Attributes as OA;

/**
 * Separate VAT activities (Art. 36 DPR 633/72), the internal transfer invoices between them and the consolidated periodic settlement.
 */
final class Art36Controller extends Controller
{
    use ApiResponse;
    use InteractsWithMultiBranch;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/multi-branch/art36/activities', operationId: 'multiBranchArt36ActivitiesIndex', summary: 'Separate VAT activities', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Activities')])]
    public function index(ListFilterRequest $request, VatActivityService $service): JsonResponse
    {
        Gate::authorize('viewAny', SeparateVatActivityArt36::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), VatActivityResource::class);
    }

    #[OA\Post(path: '/api/v1/multi-branch/art36/activities', operationId: 'multiBranchArt36ActivitiesStore', summary: 'Create a separate VAT activity', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 201, description: 'Activity')])]
    public function store(SaveVatActivityRequest $request, VatActivityService $service): JsonResponse
    {
        Gate::authorize('create', SeparateVatActivityArt36::class);

        return $this->createdResponse(new VatActivityResource($service->create($request->validated(), $this->userId())), $this->message('activity_saved'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/art36/activities/{id}', operationId: 'multiBranchArt36ActivitiesShow', summary: 'A separate VAT activity', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Activity')])]
    public function show(string $id, VatActivityService $service): JsonResponse
    {
        $activity = $service->find($id);
        Gate::authorize('view', $activity);

        return $this->successResponse(new VatActivityResource($activity), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/multi-branch/art36/activities/{id}', operationId: 'multiBranchArt36ActivitiesUpdate', summary: 'Change a separate VAT activity', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Activity')])]
    public function update(SaveVatActivityRequest $request, string $id, VatActivityService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new VatActivityResource($service->update($id, $request->validated())), $this->message('activity_saved'));
    }

    #[OA\Delete(path: '/api/v1/multi-branch/art36/activities/{id}', operationId: 'multiBranchArt36ActivitiesDestroy', summary: 'Delete a separate VAT activity that is not in use', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, VatActivityService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('activity_deleted'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/art36/transfers', operationId: 'multiBranchArt36TransfersIndex', summary: 'Internal transfer invoices between separate activities', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Transfers')])]
    public function transfers(VatActivityService $service): JsonResponse
    {
        Gate::authorize('viewAny', Art36InternalTransfer::class);

        return $this->paged($service->transfers($this->perPage()), InternalTransferResource::class);
    }

    #[OA\Post(path: '/api/v1/multi-branch/art36/transfers', operationId: 'multiBranchArt36TransfersStore', summary: 'Issue and book an internal transfer invoice (Art. 36 co. 5 DPR 633/72)', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 201, description: 'Transfer')])]
    public function issueTransfer(InternalTransferRequest $request, IssueArt36InternalTransferInvoiceHandler $handler): JsonResponse
    {
        Gate::authorize('create', Art36InternalTransfer::class);
        $data = $request->validated();

        $transfer = $handler->handle(new IssueArt36InternalTransferInvoiceCommand(
            fromActivityId: $data['from_activity_id'],
            toActivityId: $data['to_activity_id'],
            transferDate: $data['transfer_date'],
            taxableAmount: (float) $data['taxable_amount'],
            vatRate: (float) $data['vat_rate'],
            description: $data['description'],
            branchId: $data['branch_id'] ?? null,
            userId: $this->userId(),
        ));

        return $this->createdResponse(new InternalTransferResource($transfer->load(['fromActivity', 'toActivity'])), $this->message('transfer_issued'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/art36/settlement', operationId: 'multiBranchArt36Settlement', summary: 'Periodic VAT settlement per separate activity with the consolidated LIPE Quadro VP and F24 payload', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Settlement')])]
    public function settlement(SettlementRequest $request, ConsolidateArt36SeparateVatActivitiesHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', SeparateVatActivityArt36::class);
        $data = $request->validated();

        $result = $handler->handle(new ConsolidateArt36SeparateVatActivitiesCommand(
            year: (int) $data['year'],
            periodType: $data['period_type'],
            period: (int) $data['period'],
            openingCredit: (float) ($data['opening_credit'] ?? 0),
        ));

        return $this->successResponse($result, $this->message('settlement_calculated'));
    }
}
