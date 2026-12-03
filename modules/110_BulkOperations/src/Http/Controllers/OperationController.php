<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;
use Modules\BulkOperations\Http\Requests\OperationListRequest;
use Modules\BulkOperations\Http\Requests\ResolveDuplicateRequest;
use Modules\BulkOperations\Http\Resources\BulkOperationResource;
use Modules\BulkOperations\Http\Resources\DuplicateReviewResource;
use Modules\BulkOperations\Models\BulkDuplicateReview;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Policies\BulkOperationsPolicy;
use Modules\BulkOperations\Services\ImportService;
use Modules\BulkOperations\Services\Io\ErrorReportBuilder;
use Modules\BulkOperations\Services\Snapshot\RollbackService;
use Modules\BulkOperations\Support\BulkStorage;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\BinaryFileResponse;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Operation history: progress polling, error report and export downloads, rollback and the duplicates parked for review.
 */
final class OperationController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(
        path: '/api/v1/bulk-operations/operations',
        operationId: 'bulkOperationsOperationsIndex',
        summary: 'List the import, export, bulk update and merge operations (newest first)',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Operations')]
    )]
    public function index(OperationListRequest $request): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $page = BulkOperation::query()
            ->with('user')
            ->when($request->query('type'), fn ($query, string $type) => $query->where('type', $type))
            ->when($request->query('status'), fn ($query, string $status) => $query->where('status', $status))
            ->when($request->query('entity_type'), fn ($query, string $entity) => $query->where('entity_type', $entity))
            ->orderByDesc('created_at')
            ->orderByDesc('id')
            ->paginate((int) $request->query('per_page', 20));

        return $this->successResponse(
            BulkOperationResource::collection($page->items()),
            __('bulk_operations.operations_listed'),
            meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()],
        );
    }

    #[OA\Get(
        path: '/api/v1/bulk-operations/operations/{id}',
        operationId: 'bulkOperationsOperationsShow',
        summary: 'Progress and result of one operation (polled by the interface while it runs)',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Operation')]
    )]
    public function show(string $id): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        return $this->successResponse(new BulkOperationResource(BulkOperation::query()->with('user')->findOrFail($id)), __('bulk_operations.operation_loaded'));
    }

    #[OA\Get(
        path: '/api/v1/bulk-operations/operations/{id}/error-report',
        operationId: 'bulkOperationsOperationsErrorReport',
        summary: 'Download the error report (every rejected row with raw values, failing columns and localized messages) as CSV or XLSX',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Error report file')]
    )]
    public function errorReport(string $id, OperationListRequest $request, ErrorReportBuilder $builder, BulkStorage $storage): BinaryFileResponse|StreamedResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = BulkOperation::query()->findOrFail($id);
        $format = $request->query('format') === 'xlsx' ? 'xlsx' : 'csv';
        $name = sprintf('error-report-%s-%s.%s', $operation->entity_type, substr($operation->id, 0, 8), $format);

        if ($format === 'csv' && $storage->exists($operation->error_report_path)) {
            return $storage->disk()->download((string) $operation->error_report_path, $name);
        }

        abort_unless($operation->error_rows > 0 || $operation->meta('dry_run.errors', 0) > 0, 404);

        $path = $storage->temporaryPath('.'.$format);
        $builder->build($operation, $path, $format, app()->getLocale());

        return response()->download($path, $name)->deleteFileAfterSend(true);
    }

    #[OA\Get(
        path: '/api/v1/bulk-operations/operations/{id}/download',
        operationId: 'bulkOperationsOperationsDownload',
        summary: 'Download the file produced by an export operation',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Export file')]
    )]
    public function download(string $id, BulkStorage $storage): StreamedResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = BulkOperation::query()->findOrFail($id);
        abort_unless($operation->type === BulkOperationType::Export && $storage->exists($operation->output_path), 404);

        return $storage->disk()->download((string) $operation->output_path, (string) $operation->file_name);
    }

    #[OA\Post(
        path: '/api/v1/bulk-operations/operations/{id}/rollback',
        operationId: 'bulkOperationsOperationsRollback',
        summary: 'Atomically undo an import or a bulk update from its snapshots',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Operation rolled back'), new OA\Response(response: 409, description: 'Not reversible or blocked by dependent records')]
    )]
    public function rollback(string $id, RollbackService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ROLLBACK);

        $operation = $service->rollback(BulkOperation::query()->findOrFail($id), request()->user());

        return $this->successResponse(new BulkOperationResource($operation), __('bulk_operations.rolled_back'));
    }

    #[OA\Get(
        path: '/api/v1/bulk-operations/operations/{id}/duplicates',
        operationId: 'bulkOperationsOperationsDuplicates',
        summary: 'Rows of an import parked by the flag-for-review strategy',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Duplicate reviews')]
    )]
    public function duplicates(string $id): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = BulkOperation::query()->findOrFail($id);

        return $this->successResponse(DuplicateReviewResource::collection($operation->duplicateReviews()->get()), __('bulk_operations.reviews_listed'));
    }

    #[OA\Post(
        path: '/api/v1/bulk-operations/operations/{id}/duplicates/{reviewId}/resolve',
        operationId: 'bulkOperationsOperationsDuplicatesResolve',
        summary: 'Resolve a parked duplicate: merge it into the existing record, keep both, or dismiss it',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Duplicate resolved')]
    )]
    public function resolveDuplicate(string $id, string $reviewId, ResolveDuplicateRequest $request, ImportService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $operation = BulkOperation::query()->findOrFail($id);
        $review = BulkDuplicateReview::query()->where('bulk_operation_id', $operation->id)->findOrFail($reviewId);
        $resolved = $service->resolveDuplicate($operation, $review, (string) $request->validated('action'), $request->user());

        return $this->successResponse(new DuplicateReviewResource($resolved), __('bulk_operations.duplicate_resolved'));
    }
}
