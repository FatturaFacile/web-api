<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Http\JsonResponse;
use Modules\FiscalPrinters\Application\Commands\ConfirmBridgeReceiptCommand;
use Modules\FiscalPrinters\Application\Commands\EmitFiscalReceiptCommand;
use Modules\FiscalPrinters\Application\Commands\VoidOrReturnFiscalReceiptCommand;
use Modules\FiscalPrinters\Application\Handlers\ConfirmBridgeReceiptHandler;
use Modules\FiscalPrinters\Application\Handlers\EmitFiscalReceiptHandler;
use Modules\FiscalPrinters\Application\Handlers\PreviewFiscalReceiptHandler;
use Modules\FiscalPrinters\Application\Handlers\VoidOrReturnFiscalReceiptHandler;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Http\Controllers\Concerns\RespondsWithFiscalRecords;
use Modules\FiscalPrinters\Http\Requests\ConfirmBridgeReceiptRequest;
use Modules\FiscalPrinters\Http\Requests\EmitFiscalReceiptRequest;
use Modules\FiscalPrinters\Http\Requests\ListFiscalRecordsRequest;
use Modules\FiscalPrinters\Http\Requests\VoidOrReturnFiscalReceiptRequest;
use Modules\FiscalPrinters\Http\Resources\FiscalReceiptEmissionResource;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;
use OpenApi\Attributes as OA;

final class FiscalReceiptController extends Controller
{
    use ApiResponse;
    use RespondsWithFiscalRecords;

