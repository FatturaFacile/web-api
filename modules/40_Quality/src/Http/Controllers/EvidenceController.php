<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Storage;
use Modules\Quality\Http\Controllers\Concerns\InteractsWithQuality;
use Modules\Quality\Http\Requests\EvidenceCaptionRequest;
use Modules\Quality\Http\Requests\EvidenceUploadRequest;
use Modules\Quality\Http\Resources\EvidenceResource;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsEvidence;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Services\EvidenceService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Photographic and documentary evidence of non-conformities and of CAPA implementation.
 */
final class EvidenceController extends Controller
{
    use InteractsWithQuality;

    public function __construct(private readonly EvidenceService $evidence) {}

    #[OA\Get(path: '/api/v1/quality/nonconformities/{id}/evidence', operationId: 'listQmsEvidence', description: 'Photos and documents attached to a non-conformity, newest first.', summary: 'List the evidence', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(ref: '#/components/parameters/QualityId')], responses: [
        new OA\Response(response: 200, description: 'Evidence files'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
    ])]
    public function index(string $id): AnonymousResourceCollection
    {
        $nonconformity = $this->findNonconformity($id);
        $this->authorize('view', $nonconformity);

        return EvidenceResource::collection($nonconformity->evidence()->orderByDesc('created_at')->get());
    }

    #[OA\Post(path: '/api/v1/quality/nonconformities/{id}/evidence', operationId: 'storeQmsEvidence', description: 'Uploads a photo (JPG, PNG, WebP) or a document (PDF, Office) up to 10 MB with an optional caption (multipart/form-data: file, caption).', summary: 'Upload evidence', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(ref: '#/components/parameters/QualityId')], responses: [
        new OA\Response(response: 201, description: 'Evidence stored'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/QualityUnprocessable', response: 422),
    ])]
    public function store(EvidenceUploadRequest $request, string $id): JsonResponse
    {
        $nonconformity = $this->findNonconformity($id);
        $this->authorize('update', $nonconformity);
        $evidence = $this->evidence->attachToNonconformity($nonconformity, $request->file('file'), $request->input('caption'), $this->userId());

        return (new EvidenceResource($evidence))->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/quality/capa-actions/{id}/evidence', operationId: 'storeQmsCapaEvidence', description: 'Uploads implementation evidence of a CAPA action (multipart/form-data: file, caption).', summary: 'Upload CAPA evidence', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(ref: '#/components/parameters/QualityId')], responses: [
        new OA\Response(response: 201, description: 'Evidence stored'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/QualityUnprocessable', response: 422),
    ])]
    public function storeForCapa(EvidenceUploadRequest $request, string $id): JsonResponse
    {
        $action = QmsCapaAction::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        $this->authorize('update', $action);
        $evidence = $this->evidence->attachToCapa($action, $request->file('file'), $request->input('caption'), $this->userId());

        return (new EvidenceResource($evidence))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/quality/evidence/{evidenceId}/file', operationId: 'downloadQmsEvidence', description: 'Serves the evidence file: inline for the preview (disposition=inline, default for images) or as a download (disposition=attachment).', summary: 'Download or preview evidence', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(name: 'evidenceId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'File content'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
    ])]
    public function file(Request $request, string $evidenceId): StreamedResponse
    {
        $evidence = $this->findEvidence($evidenceId);
        $this->authorize('view', $evidence);
        abort_unless(Storage::disk($evidence->disk)->exists($evidence->path), 404);

        $inline = $request->query('disposition', $evidence->isImage() ? 'inline' : 'attachment') === 'inline';

        return Storage::disk($evidence->disk)->response(
            $evidence->path,
            $evidence->original_name,
            ['Content-Type' => $evidence->mime_type, 'X-Content-Type-Options' => 'nosniff'],
            $inline ? 'inline' : 'attachment',
        );
    }

    #[OA\Put(path: '/api/v1/quality/evidence/{evidenceId}', operationId: 'updateQmsEvidence', description: 'Changes the caption of an evidence file.', summary: 'Update the evidence caption', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(name: 'evidenceId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Evidence updated'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/QualityUnprocessable', response: 422),
    ])]
    public function update(EvidenceCaptionRequest $request, string $evidenceId): EvidenceResource
    {
        $evidence = $this->findEvidence($evidenceId);
        $this->authorize('update', $evidence);
        $validated = $request->validated();

        return new EvidenceResource($this->evidence->updateCaption($evidence, $validated['caption'] ?? null));
    }

    #[OA\Delete(path: '/api/v1/quality/evidence/{evidenceId}', operationId: 'deleteQmsEvidence', description: 'Removes an evidence file from the record (the file stays archived for the audit trail).', summary: 'Delete evidence', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], parameters: [new OA\Parameter(name: 'evidenceId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 204, description: 'Evidence removed'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/QualityNotFound', response: 404),
    ])]
    public function destroy(string $evidenceId): Response
    {
        $evidence = $this->findEvidence($evidenceId);
        $this->authorize('delete', $evidence);
        $this->evidence->delete($evidence, $this->userId());

        return response()->noContent();
    }

    private function findNonconformity(string $id): QmsNonconformity
    {
        return QmsNonconformity::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
    }

    private function findEvidence(string $id): QmsEvidence
    {
        return QmsEvidence::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
