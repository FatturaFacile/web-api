<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Handlers\PlannerHandler;
use Modules\WorkshopTireShop\Application\Queries\PlannerQuery;
use Modules\WorkshopTireShop\Application\Services\BayService;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\PlannerRequest;
use Modules\WorkshopTireShop\Http\Requests\SaveBayRequest;
use Modules\WorkshopTireShop\Models\BayProfile;
use Modules\WorkshopTireShop\Models\WorkOrder;
use OpenApi\Attributes as OA;

/**
 * The planner (bays with their bookings) and the bay profiles.
 */
final class PlannerController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/planner', operationId: 'workshopTireShopPlanner', summary: 'Bays with the work orders booked on them between from and to (optional bay_type)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Planner')])]
    public function planner(PlannerRequest $request, PlannerHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', WorkOrder::class);
        $data = $request->validated();

        return $this->successResponse($handler->handle(new PlannerQuery(
            CarbonImmutable::parse((string) $data['from'])->setTimezone((string) config('app.timezone', 'UTC')),
            CarbonImmutable::parse((string) $data['to'])->setTimezone((string) config('app.timezone', 'UTC')),
            $data['bay_type'] ?? null,
        )), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/bays', operationId: 'workshopTireShopBaysIndex', summary: 'Bays with type, capacity and colour', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Bays')])]
    public function bays(BayService $service): JsonResponse
    {
        Gate::authorize('viewAny', BayProfile::class);

        return $this->successResponse($service->all(), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/bays', operationId: 'workshopTireShopBaysStore', summary: 'Create a bay (workshop bay and profile)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 201, description: 'Bay')])]
    public function store(SaveBayRequest $request, BayService $service): JsonResponse
    {
        Gate::authorize('create', BayProfile::class);

        return $this->createdResponse($service->create($request->validated()), $this->message('bay_saved'));
    }

    #[OA\Put(path: '/api/v1/workshop-tire-shop/bays/{id}', operationId: 'workshopTireShopBaysUpdate', summary: 'Change a bay: name, status, type, capacity, colour', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Bay')])]
    public function update(SaveBayRequest $request, string $id, BayService $service): JsonResponse
    {
        Gate::authorize('create', BayProfile::class);

        return $this->successResponse($service->update($id, $request->validated()), $this->message('bay_saved'));
    }
}
