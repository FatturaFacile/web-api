<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Actions\BatchScheduleSeasonalCampaignAction;
use Modules\PoolWellness\Application\Commands\BatchScheduleCampaignCommand;
use Modules\PoolWellness\Application\Queries\VisitQueries;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Http\Requests\CampaignRequest;
use Modules\PoolWellness\Http\Resources\VisitResource;
use Modules\PoolWellness\Models\ServiceVisit;
use OpenApi\Attributes as OA;

/**
 * Mass scheduling of spring openings, autumn winterizing closures and the weekly geographic rounds.
 */
final class CampaignController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/campaigns/preview', operationId: 'poolWellnessCampaignsPreview', summary: 'Preview the visits a campaign would create and the installations it skips', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(CampaignRequest $request, BatchScheduleSeasonalCampaignAction $action): JsonResponse
    {
        Gate::authorize('viewAny', ServiceVisit::class);

        return $this->successResponse($action->preview($this->command($request)), $this->message('campaign_previewed'));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/campaigns', operationId: 'poolWellnessCampaignsStore', summary: 'Batch-schedule a campaign across the installations of a window', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Campaign created')])]
    public function store(CampaignRequest $request, BatchScheduleSeasonalCampaignAction $action): JsonResponse
    {
        Gate::authorize('create', ServiceVisit::class);

        return $this->createdResponse($action->execute($this->command($request)), $this->message('campaign_created'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/routes/weekly', operationId: 'poolWellnessRoutesWeekly', summary: 'Visits of a week grouped by geographic zone', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Weekly route')])]
    public function weekly(Request $request, VisitQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ServiceVisit::class);
        $week = $request->query('week_start');
        $route = $queries->weeklyRoute(is_string($week) && strtotime($week) !== false ? $week : now()->toDateString(), is_string($request->query('technician_id')) ? $request->query('technician_id') : null);
        $names = $queries->technicians($route['zones'] === [] ? [] : array_merge(...array_map(static fn (array $zone): array => $zone['visits']->all(), $route['zones'])));
        $route['zones'] = array_map(static fn (array $zone): array => [
            'zone' => $zone['zone'],
            'planned' => $zone['planned'],
            'completed' => $zone['completed'],
            'visits' => $zone['visits']->map(static fn (ServiceVisit $visit): array => (new VisitResource($visit, $names))->resolve())->all(),
        ], $route['zones']);

        return $this->successResponse($route, $this->message('loaded'));
    }

    private function command(CampaignRequest $request): BatchScheduleCampaignCommand
    {
        $data = $request->validated();

        return new BatchScheduleCampaignCommand(
            (string) $data['campaign_type'],
            (string) $data['from'],
            (string) $data['to'],
            array_values((array) ($data['zones'] ?? [])),
            array_values((array) ($data['postal_codes'] ?? [])),
            array_values((array) ($data['technician_ids'] ?? [])),
            $data['crew_label'] ?? null,
            array_values((array) ($data['contract_tiers'] ?? [])),
            $data['assign_technician_id'] ?? null,
            $data['assign_crew_label'] ?? null,
        );
    }
}
