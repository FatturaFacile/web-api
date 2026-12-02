<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\CloudSubscriptionService;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\ActionRequest;
use Modules\SoftwareMspOperations\Http\Requests\CancelSubscriptionRequest;
use Modules\SoftwareMspOperations\Http\Requests\SaveCloudSubscriptionRequest;
use Modules\SoftwareMspOperations\Http\Requests\SeatChangeRequest;
use Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource;
use Modules\SoftwareMspOperations\Http\Resources\SeatEventResource;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\SubscriptionSeatEvent;
use OpenApi\Attributes as OA;

/**
 * Cloud / SaaS subscriptions resold to the customers, the mid-period seat / GB changes with their daily pro-rata preview, and the approval of the changes
 * asked in the customer portal.
 */
final class CloudSubscriptionController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/cloud-subscriptions', operationId: 'mspCloudSubscriptionsIndex', summary: 'Cloud subscriptions', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Subscriptions')])]
    public function index(CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('viewAny', MspCloudSubscription::class);
        $page = $subscriptions->search($this->filters(), $this->perPage());

        return $this->listed(CloudSubscriptionResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/msp/cloud-subscriptions', operationId: 'mspCloudSubscriptionsStore', summary: 'Create a cloud subscription', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Subscription')])]
    public function store(SaveCloudSubscriptionRequest $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('create', MspCloudSubscription::class);

        return $this->createdResponse(new CloudSubscriptionResource($subscriptions->create($request->validated(), $this->userId())), $this->message('subscription_saved'));
    }

    #[OA\Get(path: '/api/v1/msp/cloud-subscriptions/{id}', operationId: 'mspCloudSubscriptionsShow', summary: 'One cloud subscription', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Subscription')])]
    public function show(string $id, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('viewAny', MspCloudSubscription::class);

        return $this->successResponse(new CloudSubscriptionResource($subscriptions->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/msp/cloud-subscriptions/{id}', operationId: 'mspCloudSubscriptionsUpdate', summary: 'Change the terms of a cloud subscription', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Subscription')])]
    public function update(string $id, SaveCloudSubscriptionRequest $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('update', $subscriptions->find($id));

        return $this->successResponse(new CloudSubscriptionResource($subscriptions->update($id, $request->validated(), $this->userId())), $this->message('subscription_saved'));
    }

    #[OA\Post(path: '/api/v1/msp/cloud-subscriptions/{id}/cancel', operationId: 'mspCloudSubscriptionsCancel', summary: 'Cancel a cloud subscription', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Subscription')])]
    public function cancel(string $id, CancelSubscriptionRequest $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('update', $subscriptions->find($id));
        $date = $request->validated('effective_date');

        return $this->successResponse(new CloudSubscriptionResource($subscriptions->cancel($id, $date !== null ? CarbonImmutable::parse((string) $date) : null, $this->userId())), $this->message('subscription_cancelled'));
    }

    #[OA\Get(path: '/api/v1/msp/cloud-subscriptions/{id}/seat-events', operationId: 'mspCloudSeatEventsIndex', summary: 'Seat changes of a subscription', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Events')])]
    public function events(string $id, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('viewAny', MspCloudSubscription::class);
        $subscriptions->find($id);

        return $this->listed(SeatEventResource::collection($subscriptions->events($id))->resolve());
    }

    #[OA\Get(path: '/api/v1/msp/cloud-subscriptions/{id}/seat-preview', operationId: 'mspCloudSeatPreview', summary: 'Live pro-rata preview of a seat change', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(string $id, Request $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('viewAny', MspCloudSubscription::class);
        $effective = CarbonImmutable::parse((string) $request->query('effective_date', now()->toDateString()));

        return $this->successResponse($subscriptions->preview($subscriptions->find($id), (string) $request->query('new_quantity', ''), $effective), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/msp/cloud-subscriptions/{id}/seat-changes', operationId: 'mspCloudSeatChange', summary: 'Upgrade or downgrade the seats of a subscription', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Seat event')])]
    public function change(string $id, SeatChangeRequest $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('update', $subscriptions->find($id));
        $data = $request->validated();
        $event = $subscriptions->changeSeats($id, (string) $data['new_quantity'], CarbonImmutable::parse((string) $data['effective_date']), $data['reason'] ?? null, 'staff', (bool) ($data['requires_customer_approval'] ?? false), $this->userId());

        return $this->createdResponse(new SeatEventResource($event->load('subscription.customer')), $this->message('seat_change_saved'));
    }

    #[OA\Get(path: '/api/v1/msp/seat-events', operationId: 'mspSeatEventsIndex', summary: 'Seat changes of every subscription', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Events')])]
    public function allEvents(CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('viewAny', SubscriptionSeatEvent::class);
        $page = $subscriptions->searchEvents($this->filters(), $this->perPage());

        return $this->listed(SeatEventResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/msp/seat-events/{id}/approve', operationId: 'mspSeatEventsApprove', summary: 'Approve a seat change asked in the portal', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Seat event')])]
    public function approve(string $id, ActionRequest $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('update', SubscriptionSeatEvent::query()->findOrFail($id));

        return $this->successResponse(new SeatEventResource($subscriptions->approve($id, $this->userId())->load('subscription.customer')), $this->message('seat_change_approved'));
    }

    #[OA\Post(path: '/api/v1/msp/seat-events/{id}/reject', operationId: 'mspSeatEventsReject', summary: 'Reject a seat change asked in the portal', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Seat event')])]
    public function reject(string $id, ActionRequest $request, CloudSubscriptionService $subscriptions): JsonResponse
    {
        Gate::authorize('update', SubscriptionSeatEvent::query()->findOrFail($id));

        return $this->successResponse(new SeatEventResource($subscriptions->reject($id, $this->userId())->load('subscription.customer')), $this->message('seat_change_rejected'));
    }
}
