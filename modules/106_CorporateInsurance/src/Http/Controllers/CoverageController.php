<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CorporateInsurance\Application\Services\CoverageService;
use Modules\CorporateInsurance\Application\Services\PolicyService;
use Modules\CorporateInsurance\Http\Controllers\Concerns\InteractsWithInsurance;
use Modules\CorporateInsurance\Http\Requests\AttachAssetsRequest;
use Modules\CorporateInsurance\Http\Resources\CoveredAssetResource;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use OpenApi\Attributes as OA;

/**
 * Insured assets of a policy and the detection of the uninsured ones.
 */
final class CoverageController extends Controller
{
    use ApiResponse;
    use InteractsWithInsurance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/corporate-insurance/policies/{id}/assets', operationId: 'corporateInsuranceCoverageIndex', summary: 'Fixed assets, vehicles and sites covered by a policy', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Covered assets')])]
    public function index(string $id, PolicyService $policies, CoverageService $service): JsonResponse
    {
        Gate::authorize('view', $policies->find($id));

        return $this->successResponse(CoveredAssetResource::collection($service->forPolicy($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/policies/{id}/assets', operationId: 'corporateInsuranceCoverageAttach', summary: 'Attach fixed assets, fleet vehicles or sites to a policy', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 201, description: 'Covered assets')])]
    public function attach(AttachAssetsRequest $request, string $id, PolicyService $policies, CoverageService $service): JsonResponse
    {
        $policy = $policies->find($id);
        Gate::authorize('update', $policy);

        return $this->createdResponse(CoveredAssetResource::collection($service->attach($policy, $request->validated('assets'), $this->userId())), $this->message('assets_attached'));
    }

    #[OA\Delete(path: '/api/v1/corporate-insurance/policies/{id}/assets/{linkId}', operationId: 'corporateInsuranceCoverageDetach', summary: 'Detach an asset from a policy', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Detached')])]
    public function detach(string $id, string $linkId, PolicyService $policies, CoverageService $service): JsonResponse
    {
        $policy = $policies->find($id);
        Gate::authorize('update', $policy);
        $service->detach($policy, $linkId);

        return $this->successResponse(null, $this->message('asset_detached'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/policies/uncovered-assets-gap', operationId: 'corporateInsuranceUncoveredAssetsGap', summary: 'Active fixed assets and vehicles without a cover in force of a fit category', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Gaps')])]
    public function gaps(CoverageService $service): JsonResponse
    {
        Gate::authorize('viewAny', CorporatePolicy::class);

        return $this->successResponse($service->gaps(null, (bool) request()->boolean('include_sites')), $this->message('listed'));
    }
}
