<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Commands\TriggerSeasonalTireAndInspectionCampaignCommand;
use Modules\WorkshopTireShop\Application\Handlers\TriggerSeasonalTireAndInspectionCampaignHandler;
use Modules\WorkshopTireShop\Application\Services\CampaignSettingsService;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\RunCampaignRequest;
use Modules\WorkshopTireShop\Http\Requests\SaveCampaignSettingsRequest;
use Modules\WorkshopTireShop\Http\Resources\CampaignResource;
use Modules\WorkshopTireShop\Models\CampaignDispatch;
use Modules\WorkshopTireShop\Models\CampaignRun;
use Modules\WorkshopTireShop\Models\CampaignSetting;
use OpenApi\Attributes as OA;

/**
 * Seasonal tire and inspection campaigns: settings, manual runs, run history and dispatches.
 */
final class CampaignController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/campaigns/settings', operationId: 'workshopTireShopCampaignSettings', summary: 'Campaign settings of the company (saved row over the defaults)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Settings')])]
    public function settings(CampaignSettingsService $service): JsonResponse
    {
        Gate::authorize('viewAny', CampaignSetting::class);

        return $this->successResponse($service->effective(), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/workshop-tire-shop/campaigns/settings', operationId: 'workshopTireShopCampaignSettingsUpdate', summary: 'Save the campaign settings', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Settings')])]
    public function updateSettings(SaveCampaignSettingsRequest $request, CampaignSettingsService $service): JsonResponse
    {
        Gate::authorize('create', CampaignSetting::class);

        return $this->successResponse($service->update($request->validated()), $this->message('settings_saved'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/campaigns/runs', operationId: 'workshopTireShopCampaignRuns', summary: 'Campaign runs, newest first', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Runs')])]
    public function runs(): JsonResponse
    {
        Gate::authorize('viewAny', CampaignRun::class);

        return $this->paged(CampaignRun::query()->orderByDesc('started_at')->paginate($this->perPage()), CampaignResource::class);
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/campaigns/run', operationId: 'workshopTireShopCampaignRun', summary: 'Run the campaign now (optionally dry run and as of another day)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Run result')])]
    public function run(RunCampaignRequest $request, TriggerSeasonalTireAndInspectionCampaignHandler $handler): JsonResponse
    {
        Gate::authorize('create', CampaignRun::class);
        $data = $request->validated();

        $result = $handler->handle(new TriggerSeasonalTireAndInspectionCampaignCommand(
            'manual',
            (bool) ($data['dry_run'] ?? false),
            isset($data['date']) ? CarbonImmutable::parse((string) $data['date']) : null,
            $this->userId(),
        ));

        return $this->successResponse([
            'run' => $result['run'] === null ? null : new CampaignResource($result['run']),
            'candidates' => $result['candidates'],
            'counts' => $result['counts'],
        ], $this->message('campaign_run'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/campaigns/runs/{id}/dispatches', operationId: 'workshopTireShopCampaignDispatches', summary: 'The reminders of a campaign run', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Dispatches')])]
    public function dispatches(string $id): JsonResponse
    {
        Gate::authorize('view', CampaignRun::query()->findOrFail($id));

        return $this->paged(CampaignDispatch::query()->where('campaign_run_id', $id)->orderBy('created_at')->paginate($this->perPage()), CampaignResource::class);
    }
}
