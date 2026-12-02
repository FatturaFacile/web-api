<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\JsonResponse;
use Modules\MasterProductionSchedule\Application\Commands\DeleteMpsItemScheduleCommand;
use Modules\MasterProductionSchedule\Application\Commands\FreezeAndReleaseMpsToMrpCommand;
use Modules\MasterProductionSchedule\Application\Commands\ImportDemandForecastIntoMpsCommand;
use Modules\MasterProductionSchedule\Application\Commands\RecalculateMpsNettingAndPabCommand;
use Modules\MasterProductionSchedule\Application\Commands\SaveMpsItemScheduleCommand;
use Modules\MasterProductionSchedule\Application\Commands\SaveMpsPlanningHorizonCommand;
use Modules\MasterProductionSchedule\Application\Commands\UpdateMpsBucketCellCommand;
use Modules\MasterProductionSchedule\Application\Handlers\DeleteMpsItemScheduleHandler;
use Modules\MasterProductionSchedule\Application\Handlers\FreezeAndReleaseMpsToMrpHandler;
use Modules\MasterProductionSchedule\Application\Handlers\GetMpsHorizonListHandler;
use Modules\MasterProductionSchedule\Application\Handlers\GetMpsMatrixGridHandler;
use Modules\MasterProductionSchedule\Application\Handlers\GetMpsRccpCapacitySummaryHandler;
use Modules\MasterProductionSchedule\Application\Handlers\GetMpsReleaseValidationHandler;
use Modules\MasterProductionSchedule\Application\Handlers\ImportDemandForecastIntoMpsHandler;
use Modules\MasterProductionSchedule\Application\Handlers\RecalculateMpsNettingAndPabHandler;
use Modules\MasterProductionSchedule\Application\Handlers\SaveMpsItemScheduleHandler;
use Modules\MasterProductionSchedule\Application\Handlers\SaveMpsPlanningHorizonHandler;
use Modules\MasterProductionSchedule\Application\Handlers\UpdateMpsBucketCellHandler;
use Modules\MasterProductionSchedule\Application\Queries\GetMpsHorizonListQuery;
use Modules\MasterProductionSchedule\Application\Queries\GetMpsMatrixGridQuery;
use Modules\MasterProductionSchedule\Application\Queries\GetMpsRccpCapacitySummaryQuery;
use Modules\MasterProductionSchedule\Application\Queries\GetMpsReleaseValidationQuery;
use Modules\MasterProductionSchedule\Domain\Enums\BucketGranularity;
use Modules\MasterProductionSchedule\Domain\Enums\ForecastSource;
use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\Enums\MpsCellField;
use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsNotFoundException;
use Modules\MasterProductionSchedule\Domain\Exceptions\TimeFenceViolationException;
use Modules\MasterProductionSchedule\Presentation\Http\Requests\ImportMpsDemandRequest;
use Modules\MasterProductionSchedule\Presentation\Http\Requests\MpsMatrixRequest;
use Modules\MasterProductionSchedule\Presentation\Http\Requests\ReleaseMpsRequest;
use Modules\MasterProductionSchedule\Presentation\Http\Requests\SaveMpsHorizonRequest;
use Modules\MasterProductionSchedule\Presentation\Http\Requests\SaveMpsItemScheduleRequest;
use Modules\MasterProductionSchedule\Presentation\Http\Requests\UpdateMpsCellRequest;
use Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsBucketResource;
use Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsHorizonResource;
use Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsItemScheduleResource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Master Production Schedule (Mod 062): horizons, item schedules, the matrix, the import, the recalculation, the inline cell
 * edits under the time fences, the RCCP summary and the release to MRP. The controller only turns requests into commands and
 * queries and results into resources; the rules live in the handlers and the domain services.
 */
