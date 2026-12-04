<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\PortalDecisionRequest;
use Modules\SupplierPortal\Http\Resources\ProfileChangeResource;
use Modules\SupplierPortal\Models\SupplierProfileChange;
use Modules\SupplierPortal\Services\PortalProfileService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use OpenApi\Attributes as OA;

/**
 * Buyer side: the requests of suppliers to change their company data, to approve or refuse.
 */
final class ProfileChangeReviewController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly PortalProfileService $profiles, private readonly SupplierActivityLogger $activity) {}

    #[OA\Get(path: '/api/v1/supplier-portal/profile-changes', operationId: 'listSupplierProfileChanges', description: 'Requests of suppliers to change their company data, newest first. Filters: status, supplier_id.', summary: 'List profile change requests', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['pending', 'approved', 'rejected'])),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'Requests', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SupplierProfileChange::class);
        $request->validate(['status' => ['nullable', Rule::in(SupplierProfileChange::Statuses)]]);

        return ProfileChangeResource::collection(
            SupplierProfileChange::query()
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('status'), static fn ($query) => $query->where('status', (string) $request->query('status')))
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->orderByDesc('created_at')
                ->gridPaginate($this->perPage())
        );
    }

    #[OA\Post(path: '/api/v1/supplier-portal/profile-changes/{id}/approve', operationId: 'approveSupplierProfileChange', description: 'Applies the requested company data to the supplier. Owners, administrators, procurement managers or supplier_portal.approve.', summary: 'Approve a profile change', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [new OA\Property(property: 'note', type: 'string')])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Approved', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function approve(PortalDecisionRequest $request, string $id): ProfileChangeResource
    {
        $change = $this->find($id);
        $this->authorize('decide', $change);
        $decided = $this->profiles->approve($change, (string) $this->userId(), $request->validated('note'));
        $this->activity->buyer($request, $this->tenantId(), (string) $decided->supplier_id, $this->userId(), 'profile_change_approved', 'profile_change', (string) $decided->id, $decided->current_values, $decided->requested_values);

        return new ProfileChangeResource($decided);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/profile-changes/{id}/reject', operationId: 'rejectSupplierProfileChange', description: 'Refuses the request with a reason; the company data does not change.', summary: 'Reject a profile change', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [new OA\Property(property: 'note', type: 'string')])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Rejected', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function reject(PortalDecisionRequest $request, string $id): ProfileChangeResource
    {
        $change = $this->find($id);
        $this->authorize('decide', $change);
        $decided = $this->profiles->reject($change, (string) $this->userId(), (string) $request->validated('note'));
        $this->activity->buyer($request, $this->tenantId(), (string) $decided->supplier_id, $this->userId(), 'profile_change_rejected', 'profile_change', (string) $decided->id);

        return new ProfileChangeResource($decided);
    }

    private function find(string $id): SupplierProfileChange
    {
        return SupplierProfileChange::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
