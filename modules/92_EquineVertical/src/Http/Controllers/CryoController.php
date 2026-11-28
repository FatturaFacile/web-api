<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Commands\ManageCryoTankSemenInventoryCommand;
use Modules\EquineVertical\Application\Handlers\CryoHandler;
use Modules\EquineVertical\Application\Queries\StableQueries;
use Modules\EquineVertical\Domain\Enums\ShipmentStatus;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\CryoStrawRequest;
use Modules\EquineVertical\Http\Requests\ShipmentRequest;
use Modules\EquineVertical\Http\Requests\ShipmentStatusRequest;
use Modules\EquineVertical\Http\Resources\ShipmentResource;
use Modules\EquineVertical\Http\Resources\StrawResource;
use Modules\EquineVertical\Models\CryoStraw;
use Modules\EquineVertical\Models\SemenShipment;
use OpenApi\Attributes as OA;

/**
 * Cryo tank inventory (tank, canister, goblet colour, stallion batch) and the semen shipments.
 */
final class CryoController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/cryo/map', operationId: 'equineCryoMap', summary: 'Tank map: tanks, canisters, goblets and stallion straws', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Map')])]
    public function map(StableQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', CryoStraw::class);

        return $this->successResponse($queries->cryoMap(), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/equine/cryo/straws', operationId: 'equineCryoStraws', summary: 'Add, adjust, reserve, release or consume straws of the cryo tank', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Straws')])]
    public function straws(CryoStrawRequest $request, CryoHandler $handler): JsonResponse
    {
        Gate::authorize('create', CryoStraw::class);
        $data = $request->validated();
        $straw = $handler->manage(new ManageCryoTankSemenInventoryCommand(
            $data['action'],
            (int) $data['quantity'],
            $data['straw_id'] ?? null,
            array_intersect_key($data, array_flip(['tank_code', 'canister_number', 'goblet_color_code', 'stallion_name', 'stallion_ueln', 'batch_code'])),
        ));

        return $this->successResponse(new StrawResource($straw), $this->message('straws_saved'));
    }

    #[OA\Get(path: '/api/v1/equine/cryo/shipments', operationId: 'equineCryoShipmentsIndex', summary: 'Semen shipments', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Shipments')])]
    public function shipments(StableQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SemenShipment::class);

        return $this->successResponse(ShipmentResource::collection($queries->shipments()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/equine/cryo/shipments', operationId: 'equineCryoShipmentsStore', summary: 'Dispatch (cooled) semen to a recipient', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Shipment')])]
    public function ship(ShipmentRequest $request, CryoHandler $handler): JsonResponse
    {
        Gate::authorize('create', SemenShipment::class);

        return $this->createdResponse(new ShipmentResource($handler->ship($request->validated())), $this->message('shipment_saved'));
    }

    #[OA\Put(path: '/api/v1/equine/cryo/shipments/{id}', operationId: 'equineCryoShipmentsUpdate', summary: 'Change the state of a semen shipment', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Shipment')])]
    public function updateShipment(ShipmentStatusRequest $request, string $id, CryoHandler $handler): JsonResponse
    {
        Gate::authorize('update', SemenShipment::query()->findOrFail($id));

        return $this->successResponse(new ShipmentResource($handler->updateShipmentStatus($id, ShipmentStatus::from($request->validated('status')))), $this->message('shipment_saved'));
    }
}
