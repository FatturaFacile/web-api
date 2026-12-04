<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Support\Carbon;
use Illuminate\Validation\Rule;
use Modules\Fleet\Application\Commands\BookPoolVehicleCommand;
use Modules\Fleet\Application\Commands\CompletePoolVehicleBookingCommand;
use Modules\Fleet\Application\Handlers\BookPoolVehicleHandler;
use Modules\Fleet\Application\Handlers\CompletePoolVehicleBookingHandler;
use Modules\Fleet\Fiscal\Enums\PoolBookingStatus;
use Modules\Fleet\Http\Controllers\Concerns\InteractsWithFleet;
use Modules\Fleet\Http\Requests\BookPoolVehicleRequest;
use Modules\Fleet\Http\Requests\CancelPoolBookingRequest;
use Modules\Fleet\Http\Requests\CompletePoolBookingRequest;
use Modules\Fleet\Http\Requests\StartPoolBookingRequest;
use Modules\Fleet\Http\Resources\PoolBookingResource;
use Modules\Fleet\Http\Resources\VehicleResource;
use Modules\Fleet\Models\FleetPoolBooking;
use Modules\Fleet\Services\PoolBookingService;
use OpenApi\Attributes as OA;

/**
 * Pool vehicle bookings: availability, booking, start with the damage check, return and cancellation.
 */
final class PoolBookingController extends Controller
{
    use InteractsWithFleet;

    public function __construct(private readonly PoolBookingService $bookings) {}

    #[OA\Get(path: '/api/v1/fleet/pool-bookings', operationId: 'listFleetPoolBookings', description: 'Pool bookings, the latest start first. Filters: vehicle_id, employee_id, status, from, to (bookings that overlap the window).', summary: 'List pool bookings', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Bookings', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', FleetPoolBooking::class);
        $filters = $request->validate([
            'vehicle_id' => ['nullable', 'uuid'],
            'employee_id' => ['nullable', 'uuid'],
            'status' => ['nullable', Rule::in(PoolBookingStatus::values())],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date'],
        ]);

        return PoolBookingResource::collection(
            FleetPoolBooking::query()
                ->with(['vehicle:id,license_plate,make,model', 'employee'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['vehicle_id']), static fn ($query) => $query->where('vehicle_id', $filters['vehicle_id']))
                ->when(isset($filters['employee_id']), static fn ($query) => $query->where('employee_id', $filters['employee_id']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['from']), static fn ($query) => $query->where('end_datetime', '>', Carbon::parse($filters['from'])))
                ->when(isset($filters['to']), static fn ($query) => $query->where('start_datetime', '<', Carbon::parse($filters['to'])))
                ->orderByDesc('start_datetime')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Get(path: '/api/v1/fleet/pool-bookings/availability', operationId: 'showFleetPoolAvailability', description: 'The pool vehicles with the bookings that overlap the window (from, to) and whether each one is free for all of it.', summary: 'Pool vehicle availability', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Availability', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function availability(Request $request): JsonResponse
    {
        $this->authorize('viewAny', FleetPoolBooking::class);
        $window = $request->validate(['from' => ['required', 'date'], 'to' => ['required', 'date', 'after:from']]);
        $rows = $this->bookings->availability($this->tenantId(), Carbon::parse($window['from']), Carbon::parse($window['to']));

        return response()->json(['data' => array_map(static fn (array $row): array => [
            'vehicle' => (new VehicleResource($row['vehicle']))->resolve(),
            'is_available' => $row['is_available'],
            'bookings' => PoolBookingResource::collection(collect($row['bookings']))->resolve(),
        ], $rows)]);
    }

    #[OA\Post(path: '/api/v1/fleet/pool-bookings', operationId: 'storeFleetPoolBooking', description: 'Book a pool vehicle for an employee; overlapping bookings of the same vehicle are refused.', summary: 'Book a pool vehicle', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], responses: [
        new OA\Response(response: 201, description: 'Booking created', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function store(BookPoolVehicleRequest $request, BookPoolVehicleHandler $handler): JsonResponse
    {
        $this->authorize('create', FleetPoolBooking::class);
        $booking = $handler->handle(new BookPoolVehicleCommand($this->tenantId(), (string) $request->validated('vehicle_id'), (string) $request->validated('employee_id'), (string) $request->validated('start_datetime'), (string) $request->validated('end_datetime'), $request->validated('purpose')));

        return (new PoolBookingResource($booking->load(['vehicle:id,license_plate,make,model', 'employee'])))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/fleet/pool-bookings/{id}/start', operationId: 'startFleetPoolBooking', description: 'The employee takes the vehicle: the odometer at the start (the one of the vehicle by default) and the damage check are recorded.', summary: 'Start a pool booking', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 200, description: 'Booking started', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function start(StartPoolBookingRequest $request, string $id): PoolBookingResource
    {
        $booking = FleetPoolBooking::query()->findOrFail($id);
        $this->authorize('update', $booking);

        return new PoolBookingResource($this->bookings->start($booking, $request->validated())->load(['vehicle:id,license_plate,make,model', 'employee']));
    }

    #[OA\Post(path: '/api/v1/fleet/pool-bookings/{id}/complete', operationId: 'completeFleetPoolBooking', description: 'The employee returns the vehicle: the odometer at the return (not below the one at the start) and the damage check are recorded.', summary: 'Complete a pool booking', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 200, description: 'Booking completed', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function complete(CompletePoolBookingRequest $request, CompletePoolVehicleBookingHandler $handler, string $id): PoolBookingResource
    {
        $booking = FleetPoolBooking::query()->findOrFail($id);
        $this->authorize('update', $booking);
        $done = $handler->handle(new CompletePoolVehicleBookingCommand($booking->id, (int) $request->validated('end_odometer_km'), $request->validated('start_odometer_km') !== null ? (int) $request->validated('start_odometer_km') : null, $request->validated('damage_check_notes')));

        return new PoolBookingResource($done->load(['vehicle:id,license_plate,make,model', 'employee']));
    }

    #[OA\Post(path: '/api/v1/fleet/pool-bookings/{id}/cancel', operationId: 'cancelFleetPoolBooking', description: 'Cancel a booking that has not started.', summary: 'Cancel a pool booking', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 200, description: 'Booking cancelled', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function cancel(CancelPoolBookingRequest $request, string $id): PoolBookingResource
    {
        $booking = FleetPoolBooking::query()->findOrFail($id);
        $this->authorize('update', $booking);

        return new PoolBookingResource($this->bookings->cancel($booking)->load(['vehicle:id,license_plate,make,model', 'employee']));
    }
}
