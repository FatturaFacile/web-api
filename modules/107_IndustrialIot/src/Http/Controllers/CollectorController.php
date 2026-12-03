<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialIot\Application\Actions\IngestMachineTelemetryAndAutoDeclareProgressAction;
use Modules\IndustrialIot\Application\Services\DownlinkOutbox;
use Modules\IndustrialIot\Application\Services\GatewayService;
use Modules\IndustrialIot\Http\Controllers\Concerns\InteractsWithIot;
use Modules\IndustrialIot\Http\Requests\CollectorRequest;
use Modules\IndustrialIot\Http\Resources\CollectorCommandResource;
use Modules\IndustrialIot\Http\Resources\DispatchResource;
use Modules\IndustrialIot\Models\IoTGateway;
use OpenApi\Attributes as OA;

/**
 * Edge collector endpoints: plant gateways behind NAT or a firewall call out to report their heartbeat, poll the queued downlink commands and
 * acknowledge them.
 */
final class CollectorController extends Controller
{
    use ApiResponse;
    use InteractsWithIot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/iot/collector/heartbeat', operationId: 'iotCollectorHeartbeat', summary: 'Heartbeat of an edge collector for a gateway', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Heartbeat recorded')])]
    public function heartbeat(CollectorRequest $request, GatewayService $gateways, IngestMachineTelemetryAndAutoDeclareProgressAction $action): JsonResponse
    {
        Gate::authorize('create', IoTGateway::class);
        $gateway = $action->heartbeat($gateways->resolve($request->validated('gateway_id'), $request->validated('gateway_code')));

        return $this->successResponse(['gateway_id' => $gateway->id, 'heartbeat_status' => $gateway->heartbeat_status->value, 'last_heartbeat_at' => $gateway->last_heartbeat_at?->toIso8601String()], $this->message('heartbeat_recorded'));
    }

    #[OA\Get(path: '/api/v1/iot/collector/pending-downlinks', operationId: 'iotCollectorPendingDownlinks', summary: 'Queued downlink commands waiting for the edge collector', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Commands')])]
    public function pending(Request $request, DownlinkOutbox $outbox): JsonResponse
    {
        Gate::authorize('create', IoTGateway::class);
        $gatewayId = $request->query('gateway_id');

        return $this->successResponse(CollectorCommandResource::collection($outbox->pending(is_string($gatewayId) ? $gatewayId : null, (int) $request->query('limit', 50))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/iot/collector/downlinks/{id}/ack', operationId: 'iotCollectorAckDownlink', summary: 'Acknowledge (or fail) a downlink command written to the machine', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Dispatch')])]
    public function acknowledge(string $id, CollectorRequest $request, DownlinkOutbox $outbox): JsonResponse
    {
        Gate::authorize('create', IoTGateway::class);
        $ack = $request->validated('machine_ack_payload');
        $dispatch = $outbox->acknowledge($id, (bool) ($request->validated('success') ?? true), is_array($ack) ? $ack : null);

        return $this->successResponse(new DispatchResource($dispatch), $this->message('downlink_acknowledged'));
    }
}
