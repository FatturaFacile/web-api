<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierCatalog\Application\Services\ImportService;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\ImportDiscountFileRequest;
use Modules\SupplierCatalog\Http\Requests\StoreImportRequest;
use Modules\SupplierCatalog\Http\Resources\ImportResource;
use Modules\SupplierCatalog\Models\CatalogImport;
use OpenApi\Attributes as OA;

/**
 * Upload of supplier price lists and live progress of their streaming import.
 */
final class ImportController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    #[OA\Get(path: '/api/v1/supplier-catalog/imports', operationId: 'supplierCatalogImportsIndex', summary: 'Price list imports (filters: status, supplier_id)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Imports')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', CatalogImport::class);

        $query = CatalogImport::query()->with('supplier:id,company_name')->orderByDesc('created_at');

        if (request()->filled('status')) {
            $query->where('status', (string) request()->query('status'));
        }

        if (request()->filled('supplier_id')) {
            $query->where('supplier_id', (string) request()->query('supplier_id'));
        }

        return $this->paged($query->paginate($this->perPage()), ImportResource::class);
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/imports', operationId: 'supplierCatalogImportsStore', summary: 'Upload a price list (BMEcat, METEL, ELDAS, DATANORM, CSV/XLSX) and queue its streaming import', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 202, description: 'Import queued')])]
    public function store(StoreImportRequest $request, ImportService $imports): JsonResponse
    {
        Gate::authorize('create', CatalogImport::class);

        $import = $imports->store($request->file('file'), $request->safe()->except('file'), $this->userId());

        return $this->successResponse(new ImportResource($import->load('supplier:id,company_name')), $this->message('import_queued'), 202);
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/imports/{id}', operationId: 'supplierCatalogImportsShow', summary: 'Progress and result of one import (poll while status is pending, validating, parsing or diff_analyzing)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Import')])]
    public function show(string $id): JsonResponse
    {
        $import = CatalogImport::query()->with('supplier:id,company_name')->findOrFail($id);
        Gate::authorize('view', $import);

        return $this->successResponse(new ImportResource($import), $this->message('loaded'));
    }

    #[OA\Delete(path: '/api/v1/supplier-catalog/imports/{id}', operationId: 'supplierCatalogImportsDestroy', summary: 'Delete a finished import and its uploaded file (the articles stay in the catalogue)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ImportService $imports): JsonResponse
    {
        $import = CatalogImport::query()->findOrFail($id);
        Gate::authorize('delete', $import);
        $imports->delete($import);

        return $this->successResponse(null, $this->message('import_deleted'));
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/discount-matrices/import-metel', operationId: 'supplierCatalogDiscountMatricesImportMetel', summary: 'Upload a METEL discount family file; the rules are stored and the supplier articles priced again', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 202, description: 'Import queued')])]
    public function importMetelDiscounts(ImportDiscountFileRequest $request, ImportService $imports): JsonResponse
    {
        Gate::authorize('create', CatalogImport::class);

        $data = $request->safe()->except('file');
        $data['format'] = ImportFormat::METEL_DISCOUNT->value;
        $import = $imports->store($request->file('file'), $data, $this->userId());

        return $this->successResponse(new ImportResource($import->load('supplier:id,company_name')), $this->message('import_queued'), 202);
    }
}
