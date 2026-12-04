<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\BillsPortfolio\Application\Services\ProtestService;
use Modules\BillsPortfolio\Http\Controllers\Concerns\InteractsWithPortfolio;
use Modules\BillsPortfolio\Http\Requests\RegisterProtestRequest;
use Modules\BillsPortfolio\Http\Requests\UpdateDossierRequest;
use Modules\BillsPortfolio\Http\Resources\DossierResource;
use Modules\BillsPortfolio\Models\ProtestDossier;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Recalls, unpaid returns and protests: the guided resolution (preview, registration) and the recovery of the dossiers.
 */
final class ProtestController extends Controller
{
    use ApiResponse;
    use InteractsWithPortfolio;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/bills-portfolio/dossiers', operationId: 'billsPortfolioDossiersIndex', summary: 'Recall, unpaid and protest dossiers', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Dossiers')])]
    public function index(Request $request, ProtestService $service): JsonResponse
    {
        Gate::authorize('viewAny', ProtestDossier::class);

        return $this->paged($service->paginate($request->query(), $this->perPage()), DossierResource::class);
    }

    #[OA\Get(path: '/api/v1/bills-portfolio/dossiers/{id}', operationId: 'billsPortfolioDossiersShow', summary: 'Dossier', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function show(string $id, ProtestService $service): JsonResponse
    {
        $dossier = $service->find($id);
        Gate::authorize('view', $dossier);

        return $this->successResponse(new DossierResource($dossier), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects/{id}/return-preview', operationId: 'billsPortfolioEffectsReturnPreview', summary: 'Preview of a recall, unpaid or protest: Prima Nota, schedule reopening, credit block', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(string $id, RegisterProtestRequest $request, ProtestService $service): JsonResponse
    {
        Gate::authorize('viewAny', ProtestDossier::class);

        return $this->successResponse($service->preview($id, $request->validated()), $this->message('previewed'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/effects/{id}/return', operationId: 'billsPortfolioEffectsReturn', summary: 'Register a recall, an unpaid return or a protest of an effect', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 201, description: 'Dossier')])]
    public function store(string $id, RegisterProtestRequest $request, ProtestService $service): JsonResponse
    {
        Gate::authorize('create', ProtestDossier::class);

        return $this->successResponse(new DossierResource($service->register($id, $request->validated(), $this->userId())), $this->message('dossier_registered'), Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/bills-portfolio/dossiers/{id}', operationId: 'billsPortfolioDossiersUpdate', summary: 'Follow the recovery of a dossier (charged back, legal recovery, closed)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function update(string $id, UpdateDossierRequest $request, ProtestService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->updateRecovery($id, $request->validated(), $this->userId())), $this->message('dossier_saved'));
    }

    #[OA\Post(path: '/api/v1/bills-portfolio/dossiers/{id}/recharge', operationId: 'billsPortfolioDossiersRecharge', summary: 'Charge the fees and interest back to the customer (draft debit note)', security: self::SECURITY, tags: ['Bills portfolio'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function recharge(string $id, ProtestService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new DossierResource($service->recharge($id, $this->userId())), $this->message('dossier_recharged'));
    }
}
