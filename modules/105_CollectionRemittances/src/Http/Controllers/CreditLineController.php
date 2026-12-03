<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\CollectionRemittances\Application\Queries\GetBankCreditLinesDashboardQuery;
use Modules\CollectionRemittances\Application\Services\CreditLineService;
use Modules\CollectionRemittances\Http\Controllers\Concerns\InteractsWithCollections;
use Modules\CollectionRemittances\Http\Requests\SaveCreditLineRequest;
use Modules\CollectionRemittances\Http\Resources\CreditLineResource;
use Modules\CollectionRemittances\Models\BankCreditLine;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Bank credit lines (castelletto) and their utilisation dashboard.
 */
final class CreditLineController extends Controller
{
    use ApiResponse;
    use InteractsWithCollections;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/collection-remittances/credit-lines/dashboard', operationId: 'collectionCreditLinesDashboard', summary: 'Castelletto utilisation per bank with traffic light and active batches', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(Request $request, GetBankCreditLinesDashboardQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', BankCreditLine::class);

        return $this->successResponse($query($request->query('bank_account_id') === null ? null : (string) $request->query('bank_account_id')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/collection-remittances/credit-lines', operationId: 'collectionCreditLinesIndex', summary: 'Bank credit lines', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Credit lines')])]
    public function index(Request $request, CreditLineService $service): JsonResponse
    {
        Gate::authorize('viewAny', BankCreditLine::class);

        return $this->paged($service->paginate($request->query(), $this->perPage()), CreditLineResource::class);
    }

    #[OA\Post(path: '/api/v1/collection-remittances/credit-lines', operationId: 'collectionCreditLinesStore', summary: 'Create a bank credit line', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 201, description: 'Credit line')])]
    public function store(SaveCreditLineRequest $request, CreditLineService $service): JsonResponse
    {
        Gate::authorize('create', BankCreditLine::class);

        return $this->successResponse(new CreditLineResource($service->create($request->validated(), $this->userId())), $this->message('credit_line_saved'), Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/collection-remittances/credit-lines/{id}', operationId: 'collectionCreditLinesUpdate', summary: 'Change a bank credit line', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Credit line')])]
    public function update(string $id, SaveCreditLineRequest $request, CreditLineService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new CreditLineResource($service->update($id, $request->validated(), $this->userId())), $this->message('credit_line_saved'));
    }
}
