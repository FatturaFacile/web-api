<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Handlers\BookingSlotsHandler;
use Modules\WorkshopTireShop\Application\Queries\BookingSlotsQuery;
use Modules\WorkshopTireShop\Application\Services\BookingService;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\BookingSlotsRequest;
use Modules\WorkshopTireShop\Http\Requests\CreateBookingRequest;
use Modules\WorkshopTireShop\Http\Resources\WorkOrderResource;
use Modules\WorkshopTireShop\Models\WorkOrder;
use OpenApi\Attributes as OA;

/**
 * Online booking: free slots and the booking itself, with the tire hotel readiness.
 */
final class BookingController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/booking/slots', operationId: 'workshopTireShopBookingSlots', summary: 'Free appointment slots of a day for a bay type, with the tire readiness of the vehicle', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Slots')])]
    public function slots(BookingSlotsRequest $request, BookingSlotsHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', WorkOrder::class);
        $data = $request->validated();

        return $this->successResponse($handler->handle(new BookingSlotsQuery(
            CarbonImmutable::createFromFormat('Y-m-d', (string) $data['date'])->startOfDay(),
            (string) $data['bay_type'],
            isset($data['duration_minutes']) ? (int) $data['duration_minutes'] : null,
            $data['vehicle_id'] ?? null,
            $data['plate'] ?? null,
        )), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/booking', operationId: 'workshopTireShopBookingStore', summary: 'Book a bay slot; a tire change requests the picking of the stored set and answers with tire_readiness', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 201, description: 'Booked work order')])]
    public function book(CreateBookingRequest $request, BookingService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrder::class);

        $outcome = $service->book($request->validated(), $this->userId());

        return $this->createdResponse(['order' => new WorkOrderResource($outcome['order']), 'tire_readiness' => $outcome['tire_readiness'], 'warnings' => $outcome['warnings']], $this->message('booked'));
    }
}
