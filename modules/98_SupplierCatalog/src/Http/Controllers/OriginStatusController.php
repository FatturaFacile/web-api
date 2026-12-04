<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\SaveOriginStatusRequest;
use Modules\SupplierCatalog\Http\Resources\OriginStatusResource;
use Modules\SupplierCatalog\Models\SupplierOriginStatus;
use OpenApi\Attributes as OA;

/**
 * Origin country, preferential status and duty rates of the articles of a supplier (one row per article, or the default of the
 * supplier). The landed cost comparison reads them.
 */
final class OriginStatusController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    #[OA\Get(path: '/api/v1/supplier-catalog/origin-statuses', operationId: 'supplierCatalogOriginStatusesIndex', summary: 'Origin and duty data (filters: supplier_id, item_id, preferential_status)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Origin data')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', SupplierOriginStatus::class);

        $query = SupplierOriginStatus::query()->orderBy('origin_country')->orderByDesc('created_at');

        foreach (['supplier_id', 'item_id', 'preferential_status'] as $filter) {
            if (request()->filled($filter)) {
                $query->where($filter, (string) request()->query($filter));
            }
        }

        return $this->paged($query->paginate($this->perPage(50)), OriginStatusResource::class);
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/origin-statuses', operationId: 'supplierCatalogOriginStatusesStore', summary: 'Record the origin and duty data of a supplier or of one of its articles', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 201, description: 'Origin data')])]
    public function store(SaveOriginStatusRequest $request): JsonResponse
    {
        Gate::authorize('create', SupplierOriginStatus::class);

        $status = SupplierOriginStatus::create($this->values($request->validated()) + ['tenant_id' => $this->tenantId()]);

        return $this->createdResponse(new OriginStatusResource($status->refresh()), $this->message('origin_status_saved'));
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/origin-statuses/{id}', operationId: 'supplierCatalogOriginStatusesShow', summary: 'One origin record', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Origin data')])]
    public function show(string $id): JsonResponse
    {
        $status = SupplierOriginStatus::query()->findOrFail($id);
        Gate::authorize('view', $status);

        return $this->successResponse(new OriginStatusResource($status), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/supplier-catalog/origin-statuses/{id}', operationId: 'supplierCatalogOriginStatusesUpdate', summary: 'Change an origin record', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Origin data')])]
    public function update(string $id, SaveOriginStatusRequest $request): JsonResponse
    {
        $status = SupplierOriginStatus::query()->findOrFail($id);
        Gate::authorize('update', $status);

        $status->update($this->values($request->validated()));

        return $this->successResponse(new OriginStatusResource($status->refresh()), $this->message('origin_status_saved'));
    }

    #[OA\Delete(path: '/api/v1/supplier-catalog/origin-statuses/{id}', operationId: 'supplierCatalogOriginStatusesDestroy', summary: 'Delete an origin record', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $status = SupplierOriginStatus::query()->findOrFail($id);
        Gate::authorize('delete', $status);

        $status->delete();

        return $this->successResponse(null, $this->message('origin_status_deleted'));
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function values(array $data): array
    {
        if (array_key_exists('duty_rate_percent', $data)) {
            $data['duty_rate_percent'] = (float) ($data['duty_rate_percent'] ?? 0);
        }

        if (isset($data['hs_code'])) {
            $data['hs_code'] = preg_replace('/[^0-9]/', '', (string) $data['hs_code']);
        }

        return $data;
    }
}
