<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\User;
use Illuminate\Http\JsonResponse;
use Modules\HumanResources\Http\Requests\MasterData\StoreDocumentVersionRequest;
use Modules\HumanResources\Http\Resources\EmployeeDocumentResource;
use Modules\HumanResources\Models\EmployeeDocument;
use Modules\HumanResources\Services\EmployeeDocumentService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Versions of the contract, amendment and payslip files of the personnel file. A specific version is downloaded with
 * GET /api/v1/hr/employee-documents/{id}/download using the id of that version.
 */
final class EmployeeDocumentVersionController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly EmployeeDocumentService $documents) {}

    #[OA\Get(path: '/api/v1/hr/employee-documents/{id}/versions', operationId: 'listHrEmployeeDocumentVersions', summary: 'Version history of a personnel file document', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Documents'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The versions, oldest first')])]
    public function index(string $id): JsonResponse
    {
        return $this->successResponse(EmployeeDocumentResource::collection($this->documents->versions(EmployeeDocument::query()->findOrFail($id))));
    }

    #[OA\Post(path: '/api/v1/hr/employee-documents/{id}/versions', operationId: 'storeHrEmployeeDocumentVersion', summary: 'Upload a new version of a contract, amendment or payslip', description: 'The previous versions are kept; only the latest version can be superseded.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Documents'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'The new version'), new OA\Response(response: 422, description: 'Not a versioned type or not the latest version')])]
    public function store(StoreDocumentVersionRequest $request, string $id): JsonResponse
    {
        /** @var User $actor */
        $actor = $request->user();
        $version = $this->documents->addVersion(EmployeeDocument::query()->findOrFail($id), $request->file('file'), $request->safe()->except('file'), $actor);

        return $this->successResponse(new EmployeeDocumentResource($version), statusCode: Response::HTTP_CREATED);
    }
}
