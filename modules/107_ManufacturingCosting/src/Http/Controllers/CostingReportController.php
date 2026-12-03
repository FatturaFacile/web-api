<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\ManufacturingCosting\Application\Handlers\GetProductionVarianceAnalysisReportHandler;
use Modules\ManufacturingCosting\Application\Queries\GetProductionVarianceAnalysisReportQuery;
use Modules\ManufacturingCosting\Application\Services\CostingExportService;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;
use Modules\ManufacturingCosting\Http\Controllers\Concerns\InteractsWithManufacturingCosting;
use Modules\ManufacturingCosting\Http\Requests\CostingReportRequest;
use Modules\ManufacturingCosting\Models\ProductionCostVarianceBreakdown;
use OpenApi\Attributes as OA;

/**
 * Production variance analysis (KPIs, Pareto, waterfall), the statutory WIP valuation schedule and their CSV / XLSX / PDF / JSON export.
 */
final class CostingReportController extends Controller
{
    use ApiResponse;
    use InteractsWithManufacturingCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/manufacturing/costing/reports/variance-analysis', operationId: 'manufacturingCostingReportVariance', summary: 'Variance analysis: KPIs, Pareto by work center, department, item and cause, waterfall', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Report')])]
    public function varianceAnalysis(CostingReportRequest $request, GetProductionVarianceAnalysisReportHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', ProductionCostVarianceBreakdown::class);

        return $this->successResponse($handler->handle($this->query($request)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/reports/wip-valuation', operationId: 'manufacturingCostingReportWip', summary: 'Statutory WIP valuation schedule (OIC 13 / art. 92 TUIR, art. 960c CO / Swiss GAAP FER 17)', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'WIP schedule')])]
    public function wipValuation(CostingReportRequest $request, GetProductionVarianceAnalysisReportHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', ProductionCostVarianceBreakdown::class);

        return $this->successResponse($handler->wipSchedule($this->query($request)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/reports/export', operationId: 'manufacturingCostingReportExport', summary: 'Export the variance analysis or the WIP schedule (csv, xlsx, pdf or json)', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function export(CostingReportRequest $request, GetProductionVarianceAnalysisReportHandler $handler, CostingExportService $exports): Response
    {
        Gate::authorize('viewAny', ProductionCostVarianceBreakdown::class);
        $data = $request->validated();
        $file = $exports->export($handler->handle($this->query($request)), (string) ($data['dataset'] ?? 'variance'), (string) ($data['format'] ?? 'csv'));

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
        ]);
    }

    private function query(CostingReportRequest $request): GetProductionVarianceAnalysisReportQuery
    {
        $data = $request->validated();

        return new GetProductionVarianceAnalysisReportQuery(
            from: $data['from'] ?? null,
            to: $data['to'] ?? null,
            departmentCode: $data['department_code'] ?? null,
            workCenterId: $data['work_center_id'] ?? null,
            itemId: $data['item_id'] ?? null,
            category: $data['category'] ?? null,
            standard: ValuationStandard::tryFrom((string) ($data['standard'] ?? '')) ?? ValuationStandard::ItalianOic13Tuir,
            fiscalYear: isset($data['fiscal_year']) ? (int) $data['fiscal_year'] : null,
        );
    }
}
