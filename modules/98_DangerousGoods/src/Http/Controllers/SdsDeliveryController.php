<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\DangerousGoods\Application\Services\ReachOpchimSdsDispatchService;
use Modules\DangerousGoods\Application\Services\SdsLedgerService;
use Modules\DangerousGoods\Http\Controllers\Concerns\InteractsWithDangerousGoods;
use Modules\DangerousGoods\Http\Requests\LedgerFilterRequest;
use Modules\DangerousGoods\Http\Requests\ManualSdsSendRequest;
use Modules\DangerousGoods\Http\Resources\SdsDeliveryResource;
use Modules\DangerousGoods\Models\CustomerSdsDelivery;
use OpenApi\Attributes as OA;

/**
 * Evidentiary ledger of the safety data sheets sent to the customers: list, manual resend and audit export.
 */
final class SdsDeliveryController extends Controller
{
    use ApiResponse;
    use InteractsWithDangerousGoods;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/sds-deliveries', operationId: 'sdsDeliveriesIndex', summary: 'Ledger of the safety data sheet dispatches (filter by customer, product, date, status, trigger)', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Ledger rows')])]
    public function index(LedgerFilterRequest $request, SdsLedgerService $ledger): JsonResponse
    {
        Gate::authorize('viewAny', CustomerSdsDelivery::class);

        return $this->paged($ledger->paginate($request->validated(), $this->perPage()), SdsDeliveryResource::class);
    }

    #[OA\Post(path: '/api/v1/sds-deliveries/manual-send', operationId: 'sdsDeliveriesManualSend', summary: 'Resend the safety data sheet of a product to a customer', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 201, description: 'Ledger row')])]
    public function manualSend(ManualSdsSendRequest $request, ReachOpchimSdsDispatchService $dispatcher): JsonResponse
    {
        Gate::authorize('create', CustomerSdsDelivery::class);
        $data = $request->validated();
        $result = $dispatcher->manualSend($data['customer_id'], $data['product_id'], $this->userId(), $data['revision_id'] ?? null, $data['language'] ?? null);
        $delivery = CustomerSdsDelivery::query()->with('revision')->findOrFail($result['delivery_id']);

        return $this->createdResponse(new SdsDeliveryResource($delivery), $this->message('sds_sent'));
    }

    #[OA\Get(path: '/api/v1/sds-deliveries/export', operationId: 'sdsDeliveriesExport', summary: 'Export of the ledger for REACH / OPChim / SUVA inspections (csv or pdf)', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function export(LedgerFilterRequest $request, SdsLedgerService $ledger): Response
    {
        Gate::authorize('viewAny', CustomerSdsDelivery::class);
        $file = $ledger->export($request->validated(), (string) ($request->validated('format') ?? 'csv'));

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
        ]);
    }
}
