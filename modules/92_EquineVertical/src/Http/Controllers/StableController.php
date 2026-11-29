<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Handlers\StableHandler;
use Modules\EquineVertical\Application\Queries\StableQueries;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\AssignBoxRequest;
use Modules\EquineVertical\Http\Requests\DiaryRequest;
use Modules\EquineVertical\Http\Requests\SaveBoxRequest;
use Modules\EquineVertical\Http\Resources\BoxResource;
use Modules\EquineVertical\Http\Resources\DiaryResource;
use Modules\EquineVertical\Models\StableBox;
use Modules\EquineVertical\Models\StableDiaryEntry;
use OpenApi\Attributes as OA;

/**
 * Stable boxes and paddocks, the feeding sheet and the daily diary.
 */
final class StableController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/stable/boxes', operationId: 'equineStableBoxesIndex', summary: 'Boxes and paddocks with their horse and feeding plan', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Boxes')])]
    public function index(StableQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', StableBox::class);

        return $this->successResponse($queries->boxes(), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/equine/stable/boxes', operationId: 'equineStableBoxesStore', summary: 'Create a box or paddock', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Box')])]
    public function store(SaveBoxRequest $request, StableHandler $handler): JsonResponse
    {
        Gate::authorize('create', StableBox::class);

        return $this->createdResponse(new BoxResource($handler->createBox($request->validated())), $this->message('box_saved'));
    }

    #[OA\Put(path: '/api/v1/equine/stable/boxes/{id}', operationId: 'equineStableBoxesUpdate', summary: 'Change zone, status or note of a box', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Box')])]
    public function update(SaveBoxRequest $request, string $id, StableHandler $handler): JsonResponse
    {
        Gate::authorize('update', StableBox::query()->findOrFail($id));

        return $this->successResponse(new BoxResource($handler->updateBox($id, $request->validated())), $this->message('box_saved'));
    }

    #[OA\Post(path: '/api/v1/equine/stable/boxes/{id}/assign', operationId: 'equineStableBoxesAssign', summary: 'Assign a horse to a box (no horse empties it)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Box')])]
    public function assign(AssignBoxRequest $request, string $id, StableHandler $handler): JsonResponse
    {
        Gate::authorize('update', StableBox::query()->findOrFail($id));

        return $this->successResponse(new BoxResource($handler->assign($id, $request->validated('dossier_id'))), $this->message('box_assigned'));
    }

    #[OA\Get(path: '/api/v1/equine/stable/feeding-sheet', operationId: 'equineStableFeedingSheet', summary: 'Daily feeding sheet of the occupied boxes', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Feeding sheet')])]
    public function feedingSheet(StableQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', StableBox::class);

        return $this->successResponse($queries->feedingSheet(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/equine/stable/diary', operationId: 'equineStableDiaryIndex', summary: 'Daily stable diary (filter by box_id, date)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Diary')])]
    public function diary(StableQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', StableDiaryEntry::class);
        $box = request()->query('box_id');
        $date = request()->query('date');

        return $this->successResponse(DiaryResource::collection($queries->diary($box === null ? null : (string) $box, $date === null ? null : (string) $date)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/equine/stable/diary', operationId: 'equineStableDiaryStore', summary: 'Add a diary entry', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Diary entry')])]
    public function addDiary(DiaryRequest $request, StableHandler $handler): JsonResponse
    {
        Gate::authorize('create', StableDiaryEntry::class);
        $data = $request->validated();

        return $this->createdResponse(new DiaryResource($handler->addDiaryEntry($data['box_id'], $data['dossier_id'] ?? null, $data['entry_date'], $data['entry'], $this->userId())), $this->message('diary_saved'));
    }
}
