<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Modules\RmaEngine\Application\Commands\ApproveRmaAndGenerateReturnLabelCommand;
use Modules\RmaEngine\Application\Commands\CreateRmaRequestCommand;
use Modules\RmaEngine\Application\Commands\GenerateReturnLabelCommand;
use Modules\RmaEngine\Application\Commands\ReceiveAndInspectRmaItemsCommand;
use Modules\RmaEngine\Application\Commands\SettleRmaFinancialResolutionCommand;
use Modules\RmaEngine\Application\Contracts\ReturnLabelGateway;
use Modules\RmaEngine\Application\Handlers\ApproveRmaAndGenerateReturnLabelHandler;
use Modules\RmaEngine\Application\Handlers\CreateRmaRequestHandler;
use Modules\RmaEngine\Application\Handlers\GenerateReturnLabelHandler;
use Modules\RmaEngine\Application\Handlers\ReceiveAndInspectRmaItemsHandler;
use Modules\RmaEngine\Application\Handlers\SettleRmaFinancialResolutionHandler;
use Modules\RmaEngine\Application\Queries\GetRmaInspectionQueueQuery;
use Modules\RmaEngine\Application\Services\ReturnEligibilityService;
use Modules\RmaEngine\Application\Services\ReturnSourceRepository;
use Modules\RmaEngine\Domain\Enums\ReturnChannel;
use Modules\RmaEngine\Http\Controllers\Concerns\InteractsWithRma;
use Modules\RmaEngine\Http\Requests\ApproveRmaRequest;
use Modules\RmaEngine\Http\Requests\CreateRmaRequest;
use Modules\RmaEngine\Http\Requests\GenerateLabelRequest;
use Modules\RmaEngine\Http\Requests\ReceiveInspectRequest;
use Modules\RmaEngine\Http\Requests\SettleRmaRequest;
use Modules\RmaEngine\Http\Resources\RmaResource;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Policies\RmaPolicy;
use OpenApi\Attributes as OA;

/**
 * RMA authorizations: the queue and KPI strip, eligible sources, request, approval with return label, dock receipt and inspection (web and
 * mobile WMS scanner), financial settlement and its preview.
 */
final class RmaController extends Controller
{
    use InteractsWithRma;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    private const array Relations = ['customer', 'lines', 'history', 'inspectionLogs', 'documents'];

