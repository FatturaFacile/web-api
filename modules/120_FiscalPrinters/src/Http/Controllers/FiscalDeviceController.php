<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Http\JsonResponse;
use Modules\FiscalPrinters\Application\Commands\ExecuteDailyFiscalZClosureCommand;
use Modules\FiscalPrinters\Application\Handlers\ExecuteDailyFiscalZClosureHandler;
use Modules\FiscalPrinters\Application\Handlers\GetFiscalDeviceStatusHandler;
use Modules\FiscalPrinters\Application\Handlers\GetFiscalPrintersOptionsHandler;
use Modules\FiscalPrinters\Application\Queries\GetFiscalDeviceStatusQuery;
use Modules\FiscalPrinters\Application\Services\FiscalDeviceService;
use Modules\FiscalPrinters\Http\Controllers\Concerns\RespondsWithFiscalRecords;
use Modules\FiscalPrinters\Http\Requests\ExecuteDailyFiscalZClosureRequest;
use Modules\FiscalPrinters\Http\Requests\ListFiscalRecordsRequest;
use Modules\FiscalPrinters\Http\Requests\StoreFiscalDeviceRequest;
use Modules\FiscalPrinters\Http\Requests\UpdateFiscalDeviceRequest;
use Modules\FiscalPrinters\Http\Resources\DailyCorrispettiviClosureResource;
use Modules\FiscalPrinters\Http\Resources\FiscalPrinterDeviceResource;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use OpenApi\Attributes as OA;

final class FiscalDeviceController extends Controller
{
    use ApiResponse;
    use RespondsWithFiscalRecords;

