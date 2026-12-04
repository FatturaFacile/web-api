<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Storage;
use Modules\Sustainability\Http\Controllers\Concerns\InteractsWithSustainability;
use Modules\Sustainability\Http\Requests\DisclosureReportRequest;
use Modules\Sustainability\Http\Resources\DisclosureReportResource;
use Modules\Sustainability\Models\EsgDisclosureReport;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Services\EsgReportGeneratorService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Generation, archive and download of the ESG disclosure reports (PDF, XBRL, JSON audit package).
 */
final class DisclosureReportController extends Controller
{
    use InteractsWithSustainability;

    public function __construct(private readonly EsgReportGeneratorService $reports) {}

    #[OA\Get(path: '/api/v1/sustainability/periods/{id}/reports', operationId: 'listEsgDisclosureReports', description: 'The reports generated for the period, newest first, with their SHA-256 checksums.', summary: 'List the generated disclosure reports', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Generated reports', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
    ])]
    public function index(string $id): AnonymousResourceCollection
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('view', $period);

        return DisclosureReportResource::collection(
            EsgDisclosureReport::query()
                ->where('tenant_id', $this->tenantId())
                ->where('reporting_period_id', $period->id)
                ->orderByDesc('generated_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/reports', operationId: 'generateEsgDisclosureReport', description: 'Render and archive the disclosure package of the period for a standard (EFRAG_VSME, EU_CSRD_ESRS, CH_CO_964a_TCFD) as PDF, XBRL or JSON_AUDIT. Returns the download metadata.', summary: 'Generate a disclosure report', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 201, description: 'Report generated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function store(DisclosureReportRequest $request, string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('update', $period);
        $data = $request->validated();

        $report = $this->reports->generate($period, (string) $data['standard'], (string) $data['format'], (string) ($data['locale'] ?? $request->user()?->locale ?? 'en'), $this->userId());

        return (new DisclosureReportResource($report))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/sustainability/reports/{id}/download', operationId: 'downloadEsgDisclosureReport', description: 'Download the stored file of a generated report. The X-Checksum-Sha256 header carries the checksum recorded at generation.', summary: 'Download a disclosure report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'The report file'),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
    ])]
    public function download(string $id): StreamedResponse
    {
        $report = EsgDisclosureReport::query()->findOrFail($id);
        $this->authorize('view', $report);
        abort_unless(Storage::disk($report->disk)->exists($report->file_path), 404);

        return Storage::disk($report->disk)->download($report->file_path, $report->file_name, [
            'Content-Type' => $this->reports->mimeType($report),
            'X-Checksum-Sha256' => $report->checksum_sha256,
        ]);
    }
}
