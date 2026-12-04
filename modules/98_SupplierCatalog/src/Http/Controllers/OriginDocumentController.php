<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierCatalog\Application\Services\OriginDocumentService;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\SaveOriginDocumentRequest;
use Modules\SupplierCatalog\Http\Resources\OriginDocumentResource;
use Modules\SupplierCatalog\Models\SupplierOriginDocument;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Proofs of preferential origin of the suppliers: EUR.1 certificates, REX declarations and approved exporter authorisations with
 * validity, issuing customs office, covered articles and the attached scan. Expiring proofs are listed and alerted daily.
 */
final class OriginDocumentController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    public function __construct(private readonly OriginDocumentService $documents) {}

    #[OA\Get(path: '/api/v1/supplier-catalog/origin-documents', operationId: 'supplierCatalogOriginDocumentsIndex', summary: 'Proofs of origin (filters: supplier_id, document_type, status, expiring_within_days)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Proofs of origin')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', SupplierOriginDocument::class);

        $query = SupplierOriginDocument::query()->orderByRaw('CASE WHEN valid_until IS NULL THEN 1 ELSE 0 END')->orderBy('valid_until');

        foreach (['supplier_id', 'document_type', 'status'] as $filter) {
            if (request()->filled($filter)) {
                $query->where($filter, (string) request()->query($filter));
            }
        }

        if (request()->filled('expiring_within_days')) {
            $query->where('status', SupplierOriginDocument::Active)->whereNotNull('valid_until')->whereDate('valid_until', '<=', now()->addDays((int) request()->query('expiring_within_days'))->toDateString());
        }

        return $this->paged($query->paginate($this->perPage(50)), OriginDocumentResource::class);
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/origin-documents/expiring', operationId: 'supplierCatalogOriginDocumentsExpiring', summary: 'Active proofs of origin that end within the given days (default 30), overdue ones included', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Expiring proofs')])]
    public function expiring(): JsonResponse
    {
        Gate::authorize('viewAny', SupplierOriginDocument::class);

        $days = max(0, min(365, (int) request()->query('days', 30)));

        return $this->successResponse(OriginDocumentResource::collection($this->documents->expiring($days)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/origin-documents', operationId: 'supplierCatalogOriginDocumentsStore', summary: 'Record a proof of origin (multipart when a scan is attached)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 201, description: 'Proof of origin')])]
    public function store(SaveOriginDocumentRequest $request): JsonResponse
    {
        Gate::authorize('create', SupplierOriginDocument::class);

        $document = $this->documents->save($this->tenantId(), null, $this->fields($request), $request->has('item_ids') ? (array) $request->validated('item_ids') : [], $request->file('file'));

        return $this->createdResponse(new OriginDocumentResource($document), $this->message('origin_document_saved'));
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/origin-documents/{id}', operationId: 'supplierCatalogOriginDocumentsShow', summary: 'One proof of origin', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Proof of origin')])]
    public function show(string $id): JsonResponse
    {
        $document = SupplierOriginDocument::query()->findOrFail($id);
        Gate::authorize('view', $document);

        return $this->successResponse(new OriginDocumentResource($document), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/origin-documents/{id}', operationId: 'supplierCatalogOriginDocumentsUpdate', summary: 'Change a proof of origin (POST because the scan is uploaded as multipart)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Proof of origin')])]
    public function update(string $id, SaveOriginDocumentRequest $request): JsonResponse
    {
        $document = SupplierOriginDocument::query()->findOrFail($id);
        Gate::authorize('update', $document);

        $document = $this->documents->save($this->tenantId(), $document, $this->fields($request), $request->has('item_ids') ? (array) $request->validated('item_ids') : null, $request->file('file'));

        return $this->successResponse(new OriginDocumentResource($document), $this->message('origin_document_saved'));
    }

    #[OA\Delete(path: '/api/v1/supplier-catalog/origin-documents/{id}', operationId: 'supplierCatalogOriginDocumentsDestroy', summary: 'Delete a proof of origin and its scan', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $document = SupplierOriginDocument::query()->findOrFail($id);
        Gate::authorize('delete', $document);

        $this->documents->delete($document);

        return $this->successResponse(null, $this->message('origin_document_deleted'));
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/origin-documents/{id}/file', operationId: 'supplierCatalogOriginDocumentsFile', summary: 'Download the scan of a proof of origin', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'File'), new OA\Response(response: 404, description: 'No scan attached')])]
    public function file(string $id): StreamedResponse
    {
        $document = SupplierOriginDocument::query()->findOrFail($id);
        Gate::authorize('view', $document);

        abort_if($document->file_path === null || ! $this->documents->disk()->exists($document->file_path), 404, $this->message('origin_file_missing'));

        return $this->documents->disk()->download($document->file_path, $document->file_name ?? 'origin-document', ['Content-Type' => $document->file_mime ?? 'application/octet-stream', 'X-Content-Type-Options' => 'nosniff']);
    }

    /**
     * The attributes of the record: the validated fields without the scan and the article list.
     *
     * @return array<string, mixed>
     */
    private function fields(SaveOriginDocumentRequest $request): array
    {
        return collect($request->validated())->except(['file', 'item_ids'])->all();
    }
}
