<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Quality\Http\Controllers\Concerns\InteractsWithQuality;
use Modules\Quality\Http\Requests\RcaAnalysisRequest;
use Modules\Quality\Http\Requests\RcaConcludeRequest;
use Modules\Quality\Http\Resources\RcaAnalysisResource;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Models\QmsRcaAnalysis;
use Modules\Quality\Services\RcaService;
use OpenApi\Attributes as OA;

/**
 * Root cause analyses of a non-conformity: 5 Whys, Ishikawa (6M) and 8D report.
 */
final class RcaController extends Controller
{
    use InteractsWithQuality;

    public function __construct(private readonly RcaService $analyses) {}

    #[OA\Get(path: '/api/v1/quality/nonconformities/{id}/analyses', operationId: 'listQmsRcaAnalyses', description: 'Root cause analyses of a non-conformity (5 Whys, Ishikawa, 8D), oldest first. Filter: method.', summary: 'List the analyses', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(ref: '#/components/parameters/QualityId')], responses: [
        new OA\Response(response: 200, description: 'Analyses'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
    ])]
    public function index(Request $request, string $id): AnonymousResourceCollection
    {
        $nonconformity = $this->findNonconformity($id);
        $this->authorize('view', $nonconformity);

        return RcaAnalysisResource::collection(
            $nonconformity->rcaAnalyses()
                ->when($request->filled('method'), static fn ($query) => $query->where('method', (string) $request->query('method')))
                ->orderBy('created_at')
                ->orderBy('id')
                ->get()
        );
    }

    #[OA\Post(path: '/api/v1/quality/nonconformities/{id}/analyses', operationId: 'storeQmsRcaAnalysis', description: 'Opens a 5 Whys, Ishikawa or 8D analysis on an open non-conformity (one or more methods per non-conformity). The first analysis moves the non-conformity to rca_in_progress.', summary: 'Open an analysis', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(ref: '#/components/parameters/QualityId')], responses: [
        new OA\Response(response: 201, description: 'Analysis opened'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/QualityUnprocessable', response: 422),
    ])]
    public function store(RcaAnalysisRequest $request, string $id): JsonResponse
    {
        $nonconformity = $this->findNonconformity($id);
        $this->authorize('update', $nonconformity);

        return (new RcaAnalysisResource($this->analyses->create($nonconformity, $request->validated(), $this->userId())))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/quality/analyses/{analysisId}', operationId: 'showQmsRcaAnalysis', description: 'A root cause analysis with its structured content.', summary: 'Show an analysis', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(name: 'analysisId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Analysis'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
    ])]
    public function show(string $analysisId): RcaAnalysisResource
    {
        $analysis = $this->findAnalysis($analysisId);
        $this->authorize('view', $analysis);

        return new RcaAnalysisResource($analysis);
    }

    #[OA\Put(path: '/api/v1/quality/analyses/{analysisId}', operationId: 'updateQmsRcaAnalysis', description: 'Changes the problem statement, root cause, verification notes or the structured content of an analysis of an open non-conformity.', summary: 'Update an analysis', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(name: 'analysisId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Analysis updated'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/QualityUnprocessable', response: 422),
    ])]
    public function update(RcaAnalysisRequest $request, string $analysisId): RcaAnalysisResource
    {
        $analysis = $this->findAnalysis($analysisId);
        $this->authorize('update', $analysis);

        return new RcaAnalysisResource($this->analyses->update($analysis, $request->validated(), $this->userId()));
    }

    #[OA\Post(path: '/api/v1/quality/analyses/{analysisId}/conclude', operationId: 'concludeQmsRcaAnalysis', description: 'Concludes the analysis with the identified root cause (copied to the non-conformity when it has none).', summary: 'Conclude an analysis', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(name: 'analysisId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Analysis concluded'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/QualityUnprocessable', response: 422),
    ])]
    public function conclude(RcaConcludeRequest $request, string $analysisId): RcaAnalysisResource
    {
        $analysis = $this->findAnalysis($analysisId);
        $this->authorize('update', $analysis);
        $validated = $request->validated();

        return new RcaAnalysisResource($this->analyses->conclude($analysis, $validated['root_cause'] ?? null, $this->userId()));
    }

    #[OA\Delete(path: '/api/v1/quality/analyses/{analysisId}', operationId: 'deleteQmsRcaAnalysis', description: 'Removes an analysis that no CAPA action refers to.', summary: 'Delete an analysis', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(name: 'analysisId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 204, description: 'Analysis deleted'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/QualityUnprocessable', response: 422),
    ])]
    public function destroy(string $analysisId): Response
    {
        $analysis = $this->findAnalysis($analysisId);
        $this->authorize('delete', $analysis);
        $this->analyses->delete($analysis, $this->userId());

        return response()->noContent();
    }

    private function findNonconformity(string $id): QmsNonconformity
    {
        return QmsNonconformity::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
    }

    private function findAnalysis(string $id): QmsRcaAnalysis
    {
        return QmsRcaAnalysis::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
