<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\ConsignmentStock\Application\Queries\DashboardQuery;
use Modules\ConsignmentStock\Application\Queries\RegisterQuery;
use Modules\ConsignmentStock\Application\Queries\ReplenishmentSuggestionsQuery;
use Modules\ConsignmentStock\Application\Queries\ValuationQuery;
use Modules\ConsignmentStock\Http\Controllers\Concerns\InteractsWithConsignmentStock;
use Modules\ConsignmentStock\Http\Requests\ListFilterRequest;
use Modules\ConsignmentStock\Http\Resources\RegisterEntryResource;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;
use OpenApi\Attributes as OA;

/**
 * Read side: dashboard KPIs, the official register of Art. 50 co. 5-bis DL 331/1993 with its export, the valuation split and the Min-Max suggestions.
 */
final class ReportController extends Controller
{
    use ApiResponse;
    use InteractsWithConsignmentStock;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/consignment-stock/dashboard', operationId: 'consignmentDashboard', summary: 'Dashboard KPIs: our goods at third parties, third party goods at our premises, expiring and overdue lots', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'KPIs')])]
    public function dashboard(DashboardQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', ConsignmentAndApprovalStockAgreement::class);

        return $this->successResponse($query->execute(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/consignment-stock/register', operationId: 'consignmentRegisterIndex', summary: 'Register of Art. 50 co. 5-bis DL 331/1993 (INTRA 1-sexies / 2-quinquies flags)', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Register entries')])]
    public function register(ListFilterRequest $request, RegisterQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', ConsignmentRegisterEntry::class);

        return $this->paged($query->paginate($request->validated(), $this->perPage()), RegisterEntryResource::class);
    }

    #[OA\Get(path: '/api/v1/consignment-stock/register/export', operationId: 'consignmentRegisterExport', summary: 'Export of the register (csv or pdf)', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function export(ListFilterRequest $request, RegisterQuery $query): Response
    {
        Gate::authorize('viewAny', ConsignmentRegisterEntry::class);
        $file = $query->export($request->validated(), (string) ($request->validated('format') ?? 'csv'), $request->user()?->locale);

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
        ]);
    }

    #[OA\Get(path: '/api/v1/consignment-stock/valuation', operationId: 'consignmentValuation', summary: 'Inventory valuation split: balance sheet versus insurance-only value', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Valuation')])]
    public function valuation(ValuationQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', ConsignmentAndApprovalStockAgreement::class);

        return $this->successResponse($query->execute(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/consignment-stock/replenishment-suggestions', operationId: 'consignmentReplenishmentSuggestions', summary: 'Min-Max replenishment suggestions', security: self::SECURITY, tags: ['Consignment stock'], responses: [new OA\Response(response: 200, description: 'Suggestions')])]
    public function replenishment(ListFilterRequest $request, ReplenishmentSuggestionsQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', ConsignmentAndApprovalStockAgreement::class);

        return $this->successResponse($query->execute($request->validated('agreement_id')), $this->message('loaded'));
    }
}
