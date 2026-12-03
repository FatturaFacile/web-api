<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\MultiBranch\Application\Commands\AllocateChronologicalBranchDocumentNumberCommand;
use Modules\MultiBranch\Application\Handlers\AllocateChronologicalBranchDocumentNumberHandler;
use Modules\MultiBranch\Application\Services\SequenceService;
use Modules\MultiBranch\Http\Controllers\Concerns\InteractsWithMultiBranch;
use Modules\MultiBranch\Http\Requests\AllocateNumberRequest;
use Modules\MultiBranch\Http\Requests\ListFilterRequest;
use Modules\MultiBranch\Http\Requests\PreviewSequenceRequest;
use Modules\MultiBranch\Http\Requests\SaveSequenceRequest;
use Modules\MultiBranch\Http\Resources\SequenceResource;
use Modules\MultiBranch\Models\SectionalDocumentSequence;
use OpenApi\Attributes as OA;

/**
 * Sectional document sequences of the branches and the allocation of the next number.
 */
final class SequenceController extends Controller
{
    use ApiResponse;
    use InteractsWithMultiBranch;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/multi-branch/sequences', operationId: 'multiBranchSequencesIndex', summary: 'Sectional sequences', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Sequences')])]
    public function index(ListFilterRequest $request, SequenceService $service): JsonResponse
    {
        Gate::authorize('viewAny', SectionalDocumentSequence::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), SequenceResource::class);
    }

    #[OA\Post(path: '/api/v1/multi-branch/sequences', operationId: 'multiBranchSequencesStore', summary: 'Create a sectional sequence', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 201, description: 'Sequence')])]
    public function store(SaveSequenceRequest $request, SequenceService $service): JsonResponse
    {
        Gate::authorize('create', SectionalDocumentSequence::class);

        return $this->createdResponse(new SequenceResource($service->create($request->validated())), $this->message('sequence_saved'));
    }

    #[OA\Post(path: '/api/v1/multi-branch/sequences/preview', operationId: 'multiBranchSequencesPreview', summary: 'Live preview of a prefix pattern', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Example numbers')])]
    public function preview(PreviewSequenceRequest $request, SequenceService $service): JsonResponse
    {
        Gate::authorize('viewAny', SectionalDocumentSequence::class);

        return $this->successResponse($service->preview($request->validated()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/multi-branch/sequences/allocate', operationId: 'multiBranchSequencesAllocate', summary: 'Allocate the next number of a sequence (atomic, chronologically checked)', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 201, description: 'Allocated number')])]
    public function allocate(AllocateNumberRequest $request, AllocateChronologicalBranchDocumentNumberHandler $handler): JsonResponse
    {
        Gate::authorize('create', SectionalDocumentSequence::class);
        $data = $request->validated();

        $number = $handler->handle(new AllocateChronologicalBranchDocumentNumberCommand(
            documentDate: $data['document_date'],
            sequenceId: $data['sequence_id'] ?? null,
            branchId: $data['branch_id'] ?? null,
            documentType: $data['document_type'] ?? null,
            fiscalYear: isset($data['fiscal_year']) ? (int) $data['fiscal_year'] : null,
            activityId: $data['separate_vat_activity_art36_id'] ?? null,
            userId: $this->userId(),
        ));

        return $this->createdResponse($number->toArray(), $this->message('number_allocated'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/sequences/{id}', operationId: 'multiBranchSequencesShow', summary: 'A sequence', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Sequence')])]
    public function show(string $id, SequenceService $service): JsonResponse
    {
        $sequence = $service->find($id);
        Gate::authorize('view', $sequence);

        return $this->successResponse(new SequenceResource($sequence), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/multi-branch/sequences/{id}', operationId: 'multiBranchSequencesUpdate', summary: 'Change a sequence', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Sequence')])]
    public function update(SaveSequenceRequest $request, string $id, SequenceService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new SequenceResource($service->update($id, $request->validated())), $this->message('sequence_saved'));
    }

    #[OA\Delete(path: '/api/v1/multi-branch/sequences/{id}', operationId: 'multiBranchSequencesDestroy', summary: 'Delete a sequence that has issued no number', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, SequenceService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('sequence_deleted'));
    }
}
