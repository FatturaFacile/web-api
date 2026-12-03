<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Documents\Http\Requests\SearchDocumentsRequest;
use Modules\Documents\Http\Resources\DocumentResource;
use Modules\Documents\Services\DocumentSearch;
use OpenApi\Attributes as OA;

/**
 * Full-text search of the library: keywords inside the OCR text and the metadata, with excerpts and filters.
 */
final class DocumentSearchController extends Controller
{
    use ApiResponse;

    /**
     * Inject the collaborators.
     */
    public function __construct(private readonly DocumentSearch $search) {}

    /**
     * Search documents with excerpts.
     */
    #[OA\Get(
        path: '/api/v1/dms/search',
        operationId: 'searchDmsDocuments',
        description: 'Keywords match title, description, type, tags, file names, metadata and the OCR text; every result carries an excerpt around the first match with the ranges to highlight. Filters: linked entity, category, tags, creation date range, signature state (none, pending, signed, declined, expired, cancelled), origin and confidentiality. Only documents the role of the caller can see are searched.',
        summary: 'Search documents with excerpts',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Document Management'],
        parameters: [
            new OA\Parameter(name: 'q', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'linkable_type', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'linkable_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'document_type', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'tags[]', in: 'query', required: false, schema: new OA\Schema(type: 'array', items: new OA\Items(type: 'string'))),
            new OA\Parameter(name: 'date_from', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'date')),
            new OA\Parameter(name: 'date_to', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'date')),
            new OA\Parameter(name: 'signature_status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['none', 'pending', 'signed', 'declined', 'expired', 'cancelled'])),
            new OA\Parameter(name: 'source', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['web', 'mobile_camera', 'signature', 'restore', 'api'])),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Matching documents', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/DmsDocumentResource'))])),
            new OA\Response(response: 401, description: 'Unauthenticated', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function index(SearchDocumentsRequest $request): JsonResponse
    {
        $page = $this->search->search($request->validated(), $request->user());

        return $this->successResponse(
            DocumentResource::collection($page->getCollection()),
            'Documents',
            meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'terms' => $this->search->terms((string) $request->validated('q', ''))]
        );
    }
}
