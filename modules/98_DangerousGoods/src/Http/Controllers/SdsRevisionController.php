<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DangerousGoods\Application\Services\SdsRevisionService;
use Modules\DangerousGoods\Http\Controllers\Concerns\InteractsWithDangerousGoods;
use Modules\DangerousGoods\Http\Requests\PublishSdsRevisionRequest;
use Modules\DangerousGoods\Http\Requests\UploadSdsRevisionRequest;
use Modules\DangerousGoods\Http\Resources\SdsRevisionResource;
use Modules\DangerousGoods\Models\SdsDocumentRevision;
use OpenApi\Attributes as OA;

/**
 * Revisions of the safety data sheets: upload, the audience of the twelve months dispatch and the publication.
 */
final class SdsRevisionController extends Controller
{
    use ApiResponse;
    use InteractsWithDangerousGoods;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/products/{id}/sds-revisions', operationId: 'productSdsRevisionsIndex', summary: 'Safety data sheet revisions of a product, newest first', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Revisions')])]
    public function index(string $id, SdsRevisionService $service): JsonResponse
    {
        Gate::authorize('viewAny', SdsDocumentRevision::class);

        return $this->successResponse(SdsRevisionResource::collection($service->forProduct($id, request()->query('language') !== null ? (string) request()->query('language') : null)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/products/{id}/sds-revisions', operationId: 'productSdsRevisionsStore', summary: 'Upload a safety data sheet PDF as a draft revision (SHA-256 computed on the file)', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 201, description: 'Revision')])]
    public function store(UploadSdsRevisionRequest $request, string $id, SdsRevisionService $service): JsonResponse
    {
        Gate::authorize('create', SdsDocumentRevision::class);
        $revision = $service->create($id, $request->file('file'), $request->safe()->except('file'), $this->userId());

        return $this->createdResponse(new SdsRevisionResource($revision), $this->message('revision_saved'));
    }

    #[OA\Get(path: '/api/v1/sds-revisions/{id}/audience', operationId: 'sdsRevisionAudience', summary: 'Customers of the last twelve months that receive the revision when it is published', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Audience counts')])]
    public function audience(string $id, SdsRevisionService $service): JsonResponse
    {
        Gate::authorize('viewAny', SdsDocumentRevision::class);

        return $this->successResponse($service->audience($id), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/sds-revisions/{id}/publish', operationId: 'sdsRevisionPublish', summary: 'Publish a draft revision: supersede the active one and send it to the customers of the last twelve months', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Revision')])]
    public function publish(PublishSdsRevisionRequest $request, string $id, SdsRevisionService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new SdsRevisionResource($service->publish($id, $this->userId())), $this->message('revision_published'));
    }
}
