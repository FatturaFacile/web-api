<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\SaveDiscountMatrixRequest;
use Modules\SupplierCatalog\Http\Resources\DiscountMatrixResource;
use Modules\SupplierCatalog\Jobs\RepriceSupplierCatalogJob;
use Modules\SupplierCatalog\Models\DiscountMatrix;
use OpenApi\Attributes as OA;

/**
 * Discount families, manufacturer and merchandise group rules of the suppliers. Every change prices the supplier's articles again in the background.
 */
final class DiscountMatrixController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    #[OA\Get(path: '/api/v1/supplier-catalog/discount-matrices', operationId: 'supplierCatalogDiscountMatricesIndex', summary: 'Discount rules (filters: supplier_id, rule_type, search)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', DiscountMatrix::class);

        $query = DiscountMatrix::query()->orderBy('code')->orderByDesc('valid_from');

        if (request()->filled('supplier_id')) {
            $query->where('supplier_id', (string) request()->query('supplier_id'));
        }

        if (request()->filled('rule_type')) {
            $query->where('rule_type', (string) request()->query('rule_type'));
        }

        if (request()->filled('search')) {
            $term = str_replace(['%', '_'], ' ', mb_strtolower((string) request()->query('search')));
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', ['%'.$term.'%'])->orWhereRaw('LOWER(description) LIKE ?', ['%'.$term.'%']));
        }

        return $this->paged($query->paginate($this->perPage(50)), DiscountMatrixResource::class);
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/discount-matrices', operationId: 'supplierCatalogDiscountMatricesStore', summary: 'Create a discount rule', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function store(SaveDiscountMatrixRequest $request): JsonResponse
    {
        Gate::authorize('create', DiscountMatrix::class);

        $rule = DiscountMatrix::create($this->values($request->validated()) + ['tenant_id' => $this->tenantId(), 'source' => 'manual']);
        RepriceSupplierCatalogJob::dispatch($this->tenantId(), (string) $rule->supplier_id);

        return $this->createdResponse(new DiscountMatrixResource($rule), $this->message('rule_saved'));
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/discount-matrices/{id}', operationId: 'supplierCatalogDiscountMatricesShow', summary: 'One discount rule', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function show(string $id): JsonResponse
    {
        $rule = DiscountMatrix::query()->findOrFail($id);
        Gate::authorize('view', $rule);

        return $this->successResponse(new DiscountMatrixResource($rule), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/supplier-catalog/discount-matrices/{id}', operationId: 'supplierCatalogDiscountMatricesUpdate', summary: 'Change a discount rule', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function update(string $id, SaveDiscountMatrixRequest $request): JsonResponse
    {
        $rule = DiscountMatrix::query()->findOrFail($id);
        Gate::authorize('update', $rule);

        $rule->update($this->values($request->validated()));
        RepriceSupplierCatalogJob::dispatch($this->tenantId(), (string) $rule->supplier_id);

        return $this->successResponse(new DiscountMatrixResource($rule->refresh()), $this->message('rule_saved'));
    }

    #[OA\Delete(path: '/api/v1/supplier-catalog/discount-matrices/{id}', operationId: 'supplierCatalogDiscountMatricesDestroy', summary: 'Delete a discount rule', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $rule = DiscountMatrix::query()->findOrFail($id);
        Gate::authorize('delete', $rule);

        $rule->delete();
        RepriceSupplierCatalogJob::dispatch($this->tenantId(), (string) $rule->supplier_id);

        return $this->successResponse(null, $this->message('rule_deleted'));
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function values(array $data): array
    {
        foreach (['discount_1', 'discount_2', 'discount_3'] as $column) {
            if (array_key_exists($column, $data)) {
                $data[$column] = (float) ($data[$column] ?? 0);
            }
        }

        return $data;
    }
}
