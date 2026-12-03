<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\BillsPortfolio\Application\Services\BillPrinter;
use Modules\BillsPortfolio\Application\Services\DiscountListService;
use Modules\BillsPortfolio\Http\Controllers\Concerns\InteractsWithPortfolio;
use Modules\BillsPortfolio\Http\Requests\DepositChecksRequest;
use Modules\BillsPortfolio\Http\Requests\DiscountListRequest;
use Modules\BillsPortfolio\Http\Requests\ListDateRequest;
use Modules\BillsPortfolio\Http\Resources\DiscountListResource;
use Modules\BillsPortfolio\Models\BillDiscountList;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Bank presentation lists: discount (sconto), SBF, after collection and cheque deposit.
 */
final class DiscountListController extends Controller
{
    use ApiResponse;
    use InteractsWithPortfolio;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/bills-portfolio/lists', operationId: 'billsPortfolioListsIndex', summary: 'Bank presentation lists', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Lists')])]
    public function index(Request $request, DiscountListService $service): JsonResponse
    {
        Gate::authorize('viewAny', BillDiscountList::class);

        return $this->paged($service->paginate($request->query(), $this->perPage()), DiscountListResource::class);
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/lists/quote', operationId: 'billsPortfolioListsQuote', summary: 'Simulate a list: bank days, discount interest, commissions, net proceeds and the castelletto', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Quote')])]
    public function quote(DiscountListRequest $request, DiscountListService $service): JsonResponse
    {
        Gate::authorize('viewAny', BillDiscountList::class);

        return $this->successResponse($service->quote($request->validated()), $this->message('quoted'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/lists', operationId: 'billsPortfolioListsStore', summary: 'Create a draft list and reserve its effects', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 201, description: 'List')])]
    public function store(DiscountListRequest $request, DiscountListService $service): JsonResponse
    {
        Gate::authorize('create', BillDiscountList::class);

        return $this->successResponse(new DiscountListResource($service->create($request->validated(), $this->userId())), $this->message('list_created'), Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/check-deposits', operationId: 'billsPortfolioCheckDeposits', summary: 'Deposit cheques in a company bank account (value date from the bank value days)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 201, description: 'Deposit list')])]
    public function deposit(DepositChecksRequest $request, DiscountListService $service): JsonResponse
    {
        Gate::authorize('create', BillDiscountList::class);

        return $this->successResponse(new DiscountListResource($service->deposit($request->validated(), $this->userId())), $this->message('checks_deposited'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/lists/{id}', operationId: 'billsPortfolioListsShow', summary: 'List with its effects and terms', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'List')])]
    public function show(string $id, DiscountListService $service): JsonResponse
    {
        $list = $service->find($id);
        Gate::authorize('view', $list);

        return $this->successResponse(new DiscountListResource($list), $this->message('loaded'));
    }

    #[OA\Delete(path: '/api/v1/bills-portfolio/lists/{id}', operationId: 'billsPortfolioListsDestroy', summary: 'Delete a draft list', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, DiscountListService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->destroy($id);

        return $this->successResponse(null, $this->message('list_deleted'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/lists/{id}/present', operationId: 'billsPortfolioListsPresent', summary: 'Present the list to the bank (effects change status, Prima Nota, castelletto)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'List')])]
    public function present(string $id, DiscountListService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DiscountListResource($service->present($id, $this->userId())), $this->message('list_presented'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/lists/{id}/credit', operationId: 'billsPortfolioListsCredit', summary: 'Record the bank credit of a discount or SBF list', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'List')])]
    public function credit(string $id, ListDateRequest $request, DiscountListService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DiscountListResource($service->credit($id, $request->validated(), $this->userId())), $this->message('list_credited'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/lists/{id}/settle', operationId: 'billsPortfolioListsSettle', summary: 'Settle the effects of the list that fall due (or the value date of a cheque deposit)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'List')])]
    public function settle(string $id, ListDateRequest $request, DiscountListService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DiscountListResource($service->settle($id, $request->validated(), $this->userId())), $this->message('list_settled'));
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/lists/{id}/pdf', operationId: 'billsPortfolioListsPdf', summary: 'Printable presentation list for the bank, PDF', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function pdf(string $id, Request $request, DiscountListService $service, BillPrinter $printer): Response
    {
        $list = $service->find($id);
        Gate::authorize('view', $list);

        return response($printer->listPdf($id, $request->query('language') === null ? null : (string) $request->query('language')), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="'.$list->list_number.'.pdf"']);
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/lists/{id}/export', operationId: 'billsPortfolioListsExport', summary: 'Presentation list as CSV for the home banking upload', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'CSV')])]
    public function export(string $id, DiscountListService $service, BillPrinter $printer): Response
    {
        $list = $service->find($id);
        Gate::authorize('view', $list);

        return response($printer->listCsv($id), 200, ['Content-Type' => 'text/csv; charset=UTF-8', 'Content-Disposition' => 'attachment; filename="'.$list->list_number.'.csv"']);
    }
}
