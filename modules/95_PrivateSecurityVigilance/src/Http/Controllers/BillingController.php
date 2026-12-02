<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Services\BillingService;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Http\Requests\BillingPeriodRequest;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;
use OpenApi\Attributes as OA;

/**
 * Period billing of the vigilance contracts: recurring fees and the callouts beyond the free allowance.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/private-security/billing/preview', operationId: 'privateSecurityBillingPreview', summary: 'Dry run of the period billing: recurring fees, callouts against the allowance, extra callouts and totals', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Billing preview')])]
    public function preview(BillingPeriodRequest $request, BillingService $billing): JsonResponse
    {
        Gate::authorize('viewAny', VigilanceContract::class);
        $data = $request->validated();

        return $this->successResponse($billing->preview((int) $data['year'], (int) $data['month'], $data['customer_id'] ?? null, $data['contract_id'] ?? null), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/private-security/billing/generate', operationId: 'privateSecurityBillingGenerate', summary: 'Issue the invoices of the period in the core invoicing; billed callouts are marked and never billed again', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Invoices')])]
    public function generate(BillingPeriodRequest $request, BillingService $billing): JsonResponse
    {
        Gate::authorize('create', VigilanceContract::class);
        $data = $request->validated();

        return $this->createdResponse($billing->generate((int) $data['year'], (int) $data['month'], $data['customer_id'] ?? null, $data['contract_id'] ?? null, $this->userId()), $this->message('invoices_generated'));
    }
}
