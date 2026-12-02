<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DebtAndLeasing\Application\Services\ReferenceRateService;
use Modules\DebtAndLeasing\Http\Controllers\Concerns\InteractsWithDebt;
use Modules\DebtAndLeasing\Http\Requests\SaveReferenceRatesRequest;
use Modules\DebtAndLeasing\Http\Resources\ReferenceRateResource;
use Modules\DebtAndLeasing\Models\ReferenceInterestRate;
use OpenApi\Attributes as OA;

/**
 * Benchmark fixings (SARON, EURIBOR 3M / 6M, TEGM).
 */
final class ReferenceRateController extends Controller
{
    use ApiResponse;
    use InteractsWithDebt;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/debt-leasing/reference-rates', operationId: 'debtLeasingReferenceRatesIndex', summary: 'Benchmark fixings', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Fixings')])]
    public function index(Request $request, ReferenceRateService $service): JsonResponse
    {
        Gate::authorize('viewAny', ReferenceInterestRate::class);

        return $this->paged($service->paginate($request->query(), $this->perPage(50)), ReferenceRateResource::class);
    }

    #[OA\Post(path: '/api/v1/debt-leasing/reference-rates', operationId: 'debtLeasingReferenceRatesStore', summary: 'Upsert fixings; the future installments of the floating loans are recalculated', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function store(SaveReferenceRatesRequest $request, ReferenceRateService $service): JsonResponse
    {
        Gate::authorize('create', ReferenceInterestRate::class);

        return $this->successResponse($service->upsertMany($request->validated('rates'), $this->userId()), $this->message('rates_saved'));
    }

    #[OA\Delete(path: '/api/v1/debt-leasing/reference-rates/{id}', operationId: 'debtLeasingReferenceRatesDestroy', summary: 'Delete a fixing', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ReferenceRateService $service): JsonResponse
    {
        Gate::authorize('delete', ReferenceInterestRate::query()->findOrFail($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('rate_deleted'));
    }
}
