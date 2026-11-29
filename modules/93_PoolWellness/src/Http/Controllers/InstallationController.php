<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Handlers\AssetHandler;
use Modules\PoolWellness\Application\Handlers\InstallationHandler;
use Modules\PoolWellness\Application\Queries\InstallationQueries;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Http\Requests\SaveAssetRequest;
use Modules\PoolWellness\Http\Requests\SaveInstallationRequest;
use Modules\PoolWellness\Http\Resources\AssetResource;
use Modules\PoolWellness\Http\Resources\InstallationResource;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\TechnicalRoomAsset;
use OpenApi\Attributes as OA;

/**
 * Technical registry of pools, wellness areas, fountains and water treatment plants, with the assets of their technical rooms.
 */
final class InstallationController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/installations', operationId: 'poolWellnessInstallationsIndex', summary: 'Installations filtered by type, zone, normative profile and text', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Installations')])]
    public function index(InstallationQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', Installation::class);
        $page = $queries->search($this->filters(), $this->perPage());

        return $this->listed(InstallationResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/installations', operationId: 'poolWellnessInstallationsStore', summary: 'Register an installation', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Installation')])]
    public function store(SaveInstallationRequest $request, InstallationHandler $handler, InstallationQueries $queries): JsonResponse
    {
        Gate::authorize('create', Installation::class);
        $installation = $handler->create($request->validated());

        return $this->createdResponse(new InstallationResource($queries->find((string) $installation->id)), $this->message('installation_saved'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/installations/{id}', operationId: 'poolWellnessInstallationsShow', summary: 'One installation', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Installation')])]
    public function show(string $id, InstallationQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', Installation::class);

        return $this->successResponse(new InstallationResource($queries->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/verticals/pool-wellness/installations/{id}', operationId: 'poolWellnessInstallationsUpdate', summary: 'Replace an installation', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Installation')])]
    public function update(string $id, SaveInstallationRequest $request, InstallationHandler $handler, InstallationQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $handler->update($id, $request->validated());

        return $this->successResponse(new InstallationResource($queries->find($id)), $this->message('installation_saved'));
    }

    #[OA\Delete(path: '/api/v1/verticals/pool-wellness/installations/{id}', operationId: 'poolWellnessInstallationsDestroy', summary: 'Delete an installation without open visits', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, InstallationHandler $handler, InstallationQueries $queries): JsonResponse
    {
        Gate::authorize('delete', $queries->find($id));
        $handler->delete($id);

        return $this->successResponse(null, $this->message('installation_deleted'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/installations/{id}/assets', operationId: 'poolWellnessAssetsIndex', summary: 'Technical room assets of an installation', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Assets')])]
    public function assets(string $id, InstallationQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', TechnicalRoomAsset::class);

        return $this->successResponse(AssetResource::collection($queries->assets($id))->resolve(), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/installations/{id}/assets', operationId: 'poolWellnessAssetsStore', summary: 'Add an asset to a technical room', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Asset')])]
    public function storeAsset(string $id, SaveAssetRequest $request, AssetHandler $handler): JsonResponse
    {
        Gate::authorize('create', TechnicalRoomAsset::class);

        return $this->createdResponse(new AssetResource($handler->create($id, $request->validated())), $this->message('asset_saved'));
    }
}
