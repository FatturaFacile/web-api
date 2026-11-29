<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Commands\RecordMareFollicularExamAndInseminationCommand;
use Modules\EquineVertical\Application\Handlers\ReproductionHandler;
use Modules\EquineVertical\Application\Queries\ClinicalQueries;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\CreateCycleRequest;
use Modules\EquineVertical\Http\Requests\FoalingRequest;
use Modules\EquineVertical\Http\Requests\RecordExamRequest;
use Modules\EquineVertical\Http\Resources\CycleResource;
use Modules\EquineVertical\Models\ReproductionCycle;
use OpenApi\Attributes as OA;

/**
 * Mare reproduction: breeding cycles and contracts, follicular exams with insemination and pregnancy checks, the foaling and the live foal guarantee.
 */
final class ReproductionController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/reproduction/cycles', operationId: 'equineCyclesIndex', summary: 'Breeding cycles (filter by mare_dossier_id)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Cycles')])]
    public function index(ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ReproductionCycle::class);
        $mare = request()->query('mare_dossier_id');

        return $this->successResponse(CycleResource::collection($queries->cycles($mare === null ? null : (string) $mare)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/equine/reproduction/cycles', operationId: 'equineCyclesStore', summary: 'Open a breeding cycle of a mare (LFG 48h, per dose or season contract)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Cycle')])]
    public function store(CreateCycleRequest $request, ReproductionHandler $handler): JsonResponse
    {
        Gate::authorize('create', ReproductionCycle::class);

        return $this->createdResponse(new CycleResource($handler->createCycle($request->validated())->load(['mare', 'exams'])), $this->message('cycle_saved'));
    }

    #[OA\Get(path: '/api/v1/equine/reproduction/cycles/{id}', operationId: 'equineCyclesShow', summary: 'One breeding cycle with its follicular exams', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Cycle')])]
    public function show(string $id, ClinicalQueries $queries): JsonResponse
    {
        $cycle = $queries->cycle($id);
        Gate::authorize('view', $cycle);

        return $this->successResponse(new CycleResource($cycle), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/equine/reproduction/cycles/{id}/exams', operationId: 'equineCyclesExam', summary: 'Record a follicular exam with the optional insemination and pregnancy check', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Cycle')])]
    public function exam(RecordExamRequest $request, string $id, ReproductionHandler $handler, ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->cycle($id));
        $cycle = $handler->recordExam(RecordMareFollicularExamAndInseminationCommand::fromArray($id, $request->validated()));

        return $this->successResponse(new CycleResource($cycle->load('mare')), $this->message('exam_saved'));
    }

    #[OA\Post(path: '/api/v1/equine/reproduction/cycles/{id}/foaling', operationId: 'equineCyclesFoaling', summary: 'Record the foaling (live foal guarantee billed when the foal is alive at 48 hours)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Cycle')])]
    public function foaling(FoalingRequest $request, string $id, ReproductionHandler $handler, ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->cycle($id));
        $data = $request->validated();
        $cycle = $handler->recordFoaling($id, $data['foaled_at'], (bool) $data['live_foal'], isset($data['alive_at_48h']) ? (bool) $data['alive_at_48h'] : null);

        return $this->successResponse(new CycleResource($cycle->load(['mare', 'exams'])), $this->message('foaling_saved'));
    }
}
