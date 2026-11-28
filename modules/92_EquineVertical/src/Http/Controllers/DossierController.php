<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Commands\UpdateCoOwnershipSyndicateSharesCommand;
use Modules\EquineVertical\Application\Commands\UpsertEquinePatientDossierCommand;
use Modules\EquineVertical\Application\Handlers\DossierHandler;
use Modules\EquineVertical\Application\Queries\DossierQueries;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\FoodChainRequest;
use Modules\EquineVertical\Http\Requests\SaveDossierRequest;
use Modules\EquineVertical\Http\Requests\SharesRequest;
use Modules\EquineVertical\Http\Resources\DossierResource;
use Modules\EquineVertical\Models\PatientDossier;
use OpenApi\Attributes as OA;

/**
 * Equine dossiers: search by UELN / microchip / name, the 360 degree view, the compliance dashboard, the irreversible DPA / NON-DPA choice and the syndicate shares.
 */
final class DossierController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/compliance', operationId: 'equineCompliance', summary: 'Compliance dashboard: vaccinations, Coggins, deworming, dentistry, farrier and antidoping clearance', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function compliance(DossierQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PatientDossier::class);

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/equine/dossiers', operationId: 'equineDossiersIndex', summary: 'Equine dossiers (filter by q: name, UELN or microchip, and food_chain_status)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dossiers')])]
    public function index(DossierQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', PatientDossier::class);

        return $this->paged($queries->search($this->filters(), $this->perPage()), DossierResource::class);
    }

    #[OA\Post(path: '/api/v1/equine/dossiers', operationId: 'equineDossiersStore', summary: 'Create an equine dossier', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Dossier')])]
    public function store(SaveDossierRequest $request, DossierHandler $handler, DossierQueries $queries): JsonResponse
    {
        Gate::authorize('create', PatientDossier::class);
        $dossier = $handler->upsert(new UpsertEquinePatientDossierCommand(null, $request->validated(), $this->userId()));

        return $this->createdResponse(new DossierResource($queries->find((string) $dossier->id)), $this->message('dossier_saved'));
    }

    #[OA\Get(path: '/api/v1/equine/dossiers/{id}', operationId: 'equineDossiersShow', summary: 'The 360 degree view of a horse', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function show(string $id, DossierQueries $queries): JsonResponse
    {
        $dossier = $queries->detail($id);
        Gate::authorize('view', $dossier);

        return $this->successResponse(new DossierResource($dossier), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/equine/dossiers/{id}', operationId: 'equineDossiersUpdate', summary: 'Change an equine dossier', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function update(SaveDossierRequest $request, string $id, DossierHandler $handler, DossierQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $handler->upsert(new UpsertEquinePatientDossierCommand($id, $request->validated(), $this->userId()));

        return $this->successResponse(new DossierResource($queries->find($id)), $this->message('dossier_saved'));
    }

    #[OA\Post(path: '/api/v1/equine/dossiers/{id}/food-chain', operationId: 'equineDossiersFoodChain', summary: 'Set DPA / NON_DPA (NON_DPA is an irreversible legal lock)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function foodChain(FoodChainRequest $request, string $id, DossierHandler $handler, DossierQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $handler->setFoodChainStatus($id, FoodChainStatus::from($request->validated('food_chain_status')));

        return $this->successResponse(new DossierResource($queries->find($id)), $this->message('food_chain_saved'));
    }

    #[OA\Put(path: '/api/v1/equine/dossiers/{id}/shares', operationId: 'equineDossiersShares', summary: 'Replace the syndicate shares of a horse (they must total 100.0000 %)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function shares(SharesRequest $request, string $id, DossierHandler $handler, DossierQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $handler->updateShares(new UpdateCoOwnershipSyndicateSharesCommand($id, array_values($request->validated('shares'))));

        return $this->successResponse(new DossierResource($queries->find($id)), $this->message('shares_saved'));
    }
}
