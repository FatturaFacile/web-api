<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\ProductCategory;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierCatalog\Application\Services\EtimCategoryMappingService;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\SaveEtimMappingRequest;
use Modules\SupplierCatalog\Http\Resources\EtimMappingResource;
use Modules\SupplierCatalog\Models\EtimCategoryMapping;
use OpenApi\Attributes as OA;

/**
 * ETIM class to product category mappings. A mapping files the articles of that class under the category when they are promoted
 * to products; applying the mappings files the already promoted products that have no category.
 */
final class EtimMappingController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    #[OA\Get(path: '/api/v1/supplier-catalog/etim-mappings', operationId: 'supplierCatalogEtimMappingsIndex', summary: 'ETIM class to category mappings (filter: search)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Mappings')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', EtimCategoryMapping::class);

        $query = $this->withCategoryName(EtimCategoryMapping::query())->orderBy('etim_class_code');

        if (request()->filled('search')) {
            $term = str_replace(['%', '_'], ' ', mb_strtolower((string) request()->query('search')));
            $query->whereRaw('LOWER(etim_class_code) LIKE ?', ['%'.$term.'%']);
        }

        return $this->paged($query->paginate($this->perPage(50)), EtimMappingResource::class);
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/etim-mappings', operationId: 'supplierCatalogEtimMappingsStore', summary: 'Map an ETIM class to a product category', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 201, description: 'Mapping')])]
    public function store(SaveEtimMappingRequest $request): JsonResponse
    {
        Gate::authorize('create', EtimCategoryMapping::class);

        $data = $request->validated();
        $data['etim_class_code'] = mb_strtoupper(trim((string) $data['etim_class_code']));
        $mapping = EtimCategoryMapping::create($data + ['tenant_id' => $this->tenantId()]);

        return $this->createdResponse(new EtimMappingResource($this->withCategoryName(EtimCategoryMapping::query())->findOrFail($mapping->id)), $this->message('etim_mapping_saved'));
    }

    #[OA\Put(path: '/api/v1/supplier-catalog/etim-mappings/{id}', operationId: 'supplierCatalogEtimMappingsUpdate', summary: 'Change an ETIM class mapping', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Mapping')])]
    public function update(string $id, SaveEtimMappingRequest $request): JsonResponse
    {
        $mapping = EtimCategoryMapping::query()->findOrFail($id);
        Gate::authorize('update', $mapping);

        $data = $request->validated();

        if (isset($data['etim_class_code'])) {
            $data['etim_class_code'] = mb_strtoupper(trim((string) $data['etim_class_code']));
        }

        $mapping->update($data);

        return $this->successResponse(new EtimMappingResource($this->withCategoryName(EtimCategoryMapping::query())->findOrFail($id)), $this->message('etim_mapping_saved'));
    }

    #[OA\Delete(path: '/api/v1/supplier-catalog/etim-mappings/{id}', operationId: 'supplierCatalogEtimMappingsDestroy', summary: 'Delete an ETIM class mapping', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $mapping = EtimCategoryMapping::query()->findOrFail($id);
        Gate::authorize('delete', $mapping);

        $mapping->delete();

        return $this->successResponse(null, $this->message('etim_mapping_deleted'));
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/etim-mappings/apply', operationId: 'supplierCatalogEtimMappingsApply', summary: 'File the promoted products without a category under the category of their ETIM class', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Number of products updated')])]
    public function apply(EtimCategoryMappingService $mappings): JsonResponse
    {
        Gate::authorize('create', EtimCategoryMapping::class);

        $updated = $mappings->applyToPromotedProducts();

        return $this->successResponse(['updated' => $updated], $this->message('etim_mappings_applied'));
    }

    /**
     * @param  Builder<EtimCategoryMapping>  $query
     * @return Builder<EtimCategoryMapping>
     */
    private function withCategoryName($query)
    {
        return $query->addSelect([
            'supplier_etim_category_mappings.*',
            'category_name' => ProductCategory::query()->select('name')->whereColumn('product_categories.id', 'supplier_etim_category_mappings.product_category_id')->limit(1),
        ]);
    }
}
