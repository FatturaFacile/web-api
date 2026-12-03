<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DangerousGoods\Application\Services\UnCatalogService;
use Modules\DangerousGoods\Http\Controllers\Concerns\InteractsWithDangerousGoods;
use Modules\DangerousGoods\Http\Requests\CatalogSearchRequest;
use Modules\DangerousGoods\Http\Requests\SaveUnCatalogEntryRequest;
use Modules\DangerousGoods\Http\Resources\MixedLoadingRuleResource;
use Modules\DangerousGoods\Http\Resources\UnCatalogEntryResource;
use Modules\DangerousGoods\Models\AdrMixedLoadingRule;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;
use OpenApi\Attributes as OA;

/**
 * ADR UN catalogue (global reference plus the company's own entries) and the mixed loading rules.
 */
final class UnCatalogController extends Controller
{
    use ApiResponse;
    use InteractsWithDangerousGoods;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/adr/un-catalog', operationId: 'adrUnCatalogIndex', summary: 'Search the UN catalogue by UN number, name, class, packing group or tunnel code', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Catalogue entries')])]
    public function index(CatalogSearchRequest $request, UnCatalogService $service): JsonResponse
    {
        Gate::authorize('viewAny', AdrUnCatalogEntry::class);

        return $this->paged($service->search($request->validated(), $this->perPage()), UnCatalogEntryResource::class);
    }

    #[OA\Get(path: '/api/v1/adr/un-catalog/{id}', operationId: 'adrUnCatalogShow', summary: 'A catalogue entry', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Catalogue entry')])]
    public function show(string $id, UnCatalogService $service): JsonResponse
    {
        $entry = $service->find($id);
        Gate::authorize('view', $entry);

        return $this->successResponse(new UnCatalogEntryResource($entry), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/adr/un-catalog', operationId: 'adrUnCatalogStore', summary: 'Add an entry to the own UN catalogue', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 201, description: 'Catalogue entry')])]
    public function store(SaveUnCatalogEntryRequest $request, UnCatalogService $service): JsonResponse
    {
        Gate::authorize('create', AdrUnCatalogEntry::class);

        return $this->createdResponse(new UnCatalogEntryResource($service->create($request->validated(), $this->userId())), $this->message('catalog_saved'));
    }

    #[OA\Put(path: '/api/v1/adr/un-catalog/{id}', operationId: 'adrUnCatalogUpdate', summary: 'Change an entry of the own UN catalogue (global entries are read-only)', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Catalogue entry')])]
    public function update(SaveUnCatalogEntryRequest $request, string $id, UnCatalogService $service): JsonResponse
    {
        // The service refuses the global reference rows (403) and the tenant scope hides the rows of other companies (404).
        Gate::authorize('create', AdrUnCatalogEntry::class);

        return $this->successResponse(new UnCatalogEntryResource($service->update($id, $request->validated())), $this->message('catalog_saved'));
    }

    #[OA\Delete(path: '/api/v1/adr/un-catalog/{id}', operationId: 'adrUnCatalogDestroy', summary: 'Delete an entry of the own UN catalogue that no product uses', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, UnCatalogService $service): JsonResponse
    {
        Gate::authorize('create', AdrUnCatalogEntry::class);
        $service->delete($id);

        return $this->successResponse(null, $this->message('catalog_deleted'));
    }

    #[OA\Get(path: '/api/v1/adr/mixed-loading-rules', operationId: 'adrMixedLoadingRulesIndex', summary: 'Mixed loading compatibility rules in force (ADR 7.5.2, SUVA / VKF, D.Lgs. 81/08)', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function rules(): JsonResponse
    {
        Gate::authorize('viewAny', AdrMixedLoadingRule::class);

        return $this->successResponse(MixedLoadingRuleResource::collection(AdrMixedLoadingRule::query()->orderBy('class_a')->orderBy('class_b')->get()), $this->message('listed'));
    }
}
