<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BulkOperations\Http\Requests\ImportOptionsRequest;
use Modules\BulkOperations\Http\Requests\UploadImportRequest;
use Modules\BulkOperations\Http\Resources\BulkOperationResource;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Policies\BulkOperationsPolicy;
use Modules\BulkOperations\Services\ImportService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Guided import: upload and analysis of the file, instant preview, full dry-run and the start of the asynchronous import.
 */
final class ImportController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(
        path: '/api/v1/bulk-operations/imports',
        operationId: 'bulkOperationsImportsStore',
        summary: 'Upload an import file: detects delimiter and encoding, reads the header and suggests the column mapping',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 201, description: 'Import created')]
    )]
    public function store(UploadImportRequest $request, ImportService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $validated = $request->validated();
        $result = $service->createImport(
            $request->user(),
            (string) $validated['entity'],
            $request->file('file'),
            isset($validated['delimiter']) ? (string) $validated['delimiter'] : null,
            isset($validated['encoding']) ? (string) $validated['encoding'] : null,
        );

        return $this->createdResponse(
            array_merge((new BulkOperationResource($result['operation']))->resolve(), ['file' => $result['file'], 'suggested_mapping' => $result['suggested_mapping']]),
            __('bulk_operations.import_uploaded'),
        );
    }

    #[OA\Post(
        path: '/api/v1/bulk-operations/imports/{id}/preview',
        operationId: 'bulkOperationsImportsPreview',
        summary: 'Validate the first rows with the chosen mapping and options (or queue the full dry-run) without writing anything',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Preview'), new OA\Response(response: 202, description: 'Dry-run queued')]
    )]
    public function preview(string $id, ImportOptionsRequest $request, ImportService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = BulkOperation::query()->findOrFail($id);
        $input = $request->validated();

        if ($request->boolean('full_dry_run')) {
            $queued = $service->startDryRun($operation, $input);

            return $this->successResponse([
                'columns' => [], 'rows' => [], 'summary' => ['checked' => 0, 'valid' => 0, 'warnings' => 0, 'errors' => 0, 'duplicates' => 0],
                'dry_run' => null, 'operation' => new BulkOperationResource($queued),
            ], __('bulk_operations.dry_run_started'), Response::HTTP_ACCEPTED);
        }

        $preview = $service->preview($operation, $input);
        $preview['operation'] = new BulkOperationResource($preview['operation']);

        return $this->successResponse($preview, __('bulk_operations.preview_ready'));
    }

    #[OA\Post(
        path: '/api/v1/bulk-operations/imports/{id}/start',
        operationId: 'bulkOperationsImportsStart',
        summary: 'Start the asynchronous import of the whole file (chunked, queued, resumable progress)',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 202, description: 'Import queued')]
    )]
    public function start(string $id, ImportOptionsRequest $request, ImportService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = $service->startImport(BulkOperation::query()->findOrFail($id), $request->validated());

        return $this->successResponse(new BulkOperationResource($operation), __('bulk_operations.import_started'), Response::HTTP_ACCEPTED);
    }
}