    #[OA\Get(path: '/api/v1/rma-engine/rmas', operationId: 'rmaEngineQueue', summary: 'RMA queue (filters: status, stage, channel, carrier_code, aging_days, legal_entity_id, fiscal_country, customer_id, search, from, to, sort=aging)', security: self::SECURITY, tags: ['RmaEngine'], responses: [new OA\Response(response: 200, description: 'Page of returns')])]
    public function index(Request $request, GetRmaInspectionQueueQuery $query): JsonResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);
        $page = $query->handle($request->query(), min(100, max(1, (int) $request->query('per_page', 25))));

        return $this->pageResponse($page, RmaResource::collection($page->getCollection())->resolve());
    }

    #[OA\Get(path: '/api/v1/rma-engine/summary', operationId: 'rmaEngineSummary', summary: 'KPI strip of the workbench: pending approvals, in transit, awaiting inspection, ready for settlement', security: self::SECURITY, tags: ['RmaEngine'], responses: [new OA\Response(response: 200, description: 'KPIs')])]
    public function summary(Request $request, GetRmaInspectionQueueQuery $query): JsonResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);

        return $this->successResponse($query->summary($request->query()));
    }

    #[OA\Get(path: '/api/v1/rma-engine/sources', operationId: 'rmaEngineSources', summary: 'Original invoices, orders and POS receipts a return can refer to (customer_id, type, search) with the returnable quantity of every line', security: self::SECURITY, tags: ['RmaEngine'], responses: [new OA\Response(response: 200, description: 'Sources')])]
    public function sources(Request $request, ReturnSourceRepository $sources, ReturnEligibilityService $eligibility): JsonResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);
        $found = $sources->search($this->tenantId(), $request->query('customer_id') ?: null, $request->query('type') ?: null, $request->query('search') ?: null);
        $legalEntity = $request->query('legal_entity_id') ?: null;

        return $this->successResponse(array_map(fn ($source): array => $eligibility->describe($this->tenantId(), $source, $legalEntity), $found));
    }

    #[OA\Get(path: '/api/v1/rma-engine/carriers', operationId: 'rmaEngineCarriers', summary: 'Carriers that can book a prepaid return label', security: self::SECURITY, tags: ['RmaEngine'], responses: [new OA\Response(response: 200, description: 'Carriers')])]
    public function carriers(ReturnLabelGateway $labels): JsonResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);

        return $this->successResponse(array_map(static fn (string $code, string $name): array => ['code' => $code, 'name' => $name], array_keys($labels->carriers()), $labels->carriers()));
    }

    #[OA\Post(path: '/api/v1/rma-engine/rmas', operationId: 'rmaEngineCreate', summary: 'Open a return request', security: self::SECURITY, tags: ['RmaEngine'], responses: [new OA\Response(response: 201, description: 'Created')])]
    public function store(CreateRmaRequest $request, CreateRmaRequestHandler $handler): JsonResponse
    {
        $this->authorize('create', RmaAuthorization::class);
        $data = $request->validated();
        $mayOverride = (new RmaPolicy)->mayApprove($request->user());
        $rma = $handler->handle(new CreateRmaRequestCommand(
            tenantId: $this->tenantId(),
            userId: (string) $request->user()?->id,
            customerId: $data['customer_id'],
            channel: ReturnChannel::from($data['return_channel']),
            sourceType: $data['source_type'],
            sourceId: $data['source_id'],
            lines: $data['lines'],
            legalEntityId: $data['legal_entity_id'] ?? null,
            notes: $data['notes'] ?? null,
            overrideWindow: (bool) ($data['override_window'] ?? false),
            mayOverrideWindow: $mayOverride,
        ));

        return $this->createdResponse($this->present($rma));
    }

    #[OA\Get(path: '/api/v1/rma-engine/rmas/{id}', operationId: 'rmaEngineShow', summary: 'A return with lines, history, inspection log and generated documents', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Return')])]
    public function show(string $id): JsonResponse
    {
        $rma = RmaAuthorization::query()->with(self::Relations)->findOrFail($id);
        $this->authorize('view', $rma);

        return $this->successResponse($this->present($rma));
    }

    #[OA\Post(path: '/api/v1/rma-engine/rmas/{id}/approve', operationId: 'rmaEngineApprove', summary: 'Approve a return (or reject it with a reason) and book the prepaid return label', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Approved or rejected')])]
    public function approve(string $id, ApproveRmaRequest $request, ApproveRmaAndGenerateReturnLabelHandler $handler): JsonResponse
    {
        $this->authorize('approve', RmaAuthorization::query()->findOrFail($id));
        $data = $request->validated();
        $rma = $handler->handle(new ApproveRmaAndGenerateReturnLabelCommand(
            tenantId: $this->tenantId(),
            rmaId: $id,
            userId: (string) $request->user()?->id,
            lines: $data['lines'] ?? [],
            carrierCode: $data['carrier_code'] ?? null,
            generateLabel: (bool) ($data['generate_label'] ?? true),
            warehouseId: $data['warehouse_id'] ?? null,
            rejectionReason: $data['rejection_reason'] ?? null,
        ));

        return $this->successResponse($this->present($rma));
    }

    #[OA\Post(path: '/api/v1/rma-engine/rmas/{id}/label', operationId: 'rmaEngineLabelCreate', summary: 'Book the prepaid return label of an approved return', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Label booked')])]
    public function generateLabel(string $id, GenerateLabelRequest $request, GenerateReturnLabelHandler $handler): JsonResponse
    {
        $this->authorize('update', RmaAuthorization::query()->findOrFail($id));
        $rma = $handler->handle(new GenerateReturnLabelCommand($this->tenantId(), $id, $request->validated('carrier_code'), (string) $request->user()?->id));

        return $this->successResponse($this->present($rma));
    }

    #[OA\Get(path: '/api/v1/rma-engine/rmas/{id}/label', operationId: 'rmaEngineLabelShow', summary: 'Printable return label with the scannable RMA barcode (HTML)', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Label markup')])]
    public function label(string $id, ReturnLabelGateway $labels): Response
    {
        $rma = RmaAuthorization::query()->findOrFail($id);
        $this->authorize('view', $rma);

        return response($labels->render($rma), 200, ['Content-Type' => 'text/html; charset=UTF-8']);
    }

    #[OA\Post(path: '/api/v1/rma-engine/rmas/{id}/receive-inspect', operationId: 'rmaEngineReceiveInspect', summary: 'Dock receipt and warehouse inspection with dispositions (web workbench and mobile WMS scanner)', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Received and/or inspected')])]
    public function receiveInspect(string $id, ReceiveInspectRequest $request, ReceiveAndInspectRmaItemsHandler $handler): JsonResponse
    {
        $this->authorize('update', RmaAuthorization::query()->findOrFail($id));
        $data = $request->validated();
        $rma = $handler->handle(new ReceiveAndInspectRmaItemsCommand(
            tenantId: $this->tenantId(),
            rmaId: $id,
            userId: (string) $request->user()?->id,
            lines: $data['lines'] ?? [],
            warehouseId: $data['warehouse_id'] ?? null,
            source: $data['source'] ?? ReceiveAndInspectRmaItemsCommand::SourceWeb,
        ));

        return $this->successResponse($this->present($rma));
    }

    #[OA\Get(path: '/api/v1/rma-engine/scan/{barcode}', operationId: 'rmaEngineScan', summary: 'Resolve a scanned RMA barcode or tracking number to its return (mobile WMS)', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'barcode', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Return')])]
    public function scan(string $barcode): JsonResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);
        $rma = RmaAuthorization::query()->with(self::Relations)->where('rma_number', $barcode)->orWhere('tracking_number', $barcode)->firstOrFail();

        return $this->successResponse($this->present($rma));
    }

    #[OA\Post(path: '/api/v1/rma-engine/rmas/{id}/settlement/preview', operationId: 'rmaEngineSettlementPreview', summary: 'Preview the refund net of restocking fees, the fiscal treatment and the commission and loyalty clawbacks', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Settlement plan')])]
    public function preview(string $id, SettleRmaRequest $request, SettleRmaFinancialResolutionHandler $handler): JsonResponse
    {
        $this->authorize('view', RmaAuthorization::query()->findOrFail($id));

        return $this->successResponse($handler->preview($this->tenantId(), $id, $request->validated('resolutions') ?? [])->toArray());
    }

    #[OA\Post(path: '/api/v1/rma-engine/rmas/{id}/settle', operationId: 'rmaEngineSettle', summary: 'Settle the return financially: credit note (TD04 / Gutschrift / POS return receipt), replacement, store credit or no refund', security: self::SECURITY, tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Settled')])]
    public function settle(string $id, SettleRmaRequest $request, SettleRmaFinancialResolutionHandler $handler): JsonResponse
    {
        $this->authorize('approve', RmaAuthorization::query()->findOrFail($id));
        $data = $request->validated();
        $rma = $handler->handle(new SettleRmaFinancialResolutionCommand(
            tenantId: $this->tenantId(),
            rmaId: $id,
            userId: (string) $request->user()?->id,
            resolutions: $data['resolutions'] ?? [],
            issueCreditNoteNow: (bool) ($data['issue_credit_note_now'] ?? true),
            refundMethod: $data['refund_method'] ?? SettleRmaFinancialResolutionCommand::RefundCreditNoteOnly,
            refundIban: $data['refund_iban'] ?? null,
        ));

        return $this->successResponse($this->present($rma->load(self::Relations)));
    }

    /**
     * @return array<string, mixed>
     */
    private function present(RmaAuthorization $rma): array
    {
        return (new RmaResource($rma->loadMissing(self::Relations)))->resolve();
    }
}
