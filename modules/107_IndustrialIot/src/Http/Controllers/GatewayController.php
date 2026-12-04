<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialIot\Application\Actions\DispatchRecipeAndPartProgramToMachineAction;
use Modules\IndustrialIot\Application\Services\GatewayService;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Http\Controllers\Concerns\InteractsWithIot;
use Modules\IndustrialIot\Http\Requests\DispatchRecipeRequest;
use Modules\IndustrialIot\Http\Requests\GatewayRequest;
use Modules\IndustrialIot\Http\Requests\ValidateMappingsRequest;
use Modules\IndustrialIot\Http\Resources\DispatchResource;
use Modules\IndustrialIot\Http\Resources\GatewayResource;
use Modules\IndustrialIot\Http\Resources\UplinkSampleResource;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Machine gateways: CRUD, connection test, node mapping validation, the bidirectional log and the recipe / part program downlink.
 */
final class GatewayController extends Controller
{
    use ApiResponse;
    use InteractsWithIot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/iot/gateways', operationId: 'iotGatewaysIndex', summary: 'Machine gateways (CNC / PLC connections)', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Gateways')])]
    public function index(Request $request, GatewayService $service): JsonResponse
    {
        Gate::authorize('viewAny', IoTGateway::class);

        $search = $request->query('search');
        $protocol = $request->query('protocol_type');

        return $this->paged($service->paginate(is_string($search) ? $search : null, is_string($protocol) ? $protocol : null, $this->perPage()), GatewayResource::class);
    }

    #[OA\Post(path: '/api/v1/iot/gateways', operationId: 'iotGatewaysStore', summary: 'Create a machine gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 201, description: 'Gateway')])]
    public function store(GatewayRequest $request, GatewayService $service): JsonResponse
    {
        Gate::authorize('create', IoTGateway::class);

        return $this->successResponse(new GatewayResource($service->create($request->validated())), $this->message('gateway_saved'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/iot/gateways/{id}', operationId: 'iotGatewaysShow', summary: 'A machine gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Gateway')])]
    public function show(string $id, GatewayService $service): JsonResponse
    {
        $gateway = $service->find($id);
        Gate::authorize('view', $gateway);

        return $this->successResponse(new GatewayResource($gateway), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/iot/gateways/{id}', operationId: 'iotGatewaysUpdate', summary: 'Change a machine gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Gateway')])]
    public function update(string $id, GatewayRequest $request, GatewayService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new GatewayResource($service->update($id, $request->validated())), $this->message('gateway_saved'));
    }

    #[OA\Delete(path: '/api/v1/iot/gateways/{id}', operationId: 'iotGatewaysDestroy', summary: 'Delete a machine gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, GatewayService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('gateway_deleted'));
    }

    #[OA\Post(path: '/api/v1/iot/gateways/{id}/test-connection', operationId: 'iotGatewaysTestConnection', summary: 'Diagnose the connection settings and the heartbeat of a gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Diagnosis')])]
    public function testConnection(string $id, GatewayService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($service->testConnection($id), $this->message('connection_tested'));
    }

    #[OA\Post(path: '/api/v1/iot/gateways/validate-mappings', operationId: 'iotGatewaysValidateMappings', summary: 'Validate a node mapping against the addressing of a protocol', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Validation')])]
    public function validateMappings(ValidateMappingsRequest $request, GatewayService $service): JsonResponse
    {
        Gate::authorize('viewAny', IoTGateway::class);

        /** @var array<string, mixed> $mappings */
        $mappings = $request->validated('node_mappings');

        return $this->successResponse($service->validateMappings(ProtocolType::from((string) $request->validated('protocol_type')), $mappings), $this->message('mappings_validated'));
    }

    #[OA\Get(path: '/api/v1/iot/gateways/{id}/logs', operationId: 'iotGatewaysLogs', summary: 'Recent downlink commands and uplink samples of a gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Logs')])]
    public function logs(string $id, GatewayService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));
        $logs = $service->logs($id);

        return $this->successResponse([
            'downlinks' => DispatchResource::collection($logs['downlinks']),
            'uplinks' => UplinkSampleResource::collection($logs['uplinks']),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/iot/gateways/{id}/dispatches', operationId: 'iotGatewaysDispatches', summary: 'Downlink dispatches of a gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Dispatches')])]
    public function dispatches(string $id, GatewayService $service): JsonResponse
    {
        $gateway = $service->find($id);
        Gate::authorize('view', $gateway);

        return $this->paged(MachineDownlinkDispatch::query()->where('gateway_id', $gateway->id)->orderByDesc('dispatched_at')->paginate($this->perPage()), DispatchResource::class);
    }

    #[OA\Post(path: '/api/v1/iot/gateways/{gateway}/dispatch-recipe', operationId: 'iotGatewaysDispatchRecipe', summary: 'Send a part program / recipe of a work order phase to the machine', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 201, description: 'Dispatch')])]
    public function dispatchRecipe(string $gateway, DispatchRecipeRequest $request, GatewayService $service, DispatchRecipeAndPartProgramToMachineAction $action): JsonResponse
    {
        $model = $service->find($gateway);
        Gate::authorize('update', $model);

        $dispatch = $action->execute(
            $model,
            (string) $request->validated('work_order_id'),
            $request->validated('work_order_phase_id'),
            (string) $request->validated('part_program_code'),
            (float) $request->validated('target_quantity'),
            (array) ($request->validated('recipe_parameters') ?? []),
            $this->userId(),
        );

        return $this->successResponse(new DispatchResource($dispatch), $this->message('recipe_dispatched'), Response::HTTP_CREATED);
    }
}
