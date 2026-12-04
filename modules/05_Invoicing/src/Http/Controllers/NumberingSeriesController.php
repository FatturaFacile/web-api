<?php

declare(strict_types=1);

namespace Modules\Invoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Sales\DocumentNumberingService;
use App\Services\Tenancy\TenantContext;
use App\Support\Http\RequestedPerPage;
use Illuminate\Http\JsonResponse;
use Modules\Invoicing\Http\Requests\NumberingSeriesIndexRequest;
use Modules\Invoicing\Http\Requests\StoreNumberingSeriesRequest;
use Modules\Invoicing\Http\Requests\UpdateNumberingSeriesRequest;
use Modules\Invoicing\Http\Resources\NumberingSeriesResource;
use Modules\Invoicing\Services\NumberingSeriesService;
use OpenApi\Attributes as OA;

/**
 * Numbering series (sezionali) of the sales documents: a series per document type and fiscal year, with its prefix, the
 * width of the progressive number and the next number.
 */
final class NumberingSeriesController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly NumberingSeriesService $series, private readonly TenantContext $tenantContext) {}

    #[OA\Get(path: '/api/v1/invoicing/numbering-series', operationId: 'listNumberingSeries', summary: 'List numbering series', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Invoicing'], parameters: [
        new OA\Parameter(name: 'document_type', in: 'query', schema: new OA\Schema(type: 'string')),
        new OA\Parameter(name: 'fiscal_year', in: 'query', schema: new OA\Schema(type: 'integer')),
        new OA\Parameter(name: 'per_page', in: 'query', schema: new OA\Schema(type: 'integer', maximum: 200)),
    ], responses: [
        new OA\Response(response: 200, description: 'The series of the active tenant, newest year first', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function index(NumberingSeriesIndexRequest $request): JsonResponse
    {
        $page = $this->series->list($request->validated(), RequestedPerPage::resolve(50));

        return $this->successResponse(NumberingSeriesResource::collection($page->items()), __('numbering_series.messages.listed'), meta: [
            'current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total(),
        ]);
    }

    #[OA\Get(path: '/api/v1/invoicing/numbering-series/document-types', operationId: 'listNumberingDocumentTypes', summary: 'Document types that have a numbering series', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Invoicing'], responses: [
        new OA\Response(response: 200, description: 'Document types with their default prefix', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function documentTypes(): JsonResponse
    {
        return $this->successResponse(array_map(
            static fn (string $type): array => ['document_type' => $type, 'default_prefix' => DocumentNumberingService::defaultPrefix($type)],
            DocumentNumberingService::documentTypes(),
        ), __('numbering_series.messages.types_listed'));
    }

    #[OA\Post(path: '/api/v1/invoicing/numbering-series', operationId: 'createNumberingSeries', summary: 'Open a numbering series', description: 'Opens the series of a document type for a fiscal year with the chosen prefix, width and first number. One series per type and year.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Invoicing'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['document_type', 'fiscal_year'], properties: [
        new OA\Property(property: 'document_type', type: 'string', example: 'invoice'),
        new OA\Property(property: 'fiscal_year', type: 'integer', example: 2027),
        new OA\Property(property: 'prefix', type: 'string', maxLength: 20, example: 'FT/A-'),
        new OA\Property(property: 'padding', type: 'integer', minimum: 1, maximum: 10, example: 4),
        new OA\Property(property: 'next_number', type: 'integer', minimum: 1, example: 1),
    ])), responses: [
        new OA\Response(response: 201, description: 'The series', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Validation error or the series exists', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
    ])]
    public function store(StoreNumberingSeriesRequest $request): JsonResponse
    {
        $series = $this->series->create((string) $this->tenantContext->getTenantId(), $request->validated());

        return $this->createdResponse(new NumberingSeriesResource($series), __('numbering_series.messages.created'));
    }

    #[OA\Put(path: '/api/v1/invoicing/numbering-series/{id}', operationId: 'updateNumberingSeries', summary: 'Change a numbering series', description: 'A series that has issued numbers keeps its prefix and next number (gapless numbering); its width can only grow.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Invoicing'], responses: [
        new OA\Response(response: 200, description: 'The series', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 404, description: 'Not found in the active tenant', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 422, description: 'The series is in use or the width would shrink', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
    ])]
    public function update(UpdateNumberingSeriesRequest $request, string $id): JsonResponse
    {
        return $this->successResponse(new NumberingSeriesResource($this->series->update($id, $request->validated())), __('numbering_series.messages.updated'));
    }
}
