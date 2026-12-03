<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Services\PortfolioService;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Http\Requests\ActionRequest;
use Modules\IntellectualProperty\Http\Requests\LinkProductsRequest;
use Modules\IntellectualProperty\Http\Requests\SaveFamilyRequest;
use Modules\IntellectualProperty\Http\Resources\FamilyResource;
use Modules\IntellectualProperty\Models\IpFamily;
use OpenApi\Attributes as OA;

/**
 * IP families: master data, links to the catalog and the statutory timeline.
 */
final class FamilyController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/ip/families', operationId: 'ipFamiliesIndex', summary: 'IP families with filters and paging', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Families')])]
    public function index(PortfolioService $service): JsonResponse
    {
        Gate::authorize('viewAny', IpFamily::class);

        return $this->paged($service->families($this->filters(), $this->perPage()), FamilyResource::class);
    }

    #[OA\Post(path: '/api/v1/ip/families', operationId: 'ipFamiliesStore', summary: 'Create an IP family', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 201, description: 'Family')])]
    public function store(SaveFamilyRequest $request, PortfolioService $service): JsonResponse
    {
        Gate::authorize('create', IpFamily::class);

        return $this->createdResponse(new FamilyResource($service->createFamily($request->validated(), $this->userId())), $this->message('family_saved'));
    }

    #[OA\Get(path: '/api/v1/ip/families/{id}', operationId: 'ipFamiliesShow', summary: 'IP family with its protected revenue', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Family')])]
    public function show(string $id, PortfolioService $service): JsonResponse
    {
        $family = $service->family($id);
        Gate::authorize('view', $family);

        return $this->successResponse((new FamilyResource($family->loadCount('filings')))->resolve() + ['protected_revenue' => $service->protectedRevenue($family)], $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/ip/families/{id}', operationId: 'ipFamiliesUpdate', summary: 'Change an IP family (a new priority date re-dates its filings)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Family')])]
    public function update(SaveFamilyRequest $request, string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('update', $service->family($id));

        return $this->successResponse(new FamilyResource($service->updateFamily($id, $request->validated())), $this->message('family_saved'));
    }

    #[OA\Delete(path: '/api/v1/ip/families/{id}', operationId: 'ipFamiliesDestroy', summary: 'Delete an IP family', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('delete', $service->family($id));
        $service->deleteFamily($id);

        return $this->successResponse(null, $this->message('family_deleted'));
    }

    #[OA\Put(path: '/api/v1/ip/families/{id}/products', operationId: 'ipFamiliesLinkProducts', summary: 'Link the catalog SKUs a family protects', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Family')])]
    public function linkProducts(LinkProductsRequest $request, string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('update', $service->family($id));

        return $this->successResponse(new FamilyResource($service->linkProducts($id, (array) $request->validated('product_skus'))), $this->message('products_linked'));
    }

    #[OA\Get(path: '/api/v1/ip/families/{id}/timeline', operationId: 'ipFamiliesTimeline', summary: 'Priority, Paris Convention and PCT milestones of a family', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Timeline')])]
    public function timeline(string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('view', $service->family($id));

        return $this->successResponse($service->timeline($id), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ip/families/{id}/refresh-deadlines', operationId: 'ipFamiliesRefreshDeadlines', summary: 'Recalculate the statutory deadlines of every filing of a family', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Family')])]
    public function refreshDeadlines(ActionRequest $request, string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('update', $service->family($id));

        return $this->successResponse(new FamilyResource($service->refreshDeadlines($id)), $this->message('deadlines_refreshed'));
    }
}
