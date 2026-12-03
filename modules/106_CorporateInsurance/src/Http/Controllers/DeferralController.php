<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CorporateInsurance\Application\Services\DeferralService;
use Modules\CorporateInsurance\Application\Services\PolicyService;
use Modules\CorporateInsurance\Http\Controllers\Concerns\InteractsWithInsurance;
use Modules\CorporateInsurance\Http\Requests\GenerateDeferralRequest;
use Modules\CorporateInsurance\Http\Requests\PostDeferralsRequest;
use Modules\CorporateInsurance\Http\Resources\DeferralScheduleResource;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use OpenApi\Attributes as OA;

/**
 * Premium competence plan (risconti attivi) and its posting to the ledger.
 */
final class DeferralController extends Controller
{
    use ApiResponse;
    use InteractsWithInsurance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/corporate-insurance/policies/{id}/deferrals', operationId: 'corporateInsuranceDeferralsIndex', summary: 'Competence plan of a policy with posted and pending totals', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function index(string $id, PolicyService $policies, DeferralService $service): JsonResponse
    {
        Gate::authorize('view', $policies->find($id));

        return $this->successResponse(['rows' => DeferralScheduleResource::collection($service->forPolicy($id)), 'summary' => $service->summary($id)], $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/policies/{id}/generate-deferral-schedule', operationId: 'corporateInsuranceDeferralsGenerate', summary: 'Build the pro rata temporis competence plan of the policy term', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 201, description: 'Plan')])]
    public function generate(GenerateDeferralRequest $request, string $id, PolicyService $policies, DeferralService $service): JsonResponse
    {
        $policy = $policies->find($id);
        Gate::authorize('update', $policy);

        $rows = $service->generate(
            $policy,
            $request->validated('total_cost') === null ? null : (string) $request->validated('total_cost'),
            (bool) $request->boolean('regenerate'),
            (bool) $request->boolean('book_inception'),
            $this->userId(),
        );

        return $this->createdResponse(['rows' => DeferralScheduleResource::collection($rows), 'summary' => $service->summary($id)], $this->message('schedule_generated'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/deferrals/post-accounting-entries', operationId: 'corporateInsuranceDeferralsPost', summary: 'Post the pending months of the competence plans up to a date, once each', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Posted entries')])]
    public function post(PostDeferralsRequest $request, DeferralService $service): JsonResponse
    {
        Gate::authorize('create', CorporatePolicy::class);

        $asOf = $request->validated('as_of') === null ? CarbonImmutable::today()->endOfMonth() : CarbonImmutable::parse((string) $request->validated('as_of'));
        $result = $service->post($request->validated('policy_id'), $asOf, $request->validated('fiscal_year') === null ? null : (int) $request->validated('fiscal_year'), $this->userId());

        return $this->successResponse($result, $this->message('deferrals_posted'));
    }
}
