<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Handlers\CatalogHandler;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Http\Requests\SaveCaliberRequest;
use Modules\EyewearManufacturing\Http\Requests\SaveColorwayRequest;
use Modules\EyewearManufacturing\Http\Requests\SaveModelRequest;
use Modules\EyewearManufacturing\Http\Resources\CaliberResource;
use Modules\EyewearManufacturing\Http\Resources\CollectionModelResource;
use Modules\EyewearManufacturing\Http\Resources\ColorwayResource;
use Modules\EyewearManufacturing\Models\Caliber;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\Colorway;
use OpenApi\Attributes as OA;

/**
 * Collection models with their caliber grid and colorways.
 */
final class ModelController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/models', operationId: 'eyewearModelsIndex', summary: 'Collection models (filter by class, material, activity, search)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Models')])]
    public function index(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', CollectionModel::class);

        return $this->paged($queries->models($this->filters(), $this->perPage()), CollectionModelResource::class);
    }

    #[OA\Post(path: '/api/v1/eyewear/models', operationId: 'eyewearModelsStore', summary: 'Register a collection model with its regulatory classification', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Model')])]
    public function store(SaveModelRequest $request, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('create', CollectionModel::class);

        return $this->createdResponse(new CollectionModelResource($handler->saveModel($request->validated(), null, $this->userId())), $this->message('model_saved'));
    }

    #[OA\Get(path: '/api/v1/eyewear/models/{id}', operationId: 'eyewearModelsShow', summary: 'One model with its calibers and colorways', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Model')])]
    public function show(string $id, EyewearQueries $queries): JsonResponse
    {
        $model = $queries->model($id);
        Gate::authorize('view', $model);

        return $this->successResponse(new CollectionModelResource($model), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/eyewear/models/{id}', operationId: 'eyewearModelsUpdate', summary: 'Change a collection model', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Model')])]
    public function update(SaveModelRequest $request, string $id, CatalogHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->model($id));
        $handler->saveModel($request->validated(), $id, $this->userId());

        return $this->successResponse(new CollectionModelResource($queries->model($id)), $this->message('model_saved'));
    }

    #[OA\Delete(path: '/api/v1/eyewear/models/{id}', operationId: 'eyewearModelsDestroy', summary: 'Delete a model that has no production lot', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, CatalogHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('delete', $queries->model($id));
        $handler->deleteModel($id);

        return $this->successResponse(null, $this->message('model_deleted'));
    }

    #[OA\Post(path: '/api/v1/eyewear/models/{id}/calibers', operationId: 'eyewearCalibersStore', summary: 'Add a size to the caliber grid (52□18-145)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Caliber')])]
    public function addCaliber(SaveCaliberRequest $request, string $id, CatalogHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->model($id));

        return $this->createdResponse(new CaliberResource($handler->addCaliber($id, $request->validated())), $this->message('caliber_saved'));
    }

    #[OA\Delete(path: '/api/v1/eyewear/calibers/{id}', operationId: 'eyewearCalibersDestroy', summary: 'Remove a size that has no variant or lot', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroyCaliber(string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('delete', Caliber::query()->findOrFail($id));
        $handler->deleteCaliber($id);

        return $this->successResponse(null, $this->message('caliber_deleted'));
    }

    #[OA\Post(path: '/api/v1/eyewear/models/{id}/colorways', operationId: 'eyewearColorwaysStore', summary: 'Add a colorway to a model', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Colorway')])]
    public function storeColorway(SaveColorwayRequest $request, string $id, CatalogHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->model($id));

        return $this->createdResponse(new ColorwayResource($handler->saveColorway($id, $request->validated(), null)), $this->message('colorway_saved'));
    }

    #[OA\Put(path: '/api/v1/eyewear/colorways/{id}', operationId: 'eyewearColorwaysUpdate', summary: 'Change a colorway', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Colorway')])]
    public function updateColorway(SaveColorwayRequest $request, string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('update', Colorway::query()->findOrFail($id));

        return $this->successResponse(new ColorwayResource($handler->saveColorway(null, $request->validated(), $id)), $this->message('colorway_saved'));
    }

    #[OA\Delete(path: '/api/v1/eyewear/colorways/{id}', operationId: 'eyewearColorwaysDestroy', summary: 'Remove a colorway that has no variant or lot', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroyColorway(string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('delete', Colorway::query()->findOrFail($id));
        $handler->deleteColorway($id);

        return $this->successResponse(null, $this->message('colorway_deleted'));
    }
}
