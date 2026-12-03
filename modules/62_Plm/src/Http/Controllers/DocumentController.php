<?php

declare(strict_types=1);

namespace Modules\Plm\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Plm\Http\Controllers\Concerns\InteractsWithPlm;
use Modules\Plm\Http\Requests\DecisionRequest;
use Modules\Plm\Http\Requests\DocumentRequest;
use Modules\Plm\Http\Requests\DocumentVersionRequest;
use Modules\Plm\Http\Resources\DocumentResource;
use Modules\Plm\Models\PlmDocument;
use Modules\Plm\Models\PlmItemRevision;
use Modules\Plm\Services\TechnicalDocumentService;
use OpenApi\Attributes as OA;

/**
 * Technical document vault: drawings, datasheets, certificates and work instructions per item and revision.
 */
final class DocumentController extends Controller
{
    use InteractsWithPlm;

    public function __construct(private readonly TechnicalDocumentService $documents) {}

    #[OA\Get(path: '/api/v1/plm/documents', operationId: 'listPlmDocuments', summary: 'List technical documents (filters: mfg_item_id, revision_id, category, status, search)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], responses: [new OA\Response(response: 200, description: 'Technical documents')])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PlmDocument::class);
        $filters = $request->validate([
            'mfg_item_id' => ['nullable', 'uuid'],
            'revision_id' => ['nullable', 'uuid'],
            'category' => ['nullable', 'in:'.implode(',', PlmDocument::Categories)],
            'status' => ['nullable', 'in:'.implode(',', PlmDocument::Statuses)],
            'search' => ['nullable', 'string', 'max:100'],
        ]);

