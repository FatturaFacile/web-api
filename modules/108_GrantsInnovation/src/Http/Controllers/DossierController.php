<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GrantsInnovation\Application\Commands\PostGrantAccountingCommand;
use Modules\GrantsInnovation\Application\Commands\SyncAssetGrantAccountingAndF24Command;
use Modules\GrantsInnovation\Application\Services\DossierService;
use Modules\GrantsInnovation\Http\Controllers\Concerns\InteractsWithGrants;
use Modules\GrantsInnovation\Http\Requests\AuditorCertificationRequest;
use Modules\GrantsInnovation\Http\Requests\GseCommunicationRequest;
use Modules\GrantsInnovation\Http\Requests\InterconnectionRequest;
use Modules\GrantsInnovation\Http\Requests\SaveDossierRequest;
use Modules\GrantsInnovation\Http\Requests\SyncAccountingRequest;
use Modules\GrantsInnovation\Http\Resources\DeferredIncomeResource;
use Modules\GrantsInnovation\Http\Resources\DossierResource;
use Modules\GrantsInnovation\Http\Resources\QuotaResource;
use Modules\GrantsInnovation\Models\DeferredIncomeSchedule;
use Modules\GrantsInnovation\Models\Transition50Dossier;
use OpenApi\Attributes as OA;

/**
 * Transizione 5.0 dossiers: calculator and simulator, GSE ex-ante / ex-post, interconnection, auditor certification, five pillars, closure and the
 * synchronisation of the OIC 16 deferred income and the F24 quotas.
 */
final class DossierController extends Controller
{
    use ApiResponse;
    use InteractsWithGrants;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/grants/dossiers', operationId: 'grantsDossiersIndex', summary: 'Transizione 5.0 dossiers (filters: project_id, status)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossiers')])]
    public function index(DossierService $service): JsonResponse
    {
        Gate::authorize('viewAny', Transition50Dossier::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), DossierResource::class);
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/simulate', operationId: 'grantsDossiersSimulate', summary: 'Energy class, ENEA photovoltaic bonus, credit by bracket and F24 quotas without saving', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function simulate(SaveDossierRequest $request, DossierService $service): JsonResponse
    {
        Gate::authorize('viewAny', Transition50Dossier::class);

        return $this->successResponse($service->simulate($request->validated()), $this->message('simulated'));
    }

    #[OA\Post(path: '/api/v1/grants/projects/{id}/dossiers', operationId: 'grantsDossiersStore', summary: 'Open the Transizione 5.0 dossier of an asset', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 201, description: 'Dossier')])]
    public function store(SaveDossierRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('create', Transition50Dossier::class);

        return $this->createdResponse(new DossierResource($service->create($id, $request->validated(), $this->userId())), $this->message('dossier_saved'));
    }

    #[OA\Get(path: '/api/v1/grants/dossiers/{id}', operationId: 'grantsDossiersShow', summary: 'A dossier with its five pillar state', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function show(string $id, DossierService $service): JsonResponse
    {
        $dossier = $service->find($id);
        Gate::authorize('view', $dossier);

        return $this->successResponse(new DossierResource($dossier), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/grants/dossiers/{id}', operationId: 'grantsDossiersUpdate', summary: 'Change the data of a dossier and recalculate the credit', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function update(SaveDossierRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->update($id, $request->validated())), $this->message('dossier_saved'));
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/{id}/ex-ante', operationId: 'grantsDossiersExAnte', summary: 'GSE ex-ante communication', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function exAnte(GseCommunicationRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->exAnte($id, $request->validated())), $this->message('ex_ante_saved'));
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/{id}/interconnection', operationId: 'grantsDossiersInterconnection', summary: 'Verify delivery and interconnection of the asset', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function interconnection(InterconnectionRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->interconnection($id, $request->validated())), $this->message('interconnection_saved'));
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/{id}/ex-post', operationId: 'grantsDossiersExPost', summary: 'GSE ex-post communication', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function exPost(GseCommunicationRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->exPost($id, $request->validated())), $this->message('ex_post_saved'));
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/{id}/auditor-certification', operationId: 'grantsDossiersAuditor', summary: 'Certification of the investment by the legal auditor', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function auditor(AuditorCertificationRequest $request, string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->auditorCertification($id, $request->validated())), $this->message('auditor_saved'));
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/{id}/close', operationId: 'grantsDossiersClose', summary: 'Close the dossier (refused while invoice anomalies are unresolved)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function close(string $id, DossierService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->close($id)), $this->message('dossier_closed'));
    }

    #[OA\Get(path: '/api/v1/grants/dossiers/{id}/pillars', operationId: 'grantsDossiersPillars', summary: 'Traffic light of the five compliance pillars', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Pillars')])]
    public function pillars(string $id, DossierService $service): JsonResponse
    {
        $dossier = $service->find($id);
        Gate::authorize('view', $dossier);

        return $this->successResponse($service->pillars($dossier), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/{id}/post-accounting', operationId: 'grantsDossiersPostAccounting', summary: 'Post the OIC 16 entries to the ledger: credit recognition and the release of the deferred income of the years that have ended', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Posted')])]
    public function postAccounting(string $id, DossierService $service, PostGrantAccountingCommand $command): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $year = request()->input('up_to_year');

        return $this->successResponse($command->handle($id, $this->userId(), is_numeric($year) ? (int) $year : null), $this->message('accounting_posted'));
    }

    #[OA\Post(path: '/api/v1/grants/dossiers/{id}/sync', operationId: 'grantsDossiersSync', summary: 'Synchronise the OIC 16 deferred income with the asset depreciation and generate the F24 quotas', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Synchronised')])]
    public function sync(SyncAccountingRequest $request, string $id, DossierService $service, SyncAssetGrantAccountingAndF24Command $command): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $result = $command->handle($id, $request->validated('first_quota_year') === null ? null : (int) $request->validated('first_quota_year'));

        return $this->successResponse([
            'dossier' => new DossierResource($result['dossier']),
            'deferred_income' => DeferredIncomeResource::collection($result['deferred']),
            'quotas' => QuotaResource::collection($result['quotas']),
        ], $this->message('synchronised'));
    }

    #[OA\Get(path: '/api/v1/grants/dossiers/{id}/deferred-income', operationId: 'grantsDossiersDeferredIncome', summary: 'OIC 16 deferred income schedule of the dossier', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function deferredIncome(string $id, DossierService $service): JsonResponse
    {
        $dossier = $service->find($id);
        Gate::authorize('view', $dossier);

        return $this->successResponse(DeferredIncomeResource::collection(DeferredIncomeSchedule::query()->where('dossier_id', $dossier->id)->orderBy('fiscal_year')->get()), $this->message('listed'));
    }
}
