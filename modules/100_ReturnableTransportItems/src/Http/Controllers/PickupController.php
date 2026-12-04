<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ReturnableTransportItems\Application\Services\PickupRequestService;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Http\Controllers\Concerns\InteractsWithRti;
use Modules\ReturnableTransportItems\Http\Requests\CreatePickupRequest;
use Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest;
use Modules\ReturnableTransportItems\Http\Requests\SchedulePickupRequest;
use Modules\ReturnableTransportItems\Http\Resources\PickupResource;
use Modules\ReturnableTransportItems\Models\RtiPickupRequest;
use OpenApi\Attributes as OA;

/**
 * Queue of the empty pickup requests that logistics works from (requests from the customer portal or entered by the office).
 */
final class PickupController extends Controller
{
    use ApiResponse;
    use InteractsWithRti;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/rti/pickup-requests', operationId: 'rtiPickupRequestsIndex', summary: 'Empty pickup requests (the pickup queue)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Pickup requests')])]
    public function index(ListFilterRequest $request, PickupRequestService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiPickupRequest::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), PickupResource::class);
    }

    #[OA\Post(path: '/api/v1/rti/pickup-requests', operationId: 'rtiPickupRequestsStore', summary: 'Enter an empty pickup request on behalf of a counterparty', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Pickup request')])]
    public function store(CreatePickupRequest $request, PickupRequestService $service): JsonResponse
    {
        Gate::authorize('create', RtiPickupRequest::class);
        $data = $request->validated();
        $pickup = $service->create(CounterpartyType::from((string) $data['counterparty_type']), (string) $data['counterparty_id'], $data);
        $this->named([$pickup]);

        return $this->createdResponse(new PickupResource($pickup), $this->message('pickup_saved'));
    }

    #[OA\Get(path: '/api/v1/rti/pickup-requests/{id}', operationId: 'rtiPickupRequestsShow', summary: 'A pickup request', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Pickup request')])]
    public function show(string $id, PickupRequestService $service): JsonResponse
    {
        $pickup = $service->find($id);
        Gate::authorize('view', $pickup);
        $this->named([$pickup]);

        return $this->successResponse(new PickupResource($pickup), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/rti/pickup-requests/{id}/schedule', operationId: 'rtiPickupRequestsSchedule', summary: 'Put a pickup request on a truck route', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Pickup request')])]
    public function schedule(SchedulePickupRequest $request, string $id, PickupRequestService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();
        $pickup = $service->schedule($id, (string) $data['scheduled_for'], $data['route_reference'] ?? null);
        $this->named([$pickup]);

        return $this->successResponse(new PickupResource($pickup), $this->message('pickup_scheduled'));
    }

    #[OA\Post(path: '/api/v1/rti/pickup-requests/{id}/complete', operationId: 'rtiPickupRequestsComplete', summary: 'Mark a pickup request as collected (the return itself is posted on the return console)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Pickup request')])]
    public function complete(string $id, PickupRequestService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $pickup = $service->complete($id);
        $this->named([$pickup]);

        return $this->successResponse(new PickupResource($pickup), $this->message('pickup_completed'));
    }

    #[OA\Post(path: '/api/v1/rti/pickup-requests/{id}/cancel', operationId: 'rtiPickupRequestsCancel', summary: 'Cancel a pickup request', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Pickup request')])]
    public function cancel(string $id, PickupRequestService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $pickup = $service->cancel($id);
        $this->named([$pickup]);

        return $this->successResponse(new PickupResource($pickup), $this->message('pickup_cancelled'));
    }
}
