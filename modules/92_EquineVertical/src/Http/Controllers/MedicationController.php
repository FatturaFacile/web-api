<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Commands\AdministerEquineMedicationWithDpaAndFeiCheckCommand;
use Modules\EquineVertical\Application\Handlers\MedicationHandler;
use Modules\EquineVertical\Application\Queries\ClinicalQueries;
use Modules\EquineVertical\Application\Services\EquineCatalog;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\AdministerMedicationRequest;
use Modules\EquineVertical\Http\Requests\MedicationPreviewRequest;
use Modules\EquineVertical\Http\Requests\StoreLotRequest;
use Modules\EquineVertical\Http\Resources\LotResource;
use Modules\EquineVertical\Http\Resources\MedicationResource;
use Modules\EquineVertical\Models\MedicationAdministration;
use Modules\EquineVertical\Models\MedicationLot;
use Modules\EquineVertical\Models\Substance;
use OpenApi\Attributes as OA;

/**
 * Antidoping substance catalogue, medication lots (clinic and ambulatory van) and the administration with the DPA guard, the FEI clearance date,
 * the milliliter deduction and the REV / OMedV record.
 */
final class MedicationController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/substances', operationId: 'equineSubstancesIndex', summary: 'Antidoping / withdrawal substance catalogue (filter by category)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Substances')])]
    public function substances(EquineCatalog $catalog): JsonResponse
    {
        Gate::authorize('viewAny', Substance::class);

        return $this->successResponse($catalog->substances(request()->query('category') === null ? null : (string) request()->query('category')), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/equine/medication-lots', operationId: 'equineMedicationLotsIndex', summary: 'Medication lots of the clinic and the van (filter by location_type)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Lots')])]
    public function lots(ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', MedicationLot::class);

        return $this->successResponse(LotResource::collection($queries->lots(request()->query('location_type') === null ? null : (string) request()->query('location_type'))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/equine/medication-lots', operationId: 'equineMedicationLotsStore', summary: 'Register a medication lot (milliliters)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Lot')])]
    public function storeLot(StoreLotRequest $request, TenantContext $tenant, EquineCatalog $catalog): JsonResponse
    {
        Gate::authorize('create', MedicationLot::class);
        $data = $request->validated();
        $catalog->substance($data['substance_code']);
        $lot = MedicationLot::query()->create($data + [
            'tenant_id' => (string) $tenant->getTenantId(),
            'ml_remaining' => $data['ml_total'],
            'unit_cost_per_ml' => $data['unit_cost_per_ml'] ?? 0,
        ]);

        return $this->createdResponse(new LotResource($lot->refresh()), $this->message('lot_saved'));
    }

    #[OA\Get(path: '/api/v1/equine/medications', operationId: 'equineMedicationsIndex', summary: 'Medication administrations (filter by dossier_id)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Administrations')])]
    public function index(ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', MedicationAdministration::class);

        return $this->paged($queries->medications($this->filters(), $this->perPage()), MedicationResource::class);
    }

    #[OA\Post(path: '/api/v1/equine/medications/preview', operationId: 'equineMedicationsPreview', summary: 'Dry run of the DPA guard and the FEI clearance date', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Outcome')])]
    public function preview(MedicationPreviewRequest $request, MedicationHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', MedicationAdministration::class);
        $data = $request->validated();

        return $this->successResponse($handler->preview($data['dossier_id'], $data['substance_code'], $data['route'], (string) ($data['administered_at'] ?? now()->toIso8601String())), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/equine/medications', operationId: 'equineMedicationsStore', summary: 'Administer a medication: DPA guard, FEI clearance, lot deduction and REV / OMedV record', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Administration')])]
    public function store(AdministerMedicationRequest $request, MedicationHandler $handler): JsonResponse
    {
        Gate::authorize('create', MedicationAdministration::class);
        $administration = $handler->administer(AdministerEquineMedicationWithDpaAndFeiCheckCommand::fromArray($request->validated(), $this->userId()));

        return $this->createdResponse(new MedicationResource($administration), $this->message('medication_administered'));
    }
}
