<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\MultiBranch\Application\Handlers\GetBranchProfitAndLossHandler;
use Modules\MultiBranch\Application\Queries\GetBranchProfitAndLossQuery;
use Modules\MultiBranch\Http\Controllers\Concerns\InteractsWithMultiBranch;
use Modules\MultiBranch\Http\Requests\ProfitAndLossRequest;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use OpenApi\Attributes as OA;

/**
 * Branch reports.
 */
final class ReportController extends Controller
{
    use ApiResponse;
    use InteractsWithMultiBranch;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/multi-branch/reports/branch-profit-and-loss', operationId: 'multiBranchProfitAndLoss', summary: 'Profit and loss by branch with the consolidated total', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Profit and loss')])]
    public function profitAndLoss(ProfitAndLossRequest $request, GetBranchProfitAndLossHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', CompanyBranchLocation::class);
        $data = $request->validated();

        return $this->successResponse($handler->handle(new GetBranchProfitAndLossQuery($data['from'], $data['to'], $data['branch_ids'] ?? null)), $this->message('loaded'));
    }
}
