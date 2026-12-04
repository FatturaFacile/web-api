<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ScanDecodeRequest;
use Modules\Wms\Scanning\Enums\ScannerDriver;
use Modules\Wms\Scanning\Gs1\Gs1Catalog;
use Modules\Wms\Scanning\Services\ScannerProvisioningBuilder;
use Modules\Wms\Scanning\Services\ScanWorkflowService;
use OpenApi\Attributes as OA;

/**
 * Decoding and resolving of raw scans (GS1-128, DataMatrix, QR, EAN/UPC, RFID EPC) and the reference data the scanner screens
 * are built from.
 */
final class ScanLookupController extends Controller
{
    use ApiResponse;
    use InteractsWithScanning;

    public function __construct(private readonly ScanWorkflowService $workflows) {}

    #[OA\Post(path: '/api/v1/wms/scanning/decode', operationId: 'decodeWmsScan', description: 'Decodes a raw scan: symbology identifier, GS1 application identifiers (SSCC, GTIN, lot, dates, weights, internal AIs), EPC tags, EAN/UPC, URL and JSON payloads. Nothing is looked up.', summary: 'Decode a raw scan', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'The decoded scan'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function decode(ScanDecodeRequest $request): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse($this->workflows->decode($this->tenantId(), $this->userId(), (string) $data['scan'], $data));
    }

    #[OA\Post(path: '/api/v1/wms/scanning/resolve', operationId: 'resolveWmsScan', description: 'Decodes a raw scan and resolves it to the item, lot (or whether the lot can be created), serial number, bin and load unit it names, with the expiry status and the stock available, in one round trip.', summary: 'Resolve a raw scan to records', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'The decoded scan, the records it names and the feedback directive'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function resolve(ScanDecodeRequest $request): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse($this->workflows->resolve($this->tenantId(), $this->userId(), (string) $data['scan'], $data));
    }

    #[OA\Get(path: '/api/v1/wms/scanning/reference', operationId: 'wmsScanningReference', description: 'Reference data of the scanner screens: the hardware drivers with their default settings, the symbologies, the GS1 application identifiers the server reads and the feedback defaults.', summary: 'Scanning reference data', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'Reference data'),
    ])]
    public function reference(ScannerProvisioningBuilder $builder): JsonResponse
    {
        $drivers = [];

        foreach (ScannerDriver::cases() as $driver) {
            $drivers[] = ['driver' => $driver->value, 'is_rfid' => $driver->isRfid(), 'defaults' => $builder->defaults($driver)];
        }

        return $this->successResponse([
            'drivers' => $drivers,
            'symbologies' => [...array_keys(ScannerProvisioningBuilder::DATAWEDGE_DECODERS), 'code39', 'code93'],
            'default_symbologies' => ScannerProvisioningBuilder::DEFAULT_SYMBOLOGIES,
            'feedback_defaults' => $builder->defaultFeedback(),
            'near_expiry_days' => (int) config('wms_scanning.near_expiry_days', 30),
            'heartbeat_stale_minutes' => (int) config('wms_scanning.heartbeat_stale_minutes', 5),
            'application_identifiers' => collect(Gs1Catalog::all())->map(static fn (array $definition, string $ai): array => ['ai' => $ai, 'key' => $definition['key'], 'kind' => $definition['kind'], 'unit' => $definition['unit']])->values()->all(),
        ]);
    }
}
