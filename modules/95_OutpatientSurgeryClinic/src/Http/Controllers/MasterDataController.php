<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\OutpatientSurgeryClinic\Application\Commands\SterilizeKitCommand;
use Modules\OutpatientSurgeryClinic\Application\Handlers\SterilizeKitHandler;
use Modules\OutpatientSurgeryClinic\Application\Services\MasterDataService;
use Modules\OutpatientSurgeryClinic\Http\Controllers\Concerns\InteractsWithClinic;
use Modules\OutpatientSurgeryClinic\Http\Requests\SaveMasterDataRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\SterilizeKitRequest;
use Modules\OutpatientSurgeryClinic\Http\Resources\KitCycleResource;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use OpenApi\Attributes as OA;

/**
 * Master data of the clinic by entity: rooms, staff, kits, fee-rules, payer-conventions, stock-lots. The sterilisation cycle of a kit is a command of its own.
 */
final class MasterDataController extends Controller
{
    use ApiResponse;
    use InteractsWithClinic;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/surgery-clinic/master/{entity}', operationId: 'surgeryClinicMasterIndex', summary: 'List the records of a master data entity (rooms, staff, kits, fee-rules, payer-conventions, stock-lots)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Records')])]
    public function index(Request $request, string $entity, MasterDataService $service): JsonResponse
    {
        Gate::authorize('viewAny', SterileInstrumentKit::class);

        $resource = $service->resource($entity);
        $page = $service->paginate($entity, $request->query(), $this->perPage(100));

        return $this->paged($page, $resource);
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/master/{entity}', operationId: 'surgeryClinicMasterStore', summary: 'Create a master data record', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Record')])]
    public function store(SaveMasterDataRequest $request, string $entity, MasterDataService $service): JsonResponse
    {
        Gate::authorize('create', SterileInstrumentKit::class);

        $resource = $service->resource($entity);

        return $this->createdResponse(new $resource($service->create($entity, $request->validated())), $this->message('master_saved'));
    }

    #[OA\Put(path: '/api/v1/surgery-clinic/master/{entity}/{id}', operationId: 'surgeryClinicMasterUpdate', summary: 'Change a master data record', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function update(SaveMasterDataRequest $request, string $entity, string $id, MasterDataService $service): JsonResponse
    {
        $record = $service->find($entity, $id);
        Gate::authorize('update', $record);

        $resource = $service->resource($entity);

        return $this->successResponse(new $resource($service->update($entity, $id, $request->validated())), $this->message('master_saved'));
    }

    #[OA\Delete(path: '/api/v1/surgery-clinic/master/{entity}/{id}', operationId: 'surgeryClinicMasterDestroy', summary: 'Delete a master data record that no procedure uses', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $entity, string $id, MasterDataService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($entity, $id));
        $service->delete($entity, $id);

        return $this->successResponse(null, $this->message('master_deleted'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/kits/{id}/sterilize', operationId: 'surgeryClinicKitSterilize', summary: 'Record a sterilisation cycle of an instrument kit', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Cycle')])]
    public function sterilize(SterilizeKitRequest $request, string $id, SterilizeKitHandler $handler): JsonResponse
    {
        Gate::authorize('create', SterileInstrumentKit::class);

        return $this->createdResponse(new KitCycleResource($handler->handle(new SterilizeKitCommand($id, $request->validated(), $this->userId()))), $this->message('kit_sterilized'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/kits/{id}/cycles', operationId: 'surgeryClinicKitCycles', summary: 'Sterilisation cycles of an instrument kit', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Cycles')])]
    public function cycles(string $id): JsonResponse
    {
        Gate::authorize('viewAny', SterileInstrumentKit::class);

        $kit = SterileInstrumentKit::query()->findOrFail($id);

        return $this->successResponse(KitCycleResource::collection($kit->cycles()->orderByDesc('started_at')->limit(50)->get()), $this->message('listed'));
    }
}
