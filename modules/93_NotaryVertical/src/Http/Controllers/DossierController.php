<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Services\DossierService;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Http\Controllers\Concerns\InteractsWithNotary;
use Modules\NotaryVertical\Http\Requests\AmlRequest;
use Modules\NotaryVertical\Http\Requests\AssetsRequest;
use Modules\NotaryVertical\Http\Requests\ChecklistRequest;
use Modules\NotaryVertical\Http\Requests\PartiesRequest;
use Modules\NotaryVertical\Http\Requests\SaveDossierRequest;
use Modules\NotaryVertical\Http\Requests\StipulateRequest;
use Modules\NotaryVertical\Http\Requests\TransitionRequest;
use Modules\NotaryVertical\Http\Resources\DossierResource;
use Modules\NotaryVertical\Models\DeedDossier;
use OpenApi\Attributes as OA;

/**
 * Deed dossiers (fascicolo istruttorio): data, parties, assets, checklist, AML due diligence, workflow and stipulation.
 */
final class DossierController extends Controller
{
    use ApiResponse;
    use InteractsWithNotary;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/notary/dossiers', operationId: 'notaryDossiersIndex', summary: 'Deed dossiers (filter by status, category, jurisdiction, q)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossiers')])]
    public function index(DossierService $service): JsonResponse
    {
        Gate::authorize('viewAny', DeedDossier::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), DossierResource::class);
    }

    #[OA\Post(path: '/api/v1/notary/dossiers', operationId: 'notaryDossiersStore', summary: 'Open a deed dossier', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Dossier')])]
    public function store(SaveDossierRequest $request, DossierService $service): JsonResponse
    {
        Gate::authorize('create', DeedDossier::class);

        return $this->createdResponse(new DossierResource($service->create($request->validated(), $this->userId())), $this->message('dossier_saved'));
    }

    #[OA\Get(path: '/api/v1/notary/dossiers/{id}', operationId: 'notaryDossiersShow', summary: 'Full dossier with parties, assets, checklist, MUI, escrows and billing', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function show(string $id, DossierService $service): JsonResponse
    {
        $dossier = $service->find($id);
        Gate::authorize('view', $dossier);

        return $this->successResponse(new DossierResource($dossier), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/notary/dossiers/{id}', operationId: 'notaryDossiersUpdate', summary: 'Change a dossier (only the notes once the deed is stipulated)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function update(SaveDossierRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->update($id, $request->validated())), $this->message('dossier_saved'));
    }

    #[OA\Put(path: '/api/v1/notary/dossiers/{id}/parties', operationId: 'notaryDossiersParties', summary: 'Replace the appearing parties', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function parties(PartiesRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->replaceParties($id, array_values($request->validated('parties')))), $this->message('parties_saved'));
    }

    #[OA\Put(path: '/api/v1/notary/dossiers/{id}/assets', operationId: 'notaryDossiersAssets', summary: 'Replace the assets (cadastral and land registry data)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function assets(AssetsRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->replaceAssets($id, array_values($request->validated('assets')))), $this->message('assets_saved'));
    }

    #[OA\Put(path: '/api/v1/notary/dossiers/{id}/checklist', operationId: 'notaryDossiersChecklist', summary: 'Replace the instructional checklist', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function checklist(ChecklistRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->replaceChecklist($id, array_values($request->validated('items')))), $this->message('checklist_saved'));
    }

    #[OA\Put(path: '/api/v1/notary/dossiers/{id}/aml', operationId: 'notaryDossiersAml', summary: 'Anti money laundering due diligence, risk score and SOS flag', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function aml(AmlRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->assessAml($id, $request->validated())), $this->message('aml_saved'));
    }

    #[OA\Post(path: '/api/v1/notary/dossiers/{id}/transition', operationId: 'notaryDossiersTransition', summary: 'Move the dossier through its workflow', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function transition(TransitionRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->transition($id, DossierStatus::from($request->validated('status')))), $this->message('dossier_moved'));
    }

    #[OA\Post(path: '/api/v1/notary/dossiers/{id}/stipulate', operationId: 'notaryDossiersStipulate', summary: 'Sign the deed: issues the repertory entry and freezes the dossier', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function stipulate(StipulateRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $at = $request->validated('stipulation_at');

        return $this->successResponse(
            new DossierResource($service->stipulate($id, $at === null ? null : CarbonImmutable::parse($at), (bool) $request->validated('collected', false))),
            $this->message('deed_stipulated'),
        );
    }
}
