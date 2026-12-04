<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TaxPaymentCompliance\Application\Handlers\GetAvailableTaxCreditsDrawerHandler;
use Modules\TaxPaymentCompliance\Application\Queries\GetAvailableTaxCreditsDrawerQuery;
use Modules\TaxPaymentCompliance\Application\Services\TaxCreditService;
use Modules\TaxPaymentCompliance\Http\Controllers\Concerns\InteractsWithTaxPayments;
use Modules\TaxPaymentCompliance\Http\Requests\ListFilterRequest;
use Modules\TaxPaymentCompliance\Http\Requests\SaveTaxCreditRequest;
use Modules\TaxPaymentCompliance\Http\Resources\TaxCreditResource;
use Modules\TaxPaymentCompliance\Models\TaxCredit;
use OpenApi\Attributes as OA;

/**
 * The drawer of the tax credits available for horizontal offset (cassetto crediti tributari).
 */
final class TaxCreditController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxPayments;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-payments/credits/drawer', operationId: 'taxPaymentsCreditsDrawer', summary: 'Available credits with accrued, used and residual amounts', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Drawer')])]
    public function drawer(GetAvailableTaxCreditsDrawerHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TaxCredit::class);
        $result = $handler->handle(new GetAvailableTaxCreditsDrawerQuery(request()->query('on') === null ? null : (string) request()->query('on')));

        return $this->successResponse(['credits' => TaxCreditResource::collection($result['credits']), 'totals' => $result['totals']], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/credits', operationId: 'taxPaymentsCreditsIndex', summary: 'Tax credits', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Credits')])]
    public function index(ListFilterRequest $request, TaxCreditService $service): JsonResponse
    {
        Gate::authorize('viewAny', TaxCredit::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), TaxCreditResource::class);
    }

    #[OA\Post(path: '/api/v1/tax-payments/credits', operationId: 'taxPaymentsCreditsStore', summary: 'Create a tax credit', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 201, description: 'Credit')])]
    public function store(SaveTaxCreditRequest $request, TaxCreditService $service): JsonResponse
    {
        Gate::authorize('create', TaxCredit::class);

        return $this->createdResponse(new TaxCreditResource($service->create($request->validated(), $this->userId())), $this->message('credit_saved'));
    }

    #[OA\Put(path: '/api/v1/tax-payments/credits/{id}', operationId: 'taxPaymentsCreditsUpdate', summary: 'Change a tax credit', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Credit')])]
    public function update(SaveTaxCreditRequest $request, string $id, TaxCreditService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new TaxCreditResource($service->update($id, $request->validated())), $this->message('credit_saved'));
    }

    #[OA\Delete(path: '/api/v1/tax-payments/credits/{id}', operationId: 'taxPaymentsCreditsDestroy', summary: 'Delete a credit that no F24 uses', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, TaxCreditService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('credit_deleted'));
    }
}