    #[OA\Post(
        path: '/api/v1/fiscal-printers/receipts/preview',
        operationId: 'previewFiscalReceipt',
        description: 'Validates a receipt with the rules of the country of the device and returns the totals, the tender split, the Swiss 5 Rappen cash rounding, the VAT breakdown and the raw payload, without recording or sending anything.',
        summary: 'Preview a fiscal receipt',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [
            new OA\Response(response: 200, description: 'The prepared receipt', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'A fiscal rule is broken', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function preview(EmitFiscalReceiptRequest $request, PreviewFiscalReceiptHandler $handler): JsonResponse
    {
        $this->authorize('viewAny', FiscalReceiptEmission::class);
        $data = $request->validated();

        return $this->successResponse($handler->handle(new EmitFiscalReceiptCommand((string) $data['fiscal_device_id'], $data, $this->userId())), $this->message('receipt_previewed'));
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/receipts',
        operationId: 'emitFiscalReceipt',
        description: 'Emits a sale receipt on a fiscal device from a POS order or explicit lines. With the simulated transport the status is `Simulated`; behind the local bridge the receipt stays `Pending` and carries the payload to print.',
        summary: 'Emit a fiscal receipt',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [
            new OA\Response(response: 201, description: 'Receipt emitted', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'A fiscal rule is broken or the device failed', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function store(EmitFiscalReceiptRequest $request, EmitFiscalReceiptHandler $handler): JsonResponse
    {
        $this->authorize('create', FiscalReceiptEmission::class);
        $data = $request->validated();

        $emission = $handler->handle(new EmitFiscalReceiptCommand((string) $data['fiscal_device_id'], $data, $this->userId()));

        return $this->createdResponse((new FiscalReceiptEmissionResource($emission->load('device')))->additional(['detail' => true]), $this->message('receipt_emitted'));
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/receipts',
        operationId: 'listFiscalReceipts',
        description: 'Fiscal receipts, newest first. Filter with `fiscal_device_id`, `document_type`, `transmission_status`, `from` and `to`.',
        summary: 'List fiscal receipts',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [new OA\Response(response: 200, description: 'Paginated list', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function index(ListFiscalRecordsRequest $request): JsonResponse
    {
        $this->authorize('viewAny', FiscalReceiptEmission::class);
        $filters = $request->validated();

        $page = $this->withVoidFlag(FiscalReceiptEmission::query()->with('device:id,name,country_code,driver_protocol'))
            ->when($filters['fiscal_device_id'] ?? null, static fn (Builder $query, string $device) => $query->where('fiscal_device_id', $device))
            ->when($filters['document_type'] ?? null, static fn (Builder $query, string $type) => $query->where('document_type', $type))
            ->when($filters['transmission_status'] ?? null, static fn (Builder $query, string $status) => $query->where('transmission_status', $status))
            ->when($filters['from'] ?? null, static fn (Builder $query, string $from) => $query->whereDate('emitted_at', '>=', $from))
            ->when($filters['to'] ?? null, static fn (Builder $query, string $to) => $query->whereDate('emitted_at', '<=', $to))
            ->orderByDesc('emitted_at')->orderByDesc('created_at')
            ->paginate((int) ($filters['per_page'] ?? 25));

        return $this->paged($page, FiscalReceiptEmissionResource::class);
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/receipts/{id}',
        operationId: 'getFiscalReceipt',
        description: 'A receipt with its lines, the raw payload sent to the device and the raw answer of the device.',
        summary: 'Show a fiscal receipt',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'The receipt', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function show(string $id): JsonResponse
    {
        $emission = $this->withVoidFlag(FiscalReceiptEmission::query()->with('device'))->findOrFail($id);
        $this->authorize('view', $emission);

        return $this->successResponse((new FiscalReceiptEmissionResource($emission))->additional(['detail' => true]), $this->message('receipt_shown'));
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/receipts/{id}/void',
        operationId: 'voidFiscalReceipt',
        description: 'Voids (Annullo) a receipt of the open fiscal day, once. The document refers to the original with the RT serial number, date, Z closure number and receipt number.',
        summary: 'Void a fiscal receipt',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 201, description: 'Void receipt', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Already voided, day closed or reference incomplete', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function void(VoidOrReturnFiscalReceiptRequest $request, string $id, VoidOrReturnFiscalReceiptHandler $handler): JsonResponse
    {
        return $this->reverse($request, $id, $handler, ReceiptDocumentType::VoidReceipt);
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/receipts/{id}/return',
        operationId: 'returnFiscalReceipt',
        description: 'Returns (Reso) all or some lines of a receipt, until the returned amount reaches the total of the original. The document refers to the original with the RT serial number, date, Z closure number and receipt number.',
        summary: 'Return goods of a fiscal receipt',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 201, description: 'Return receipt', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Amount exceeds the original or reference incomplete', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function return(VoidOrReturnFiscalReceiptRequest $request, string $id, VoidOrReturnFiscalReceiptHandler $handler): JsonResponse
    {
        return $this->reverse($request, $id, $handler, ReceiptDocumentType::ReturnReceipt);
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/receipts/{id}/confirm',
        operationId: 'confirmFiscalReceiptFromBridge',
        description: 'The local bridge reports the raw answer of the printer for a `Pending` receipt; the receipt gets its numbers and becomes `Sent`.',
        summary: 'Confirm a receipt printed through the local bridge',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Receipt confirmed', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Receipt not pending or refused by the printer', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function confirm(ConfirmBridgeReceiptRequest $request, string $id, ConfirmBridgeReceiptHandler $handler): JsonResponse
    {
        $emission = FiscalReceiptEmission::query()->findOrFail($id);
        $this->authorize('update', $emission);

        $confirmed = $handler->handle(new ConfirmBridgeReceiptCommand($emission->id, (string) $request->validated('raw_device_response')));

        return $this->successResponse((new FiscalReceiptEmissionResource($confirmed->load('device')))->additional(['detail' => true]), $this->message('receipt_confirmed'));
    }

    private function reverse(VoidOrReturnFiscalReceiptRequest $request, string $id, VoidOrReturnFiscalReceiptHandler $handler, ReceiptDocumentType $type): JsonResponse
    {
        $original = FiscalReceiptEmission::query()->findOrFail($id);
        $this->authorize('update', $original);

        $emission = $handler->handle(new VoidOrReturnFiscalReceiptCommand($original->id, $type, $request->validated('lines'), $request->validated('reason'), $this->userId()));

        return $this->createdResponse((new FiscalReceiptEmissionResource($emission->load('device')))->additional(['detail' => true]), $this->message($type === ReceiptDocumentType::VoidReceipt ? 'receipt_voided' : 'receipt_returned'));
    }

    /**
     * @param  Builder<FiscalReceiptEmission>  $query
     * @return Builder<FiscalReceiptEmission>
     */
    private function withVoidFlag(Builder $query): Builder
    {
        return $query->withExists(['reversals as voided_flag' => static fn (Builder $reversals) => $reversals
            ->where('document_type', ReceiptDocumentType::VoidReceipt->value)
            ->whereIn('transmission_status', [EmissionTransmissionStatus::Pending->value, EmissionTransmissionStatus::Sent->value, EmissionTransmissionStatus::Simulated->value])]);
    }
}