final class MpsController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly TenantContext $tenantContext) {}

    #[OA\Get(path: '/api/v1/mps/horizons', operationId: 'listMpsHorizons', summary: 'List the MPS planning horizons', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'The horizons with their item counts')])]
    public function horizons(GetMpsHorizonListHandler $handler): JsonResponse
    {
        $list = $handler->handle(new GetMpsHorizonListQuery($this->tenantId(), (bool) request()->boolean('active_only')));

        return $this->successResponse(MpsHorizonResource::collection($list)->resolve());
    }

    #[OA\Post(path: '/api/v1/mps/horizons', operationId: 'createMpsHorizon', summary: 'Create an MPS planning horizon', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 201, description: 'The horizon')])]
    public function storeHorizon(SaveMpsHorizonRequest $request, SaveMpsPlanningHorizonHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->createdResponse((new MpsHorizonResource($handler->handle($this->horizonCommand($request, null))))->resolve()));
    }

    #[OA\Put(path: '/api/v1/mps/horizons/{id}', operationId: 'updateMpsHorizon', summary: 'Update an MPS planning horizon', description: 'Changing the window, granularity, anchor or fences re-cuts the buckets and recalculates the plan.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'The horizon')])]
    public function updateHorizon(string $id, SaveMpsHorizonRequest $request, SaveMpsPlanningHorizonHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse((new MpsHorizonResource($handler->handle($this->horizonCommand($request, $id))))->resolve()));
    }

    #[OA\Get(path: '/api/v1/mps/horizons/{id}/matrix', operationId: 'getMpsMatrix', summary: 'The MPS matrix of a horizon', description: 'Bucket columns with time fence zones and working days, rows per item with forecast, firm orders, net demand, suggested and confirmed receipts, PAB and ATP, and the RCCP series.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'The matrix')])]
    public function matrix(string $id, MpsMatrixRequest $request, GetMpsMatrixGridHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->handle(new GetMpsMatrixGridQuery(
            $this->tenantId(), $id, $request->filled('warehouse_id') ? (string) $request->input('warehouse_id') : null, $request->filled('search') ? (string) $request->input('search') : null,
        ))));
    }

    #[OA\Get(path: '/api/v1/mps/horizons/{id}/rccp', operationId: 'getMpsRccpSummary', summary: 'Rough-cut capacity load of a horizon', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'Load per work centre and bucket')])]
    public function rccp(string $id, GetMpsRccpCapacitySummaryHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->handle(new GetMpsRccpCapacitySummaryQuery($this->tenantId(), $id))));
    }

    #[OA\Get(path: '/api/v1/mps/horizons/{id}/release-validation', operationId: 'getMpsReleaseValidation', summary: 'Pre-release validation of the plan', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'Blocking findings, negative PAB and RCCP overloads')])]
    public function releaseValidation(string $id, ReleaseMpsRequest $request, GetMpsReleaseValidationHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->handle(new GetMpsReleaseValidationQuery($this->tenantId(), $id, $this->scheduleIds($request)))));
    }

    #[OA\Post(path: '/api/v1/mps/horizons/{id}/import', operationId: 'importMpsDemand', summary: 'Import forecasts and firm orders into the MPS', description: 'Forecast from Mod 094 (or the Mod 035 sales quotas where it is missing), confirmed sales orders from Mod 037; frozen buckets only get their firm orders.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'Import and recalculation summary')])]
    public function import(string $id, ImportMpsDemandRequest $request, ImportDemandForecastIntoMpsHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->handle(new ImportDemandForecastIntoMpsCommand(
            $this->tenantId(), $id, ForecastSource::from((string) $request->input('source', ForecastSource::Auto->value)), $request->boolean('sync_on_hand', true), $request->boolean('recalculate', true),
        ))));
    }

    #[OA\Post(path: '/api/v1/mps/horizons/{id}/recalculate', operationId: 'recalculateMps', summary: 'Recalculate netting, PAB, ATP and RCCP', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'Recalculation summary')])]
    public function recalculate(string $id, RecalculateMpsNettingAndPabHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->handle(new RecalculateMpsNettingAndPabCommand($this->tenantId(), $id))));
    }

    #[OA\Post(path: '/api/v1/mps/horizons/{id}/release', operationId: 'releaseMpsToMrp', summary: 'Freeze and release the MPS to MRP I & II', description: 'Validates the plan, freezes the buckets with a confirmed receipt and writes them as independent demand for Mod 063.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'The released buckets and the validation')])]
    public function release(string $id, ReleaseMpsRequest $request, FreezeAndReleaseMpsToMrpHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->handle(new FreezeAndReleaseMpsToMrpCommand(
            $this->tenantId(), $id, $this->scheduleIds($request), $request->boolean('acknowledge_warnings'), $this->userId(),
        ))));
    }

    #[OA\Post(path: '/api/v1/mps/horizons/{id}/schedules', operationId: 'createMpsItemSchedule', summary: 'Add an item to an MPS horizon', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 201, description: 'The item schedule')])]
    public function storeSchedule(string $id, SaveMpsItemScheduleRequest $request, SaveMpsItemScheduleHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->createdResponse((new MpsItemScheduleResource($handler->handle($this->scheduleCommand($request, $id, null))))->resolve()));
    }

    #[OA\Put(path: '/api/v1/mps/schedules/{id}', operationId: 'updateMpsItemSchedule', summary: 'Change the lot sizing and stock parameters of an item', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'The item schedule')])]
    public function updateSchedule(string $id, SaveMpsItemScheduleRequest $request, SaveMpsItemScheduleHandler $handler): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse((new MpsItemScheduleResource($handler->handle($this->scheduleCommand($request, null, $id))))->resolve()));
    }

    #[OA\Delete(path: '/api/v1/mps/schedules/{id}', operationId: 'deleteMpsItemSchedule', summary: 'Remove an item from an MPS horizon', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroySchedule(string $id, DeleteMpsItemScheduleHandler $handler): JsonResponse
    {
        return $this->guarded(function () use ($id, $handler): JsonResponse {
            $handler->handle(new DeleteMpsItemScheduleCommand($this->tenantId(), $id));

            return $this->successResponse(null, 'Item schedule removed');
        });
    }

    #[OA\Patch(path: '/api/v1/mps/buckets/{id}', operationId: 'updateMpsBucketCell', summary: 'Edit a cell of the MPS matrix', description: 'Confirmed receipt, forecast or manual lock. Frozen buckets are refused (use the override endpoint); slushy buckets return a capacity and material warning.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'The bucket with the warnings and the recalculation summary')])]
    public function updateCell(string $id, UpdateMpsCellRequest $request, UpdateMpsBucketCellHandler $handler): JsonResponse
    {
        return $this->editCell($id, $request, $handler, false);
    }

    #[OA\Patch(path: '/api/v1/mps/buckets/{id}/override', operationId: 'overrideMpsBucketCell', summary: 'Management override of a cell inside the frozen zone', description: 'Requires an audit note; the edit is logged and the plan recalculated.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MPS'], responses: [new OA\Response(response: 200, description: 'The bucket with the warnings and the recalculation summary')])]
    public function overrideCell(string $id, UpdateMpsCellRequest $request, UpdateMpsBucketCellHandler $handler): JsonResponse
    {
        return $this->editCell($id, $request, $handler, true);
    }

    private function editCell(string $id, UpdateMpsCellRequest $request, UpdateMpsBucketCellHandler $handler, bool $override): JsonResponse
    {
        return $this->guarded(function () use ($id, $request, $handler, $override): JsonResponse {
            $result = $handler->handle(new UpdateMpsBucketCellCommand(
                $this->tenantId(), $id, MpsCellField::from((string) $request->input('field')),
                $request->filled('value') ? (float) $request->input('value') : null,
                $request->boolean('locked'), $override, $request->filled('note') ? (string) $request->input('note') : null, $this->userId(),
            ));

            return $this->successResponse(['bucket' => (new MpsBucketResource($result['bucket']))->resolve(), 'warnings' => $result['warnings'], 'summary' => $result['summary']]);
        });
    }

    private function horizonCommand(SaveMpsHorizonRequest $request, ?string $id): SaveMpsPlanningHorizonCommand
    {
        return new SaveMpsPlanningHorizonCommand(
            $this->tenantId(), $id, (string) $request->input('code'), (string) $request->input('name'), $request->boolean('is_active', true),
            (string) $request->input('horizon_start'), $request->filled('horizon_end') ? (string) $request->input('horizon_end') : null, (string) $request->input('anchor_date'),
            BucketGranularity::from((string) $request->input('bucket_granularity')),
            (int) $request->input('frozen_time_fence_days'), (int) $request->input('slushy_time_fence_days'), (int) $request->input('liquid_time_fence_days'),
            NetDemandConsumptionRule::from((string) $request->input('net_demand_consumption_rule')),
            (int) $request->input('consumption_backward_buckets', 1), (int) $request->input('consumption_forward_buckets', 1),
            $request->filled('working_calendar_id') ? (string) $request->input('working_calendar_id') : null,
        );
    }

    private function scheduleCommand(SaveMpsItemScheduleRequest $request, ?string $horizonId, ?string $id): SaveMpsItemScheduleCommand
    {
        return new SaveMpsItemScheduleCommand(
            $this->tenantId(), $horizonId, $id, (string) $request->input('mfg_item_id'), $request->filled('warehouse_id') ? (string) $request->input('warehouse_id') : null,
            LotSizingPolicy::from((string) $request->input('lot_sizing_policy')),
            (float) $request->input('fixed_order_qty', 0), (float) $request->input('eoq_qty', 0), (int) $request->input('period_order_buckets', 1),
            (float) $request->input('minimum_order_qty', 0), (float) $request->input('order_multiple_qty', 0), (int) $request->input('lead_time_days', 0),
            (float) $request->input('safety_stock_qty', 0), $request->filled('initial_on_hand_qty') ? (float) $request->input('initial_on_hand_qty') : null,
            null, (float) $request->input('sales_quota_share_pct', 0),
        );
    }

    /**
     * @return list<string>
     */
    private function scheduleIds(ReleaseMpsRequest $request): array
    {
        return array_values(array_map('strval', (array) $request->input('schedule_ids', [])));
    }

    private function tenantId(): string
    {
        return (string) $this->tenantContext->getTenantId();
    }

    private function userId(): ?string
    {
        $user = auth()->user();

        return $user instanceof User ? (string) $user->getKey() : null;
    }

    /**
     * Maps the module's exceptions to RFC 7807 problem details.
     */
    private function guarded(Closure $action): JsonResponse
    {
        try {
            return $action();
        } catch (MpsNotFoundException $exception) {
            return $this->problemDetailsResponse('Not Found', $exception->getMessage(), Response::HTTP_NOT_FOUND);
        } catch (TimeFenceViolationException $exception) {
            return $this->problemDetailsResponse('Time Fence Violation', $exception->getMessage(), Response::HTTP_UNPROCESSABLE_ENTITY);
        } catch (MpsException $exception) {
            return $this->problemDetailsResponse('MPS Rule Violation', $exception->getMessage(), Response::HTTP_UNPROCESSABLE_ENTITY);
        }
    }
}
