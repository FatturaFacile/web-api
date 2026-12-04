<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\GoodsReceiving\Enums\QualityOutcome;
use Modules\GoodsReceiving\Http\Controllers\Concerns\InteractsWithGoodsReceiving;
use Modules\GoodsReceiving\Http\Requests\QualityResolutionRequest;
use Modules\GoodsReceiving\Http\Requests\RaiseNonConformanceRequest;
use Modules\GoodsReceiving\Http\Requests\SaveGoodsReceiptRequest;
use Modules\GoodsReceiving\Http\Requests\ToleranceDecisionRequest;
use Modules\GoodsReceiving\Http\Resources\GoodsReceiptResource;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Services\GoodsReceiptNcrService;
use Modules\GoodsReceiving\Services\GoodsReceiptPostingService;
use Modules\GoodsReceiving\Services\GoodsReceiptService;
use Modules\GoodsReceiving\Services\GoodsReceiptVoucherService;
use Modules\GoodsReceiving\Services\QualityResolutionService;
use OpenApi\Attributes as OA;

/**
 * Goods receipts (entrata merci) against a purchase order: draft, posting with delivery tolerances, buyer authorisation, quarantine resolution and voucher.
 */
final class GoodsReceiptController extends Controller
{
    use ApiResponse;
    use InteractsWithGoodsReceiving;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/goods-receipts', operationId: 'goodsReceivingIndex', summary: 'List goods receipts', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Paginated goods receipts')])]
    public function index(GoodsReceiptService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), GoodsReceiptResource::class);
    }

    #[OA\Post(path: '/api/v1/goods-receipts', operationId: 'goodsReceivingStore', summary: 'Create a goods receipt draft against a purchase order', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 201, description: 'Draft created'), new OA\Response(response: 422, description: 'Validation failed')])]
    public function store(SaveGoodsReceiptRequest $request, GoodsReceiptService $service): JsonResponse
    {
        Gate::authorize('create', GoodsReceipt::class);

        return $this->createdResponse(new GoodsReceiptResource($service->create($request->validated(), $this->userId())), $this->message('saved'));
    }

    #[OA\Get(path: '/api/v1/goods-receipts/{id}', operationId: 'goodsReceivingShow', summary: 'Goods receipt with lines and tracking', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Goods receipt'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id, GoodsReceiptService $service): JsonResponse
    {
        $receipt = $service->find($id);
        Gate::authorize('view', $receipt);

        return $this->successResponse(new GoodsReceiptResource($receipt), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/goods-receipts/{id}', operationId: 'goodsReceivingUpdate', summary: 'Replace header and lines of a draft goods receipt', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Draft updated'), new OA\Response(response: 409, description: 'Not a draft')])]
    public function update(SaveGoodsReceiptRequest $request, string $id, GoodsReceiptService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new GoodsReceiptResource($service->update($id, $request->validated())), $this->message('saved'));
    }

    #[OA\Delete(path: '/api/v1/goods-receipts/{id}', operationId: 'goodsReceivingDestroy', summary: 'Delete a draft goods receipt', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Draft deleted'), new OA\Response(response: 409, description: 'Not a draft')])]
    public function destroy(string $id, GoodsReceiptService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->destroy($id);

        return $this->successResponse(null, $this->message('deleted'));
    }

    #[OA\Post(path: '/api/v1/goods-receipts/{id}/post', operationId: 'goodsReceivingPost', summary: 'Check the delivery tolerances and post the goods to stock (quarantine for incoming inspection)', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Posted, in quality inspection or held for tolerance approval')])]
    public function post(string $id, GoodsReceiptService $service, GoodsReceiptPostingService $posting): JsonResponse
    {
        Gate::authorize('post', $service->find($id));
        $receipt = $posting->post($id, $this->userId());

        return $this->successResponse(new GoodsReceiptResource($receipt), $this->message($receipt->status->value === 'pending_tolerance_approval' ? 'held_for_tolerance' : 'posted'));
    }

    #[OA\Post(path: '/api/v1/goods-receipts/{id}/approve-tolerance', operationId: 'goodsReceivingApproveTolerance', summary: 'Buyer authorisation of an out-of-tolerance delivery', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Tolerance approved'), new OA\Response(response: 403, description: 'Not allowed')])]
    public function approveTolerance(ToleranceDecisionRequest $request, string $id, GoodsReceiptService $service): JsonResponse
    {
        Gate::authorize('approveTolerance', $service->find($id));

        return $this->successResponse(new GoodsReceiptResource($service->approveTolerance($id, $this->userId(), (string) $request->validated('notes'))), $this->message('tolerance_approved'));
    }

    #[OA\Post(path: '/api/v1/goods-receipts/{id}/reject-tolerance', operationId: 'goodsReceivingRejectTolerance', summary: 'Buyer refusal of an out-of-tolerance delivery', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Tolerance rejected'), new OA\Response(response: 403, description: 'Not allowed')])]
    public function rejectTolerance(ToleranceDecisionRequest $request, string $id, GoodsReceiptService $service): JsonResponse
    {
        Gate::authorize('rejectTolerance', $service->find($id));

        return $this->successResponse(new GoodsReceiptResource($service->rejectTolerance($id, $this->userId(), (string) $request->validated('notes'))), $this->message('tolerance_rejected'));
    }

    #[OA\Post(path: '/api/v1/goods-receipts/{id}/cancel', operationId: 'goodsReceivingCancel', summary: 'Cancel a draft or held goods receipt', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Cancelled'), new OA\Response(response: 409, description: 'Already posted')])]
    public function cancel(string $id, GoodsReceiptService $service): JsonResponse
    {
        Gate::authorize('cancel', $service->find($id));

        return $this->successResponse(new GoodsReceiptResource($service->cancel($id)), $this->message('cancelled'));
    }

    #[OA\Post(path: '/api/v1/goods-receipts/{id}/lines/{lineId}/quality-resolution', operationId: 'goodsReceivingQualityResolution', summary: 'Approve, downgrade or reject (for return) the quarantined quantity of a line', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Resolved'), new OA\Response(response: 409, description: 'Line not pending inspection')])]
    public function resolveQuality(QualityResolutionRequest $request, string $id, string $lineId, GoodsReceiptService $service, QualityResolutionService $resolution): JsonResponse
    {
        Gate::authorize('resolveQuality', $service->find($id));

        $receipt = $resolution->resolve(
            $id,
            $lineId,
            QualityOutcome::from((string) $request->validated('outcome')),
            $request->validated('quantity') !== null ? (string) $request->validated('quantity') : null,
            $request->validated('destination_location_id'),
            $request->validated('notes'),
            $this->userId(),
        );

        return $this->successResponse(new GoodsReceiptResource($receipt), $this->message('quality_resolved'));
    }

    #[OA\Post(path: '/api/v1/goods-receipts/{id}/lines/{lineId}/ncr', operationId: 'goodsReceivingRaiseNcr', summary: 'Raise a supplier-defect Non-Conformity Report from a receipt line', description: 'Opens the NCR through the quality module and stores its id on the line; the supplier rating counts it by severity.', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 201, description: 'NCR raised, receipt returned with the NCR on the line'), new OA\Response(response: 409, description: 'NCR already raised or receipt status not allowing it'), new OA\Response(response: 422, description: 'Quantity above the received one')])]
    public function raiseNcr(RaiseNonConformanceRequest $request, string $id, string $lineId, GoodsReceiptService $service, GoodsReceiptNcrService $ncr): JsonResponse
    {
        Gate::authorize('raiseNcr', $service->find($id));

        $receipt = $ncr->raise(
            $id,
            $lineId,
            (string) $request->validated('severity'),
            $request->validated('title'),
            $request->validated('description'),
            $request->validated('quantity') !== null ? (string) $request->validated('quantity') : null,
            $this->userId(),
        );

        return $this->successResponse(new GoodsReceiptResource($receipt), $this->message('ncr_raised'), 201);
    }

    #[OA\Get(path: '/api/v1/goods-receipts/{id}/voucher', operationId: 'goodsReceivingVoucher', summary: 'Internal goods receipt voucher as structured data', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Voucher payload'), new OA\Response(response: 409, description: 'Not posted')])]
    public function voucher(string $id, GoodsReceiptService $service, GoodsReceiptVoucherService $voucher): JsonResponse
    {
        Gate::authorize('downloadVoucher', $service->find($id));

        return $this->successResponse($voucher->payload($id), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/goods-receipts/{id}/voucher-pdf', operationId: 'goodsReceivingVoucherPdf', summary: 'Internal goods receipt voucher as PDF', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'PDF document'), new OA\Response(response: 409, description: 'Not posted')])]
    public function voucherPdf(string $id, GoodsReceiptService $service, GoodsReceiptVoucherService $voucher): Response
    {
        $receipt = $service->find($id);
        Gate::authorize('downloadVoucher', $receipt);

        return response($voucher->pdf($id), 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'attachment; filename="'.$receipt->receipt_number.'.pdf"',
        ]);
    }
}
