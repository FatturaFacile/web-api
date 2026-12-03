<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Services\DeadlineService;
use Modules\IntellectualProperty\Application\Services\PortfolioService;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Http\Requests\ActionRequest;
use Modules\IntellectualProperty\Http\Requests\LinkAssetRequest;
use Modules\IntellectualProperty\Http\Requests\SaveFilingRequest;
use Modules\IntellectualProperty\Http\Resources\AnnuityResource;
use Modules\IntellectualProperty\Http\Resources\FilingResource;
use Modules\IntellectualProperty\Models\IpNationalFiling;
use OpenApi\Attributes as OA;

/**
 * National and regional filings of a family: statutory deadlines, annuity schedule and the link to the intangible fixed asset.
 */
final class FilingController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/ip/filings', operationId: 'ipFilingsIndex', summary: 'National / regional filings with filters', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Filings')])]
    public function index(PortfolioService $service): JsonResponse
    {
        Gate::authorize('viewAny', IpNationalFiling::class);

        return $this->successResponse(FilingResource::collection($service->filings($this->filters())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ip/families/{id}/filings', operationId: 'ipFilingsStore', summary: 'Add a national / regional filing to a family (deadlines and annuity schedule are generated)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 201, description: 'Filing')])]
    public function store(SaveFilingRequest $request, string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('update', $service->family($id));

        return $this->createdResponse(new FilingResource($service->createFiling($id, $request->validated(), $this->userId())), $this->message('filing_saved'));
    }

    #[OA\Get(path: '/api/v1/ip/filings/{id}', operationId: 'ipFilingsShow', summary: 'A filing with its annuity schedule', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Filing')])]
    public function show(string $id, PortfolioService $service, DeadlineService $deadlines): JsonResponse
    {
        $filing = $service->filing($id);
        Gate::authorize('view', $filing);

        return $this->successResponse((new FilingResource($filing))->resolve() + ['schedule' => AnnuityResource::collection($deadlines->scheduleOf($id))->resolve()], $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/ip/filings/{id}', operationId: 'ipFilingsUpdate', summary: 'Change a filing (deadlines and schedule are recalculated)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Filing')])]
    public function update(SaveFilingRequest $request, string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('update', $service->filing($id));

        return $this->successResponse(new FilingResource($service->updateFiling($id, $request->validated())), $this->message('filing_saved'));
    }

    #[OA\Delete(path: '/api/v1/ip/filings/{id}', operationId: 'ipFilingsDestroy', summary: 'Delete a filing', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('delete', $service->filing($id));
        $service->deleteFiling($id);

        return $this->successResponse(null, $this->message('filing_deleted'));
    }

    #[OA\Put(path: '/api/v1/ip/filings/{id}/asset', operationId: 'ipFilingsLinkAsset', summary: 'Link or unlink the intangible fixed asset of a filing', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Filing')])]
    public function linkAsset(LinkAssetRequest $request, string $id, PortfolioService $service): JsonResponse
    {
        Gate::authorize('update', $service->filing($id));
        $assetId = $request->validated('intangible_asset_id');

        return $this->successResponse(new FilingResource($service->linkAsset($id, $assetId === null ? null : (string) $assetId)), $this->message('asset_linked'));
    }

    #[OA\Post(path: '/api/v1/ip/filings/{id}/regenerate-schedule', operationId: 'ipFilingsRegenerateSchedule', summary: 'Regenerate the annuity / renewal schedule of a filing (paid rows are kept)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function regenerateSchedule(ActionRequest $request, string $id, PortfolioService $service, DeadlineService $deadlines): JsonResponse
    {
        $filing = $service->filing($id);
        Gate::authorize('update', $filing);
        $deadlines->generateSchedule($filing, $service->family((string) $filing->ip_family_id));

        return $this->successResponse(AnnuityResource::collection($deadlines->scheduleOf($id)), $this->message('schedule_regenerated'));
    }
}
