<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Vlm;

use App\Http\Controllers\Controller;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\Wms\Http\Requests\Vlm\VlmCallbackRequest;
use Modules\Wms\Http\Resources\Vlm\VlmRequestResource;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Services\VlmRequestService;
use OpenApi\Attributes as OA;

/**
 * Public callback of a lift gateway: it reports that a request is in progress, completed, failed or cancelled. The caller is
 * identified by the HMAC signature of the body, made with the callback secret of the device.
 */
final class VlmCallbackController extends Controller
{
    public function __construct(
        private readonly VlmRequestService $service,
        private readonly TenantContext $tenantContext,
    ) {}

    #[OA\Post(path: '/api/v1/wms/vlm/callbacks/{deviceId}', operationId: 'receiveWmsVlmCallback', description: 'Public endpoint called by the gateway of a lift. The body is {correlation_id, status: in_progress|completed|failed|cancelled, quantity?, error?} and must carry X-VLM-Signature: sha256=<hex HMAC-SHA256 of the raw body with the callback secret of the device>. A request already closed is returned unchanged.', summary: 'Receive the callback of a lift gateway', tags: ['WMS'], parameters: [new OA\Parameter(name: 'deviceId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), responses: [
        new OA\Response(response: 200, description: 'Request updated', content: new OA\JsonContent(type: 'object')),
        new OA\Response(response: 401, description: 'Invalid signature', content: new OA\JsonContent(type: 'object')),
        new OA\Response(response: 404, description: 'Unknown request', content: new OA\JsonContent(type: 'object')),
        new OA\Response(response: 422, description: 'Invalid payload', content: new OA\JsonContent(type: 'object')),
    ])]
    public function receive(VlmCallbackRequest $request, string $deviceId): JsonResponse
    {
        $device = $request->device();
        $tenant = $device === null ? null : Tenant::query()->find($device->tenant_id);
        abort_if($device === null || ! $tenant instanceof Tenant, 404);

        /** @var WmsVlmRequest $record */
        $record = $this->tenantContext->runWithTenant($tenant, fn (): WmsVlmRequest => $this->service->handleCallback($device, $request->validated()));

        return (new VlmRequestResource($record))->response();
    }
}
