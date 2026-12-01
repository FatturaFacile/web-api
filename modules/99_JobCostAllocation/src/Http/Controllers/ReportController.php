<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\JobCostAllocation\Application\Queries\ExportYearEndWipValuationQuery;
use Modules\JobCostAllocation\Application\Queries\GetThreeLevelJobIncomeStatementQuery;
use Modules\JobCostAllocation\Application\Queries\JobCostReadModel;
use Modules\JobCostAllocation\Http\Requests\ReportFilterRequest;
use Modules\JobCostAllocation\Models\JobFullCostSnapshot;
use OpenApi\Attributes as OA;

/**
 * Three level job income statement, year-end WIP valuation export and the lookups of the screens.
 */
final class ReportController extends Controller
{
    use ApiResponse;
    use InteractsWithJobCostAllocation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/job-cost-allocation/reports/three-level-margins', operationId: 'jobCostReportThreeLevelMargins', summary: 'Three level job income statement, standard against actual', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function threeLevelMargins(ReportFilterRequest $request, GetThreeLevelJobIncomeStatementQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', JobFullCostSnapshot::class);

        return $this->successResponse($query->execute($request->validated()), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/reports/wip-valuation', operationId: 'jobCostReportWipValuation', summary: 'Year-end work in progress valuation (OIC 23 / Swiss GAAP FER 22), json, csv or xlsx', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Valuation')])]
    public function wipValuation(ReportFilterRequest $request, ExportYearEndWipValuationQuery $query): JsonResponse|Response
    {
        Gate::authorize('viewAny', JobFullCostSnapshot::class);

        $year = (int) ($request->validated('year') ?? now()->year);
        $format = (string) ($request->validated('format') ?? 'json');

        if ($format === 'json' && ! $request->boolean('download')) {
            return $this->successResponse($query->execute($year), $this->message('loaded'));
        }

        $file = $query->file($year, $format, $request->user()?->locale);

        return response($file['content'], 200, ['Content-Type' => $file['mime'], 'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"']);
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/lookups', operationId: 'jobCostLookups', summary: 'Cost centers, allocation keys and cost tiers for the configurator', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Lookups')])]
    public function lookups(JobCostReadModel $read): JsonResponse
    {
        Gate::authorize('viewAny', JobFullCostSnapshot::class);

        return $this->successResponse($read->lookups(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/jobs', operationId: 'jobCostActiveJobs', summary: 'Job orders that take part in the allocation of a period', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Jobs')])]
    public function jobs(Request $request, JobCostReadModel $read): JsonResponse
    {
        Gate::authorize('viewAny', JobFullCostSnapshot::class);

        $year = max(2000, min(2100, (int) $request->query('year', (string) now()->year)));
        $month = max(1, min(12, (int) $request->query('month', (string) now()->month)));

        return $this->successResponse($read->jobs($year, $month), $this->message('loaded'));
    }
}
