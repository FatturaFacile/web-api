<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Handlers\AssetHandler;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Http\Requests\SaveAssetRequest;
use Modules\PoolWellness\Http\Resources\AssetResource;
use Modules\PoolWellness\Models\TechnicalRoomAsset;
use OpenApi\Attributes as OA;

/**
 * Change or remove one asset of a technical room.
 */
final class AssetController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Put(path: '/api/v1/verticals/pool-wellness/assets/{id}', operationId: 'poolWellnessAssetsUpdate', summary: 'Replace an asset', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function update(string $id, SaveAssetRequest $request, AssetHandler $handler): JsonResponse
    {
        Gate::authorize('update', TechnicalRoomAsset::query()->findOrFail($id));

        return $this->successResponse(new AssetResource($handler->update($id, $request->validated())), $this->message('asset_saved'));
    }

    #[OA\Delete(path: '/api/v1/verticals/pool-wellness/assets/{id}', operationId: 'poolWellnessAssetsDestroy', summary: 'Remove an asset', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, AssetHandler $handler): JsonResponse
    {
        Gate::authorize('delete', TechnicalRoomAsset::query()->findOrFail($id));
        $handler->delete($id);

        return $this->successResponse(null, $this->message('asset_deleted'));
    }
}
