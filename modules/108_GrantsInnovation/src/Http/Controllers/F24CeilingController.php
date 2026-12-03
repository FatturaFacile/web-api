<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GrantsInnovation\Application\Services\F24CeilingService;
use Modules\GrantsInnovation\Http\Controllers\Concerns\InteractsWithGrants;
use Modules\GrantsInnovation\Http\Requests\UtilizeQuotaRequest;
use Modules\GrantsInnovation\Http\Resources\QuotaResource;
use Modules\GrantsInnovation\Models\F24CreditCeiling;
use OpenApi\Attributes as OA;

/**
 * Annual F24 quotas of the credits and their compensation (hard lock until interconnection, GSE ex-post and auditor certification).
 */
final class F24CeilingController extends Controller
{
    use ApiResponse;
    use InteractsWithGrants;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/grants/f24-ceilings', operationId: 'grantsF24CeilingsIndex', summary: 'F24 credit quotas (filters: project_id, dossier_id, status, tax_code)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Quotas')])]
    public function index(F24CeilingService $service): JsonResponse
    {
        Gate::authorize('viewAny', F24CreditCeiling::class);

        return $this->successResponse(QuotaResource::collection($service->list($this->filters())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/grants/f24-ceilings/{id}/utilize', operationId: 'grantsF24CeilingsUtilize', summary: 'Compensate an amount of the quota in the F24 form (refused while locked, not due or over the balance)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Quota')])]
    public function utilize(UtilizeQuotaRequest $request, string $id, F24CeilingService $service): JsonResponse
    {
        Gate::authorize('create', F24CreditCeiling::class);

        return $this->successResponse(new QuotaResource($service->utilize($id, (float) $request->validated('amount'))), $this->message('quota_utilized'));
    }
}
