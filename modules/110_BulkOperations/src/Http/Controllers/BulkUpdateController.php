<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BulkOperations\Http\Requests\BulkUpdateRequest;
use Modules\BulkOperations\Http\Resources\BulkOperationResource;
use Modules\BulkOperations\Policies\BulkOperationsPolicy;
use Modules\BulkOperations\Services\Update\BulkUpdateService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

final class BulkUpdateController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(
        path: '/api/v1/bulk-operations/bulk-updates/preview',
        operationId: 'bulkOperationsBulkUpdatesPreview',
        summary: 'Preview a bulk update: number of affected records and before / after values of a sample',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Preview')]
    )]
    public function preview(BulkUpdateRequest $request, BulkUpdateService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        return $this->successResponse($service->preview($request->validated()), __('bulk_operations.update_preview_ready'));
    }

    #[OA\Post(
        path: '/api/v1/bulk-operations/bulk-updates',
        operationId: 'bulkOperationsBulkUpdatesStore',
        summary: 'Queue a bulk update on selected records; previous values are snapshotted so the operation can be rolled back',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 202, description: 'Bulk update queued')]
    )]
    public function store(BulkUpdateRequest $request, BulkUpdateService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = $service->create($request->user(), $request->validated());

        return $this->successResponse(new BulkOperationResource($operation), __('bulk_operations.update_started'), Response::HTTP_ACCEPTED);
    }
}
