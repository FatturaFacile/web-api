<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\FiscalPrinters\Application\Commands\RetryClosureTransmissionCommand;
use Modules\FiscalPrinters\Application\Handlers\GetDailyCorrispettiviLedgerHandler;
use Modules\FiscalPrinters\Application\Handlers\RetryClosureTransmissionHandler;
use Modules\FiscalPrinters\Application\Queries\GetDailyCorrispettiviLedgerQuery;
use Modules\FiscalPrinters\Http\Controllers\Concerns\RespondsWithFiscalRecords;
use Modules\FiscalPrinters\Http\Requests\ListFiscalRecordsRequest;
use Modules\FiscalPrinters\Http\Resources\DailyCorrispettiviClosureResource;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use OpenApi\Attributes as OA;

final class DailyClosureController extends Controller
{
    use ApiResponse;
    use RespondsWithFiscalRecords;

    #[OA\Get(
        path: '/api/v1/fiscal-printers/closures',
        operationId: 'listDailyCorrispettiviClosures',
        description: 'The ledger of the daily Z closures, newest first, with the VAT breakdown and the transmission status. `meta.kpis` holds cash, electronic, total, VAT and pending transmissions of the whole selection. Filter with `from`, `to`, `fiscal_device_id` and `transmission_status`.',
        summary: 'Daily corrispettivi ledger',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [new OA\Response(response: 200, description: 'Paginated list with KPIs', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function index(ListFiscalRecordsRequest $request, GetDailyCorrispettiviLedgerHandler $handler): JsonResponse
    {
        $this->authorize('viewAny', DailyCorrispettiviClosure::class);
        $filters = $request->validated();

        $result = $handler->handle(new GetDailyCorrispettiviLedgerQuery(
            from: $filters['from'] ?? null,
            to: $filters['to'] ?? null,
            fiscalDeviceId: $filters['fiscal_device_id'] ?? null,
            transmissionStatus: $filters['transmission_status'] ?? null,
            perPage: (int) ($filters['per_page'] ?? 25),
        ));

        return $this->paged($result['page'], DailyCorrispettiviClosureResource::class, ['kpis' => $result['kpis']]);
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/closures/{id}',
        operationId: 'getDailyCorrispettiviClosure',
        summary: 'Show a daily closure',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'The closure', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function show(string $id, GetDailyCorrispettiviLedgerHandler $handler): JsonResponse
    {
        $closure = $handler->find($id);
        $this->authorize('view', $closure);

        return $this->successResponse(new DailyCorrispettiviClosureResource($closure), $this->message('closure_shown'));
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/closures/{id}/xml',
        operationId: 'downloadDailyCorrispettiviClosureXml',
        description: 'The Z report of the closure as an XML file: the corrispettivi message (COR10) for Italy, the daily closure report for Switzerland.',
        summary: 'Download the Z report XML',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'XML file', content: new OA\MediaType(mediaType: 'application/xml', schema: new OA\Schema(type: 'string')))]
    )]
    public function xml(string $id, GetDailyCorrispettiviLedgerHandler $handler): Response
    {
        $closure = $handler->find($id);
        $this->authorize('view', $closure);

        return response((string) $closure->raw_z_xml_payload, 200, [
            'Content-Type' => 'application/xml; charset=UTF-8',
            'Content-Disposition' => 'attachment; filename="z-report-'.$closure->closure_date->toDateString().'-'.$closure->z_report_number.'.xml"',
        ]);
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/closures/{id}/retry-transmission',
        operationId: 'retryDailyCorrispettiviClosureTransmission',
        description: 'Sends a Pending or Rejected Italian closure to the Agenzia delle Entrate again and completes the register entry and the ledger posting it is missing.',
        summary: 'Retry the AdE transmission of a closure',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'The closure', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Closure not retryable or channel not configured', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function retry(string $id, RetryClosureTransmissionHandler $handler): JsonResponse
    {
        $closure = DailyCorrispettiviClosure::query()->findOrFail($id);
        $this->authorize('update', $closure);

        $retried = $handler->handle(new RetryClosureTransmissionCommand($closure->id, $this->userId()));

        return $this->successResponse(new DailyCorrispettiviClosureResource($retried->load('device:id,name')), $this->message('closure_retried'));
    }
}
