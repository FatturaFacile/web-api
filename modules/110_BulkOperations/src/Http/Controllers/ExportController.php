<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BulkOperations\Http\Requests\ExportRequest;
use Modules\BulkOperations\Http\Resources\BulkOperationResource;
use Modules\BulkOperations\Policies\BulkOperationsPolicy;
use Modules\BulkOperations\Services\ExportService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

final class ExportController extends Controller
{
    use ApiResponse;

    #[OA\Post(
        path: '/api/v1/bulk-operations/exports',
        operationId: 'bulkOperationsExportsStore',
        summary: 'Queue the export of an entity to CSV or XLSX (chosen columns and filters); the file is downloaded when the operation completes',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 202, description: 'Export queued')]
    )]
    public function store(ExportRequest $request, ExportService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = $service->create($request->user(), $request->validated());

        return $this->successResponse(new BulkOperationResource($operation), __('bulk_operations.export_started'), Response::HTTP_ACCEPTED);
    }
}
