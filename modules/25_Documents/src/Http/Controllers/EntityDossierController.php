<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Documents\Http\Requests\SearchDocumentsRequest;
use Modules\Documents\Http\Requests\UploadDossierDocumentsRequest;
use Modules\Documents\Http\Resources\DocumentResource;
use Modules\Documents\Services\DocumentAccess;
use Modules\Documents\Services\EntityDossier;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Digital dossier (fascicolo digitale) of a business record: customer, supplier, order, project, employee, quote, invoice...
 */
final class EntityDossierController extends Controller
{
    use ApiResponse;

    /**
     * Inject the collaborators.
     */
    public function __construct(private readonly EntityDossier $dossier, private readonly DocumentAccess $access) {}

    /**
     * List the entity types that can hold a dossier.
     */
    #[OA\Get(
        path: '/api/v1/dms/dossiers',
        operationId: 'listDmsDossierEntityTypes',
        description: 'The aliases of the business records a document can be linked to, which are the records that can have a dossier.',
        summary: 'List dossier entity types',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Document Management'],
        responses: [
            new OA\Response(response: 200, description: 'Aliases', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'string'))])),
        ]
    )]
    public function types(): JsonResponse
    {
        return $this->successResponse($this->dossier->entityTypes());
    }

    /**
     * Documents of a dossier.
     */
    #[OA\Get(
        path: '/api/v1/dms/dossiers/{type}/{id}/documents',
        operationId: 'listDmsDossierDocuments',
        description: 'Documents linked to the record that the role of the caller can see, with the filters of the search (keywords, category, tags, dates, signature state).',
        summary: 'List dossier documents',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Document Management'],
        parameters: [
            new OA\Parameter(name: 'type', in: 'path', required: true, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Documents', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/DmsDocumentResource'))])),
            new OA\Response(response: 404, description: 'Record not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        ]
    )]
    public function documents(SearchDocumentsRequest $request, string $type, string $id): JsonResponse
    {
        $page = $this->dossier->documents($type, $id, $request->validated(), $request->user());

        return $this->successResponse(
            DocumentResource::collection($page->getCollection()),
            'Documents',
            meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]
        );
    }

    /**
     * Summary of a dossier.
     */
    #[OA\Get(
        path: '/api/v1/dms/dossiers/{type}/{id}/summary',
        operationId: 'getDmsDossierSummary',
        description: 'Document count, bytes, confidential and signed counts and the documents by category.',
        summary: 'Dossier summary',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Document Management'],
        parameters: [
            new OA\Parameter(name: 'type', in: 'path', required: true, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Summary', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'object')])),
            new OA\Response(response: 404, description: 'Record not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        ]
    )]
    public function summary(Request $request, string $type, string $id): JsonResponse
    {
        return $this->successResponse($this->dossier->summary($type, $id, $request->user()));
    }

    /**
     * Upload files into a dossier.
     */
    #[OA\Post(
        path: '/api/v1/dms/dossiers/{type}/{id}/documents',
        operationId: 'uploadDmsDossierDocuments',
        description: 'Stores one or more files as new documents linked to the record. The answer lists, per file, `created`, `duplicate` (the same file is already stored; send `allow_duplicate` to store it anyway) or `quota_exceeded`.',
        summary: 'Upload into a dossier',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object', properties: [
            new OA\Property(property: 'files', type: 'array', items: new OA\Items(type: 'string', format: 'binary')),
            new OA\Property(property: 'document_type', type: 'string'),
            new OA\Property(property: 'folder_id', type: 'string', format: 'uuid'),
            new OA\Property(property: 'is_confidential', type: 'boolean'),
            new OA\Property(property: 'tag_ids', type: 'array', items: new OA\Items(type: 'string', format: 'uuid')),
            new OA\Property(property: 'allow_duplicate', type: 'boolean'),
        ]))),
        tags: ['Document Management'],
        parameters: [
            new OA\Parameter(name: 'type', in: 'path', required: true, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 201, description: 'Result per file', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
            new OA\Response(response: 403, description: 'Not allowed to mark documents confidential', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 404, description: 'Record not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function upload(UploadDossierDocumentsRequest $request, string $type, string $id): JsonResponse
    {
        if ($request->boolean('is_confidential')) {
            $this->access->assertCanClassify($request->user());
        }

        $results = $this->dossier->upload(
            $type,
            $id,
            $request->file('files', []),
            collect($request->validated())->except('files')->all(),
            $request->user()
        );

        return $this->successResponse($results, 'Files processed', Response::HTTP_CREATED);
    }
}