        return DocumentResource::collection(
            PlmDocument::query()
                ->with(['item:id,item_code,name', 'revision:id,revision,status'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['mfg_item_id']), static fn ($query) => $query->where('mfg_item_id', $filters['mfg_item_id']))
                ->when(isset($filters['revision_id']), static fn ($query) => $query->where('revision_id', $filters['revision_id']))
                ->when(isset($filters['category']), static fn ($query) => $query->where('category', $filters['category']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['search']), static fn ($query) => $query->where(static fn ($inner) => $inner
                    ->whereRaw('LOWER(code) LIKE ?', ['%'.mb_strtolower($filters['search']).'%'])
                    ->orWhereRaw('LOWER(title) LIKE ?', ['%'.mb_strtolower($filters['search']).'%'])))
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/plm/documents', operationId: 'storePlmDocument', summary: 'Create a technical document with its first file (multipart)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], responses: [new OA\Response(response: 201, description: 'Document created'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(DocumentRequest $request): JsonResponse
    {
        $this->authorize('create', PlmDocument::class);
        $document = $this->documents->create($this->tenantId(), $this->userId(), $request->safe()->except('file'), $request->file('file'));

        return (new DocumentResource($document->load(['item:id,item_code,name', 'revision:id,revision,status'])))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/plm/documents/{id}', operationId: 'showPlmDocument', summary: 'Show a technical document with its versions and audit trail', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Document'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id): DocumentResource
    {
        $document = PlmDocument::query()->with(['item:id,item_code,name', 'revision:id,revision,status', 'versions'])->findOrFail($id);
        $this->authorize('view', $document);

        return new DocumentResource($document);
    }

    #[OA\Put(path: '/api/v1/plm/documents/{id}', operationId: 'updatePlmDocument', summary: 'Change the title, category or description of a document', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Document updated'), new OA\Response(response: 422, description: 'Validation error')])]
    public function update(DocumentRequest $request, string $id): DocumentResource
    {
        $document = PlmDocument::query()->findOrFail($id);
        $this->authorize('update', $document);

        return new DocumentResource($this->documents->update($document, $this->userId(), $request->validated())->load(['item:id,item_code,name', 'revision:id,revision,status', 'versions']));
    }

    #[OA\Delete(path: '/api/v1/plm/documents/{id}', operationId: 'deletePlmDocument', summary: 'Delete a draft or rejected document (soft delete)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 204, description: 'Document deleted'), new OA\Response(response: 422, description: 'Not deletable')])]
    public function destroy(string $id): Response
    {
        $document = PlmDocument::query()->findOrFail($id);
        $this->authorize('delete', $document);
        $this->documents->delete($document);

        return response()->noContent();
    }

    #[OA\Post(path: '/api/v1/plm/documents/{id}/versions', operationId: 'storePlmDocumentVersion', summary: 'Upload a new file version of a document (multipart)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Version stored'), new OA\Response(response: 422, description: 'Validation error')])]
    public function storeVersion(DocumentVersionRequest $request, string $id): JsonResponse
    {
        $document = PlmDocument::query()->findOrFail($id);
        $this->authorize('update', $document);
        $updated = $this->documents->addVersion($document, $this->userId(), $request->file('file'), $request->validated('change_note'));

        return (new DocumentResource($updated->load(['item:id,item_code,name', 'revision:id,revision,status'])))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/plm/documents/{id}/versions/{version}/download', operationId: 'downloadPlmDocumentVersion', summary: 'Download (or preview with inline=1) a file version; the SHA-256 checksum is verified', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'version', in: 'path', required: true, schema: new OA\Schema(type: 'integer'))], responses: [new OA\Response(response: 200, description: 'File content'), new OA\Response(response: 404, description: 'Not found')])]
    public function download(Request $request, string $id, int $version): Response
    {
        $document = PlmDocument::query()->findOrFail($id);
        $this->authorize('view', $document);
        $file = $this->documents->version($document, $version);
        $inline = $request->boolean('inline') && in_array($file->extension, PlmDocument::Previewable, true);
        $name = preg_replace('/[^A-Za-z0-9._-]+/', '-', $file->file_name);

        return response($this->documents->contents($file), Response::HTTP_OK, [
            'Content-Type' => $inline ? ($file->mime_type ?: 'application/octet-stream') : 'application/octet-stream',
            'Content-Disposition' => ($inline ? 'inline' : 'attachment').'; filename="'.$name.'"',
            'X-Content-Type-Options' => 'nosniff',
            'X-Checksum-Sha256' => $file->checksum_sha256,
        ]);
    }

    #[OA\Post(path: '/api/v1/plm/documents/{id}/submit', operationId: 'submitPlmDocument', summary: 'Submit a draft document for technical approval', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Document in review'), new OA\Response(response: 422, description: 'Not a draft')])]
    public function submit(string $id): DocumentResource
    {
        $document = PlmDocument::query()->findOrFail($id);
        $this->authorize('update', $document);

        return new DocumentResource($this->documents->submit($document, $this->userId())->load('versions'));
    }

    #[OA\Post(path: '/api/v1/plm/documents/{id}/decide', operationId: 'decidePlmDocument', summary: 'Approve or reject a document in review (a rejection needs a comment)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Decision recorded'), new OA\Response(response: 403, description: 'Not an approver'), new OA\Response(response: 422, description: 'Not in review')])]
    public function decide(DecisionRequest $request, string $id): DocumentResource
    {
        $document = PlmDocument::query()->findOrFail($id);
        $this->authorize('approveDocument', $document);

        return new DocumentResource($this->documents->decide($document, $this->userId(), $request->validated('decision') === 'approve', $request->validated('comment'))->load('versions'));
    }

    #[OA\Post(path: '/api/v1/plm/documents/{id}/obsolete', operationId: 'obsoletePlmDocument', summary: 'Retire an approved document', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Document obsolete'), new OA\Response(response: 422, description: 'Not approved')])]
    public function obsolete(string $id): DocumentResource
    {
        $document = PlmDocument::query()->findOrFail($id);
        $this->authorize('approveDocument', $document);

        return new DocumentResource($this->documents->obsolete($document, $this->userId())->load('versions'));
    }

    #[OA\Get(path: '/api/v1/plm/documents-compare', operationId: 'comparePlmRevisionDocuments', summary: 'Compare the documents of two revisions (added, removed, changed, unchanged)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['PLM'], responses: [new OA\Response(response: 200, description: 'Comparison')])]
    public function compare(Request $request): JsonResponse
    {
        $this->authorize('viewAny', PlmDocument::class);
        $data = $request->validate(['from_revision_id' => ['required', 'uuid'], 'to_revision_id' => ['required', 'uuid']]);
        $from = PlmItemRevision::query()->where('tenant_id', $this->tenantId())->findOrFail($data['from_revision_id']);
        $to = PlmItemRevision::query()->where('tenant_id', $this->tenantId())->findOrFail($data['to_revision_id']);

        return response()->json(['data' => $this->documents->compare($from, $to)]);
    }
}
