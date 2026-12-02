<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CorporateInsurance\Application\Services\InsuranceDashboard;
use Modules\CorporateInsurance\Application\Services\PolicyService;
use Modules\CorporateInsurance\Http\Controllers\Concerns\InteractsWithInsurance;
use Modules\CorporateInsurance\Http\Requests\SavePolicyRequest;
use Modules\CorporateInsurance\Http\Resources\PolicyResource;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use OpenApi\Attributes as OA;

/**
 * Policy register, renewal alerts and the insurance dashboard.
 */
final class PolicyController extends Controller
{
    use ApiResponse;
    use InteractsWithInsurance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/corporate-insurance/dashboard', operationId: 'corporateInsuranceDashboard', summary: 'Premiums, deadlines, uninsured assets and open claims reserve', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(InsuranceDashboard $dashboard): JsonResponse
    {
        Gate::authorize('viewAny', CorporatePolicy::class);

        return $this->successResponse($dashboard->summary(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/policies', operationId: 'corporateInsurancePoliciesIndex', summary: 'Filterable register of the corporate policies', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Policies')])]
    public function index(PolicyService $service): JsonResponse
    {
        Gate::authorize('viewAny', CorporatePolicy::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), PolicyResource::class);
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/policies', operationId: 'corporateInsurancePoliciesStore', summary: 'Register a corporate policy', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 201, description: 'Policy')])]
    public function store(SavePolicyRequest $request, PolicyService $service): JsonResponse
    {
        Gate::authorize('create', CorporatePolicy::class);

        return $this->createdResponse(new PolicyResource($service->create($request->validated(), $this->userId())), $this->message('policy_saved'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/policies/expiring-alerts', operationId: 'corporateInsurancePoliciesExpiringAlerts', summary: 'Policies whose cancellation notice deadline is within 90, 60 or 30 days (or gone)', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Alerts')])]
    public function expiringAlerts(PolicyService $service): JsonResponse
    {
        Gate::authorize('viewAny', CorporatePolicy::class);

        $alerts = array_map(static fn (array $alert): array => ['policy' => new PolicyResource($alert['policy'])] + array_diff_key($alert, ['policy' => 1]), $service->expiringAlerts());

        return $this->successResponse($alerts, $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/policies/{id}', operationId: 'corporateInsurancePoliciesShow', summary: 'A policy with its terms and renewal status', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Policy')])]
    public function show(string $id, PolicyService $service): JsonResponse
    {
        $policy = $service->find($id);
        Gate::authorize('view', $policy);

        return $this->successResponse(new PolicyResource($policy), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/corporate-insurance/policies/{id}', operationId: 'corporateInsurancePoliciesUpdate', summary: 'Change a policy (fiscal terms are recomputed)', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Policy')])]
    public function update(SavePolicyRequest $request, string $id, PolicyService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PolicyResource($service->update($id, $request->validated(), $this->userId())), $this->message('policy_saved'));
    }

    #[OA\Delete(path: '/api/v1/corporate-insurance/policies/{id}', operationId: 'corporateInsurancePoliciesDestroy', summary: 'Delete a policy without claims or postings', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PolicyService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('policy_deleted'));
    }
}
