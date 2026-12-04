<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\PosSale;
use Illuminate\Http\JsonResponse;
use Modules\FiscalRetail\Http\Requests\OfflineSalesRequest;
use Modules\FiscalRetail\Http\Requests\SyncConflictResolveRequest;
use Modules\FiscalRetail\Http\Resources\RetailSyncConflictResource;
use Modules\FiscalRetail\Models\RetailSyncConflict;
use Modules\FiscalRetail\Services\OfflineSaleSyncService;
use OpenApi\Attributes as OA;

/**
 * Offline-first synchronisation of the tills: batches of sales identified by `client_uuid`, and the conflicts a manager
 * has to settle.
 */
final class SyncController extends Controller
{
    #[OA\Post(path: '/api/v1/fiscal-retail/pos/sync/sales', operationId: 'syncRetailOfflineSales', description: 'Takes in the sales made offline, oldest first. Sending a sale again returns the sale already registered (status duplicate); a sale the server cannot accept becomes a conflict (status conflict) instead of an error, so the till can drop it from its queue.', summary: 'Synchronise offline sales', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Outcome of every sale: created, duplicate or conflict'),
        new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function sales(OfflineSalesRequest $request, OfflineSaleSyncService $sync): JsonResponse
    {
        $this->authorize('create', PosSale::class);
        $validated = $request->validated();

        $results = $sync->batch($validated['sales'], $validated['pos_terminal_id'] ?? null);

        return response()->json([
            'data' => $results,
            'meta' => [
                'created' => count(array_filter($results, static fn (array $row): bool => $row['status'] === 'created')),
                'duplicate' => count(array_filter($results, static fn (array $row): bool => $row['status'] === 'duplicate')),
                'conflict' => count(array_filter($results, static fn (array $row): bool => $row['status'] === 'conflict')),
            ],
        ]);
    }

    #[OA\Get(path: '/api/v1/fiscal-retail/pos/sync/conflicts', operationId: 'listRetailSyncConflicts', description: 'Offline sales the server could not accept, open ones first.', summary: 'List sync conflicts', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Conflicts'),
    ])]
    public function conflicts(): JsonResponse
    {
        $this->authorize('viewAny', RetailSyncConflict::class);

        $rows = RetailSyncConflict::query()->orderByRaw('CASE WHEN resolved_at IS NULL THEN 0 ELSE 1 END')->orderByDesc('created_at')->limit(200)->get();

        return response()->json(['data' => RetailSyncConflictResource::collection($rows)->resolve()]);
    }

    #[OA\Post(path: '/api/v1/fiscal-retail/pos/sync/conflicts/{id}/resolve', operationId: 'resolveRetailSyncConflict', description: 'Discards the offline sale or books it on an open session.', summary: 'Resolve a sync conflict', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Conflict resolved'),
        new OA\Response(response: 404, description: 'Not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 422, description: 'Already resolved, or the session cannot take the sale', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function resolve(SyncConflictResolveRequest $request, string $id, OfflineSaleSyncService $sync): JsonResponse
    {
        $conflict = RetailSyncConflict::query()->findOrFail($id);
        $this->authorize('update', $conflict);
        $validated = $request->validated();

        $resolved = $sync->resolve($conflict, $validated['action'], $validated['note'] ?? null, $request->user() !== null ? (string) $request->user()->getKey() : null, $validated['pos_session_id'] ?? null);

        return response()->json(['data' => (new RetailSyncConflictResource($resolved))->resolve()]);
    }
}
