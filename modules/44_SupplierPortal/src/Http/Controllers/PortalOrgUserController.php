<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\SupplierPortal\Enums\PortalUserRole;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Http\Controllers\Concerns\ResolvesPortalPrincipal;
use Modules\SupplierPortal\Http\Requests\PortalUserInviteRequest;
use Modules\SupplierPortal\Http\Requests\PortalUserUpdateRequest;
use Modules\SupplierPortal\Http\Resources\PortalUserResource;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Services\PortalUserService;
use OpenApi\Attributes as OA;

/**
 * The users of the supplier organisation, managed by its own owners and administrators (bearer session required). Only
 * the users of the caller's own supplier are ever visible; only an owner manages owners and the organisation always keeps
 * an active owner.
 */
final class PortalOrgUserController extends Controller
{
    use ResolvesPortalPrincipal;

    public function __construct(private readonly PortalUserService $users) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/org/users', operationId: 'supplierPortalOrgUsers', description: 'The users of my organisation on the portal. Owners and administrators only.', summary: 'My organisation users', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Users', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $actor = $this->admin($request);

        return PortalUserResource::collection($this->users->listFor((string) $actor->supplier_id));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/org/users', operationId: 'supplierPortalOrgInviteUser', description: 'Invites a colleague: the user is created as INVITED and receives a one-time code and magic link by email. Roles: OWNER (owners only), ADMIN, ACCOUNTING, LOGISTICS, QUALITY.', summary: 'Invite a colleague', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'name', type: 'string'),
        new OA\Property(property: 'email', type: 'string', format: 'email'),
        new OA\Property(property: 'org_role', type: 'string', enum: ['OWNER', 'ADMIN', 'ACCOUNTING', 'LOGISTICS', 'QUALITY']),
        new OA\Property(property: 'locale', type: 'string', nullable: true),
    ])), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 201, description: 'User invited', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(PortalUserInviteRequest $request): JsonResponse
    {
        $actor = $this->admin($request);

        $user = $this->users->invite(
            $this->portalSupplier($request),
            (string) $request->validated('name'),
            (string) $request->validated('email'),
            PortalUserRole::from((string) $request->validated('org_role')),
            $request->validated('locale'),
            $actor,
            null,
            $request->ip(),
        );

        return (new PortalUserResource($user->refresh()))->response()->setStatusCode(201);
    }

    #[OA\Put(path: '/api/v1/supplier-self-service/org/users/{id}', operationId: 'supplierPortalOrgUpdateUser', description: 'Changes the name, role or language of a colleague.', summary: 'Update a colleague', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'name', type: 'string'),
        new OA\Property(property: 'org_role', type: 'string', enum: ['OWNER', 'ADMIN', 'ACCOUNTING', 'LOGISTICS', 'QUALITY']),
        new OA\Property(property: 'locale', type: 'string', nullable: true),
    ])), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'User updated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function update(PortalUserUpdateRequest $request, string $id): PortalUserResource
    {
        $actor = $this->admin($request);

        return new PortalUserResource($this->users->update($this->find($actor, $id), $request->validated(), $actor)->refresh());
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/org/users/{id}/suspend', operationId: 'supplierPortalOrgSuspendUser', description: 'Suspends a colleague: the sessions end at once. You cannot suspend yourself or the last owner.', summary: 'Suspend a colleague', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'User suspended', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function suspend(Request $request, string $id): PortalUserResource
    {
        $actor = $this->admin($request);

        return new PortalUserResource($this->users->suspend($this->find($actor, $id), $actor)->refresh());
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/org/users/{id}/reactivate', operationId: 'supplierPortalOrgReactivateUser', description: 'Reactivates a suspended colleague.', summary: 'Reactivate a colleague', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'User reactivated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function reactivate(Request $request, string $id): PortalUserResource
    {
        $actor = $this->admin($request);

        return new PortalUserResource($this->users->reactivate($this->find($actor, $id), $actor)->refresh());
    }

    /**
     * The logged in portal user, who must be an owner or administrator of the organisation.
     *
     * @throws SupplierQualificationException
     */
    private function admin(Request $request): SupplierPortalUser
    {
        $user = $this->portalUser($request);

        if (! $user->managesUsers()) {
            throw SupplierQualificationException::forbidden('portal_user_admin_required');
        }

        return $user;
    }

    private function find(SupplierPortalUser $actor, string $id): SupplierPortalUser
    {
        return SupplierPortalUser::query()->where('supplier_id', $actor->supplier_id)->findOrFail($id);
    }
}
