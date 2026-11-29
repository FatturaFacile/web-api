<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SolarOm\Application\Handlers\CampaignHandler;
use Modules\SolarOm\Application\Services\SoilingStatusService;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\ActionRequest;
use Modules\SolarOm\Http\Requests\ExecuteCampaignRequest;
use Modules\SolarOm\Http\Requests\ScheduleCampaignRequest;
use Modules\SolarOm\Http\Resources\CampaignResource;
use Modules\SolarOm\Models\Campaign;
use OpenApi\Attributes as OA;

/**
 * Module washing (soiling optimisation) and vegetation mowing: the economic break-even, the planner, the execution log and the
 * certification of the yield recovery.
 */
final class CampaignController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    public function __construct(
        private readonly CampaignHandler $campaigns,
        private readonly SoilingStatusService $soiling,
    ) {}

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/soiling', operationId: 'solarOmSoiling', summary: 'Soiling curve and washing break-even of a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Soiling')])]
    public function soiling(string $id): JsonResponse
    {
        $this->authorizeRead();
        $status = $this->soiling->status($this->plant($id), CarbonImmutable::today());

        return $this->successResponse(['since' => $status['since'], 'last_washing' => $status['last_washing']] + $status['analysis']);
    }

    #[OA\Get(path: '/api/v1/solar-om/campaigns', operationId: 'solarOmCampaigns', summary: 'Washing and mowing campaigns', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], responses: [new OA\Response(response: 200, description: 'Campaigns')])]
    public function index(Request $request): JsonResponse
    {
        $this->authorizeRead();
        $query = Campaign::query()->with('plant')->orderByDesc('created_at');

        foreach (['plant_id', 'status', 'campaign_type'] as $filter) {
            if ($request->query($filter) !== null) {
                $query->where($filter, (string) $request->query($filter));
            }
        }

        return $this->successResponse(CampaignResource::collection($query->limit(500)->get()));
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/campaigns', operationId: 'solarOmCampaignsCreate', summary: 'Schedule a washing or mowing campaign', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Scheduled')])]
    public function store(ScheduleCampaignRequest $request, string $id): JsonResponse
    {
        return $this->successResponse(new CampaignResource($this->campaigns->schedule($id, $request->validated(), $this->userId($request))), $this->message('saved'), 201);
    }

    #[OA\Post(path: '/api/v1/solar-om/campaigns/{campaignId}/plan', operationId: 'solarOmCampaignsPlan', summary: 'Confirm a proposal into the calendar', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'campaignId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Planned')])]
    public function plan(ScheduleCampaignRequest $request, string $campaignId): JsonResponse
    {
        $campaign = $this->campaigns->plan($campaignId, (string) $request->validated('scheduled_date'), $request->validated('cleaning_method'), $this->userId($request));

        return $this->successResponse(new CampaignResource($campaign->refresh()), $this->message('saved'));
    }

    #[OA\Post(path: '/api/v1/solar-om/campaigns/{campaignId}/execute', operationId: 'solarOmCampaignsExecute', summary: 'Log the execution of a campaign', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'campaignId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Executed')])]
    public function execute(ExecuteCampaignRequest $request, string $campaignId): JsonResponse
    {
        return $this->successResponse(new CampaignResource($this->campaigns->execute($campaignId, $request->validated(), $this->userId($request))->refresh()), $this->message('campaign_executed'));
    }

    #[OA\Post(path: '/api/v1/solar-om/campaigns/{campaignId}/certify', operationId: 'solarOmCampaignsCertify', summary: 'Certify the yield recovery of a washing', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'campaignId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Certified')])]
    public function certify(ActionRequest $request, string $campaignId): JsonResponse
    {
        return $this->successResponse(new CampaignResource($this->campaigns->certify($campaignId, $this->userId($request))->refresh()), $this->message('campaign_certified'));
    }
}
