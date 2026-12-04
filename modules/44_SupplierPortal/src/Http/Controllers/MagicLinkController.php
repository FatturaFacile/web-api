<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\MagicLinkIssueRequest;
use Modules\SupplierPortal\Http\Resources\MagicLinkResource;
use Modules\SupplierPortal\Models\SupplierMagicLink;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use Modules\SupplierPortal\Services\SupplierMagicLinkService;
use OpenApi\Attributes as OA;

/**
 * Buyer side: enabling a supplier for the portal with scoped single-use magic links (login, request for quotation or
 * purchase order).
 */
final class MagicLinkController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly SupplierMagicLinkService $links, private readonly SupplierActivityLogger $activity) {}

    #[OA\Get(path: '/api/v1/supplier-portal/magic-links', operationId: 'listSupplierMagicLinks', description: 'The magic links sent to suppliers, newest first. Filter: supplier_id. The token is never returned.', summary: 'List magic links', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'Links', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SupplierMagicLink::class);

        return MagicLinkResource::collection(
            SupplierMagicLink::query()
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->orderByDesc('created_at')
                ->gridPaginate($this->perPage())
        );
    }

    #[OA\Post(path: '/api/v1/supplier-portal/magic-links', operationId: 'storeSupplierMagicLink', description: 'Mails a single-use link that opens the supplier portal on a login, a request for quotation the supplier was invited to, or one of its purchase orders. Earlier unused links for the same target are revoked; the link expires after the configured time.', summary: 'Send a magic link', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Supplier Portal'], responses: [
        new OA\Response(response: 201, description: 'Link sent', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(MagicLinkIssueRequest $request): JsonResponse
    {
        $this->authorize('create', SupplierMagicLink::class);
        $supplier = $this->supplier((string) $request->validated('supplier_id'));
        $link = $this->links->issue($supplier, (string) $request->validated('purpose'), $request->validated('subject_id'), $request->validated('email'), $this->userId());
        $this->activity->buyer($request, $this->tenantId(), (string) $supplier->id, $this->userId(), 'magic_link_sent', 'magic_link', (string) $link->id, [], ['purpose' => $link->purpose, 'subject_id' => $link->subject_id]);

        return (new MagicLinkResource($link))->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/magic-links/{id}/revoke', operationId: 'revokeSupplierMagicLink', description: 'Withdraws a link that was not used yet.', summary: 'Revoke a magic link', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Revoked', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function revoke(Request $request, string $id): MagicLinkResource
    {
        $link = SupplierMagicLink::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        $this->authorize('update', $link);
        $this->links->revoke($link);
        $this->activity->buyer($request, $this->tenantId(), (string) $link->supplier_id, $this->userId(), 'magic_link_revoked', 'magic_link', (string) $link->id);

        return new MagicLinkResource($link->refresh());
    }
}
