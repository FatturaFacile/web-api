<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityInspection\Application\Commands\GenerateCertificateOfAnalysisPdfCommand;
use Modules\QualityInspection\Application\Commands\RecordQualityCheckMeasurementsCommand;
use Modules\QualityInspection\Application\Commands\TriggerQualityInspectionCheckCommand;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Http\Controllers\Concerns\InteractsWithQualityInspection;
use Modules\QualityInspection\Http\Requests\AttachEvidenceRequest;
use Modules\QualityInspection\Http\Requests\ConcedeInspectionRequest;
use Modules\QualityInspection\Http\Requests\GenerateCertificateRequest;
use Modules\QualityInspection\Http\Requests\RecordMeasurementsRequest;
use Modules\QualityInspection\Http\Requests\ReleaseCheckRequest;
use Modules\QualityInspection\Http\Requests\TriggerInspectionRequest;
use Modules\QualityInspection\Http\Resources\CertificateResource;
use Modules\QualityInspection\Http\Resources\InspectionResource;
use Modules\QualityInspection\Models\QiCertificate;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Services\CertificateService;
use Modules\QualityInspection\Services\InspectionService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Inspection executions: queue, manual trigger, measurement entry, concession, release check and EN 10204 certificates.
 */
final class InspectionController extends Controller
{
    use ApiResponse;
    use InteractsWithQualityInspection;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/quality/inspections', operationId: 'qiInspectionsIndex', summary: 'Inspection queue (filter by status, stage, result, product_id, lot_id, source_type, source_id)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Inspections')])]
    public function index(InspectionService $service): JsonResponse
    {
        Gate::authorize('viewAny', QiInspection::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), InspectionResource::class);
    }

    #[OA\Post(path: '/api/v1/quality/inspections', operationId: 'qiInspectionsStore', summary: 'Open the inspections of the plans that apply to a product at a stage', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 201, description: 'Inspections')])]
    public function store(TriggerInspectionRequest $request, InspectionService $service): JsonResponse
    {
        Gate::authorize('create', QiInspection::class);
        $data = $request->validated();

        $inspections = $service->trigger(new TriggerQualityInspectionCheckCommand(
            stage: TriggerStage::from((string) $data['trigger_stage']),
            productId: $data['product_id'] ?? null,
            quantity: (float) $data['quantity'],
            sourceType: $data['source_type'] ?? null,
            sourceId: $data['source_id'] ?? null,
            sourceReference: $data['source_reference'] ?? null,
            lotId: $data['lot_id'] ?? null,
            lotCode: $data['lot_code'] ?? null,
            serialNumber: $data['serial_number'] ?? null,
            supplierId: $data['supplier_id'] ?? null,
            customerId: $data['customer_id'] ?? null,
            inspectorId: $data['inspector_id'] ?? null,
            controlPlanId: $data['control_plan_id'] ?? null,
            actorId: $this->userId(),
        ));

        return $this->successResponse(InspectionResource::collection($inspections), 'qi.saved', Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/quality/inspections/{id}', operationId: 'qiInspectionsShow', summary: 'An inspection with its plan parameters and measurements', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Inspection')])]
    public function show(string $id, InspectionService $service): JsonResponse
    {
        $inspection = $service->find($id);
        Gate::authorize('view', $inspection);

        return $this->successResponse(new InspectionResource($inspection), 'qi.loaded');
    }

    #[OA\Post(path: '/api/v1/quality/inspections/{id}/measurements', operationId: 'qiInspectionsMeasurements', summary: 'Record measurements; complete=true evaluates and closes the inspection (a failure opens an NCR)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Inspection')])]
    public function measurements(RecordMeasurementsRequest $request, string $id, InspectionService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        $inspection = $service->recordMeasurements(new RecordQualityCheckMeasurementsCommand($id, $data['measurements'], (bool) ($data['complete'] ?? false), $this->userId()));

        return $this->successResponse(new InspectionResource($inspection), 'qi.saved');
    }

    #[OA\Post(path: '/api/v1/quality/inspections/{id}/evidence', operationId: 'qiInspectionsEvidence', summary: 'Upload the photo or document of a photo / document parameter', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 201, description: 'Inspection')])]
    public function evidence(AttachEvidenceRequest $request, string $id, InspectionService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        $service->attachEvidence($id, (string) $data['parameter_id'], (int) ($data['sample_index'] ?? 1), $request->file('file'), $data['note'] ?? null);

        return $this->createdResponse(new InspectionResource($service->find($id)), 'qi.saved');
    }

    #[OA\Post(path: '/api/v1/quality/inspections/{id}/concede', operationId: 'qiInspectionsConcede', summary: 'Let a failed inspection through with a recorded concession', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Inspection')])]
    public function concede(ConcedeInspectionRequest $request, string $id, InspectionService $service): JsonResponse
    {
        Gate::authorize('approve', $service->find($id));

        return $this->successResponse(new InspectionResource($service->concede($id, (string) $request->validated('concession_notes'), $this->userId())), 'qi.saved');
    }

    #[OA\Post(path: '/api/v1/quality/inspections/{id}/cancel', operationId: 'qiInspectionsCancel', summary: 'Cancel an inspection that is not completed', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Inspection')])]
    public function cancel(string $id, InspectionService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new InspectionResource($service->cancel($id, $this->userId())), 'qi.saved');
    }

    #[OA\Get(path: '/api/v1/quality/release-check', operationId: 'qiReleaseCheck', summary: 'Whether a source document (receipt, production order, pick list) may be released and what blocks it', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Release status')])]
    public function releaseCheck(ReleaseCheckRequest $request, InspectionService $service): JsonResponse
    {
        Gate::authorize('viewAny', QiInspection::class);
        $data = $request->validated();
        $blocking = $service->blocking($data['source_type'], $data['source_id']);

        return $this->successResponse([
            'releasable' => $blocking->isEmpty(),
            'blocking' => $blocking->map(static fn (QiInspection $inspection): array => ['id' => $inspection->id, 'number' => $inspection->number, 'status' => $inspection->status, 'result' => $inspection->result])->values()->all(),
        ], 'qi.loaded');
    }

    #[OA\Get(path: '/api/v1/quality/inspections/{id}/certificates', operationId: 'qiCertificatesIndex', summary: 'Certificates generated for an inspection', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Certificates')])]
    public function certificates(string $id, InspectionService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse(CertificateResource::collection(QiCertificate::query()->where('inspection_id', $id)->orderByDesc('generated_at')->get()), 'qi.listed');
    }

    #[OA\Post(path: '/api/v1/quality/inspections/{id}/certificates', operationId: 'qiCertificatesStore', summary: 'Generate the EN 10204 2.1 / 3.1 certificate of a released inspection in a language', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 201, description: 'Certificate')])]
    public function generateCertificate(GenerateCertificateRequest $request, string $id, InspectionService $service, CertificateService $certificates): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        $certificate = $certificates->handle(new GenerateCertificateOfAnalysisPdfCommand(
            inspectionId: $id,
            locale: (string) $data['locale'],
            certificateType: (string) ($data['certificate_type'] ?? '3.1'),
            deliveryNoteId: $data['delivery_note_id'] ?? null,
            actorId: $this->userId(),
        ));

        return $this->createdResponse(new CertificateResource($certificate), 'qi.saved');
    }

    #[OA\Get(path: '/api/v1/quality/certificates/{id}/download', operationId: 'qiCertificatesDownload', summary: 'Download the PDF of a certificate', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function downloadCertificate(string $id, CertificateService $certificates): Response
    {
        $certificate = QiCertificate::query()->findOrFail($id);
        Gate::authorize('view', $certificate);

        return response($certificates->content($certificate), 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'inline; filename="'.$certificate->number.'.pdf"',
        ]);
    }
}
