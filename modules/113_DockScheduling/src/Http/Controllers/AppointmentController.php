<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DockScheduling\Application\Services\AppointmentService;
use Modules\DockScheduling\Application\Services\DockNotificationService;
use Modules\DockScheduling\Http\Controllers\Concerns\ResolvesDockContext;
use Modules\DockScheduling\Http\Requests\AppointmentListRequest;
use Modules\DockScheduling\Http\Requests\CancelAppointmentRequest;
use Modules\DockScheduling\Http\Requests\RescheduleAppointmentRequest;
use Modules\DockScheduling\Http\Requests\SaveAppointmentRequest;
use Modules\DockScheduling\Http\Resources\DockAppointmentResource;
use Modules\DockScheduling\Models\DockAppointment;
use OpenApi\Attributes as OA;

/**
 * Carrier appointments of the warehouse and their self-booking links.
 */
final class AppointmentController extends Controller
{
    use ApiResponse;
    use ResolvesDockContext;

    public function __construct(private readonly AppointmentService $appointments, private readonly DockNotificationService $notifications) {}

    #[OA\Get(path: '/api/v1/dock-scheduling/appointments', operationId: 'dockSchedulingAppointmentsList', summary: 'List the dock appointments', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Appointments')])]
    public function index(AppointmentListRequest $request): JsonResponse
    {
        $paging = $this->paging($request);
        $page = $this->appointments->paginate($request->validated(), $paging['page'], $paging['per_page']);

        return $this->successResponse(DockAppointmentResource::collection($page->getCollection()), 'OK', 200, ['page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]);
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/appointments', operationId: 'dockSchedulingAppointmentsCreate', summary: 'Create an appointment (pending the carrier, or confirmed with a dock and a start)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 201, description: 'Appointment and booking link'), new OA\Response(response: 409, description: 'slot_unavailable')])]
    public function store(SaveAppointmentRequest $request): JsonResponse
    {
        $data = $request->validated();
        $created = $this->appointments->create($data, $this->userId($request));

        if (! empty($data['send_link'])) {
            $this->notifications->sendBookingLink($created['appointment'], $created['booking_link']['path']);
        }

        return $this->createdResponse($this->payload($created['appointment'], $created['booking_link']), $this->message('SAVED'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/purchase-orders/{id}/appointment', operationId: 'dockSchedulingPurchaseOrderAppointment', summary: 'Pending appointment and carrier booking link of a purchase order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Appointment and booking link')])]
    public function fromPurchaseOrder(SaveAppointmentRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();
        $created = $this->appointments->createFromPurchaseOrder($id, $data, $this->userId($request));

        if (! empty($data['send_link'])) {
            $this->notifications->sendBookingLink($created['appointment'], $created['booking_link']['path']);
        }

        return $this->createdResponse($this->payload($created['appointment'], $created['booking_link']), $this->message('SAVED'));
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/appointments/{id}', operationId: 'dockSchedulingAppointmentsShow', summary: 'An appointment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Appointment')])]
    public function show(string $id): JsonResponse
    {
        Gate::authorize('viewAny', DockAppointment::class);

        return $this->successResponse(new DockAppointmentResource($this->appointments->find($id)));
    }

    #[OA\Put(path: '/api/v1/dock-scheduling/appointments/{id}', operationId: 'dockSchedulingAppointmentsUpdate', summary: 'Change the cargo, carrier or driver of an appointment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Appointment saved')])]
    public function update(SaveAppointmentRequest $request, string $id): JsonResponse
    {
        $appointment = $this->appointments->update(DockAppointment::query()->findOrFail($id), $request->validated(), $this->userId($request));

        return $this->successResponse(new DockAppointmentResource($appointment), $this->message('SAVED'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/appointments/{id}/reschedule', operationId: 'dockSchedulingAppointmentsReschedule', summary: 'Move an appointment to another start or dock', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Appointment moved'), new OA\Response(response: 409, description: 'slot_unavailable')])]
    public function reschedule(RescheduleAppointmentRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();
        $appointment = $this->appointments->reschedule(DockAppointment::query()->findOrFail($id), $data['loading_dock_id'] ?? null, (string) $data['scheduled_start_at'], $this->userId($request));

        return $this->successResponse(new DockAppointmentResource($appointment), $this->message('RESCHEDULED'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/appointments/{id}/cancel', operationId: 'dockSchedulingAppointmentsCancel', summary: 'Cancel an appointment that has not reached the gate', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Appointment cancelled')])]
    public function cancel(CancelAppointmentRequest $request, string $id): JsonResponse
    {
        $appointment = $this->appointments->cancel(DockAppointment::query()->findOrFail($id), $request->validated()['reason'] ?? null, $this->userId($request));

        return $this->successResponse(new DockAppointmentResource($appointment), $this->message('CANCELLED'));
    }

    #[OA\Post(path: '/api/v1/dock-scheduling/appointments/{id}/booking-link', operationId: 'dockSchedulingAppointmentsBookingLink', summary: 'New carrier self-booking link (the previous one stops working)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Booking link')])]
    public function bookingLink(Request $request, string $id): JsonResponse
    {
        Gate::authorize('operate', DockAppointment::class);
        $appointment = DockAppointment::query()->findOrFail($id);
        $link = $this->appointments->regenerateLink($appointment);

        if ($request->boolean('send')) {
            $this->notifications->sendBookingLink($appointment, $link['path']);
        }

        return $this->successResponse($link, $this->message('LINK_CREATED'));
    }

    /**
     * @param  array{token: string, path: string, expires_at: string}  $link
     * @return array<string, mixed>
     */
    private function payload(DockAppointment $appointment, array $link): array
    {
        return array_merge((new DockAppointmentResource($appointment))->resolve(), ['booking_link' => $link]);
    }
}
