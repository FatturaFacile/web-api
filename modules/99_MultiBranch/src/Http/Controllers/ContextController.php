<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\MultiBranch\Application\Services\BranchAssignmentService;
use Modules\MultiBranch\Http\Controllers\Concerns\InteractsWithMultiBranch;
use Modules\MultiBranch\Http\Requests\SaveAssignmentsRequest;
use Modules\MultiBranch\Models\UserBranchAssignment;
use OpenApi\Attributes as OA;

/**
 * The branch context of the signed-in user (header selector) and the assignment of the users to the branches.
 */
final class ContextController extends Controller
{
    use ApiResponse;
    use InteractsWithMultiBranch;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/multi-branch/context', operationId: 'multiBranchContext', summary: 'Branches the user may work in, default branch and consolidated access', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Branch context')])]
    public function show(BranchAssignmentService $service): JsonResponse
    {
        return $this->successResponse($service->context((string) $this->userId()), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/users/{userId}/branch-assignments', operationId: 'multiBranchAssignmentsShow', summary: 'Branch assignments of a user', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Assignments')])]
    public function assignments(string $userId, BranchAssignmentService $service): JsonResponse
    {
        Gate::authorize('viewAny', UserBranchAssignment::class);

        return $this->successResponse($service->forUser($userId)->map(static fn (UserBranchAssignment $row): array => [
            'id' => $row->id,
            'user_id' => $row->user_id,
            'branch_id' => $row->branch_id,
            'branch_code' => $row->branch?->branch_code,
            'is_default_branch' => $row->is_default_branch,
            'can_view_all_branches' => $row->can_view_all_branches,
        ])->values()->all(), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/multi-branch/users/{userId}/branch-assignments', operationId: 'multiBranchAssignmentsUpdate', summary: 'Replace the branch assignments of a user', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Assignments')])]
    public function updateAssignments(SaveAssignmentsRequest $request, string $userId, BranchAssignmentService $service): JsonResponse
    {
        Gate::authorize('create', UserBranchAssignment::class);

        return $this->successResponse($service->replace($userId, $request->validated('assignments'))->map(static fn (UserBranchAssignment $row): array => [
            'id' => $row->id,
            'user_id' => $row->user_id,
            'branch_id' => $row->branch_id,
            'branch_code' => $row->branch?->branch_code,
            'is_default_branch' => $row->is_default_branch,
            'can_view_all_branches' => $row->can_view_all_branches,
        ])->values()->all(), $this->message('assignments_saved'));
    }
}
