<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Response;
use Modules\RmaEngine\Application\Services\RmaPhotoStorage;
use Modules\RmaEngine\Http\Controllers\Concerns\InteractsWithRma;
use Modules\RmaEngine\Http\Requests\UploadPhotosRequest;
use Modules\RmaEngine\Models\RmaAuthorization;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\BinaryFileResponse;

/**
 * Evidence photos of returns: upload (customer or warehouse) and download.
 */
final class PhotoController extends Controller
{
    use InteractsWithRma;

    public function __construct(private readonly RmaPhotoStorage $photos) {}

    #[OA\Post(path: '/api/v1/rma-engine/photos', operationId: 'rmaEnginePhotoUpload', summary: 'Upload evidence photos; the returned metadata goes on the return lines or the inspection', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['RmaEngine'], responses: [new OA\Response(response: 201, description: 'Stored photos')])]
    public function store(UploadPhotosRequest $request): JsonResponse
    {
        $this->authorize('create', RmaAuthorization::class);

        return $this->createdResponse($this->photos->store($this->tenantId(), $request->file('photos'), (string) $request->validated('kind', 'customer')));
    }

    #[OA\Get(path: '/api/v1/rma-engine/photos', operationId: 'rmaEnginePhotoDownload', summary: 'Download a stored photo by its path', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['RmaEngine'], parameters: [new OA\Parameter(name: 'path', in: 'query', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Image')])]
    public function show(Request $request): BinaryFileResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);

        return Response::file($this->photos->read($this->tenantId(), (string) $request->query('path')));
    }
}
