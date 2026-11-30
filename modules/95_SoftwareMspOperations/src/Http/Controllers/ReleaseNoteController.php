<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\ReleaseNoteService;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\ActionRequest;
use Modules\SoftwareMspOperations\Http\Requests\SaveReleaseNoteRequest;
use Modules\SoftwareMspOperations\Http\Resources\ReleaseNoteResource;
use Modules\SoftwareMspOperations\Models\MspReleaseNote;
use OpenApi\Attributes as OA;

/**
 * Release notes the software house / MSP publishes to its customers.
 */
final class ReleaseNoteController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/release-notes', operationId: 'mspReleaseNotesIndex', summary: 'Release notes', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Notes')])]
    public function index(Request $request, ReleaseNoteService $notes): JsonResponse
    {
        Gate::authorize('viewAny', MspReleaseNote::class);

        return $this->listed(ReleaseNoteResource::collection($notes->list($request->query('status') !== null ? (string) $request->query('status') : null))->resolve());
    }

    #[OA\Post(path: '/api/v1/msp/release-notes', operationId: 'mspReleaseNotesStore', summary: 'Create a release note', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Note')])]
    public function store(SaveReleaseNoteRequest $request, ReleaseNoteService $notes): JsonResponse
    {
        Gate::authorize('create', MspReleaseNote::class);

        return $this->createdResponse(new ReleaseNoteResource($notes->create($request->validated(), $this->userId())), $this->message('release_note_saved'));
    }

    #[OA\Put(path: '/api/v1/msp/release-notes/{id}', operationId: 'mspReleaseNotesUpdate', summary: 'Change a release note', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Note')])]
    public function update(string $id, SaveReleaseNoteRequest $request, ReleaseNoteService $notes): JsonResponse
    {
        Gate::authorize('update', $notes->find($id));

        return $this->successResponse(new ReleaseNoteResource($notes->update($id, $request->validated(), $this->userId())), $this->message('release_note_saved'));
    }

    #[OA\Delete(path: '/api/v1/msp/release-notes/{id}', operationId: 'mspReleaseNotesDestroy', summary: 'Delete a release note', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ReleaseNoteService $notes): JsonResponse
    {
        Gate::authorize('delete', $notes->find($id));
        $notes->delete($id, $this->userId());

        return $this->successResponse(null, $this->message('release_note_deleted'));
    }

    #[OA\Post(path: '/api/v1/msp/release-notes/{id}/publish', operationId: 'mspReleaseNotesPublish', summary: 'Publish a release note to the customers', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Note')])]
    public function publish(string $id, ActionRequest $request, ReleaseNoteService $notes): JsonResponse
    {
        Gate::authorize('update', $notes->find($id));

        return $this->successResponse(new ReleaseNoteResource($notes->publish($id, $this->userId())), $this->message('release_note_published'));
    }
}
