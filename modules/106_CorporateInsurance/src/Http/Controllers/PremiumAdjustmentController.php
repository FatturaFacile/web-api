<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CorporateInsurance\Application\Services\PremiumAdjustmentService;
use Modules\CorporateInsurance\Http\Controllers\Concerns\InteractsWithInsurance;
use Modules\CorporateInsurance\Http\Requests\AdjustmentStepRequest;
use Modules\CorporateInsurance\Http\Requests\ExtractCertifiedDataRequest;
use Modules\CorporateInsurance\Http\Requests\SavePremiumAdjustmentRequest;
use Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource;
use Modules\CorporateInsurance\Models\PremiumAdjustment;
use OpenApi\Attributes as OA;

/**
 * Year-end premium adjustments (regolazione del premio): certified data extraction, calculation, status path and accrual posting.
 */
final class PremiumAdjustmentController extends Controller
{
    use ApiResponse;
    use InteractsWithInsurance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/corporate-insurance/premium-adjustments/extract-certified-data', operationId: 'corporateInsuranceAdjustmentsExtract', summary: 'Extract revenue by zone, payroll by risk class, average stock and asset values of a fiscal year and calculate the adjustment', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Extraction and calculation')])]
    public function extract(ExtractCertifiedDataRequest $request, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('viewAny', PremiumAdjustment::class);

        $data = $request->validated();
        $overrides = array_filter((array) ($data['manual_overrides'] ?? []), static fn (mixed $value): bool => $value !== null && $value !== '');

        return $this->successResponse($service->preview((string) $data['policy_id'], (int) $data['fiscal_year'], array_map('strval', $overrides), isset($data['provisional_premium_paid']) ? (string) $data['provisional_premium_paid'] : null), $this->message('extracted'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/premium-adjustments', operationId: 'corporateInsuranceAdjustmentsIndex', summary: 'Premium adjustments by policy, year and status', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Adjustments')])]
    public function index(PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('viewAny', PremiumAdjustment::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), PremiumAdjustmentResource::class);
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/premium-adjustments', operationId: 'corporateInsuranceAdjustmentsStore', summary: 'Create the draft adjustment of a policy and year (the certified data is extracted by the server)', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 201, description: 'Adjustment')])]
    public function store(SavePremiumAdjustmentRequest $request, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('create', PremiumAdjustment::class);

        return $this->createdResponse(new PremiumAdjustmentResource($service->create($request->validated(), $this->userId())->load('policy')), $this->message('adjustment_saved'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/premium-adjustments/{id}', operationId: 'corporateInsuranceAdjustmentsShow', summary: 'An adjustment with its auditable extraction', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Adjustment')])]
    public function show(string $id, PremiumAdjustmentService $service): JsonResponse
    {
        $adjustment = $service->find($id);
        Gate::authorize('view', $adjustment);

        return $this->successResponse(new PremiumAdjustmentResource($adjustment), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/corporate-insurance/premium-adjustments/{id}', operationId: 'corporateInsuranceAdjustmentsUpdate', summary: 'Change the overrides and notes of a draft adjustment', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Adjustment')])]
    public function update(SavePremiumAdjustmentRequest $request, string $id, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PremiumAdjustmentResource($service->update($id, $request->validated(), $this->userId())->load('policy')), $this->message('adjustment_saved'));
    }

    #[OA\Delete(path: '/api/v1/corporate-insurance/premium-adjustments/{id}', operationId: 'corporateInsuranceAdjustmentsDestroy', summary: 'Delete a draft adjustment', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('adjustment_deleted'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/premium-adjustments/{id}/certify', operationId: 'corporateInsuranceAdjustmentsCertify', summary: 'Certify a draft adjustment', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Adjustment')])]
    public function certify(string $id, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PremiumAdjustmentResource($service->certify($id, $this->userId())), $this->message('adjustment_certified'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/premium-adjustments/{id}/submit', operationId: 'corporateInsuranceAdjustmentsSubmit', summary: 'Mark a certified adjustment as submitted to the insurer', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Adjustment')])]
    public function submit(string $id, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PremiumAdjustmentResource($service->submit($id, $this->userId())), $this->message('adjustment_submitted'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/premium-adjustments/{id}/settle', operationId: 'corporateInsuranceAdjustmentsSettle', summary: 'Mark a submitted adjustment as invoiced and settled', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Adjustment')])]
    public function settle(AdjustmentStepRequest $request, string $id, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PremiumAdjustmentResource($service->settle($id, $request->validated('settlement_reference'), $this->userId())), $this->message('adjustment_settled'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/premium-adjustments/{id}/post-accrual', operationId: 'corporateInsuranceAdjustmentsPostAccrual', summary: 'Post the accrual (invoice to receive, or credit note to receive) to the General Ledger, once', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Adjustment')])]
    public function postAccrual(AdjustmentStepRequest $request, string $id, PremiumAdjustmentService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PremiumAdjustmentResource($service->postAccrual($id, $request->validated('posting_date'), $this->userId())), $this->message('accrual_posted'));
    }
}