    #[OA\Get(
        path: '/api/v1/fiscal-printers/options',
        operationId: 'getFiscalPrintersOptions',
        description: 'The drivers (with the countries they serve), the terminal providers, the default RT VAT departments, the Swiss MWST rates and the cash rounding step the forms of the module need.',
        summary: 'Options of the fiscal printers forms',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [new OA\Response(response: 200, description: 'Options', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function options(GetFiscalPrintersOptionsHandler $handler): JsonResponse
    {
        $this->authorize('viewAny', FiscalPrinterDevice::class);

        return $this->successResponse($handler->handle(), $this->message('options'));
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/devices',
        operationId: 'listFiscalPrinterDevices',
        description: 'Fiscal devices of the active company. Filter with `country_code`, `status` and `q` (name, matricola, address).',
        summary: 'List fiscal devices',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [new OA\Response(response: 200, description: 'Paginated list', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function index(ListFiscalRecordsRequest $request): JsonResponse
    {
        $this->authorize('viewAny', FiscalPrinterDevice::class);
        $filters = $request->validated();

        $page = FiscalPrinterDevice::query()
            ->when($filters['country_code'] ?? null, static fn (Builder $query, string $country) => $query->where('country_code', $country))
            ->when($filters['status'] ?? null, static fn (Builder $query, string $status) => $query->where('status', $status))
            ->when($filters['q'] ?? null, static function (Builder $query, string $search): void {
                $like = '%'.mb_strtolower($search).'%';
                $query->where(static fn (Builder $inner) => $inner
                    ->whereRaw('LOWER(name) LIKE ?', [$like])
                    ->orWhereRaw('LOWER(COALESCE(matricola_rt, \'\')) LIKE ?', [$like])
                    ->orWhereRaw('LOWER(COALESCE(ip_address_or_serial_port, \'\')) LIKE ?', [$like]));
            })
            ->orderBy('name')
            ->paginate((int) ($filters['per_page'] ?? 25));

        return $this->paged($page, FiscalPrinterDeviceResource::class);
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/devices',
        operationId: 'createFiscalPrinterDevice',
        description: 'Creates a fiscal device for a store or POS terminal. The driver must serve the country; an Italian RT needs its matricola, a Swiss device its UID-MWST.',
        summary: 'Create fiscal device',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [
            new OA\Response(response: 201, description: 'Created', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Invalid data', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function store(StoreFiscalDeviceRequest $request, FiscalDeviceService $devices): JsonResponse
    {
        $this->authorize('create', FiscalPrinterDevice::class);

        return $this->createdResponse(new FiscalPrinterDeviceResource($devices->create($request->validated())), $this->message('device_created'));
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/devices/{id}',
        operationId: 'getFiscalPrinterDevice',
        summary: 'Show fiscal device',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'The device', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function show(string $id): JsonResponse
    {
        $device = FiscalPrinterDevice::query()->findOrFail($id);
        $this->authorize('view', $device);

        return $this->successResponse(new FiscalPrinterDeviceResource($device), $this->message('device_shown'));
    }

    #[OA\Put(
        path: '/api/v1/fiscal-printers/devices/{id}',
        operationId: 'updateFiscalPrinterDevice',
        description: 'Changes a fiscal device. A driver credential that is sent replaces the stored one, an empty one removes it, one that is not sent is kept.',
        summary: 'Update fiscal device',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Updated', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Invalid data', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function update(UpdateFiscalDeviceRequest $request, string $id, FiscalDeviceService $devices): JsonResponse
    {
        $device = FiscalPrinterDevice::query()->findOrFail($id);
        $this->authorize('update', $device);

        return $this->successResponse(new FiscalPrinterDeviceResource($devices->update($device, $request->validated())), $this->message('device_updated'));
    }

    #[OA\Delete(
        path: '/api/v1/fiscal-printers/devices/{id}',
        operationId: 'deleteFiscalPrinterDevice',
        description: 'Removes a device that has no open fiscal day. Its receipts and closures stay on record.',
        summary: 'Delete fiscal device',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Deleted', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'The day is still open', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function destroy(string $id, FiscalDeviceService $devices): JsonResponse
    {
        $device = FiscalPrinterDevice::query()->findOrFail($id);
        $this->authorize('delete', $device);
        $devices->delete($device);

        return $this->successResponse(null, $this->message('device_deleted'));
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/devices/{id}/test-connection',
        operationId: 'testFiscalPrinterConnection',
        description: 'Checks that the device answers on its address (network), or reports the transport used (simulated, local bridge).',
        summary: 'Test the connection of a device',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Result of the test', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function testConnection(string $id, FiscalDeviceService $devices): JsonResponse
    {
        $device = FiscalPrinterDevice::query()->findOrFail($id);
        $this->authorize('update', $device);

        return $this->successResponse($devices->testConnection($device), $this->message('connection_tested'));
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/devices/{id}/status',
        operationId: 'getFiscalPrinterStatus',
        description: 'Asks the device for its status (operating state, firmware, fiscal memory, paper) and the days whose Z closure is due, and stores the state.',
        summary: 'Status of a device',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'The status', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function status(string $id, GetFiscalDeviceStatusHandler $handler): JsonResponse
    {
        $device = FiscalPrinterDevice::query()->findOrFail($id);
        $this->authorize('view', $device);

        return $this->successResponse($handler->handle(new GetFiscalDeviceStatusQuery($device->id)), $this->message('status_checked'));
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/devices/{id}/z-closure',
        operationId: 'executeFiscalZClosure',
        description: 'Closes the fiscal day of the device (Z report), enters the totals in the corrispettivi register, sends them to the Agenzia delle Entrate and posts the Prima Nota entry. One closure per device and day.',
        summary: 'Execute the daily Z closure',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 201, description: 'Closure', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Day already closed, in the future or device unreachable', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function zClosure(ExecuteDailyFiscalZClosureRequest $request, string $id, ExecuteDailyFiscalZClosureHandler $handler): JsonResponse
    {
        $device = FiscalPrinterDevice::query()->findOrFail($id);
        $this->authorize('update', $device);

        $closure = $handler->handle(new ExecuteDailyFiscalZClosureCommand($device->id, $request->validated('closure_date'), $this->userId()));

        return $this->createdResponse(new DailyCorrispettiviClosureResource($closure->load('device:id,name')), $this->message('closure_executed'));
    }
}
