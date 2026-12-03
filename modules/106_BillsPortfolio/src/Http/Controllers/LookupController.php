<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\BillsPortfolio\Application\Queries\PortfolioQueries;
use Modules\BillsPortfolio\Http\Controllers\Concerns\InteractsWithPortfolio;
use Modules\BillsPortfolio\Models\PortfolioEffect;
use OpenApi\Attributes as OA;

/**
 * Read models: the dashboard, the dictionary of the codes and the receivables and supplier items an effect can be tied to.
 */
final class LookupController extends Controller
{
    use ApiResponse;
    use InteractsWithPortfolio;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/bills-portfolio/dashboard', operationId: 'billsPortfolioDashboard', summary: 'KPI cards of the vault: in vault, endorsed, with the bank, maturing, unpaid and protested, castelletto', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(PortfolioQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PortfolioEffect::class);

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/dictionary', operationId: 'billsPortfolioDictionary', summary: 'Codes of the module and the transitions of the effect state machine', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(PortfolioQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PortfolioEffect::class);

        return $this->successResponse($queries->dictionary(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/eligible-installments', operationId: 'billsPortfolioEligibleInstallments', summary: 'Open customer invoice installments an effect can cover', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Installments')])]
    public function installments(Request $request, PortfolioQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PortfolioEffect::class);

        return $this->successResponse($queries->eligibleReceivables($request->query()), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/supplier-open-items', operationId: 'billsPortfolioSupplierOpenItems', summary: 'Open supplier invoices a payable bill or an endorsement can settle', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Open items')])]
    public function supplierItems(Request $request, PortfolioQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PortfolioEffect::class);
        $supplier = (string) $request->query('supplier_id', '');

        return $this->successResponse($supplier === '' ? [] : $queries->supplierOpenItems($supplier), $this->message('loaded'));
    }
}
