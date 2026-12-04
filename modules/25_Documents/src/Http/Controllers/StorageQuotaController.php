<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Documents\Http\Requests\UpdateStorageQuotaRequest;
use Modules\Documents\Services\DocumentAccess;
use Modules\Documents\Services\StorageQuota;
use OpenApi\Attributes as OA;

/**
 * Storage usage and quota of the document vault of the tenant.
 */
final class StorageQuotaController extends Controller
{
    use ApiResponse;

    /**
     * Inject the collaborators.
     */
    public function __construct(private readonly StorageQuota $quota, private readonly DocumentAccess $access) {}

    /**
     * Show usage.
     */
    #[OA\Get(
        path: '/api/v1/dms/storage',
        operationId: 'getDmsStorageUsage',
        description: 'Physical (deduplicated) and logical bytes of the vault against the quota of the tenant, for the usage indicator.',
        summary: 'Storage usage and quota',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Document Management'],
        responses: [
            new OA\Response(response: 200, description: 'Usage', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'object')])),
        ]
    )]
    public function show(): JsonResponse
    {
        return $this->successResponse($this->quota->usage());
    }

    /**
     * Change the quota.
     */
    #[OA\Put(
        path: '/api/v1/dms/storage',
        operationId: 'updateDmsStorageQuota',
        description: 'Sets the quota of the vault in bytes (null for unlimited). Owners and administrators only.',
        summary: 'Change the storage quota',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'quota_bytes', type: 'integer', nullable: true)])),
        tags: ['Document Management'],
        responses: [
            new OA\Response(response: 200, description: 'Usage after the change', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'object')])),
            new OA\Response(response: 403, description: 'Forbidden', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function update(UpdateStorageQuotaRequest $request): JsonResponse
    {
        $this->access->assertManager($request->user());
        $this->quota->setQuota($request->validated('quota_bytes'));

        return $this->successResponse($this->quota->usage(), 'Quota updated');
    }
}
