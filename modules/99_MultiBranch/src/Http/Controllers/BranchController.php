<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\MultiBranch\Application\Services\BranchService;
use Modules\MultiBranch\Http\Controllers\Concerns\InteractsWithMultiBranch;
use Modules\MultiBranch\Http\Requests\ListFilterRequest;
use Modules\MultiBranch\Http\Requests\SaveBranchRequest;
use Modules\MultiBranch\Http\Resources\BranchResource;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use OpenApi\Attributes as OA;

/**
 * Branches / local units of the company (head office, ZEFIX / REA branches, shops, warehouse hubs).
 */
final class BranchController extends Controller
{
    use ApiResponse;
    use InteractsWithMultiBranch;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/multi-branch/branches', operationId: 'multiBranchBranchesIndex', summary: 'Branches and local units', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Branches')])]
    public function index(ListFilterRequest $request, BranchService $service): JsonResponse
    {
        Gate::authorize('viewAny', CompanyBranchLocation::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), BranchResource::class);
    }

    #[OA\Post(path: '/api/v1/multi-branch/branches', operationId: 'multiBranchBranchesStore', summary: 'Create a branch', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 201, description: 'Branch')])]
    public function store(SaveBranchRequest $request, BranchService $service): JsonResponse
    {
        Gate::authorize('create', CompanyBranchLocation::class);

        return $this->createdResponse(new BranchResource($service->create($request->validated(), $this->userId())), $this->message('branch_saved'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/branches/{id}', operationId: 'multiBranchBranchesShow', summary: 'A branch', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Branch')])]
    public function show(string $id, BranchService $service): JsonResponse
    {
        $branch = $service->find($id);
        Gate::authorize('view', $branch);

        return $this->successResponse(new BranchResource($branch), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/multi-branch/branches/{id}', operationId: 'multiBranchBranchesUpdate', summary: 'Change a branch', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Branch')])]
    public function update(SaveBranchRequest $request, string $id, BranchService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new BranchResource($service->update($id, $request->validated())), $this->message('branch_saved'));
    }

    #[OA\Delete(path: '/api/v1/multi-branch/branches/{id}', operationId: 'multiBranchBranchesDestroy', summary: 'Delete a branch that has issued no document', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, BranchService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('branch_deleted'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/branches/{id}/letterhead', operationId: 'multiBranchBranchesLetterhead', summary: 'Letterhead, language and payment details of the branch', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Letterhead')])]
    public function letterhead(string $id, BranchService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($service->letterhead($id), $this->message('loaded'));
    }
}
