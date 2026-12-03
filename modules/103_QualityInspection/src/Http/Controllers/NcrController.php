<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityInspection\Application\Commands\ExecuteNcrDispositionCommand;
use Modules\QualityInspection\Application\Commands\OpenNonConformanceReportCommand;
use Modules\QualityInspection\Domain\Enums\NcrDisposition;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrSource;
use Modules\QualityInspection\Http\Controllers\Concerns\InteractsWithQualityInspection;
use Modules\QualityInspection\Http\Requests\NcrDispositionRequest;
use Modules\QualityInspection\Http\Requests\OpenNcrRequest;
use Modules\QualityInspection\Http\Requests\UpdateNcrRequest;
use Modules\QualityInspection\Http\Resources\NcrResource;
use Modules\QualityInspection\Models\QiNcr;
use Modules\QualityInspection\Services\NcrService;
use OpenApi\Attributes as OA;

/**
 * Non-conformance reports: list, open, cost of poor quality, disposition and closure.
 */
final class NcrController extends Controller
{
    use ApiResponse;
    use InteractsWithQualityInspection;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/quality/ncrs', operationId: 'qiNcrsIndex', summary: 'NCRs (filter by status, severity, source_type, disposition, product_id, supplier_id, lot_id, q)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'NCRs')])]
    public function index(NcrService $service): JsonResponse
    {
        Gate::authorize('viewAny', QiNcr::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), NcrResource::class);
    }

    #[OA\Post(path: '/api/v1/quality/ncrs', operationId: 'qiNcrsStore', summary: 'Open an NCR; the affected lot goes into quarantine', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 201, description: 'NCR')])]
    public function store(OpenNcrRequest $request, NcrService $service): JsonResponse
    {
        Gate::authorize('create', QiNcr::class);
        $data = $request->validated();

        $ncr = $service->open(new OpenNonConformanceReportCommand(
            title: (string) $data['title'],
            source: NcrSource::from((string) $data['source_type']),
            severity: NcrSeverity::from((string) $data['severity']),
            description: $data['description'] ?? null,
            inspectionId: $data['inspection_id'] ?? null,
            productId: $data['product_id'] ?? null,
            lotId: $data['lot_id'] ?? null,
            lotCode: $data['lot_code'] ?? null,
            serialNumber: $data['serial_number'] ?? null,
            supplierId: $data['supplier_id'] ?? null,
            customerId: $data['customer_id'] ?? null,
            quantity: (float) $data['quantity'],
            unit: $data['unit'] ?? null,
            originLocationId: $data['origin_location_id'] ?? null,
            unitCost: (float) ($data['unit_cost'] ?? 0),
            currency: strtoupper((string) ($data['currency'] ?? 'CHF')),
            actorId: $this->userId(),
        ));

        return $this->createdResponse(new NcrResource($service->find($ncr->id)), 'qi.saved');
    }

    #[OA\Get(path: '/api/v1/quality/ncrs/{id}', operationId: 'qiNcrsShow', summary: 'An NCR with quarantine state, documents, COPQ and linked 8D investigations', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'NCR')])]
    public function show(string $id, NcrService $service): JsonResponse
    {
        $ncr = $service->find($id);
        Gate::authorize('view', $ncr);

        return $this->successResponse(new NcrResource($ncr), 'qi.loaded');
    }

    #[OA\Put(path: '/api/v1/quality/ncrs/{id}', operationId: 'qiNcrsUpdate', summary: 'Change the details and the cost of poor quality of an open NCR', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'NCR')])]
    public function update(UpdateNcrRequest $request, string $id, NcrService $service): JsonResponse
    {
        $ncr = $service->find($id);
        Gate::authorize('update', $ncr);
        $service->update($ncr, $request->validated());

        return $this->successResponse(new NcrResource($service->find($id)), 'qi.saved');
    }

    #[OA\Post(path: '/api/v1/quality/ncrs/{id}/disposition', operationId: 'qiNcrsDisposition', summary: 'Execute the disposition: use as is (concession), rework (production order), scrap (inventory write-off) or return to vendor (purchase return)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'NCR')])]
    public function disposition(NcrDispositionRequest $request, string $id, NcrService $service): JsonResponse
    {
        Gate::authorize('approve', $service->find($id));
        $data = $request->validated();

        $service->disposition(new ExecuteNcrDispositionCommand(
            ncrId: $id,
            disposition: NcrDisposition::from((string) $data['disposition']),
            notes: $data['disposition_notes'] ?? null,
            scrapCost: isset($data['scrap_cost']) ? (float) $data['scrap_cost'] : null,
            reworkLaborCost: isset($data['rework_labor_cost']) ? (float) $data['rework_labor_cost'] : null,
            reworkMaterialCost: isset($data['rework_material_cost']) ? (float) $data['rework_material_cost'] : null,
            adminCost: isset($data['admin_cost']) ? (float) $data['admin_cost'] : null,
            returnCost: isset($data['return_cost']) ? (float) $data['return_cost'] : null,
            actorId: $this->userId(),
        ));

        return $this->successResponse(new NcrResource($service->find($id)), 'qi.saved');
    }

    #[OA\Post(path: '/api/v1/quality/ncrs/{id}/close', operationId: 'qiNcrsClose', summary: 'Close a dispositioned NCR (a critical NCR needs a closed 8D)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'NCR')])]
    public function close(string $id, NcrService $service): JsonResponse
    {
        $ncr = $service->find($id);
        Gate::authorize('approve', $ncr);
        $service->close($ncr, $this->userId());

        return $this->successResponse(new NcrResource($service->find($id)), 'qi.saved');
    }
}
