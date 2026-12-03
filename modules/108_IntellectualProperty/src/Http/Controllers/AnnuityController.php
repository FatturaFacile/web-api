<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Services\DeadlineService;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Http\Requests\ActionRequest;
use Modules\IntellectualProperty\Http\Requests\PayRequest;
use Modules\IntellectualProperty\Http\Resources\AnnuityResource;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;
use OpenApi\Attributes as OA;

/**
 * Annuities and renewals ledger: statutory schedule, grace periods and the recording of the payments.
 */
final class AnnuityController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/ip/annuities', operationId: 'ipAnnuitiesIndex', summary: 'Annuities and renewals ledger with filters (status, family, filing, due date range)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Annuities')])]
    public function index(DeadlineService $service): JsonResponse
    {
        Gate::authorize('viewAny', IpAnnuitySchedule::class);

        return $this->successResponse(AnnuityResource::collection($service->ledger($this->filters())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ip/annuities/{id}/pay', operationId: 'ipAnnuitiesPay', summary: 'Record the payment of an annuity / renewal, optionally linked to the expense invoice', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Annuity')])]
    public function pay(PayRequest $request, string $id, DeadlineService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $invoice = $request->validated('expense_invoice_id');

        return $this->successResponse(new AnnuityResource($service->recordPayment($id, (string) $request->validated('paid_date'), $invoice === null ? null : (string) $invoice)), $this->message('annuity_paid'));
    }

    #[OA\Post(path: '/api/v1/ip/annuities/{id}/waive', operationId: 'ipAnnuitiesWaive', summary: 'Abandon the maintenance of the right (waive the annuity)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Annuity')])]
    public function waive(ActionRequest $request, string $id, DeadlineService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AnnuityResource($service->waive($id)), $this->message('annuity_waived'));
    }
}
