<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BulkOperations\Http\Requests\DataQualityQueryRequest;
use Modules\BulkOperations\Http\Requests\MergeRecordsRequest;
use Modules\BulkOperations\Http\Requests\SaveQualityRulesRequest;
use Modules\BulkOperations\Http\Resources\BulkOperationResource;
use Modules\BulkOperations\Policies\BulkOperationsPolicy;
use Modules\BulkOperations\Services\Quality\DataQualityService;
use OpenApi\Attributes as OA;

/**
 * Data quality rules of the tenant, the audit of the stored records, the duplicate groups and the safe merge.
 */
final class DataQualityController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(
        path: '/api/v1/bulk-operations/data-quality/rules',
        operationId: 'bulkOperationsDataQualityRules',
        summary: 'Normalization, integrity and deduplication rules of an entity with the tenant configuration',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Rules')]
    )]
    public function rules(DataQualityQueryRequest $request, DataQualityService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        return $this->successResponse(['rules' => $service->rules((string) $request->query('entity'))], __('bulk_operations.rules_loaded'));
    }

    #[OA\Put(
        path: '/api/v1/bulk-operations/data-quality/rules',
        operationId: 'bulkOperationsDataQualitySaveRules',
        summary: 'Enable, disable or re-grade the data quality rules of an entity for the tenant',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Rules saved')]
    )]
    public function saveRules(SaveQualityRulesRequest $request, DataQualityService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $validated = $request->validated();

        return $this->successResponse(['rules' => $service->saveRules((string) $validated['entity_type'], (array) $validated['rules'])], __('bulk_operations.rules_saved'));
    }

    #[OA\Get(
        path: '/api/v1/bulk-operations/data-quality/audit',
        operationId: 'bulkOperationsDataQualityAudit',
        summary: 'Scan the stored records of an entity for integrity issues and duplicates; returns the quality score',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Audit')]
    )]
    public function audit(DataQualityQueryRequest $request, DataQualityService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        return $this->successResponse($service->audit((string) $request->query('entity')), __('bulk_operations.audit_completed'));
    }

    #[OA\Get(
        path: '/api/v1/bulk-operations/data-quality/duplicates',
        operationId: 'bulkOperationsDataQualityDuplicates',
        summary: 'Groups of duplicate records of an entity for a dedupe key, with the records of each group side by side',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Duplicate groups')]
    )]
    public function duplicates(DataQualityQueryRequest $request, DataQualityService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $perPage = (int) $request->query('per_page', 20);
        $result = $service->duplicates((string) $request->query('entity'), (string) $request->query('key'), (int) $request->query('page', 1), $perPage);

        return $this->successResponse(
            $result['groups'],
            __('bulk_operations.duplicates_listed'),
            meta: ['current_page' => $result['page'], 'last_page' => max(1, (int) ceil($result['total'] / $perPage)), 'per_page' => $perPage, 'total' => $result['total']],
        );
    }

    #[OA\Post(
        path: '/api/v1/bulk-operations/data-quality/merge',
        operationId: 'bulkOperationsDataQualityMerge',
        summary: 'Merge duplicate records into a survivor: field choices applied, references repointed, duplicates removed',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Records merged'), new OA\Response(response: 409, description: 'Merge failed')]
    )]
    public function merge(MergeRecordsRequest $request, DataQualityService $service): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        $validated = $request->validated();
        $operation = $service->merge(
            $request->user(),
            (string) $validated['entity'],
            (string) $validated['survivor_id'],
            array_values(array_map('strval', (array) $validated['duplicate_ids'])),
            array_map('strval', (array) ($validated['field_choices'] ?? [])),
        );

        return $this->successResponse(new BulkOperationResource($operation), __('bulk_operations.merged'));
    }
}
