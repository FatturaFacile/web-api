<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Resources\ActivityLogResource;
use Modules\SupplierPortal\Models\SupplierActivityLog;
use OpenApi\Attributes as OA;

/**
 * Buyer side: the supplier activity log (who did what on the portal, from where, with the changed values).
 */
final class ActivityLogController extends Controller
{
    use InteractsWithSupplierPortal;

    #[OA\Get(path: '/api/v1/supplier-portal/activity-logs', operationId: 'listSupplierPortalActivity', description: 'Activity on the supplier portal, newest first: sign-ins, magic link redemptions, downloads, quotes, order confirmations and counter-proposals, shipping notices, documents, invoices, bank and profile changes, and the decisions of the buyer. Filters: supplier_id, action, actor_type.', summary: 'Supplier activity log', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'action', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        new OA\Parameter(name: 'actor_type', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['supplier', 'buyer'])),
    ], responses: [
        new OA\Response(response: 200, description: 'Entries', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SupplierActivityLog::class);

        return ActivityLogResource::collection(
            SupplierActivityLog::query()
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->when($request->filled('action'), static fn ($query) => $query->where('action', (string) $request->query('action')))
                ->when($request->filled('actor_type'), static fn ($query) => $query->where('actor_type', (string) $request->query('actor_type')))
                ->orderByDesc('created_at')
                ->paginate($this->perPage())
        );
    }
}
