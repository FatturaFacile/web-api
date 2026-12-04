<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ReturnableTransportItems\Application\Services\UnitService;
use Modules\ReturnableTransportItems\Http\Controllers\Concerns\InteractsWithRti;
use Modules\ReturnableTransportItems\Http\Requests\GenerateUnitsRequest;
use Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest;
use Modules\ReturnableTransportItems\Http\Requests\SaveUnitRequest;
use Modules\ReturnableTransportItems\Http\Resources\UnitResource;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;
use OpenApi\Attributes as OA;

/**
 * Registry of the serialized units (serial number, QR code, RFID EPC) with the lifecycle timeline of each asset.
 */
final class UnitController extends Controller
{
    use ApiResponse;
    use InteractsWithRti;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/rti/units', operationId: 'rtiUnitsIndex', summary: 'Serialized units (filter by status, type, holder, ADR expiry, sanitation due, serial / QR / RFID)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Units')])]
    public function index(ListFilterRequest $request, UnitService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiSerializedUnit::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), UnitResource::class);
    }

    #[OA\Post(path: '/api/v1/rti/units', operationId: 'rtiUnitsStore', summary: 'Register a serialized unit', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Unit')])]
    public function store(SaveUnitRequest $request, UnitService $service): JsonResponse
    {
        Gate::authorize('create', RtiSerializedUnit::class);

        return $this->createdResponse(new UnitResource($service->create($request->validated())), $this->message('unit_saved'));
    }

    #[OA\Post(path: '/api/v1/rti/units/generate', operationId: 'rtiUnitsGenerate', summary: 'Batch generator of consecutive serial numbers and QR codes', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Units')])]
    public function generate(GenerateUnitsRequest $request, UnitService $service): JsonResponse
    {
        Gate::authorize('create', RtiSerializedUnit::class);
        $units = $service->generateBatch($request->validated());

        return $this->createdResponse(['count' => count($units), 'units' => UnitResource::collection($units)], $this->message('units_generated'));
    }

    #[OA\Get(path: '/api/v1/rti/units/scan/{code}', operationId: 'rtiUnitsScan', summary: 'Unit found by scanned serial number, QR code or RFID EPC, with its dispatch compliance', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Unit and compliance state')])]
    public function scan(string $code, UnitService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiSerializedUnit::class);
        $result = $service->scan($code);

        return $this->successResponse(['unit' => new UnitResource($result['unit']), 'can_dispatch' => $result['can_dispatch'], 'block' => $result['block']], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/rti/units/{id}', operationId: 'rtiUnitsShow', summary: 'A unit', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Unit')])]
    public function show(string $id, UnitService $service): JsonResponse
    {
        $unit = $service->find($id);
        Gate::authorize('view', $unit);

        return $this->successResponse(new UnitResource($unit), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/rti/units/{id}/timeline', operationId: 'rtiUnitsTimeline', summary: 'Asset timeline: custody history, contained products and allergens, demurrage state, sanitation and ADR certificates', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Timeline')])]
    public function timeline(string $id, UnitService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));
        $result = $service->timeline($id);

        return $this->successResponse(['unit' => new UnitResource($result['unit']), 'events' => $result['events'], 'demurrage' => $result['demurrage']], $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/rti/units/{id}', operationId: 'rtiUnitsUpdate', summary: 'Change a unit (codes, notes, warehouse, inspection dates, manual status of a unit in the house)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Unit')])]
    public function update(SaveUnitRequest $request, string $id, UnitService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new UnitResource($service->update($id, $request->validated())), $this->message('unit_saved'));
    }

    #[OA\Delete(path: '/api/v1/rti/units/{id}', operationId: 'rtiUnitsDestroy', summary: 'Delete a unit without history', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, UnitService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('unit_deleted'));
    }
}
