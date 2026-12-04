<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\SupplierPortal\Enums\PortalUserRole;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\PortalUserInviteRequest;
use Modules\SupplierPortal\Http\Resources\PortalUserResource;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Services\PortalUserService;
use OpenApi\Attributes as OA;

/**
 * The portal users of the suppliers seen from the purchasing staff: who can log in for each supplier, invitations,
 * suspension and reactivation.
 */
final class PortalUserAdminController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly PortalUserService $users) {}

    #[OA\Get(path: '/api/v1/supplier-portal/suppliers/{supplierId}/portal-users', operationId: 'listSupplierPortalUsers', description: 'The people of a supplier who can log in to the supplier portal, with role, status, second factor and last login.', summary: 'List the portal users of a supplier', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalSupplierId')], responses: [
        new OA\Response(response: 200, description: 'Users', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function index(string $supplierId): AnonymousResourceCollection
    {
        $this->authorize('viewAny', DocumentRequirement::class);

        return PortalUserResource::collection($this->users->listFor((string) $this->supplier($supplierId)->id));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/suppliers/{supplierId}/portal-users', operationId: 'inviteSupplierPortalUser', description: 'Invites a person of the supplier to the portal: the user is created as INVITED and receives an email with a one-time code and magic link. Roles: OWNER, ADMIN, ACCOUNTING, LOGISTICS, QUALITY.', summary: 'Invite a portal user', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
        new OA\Property(property: 'name', type: 'string'),
        new OA\Property(property: 'email', type: 'string', format: 'email'),
        new OA\Property(property: 'org_role', type: 'string', enum: ['OWNER', 'ADMIN', 'ACCOUNTING', 'LOGISTICS', 'QUALITY']),
        new OA\Property(property: 'locale', type: 'string', enum: ['it', 'de', 'fr', 'en'], nullable: true),
    ])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalSupplierId')], responses: [
        new OA\Response(response: 201, description: 'User invited', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function invite(PortalUserInviteRequest $request, string $supplierId): JsonResponse
    {
        $this->authorize('managePortalUsers', SupplierPortalUser::class);
        $supplier = $this->supplier($supplierId);

        $user = $this->users->invite(
            $supplier,
            (string) $request->validated('name'),
            (string) $request->validated('email'),
            PortalUserRole::from((string) $request->validated('org_role')),
            $request->validated('locale'),
            null,
            $this->userId(),
            $request->ip(),
        );

        return (new PortalUserResource($user->refresh()))->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/portal-users/{id}/suspend', operationId: 'suspendSupplierPortalUser', description: 'Suspends a portal user: the sessions end at once and no code is sent any more.', summary: 'Suspend a portal user', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'User suspended', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function suspend(string $id): PortalUserResource
    {
        $this->authorize('managePortalUsers', SupplierPortalUser::class);

        return new PortalUserResource($this->users->suspend($this->find($id), null)->refresh());
    }

    #[OA\Post(path: '/api/v1/supplier-portal/portal-users/{id}/reactivate', operationId: 'reactivateSupplierPortalUser', description: 'Reactivates a suspended portal user (INVITED when the user never logged in, ACTIVE otherwise).', summary: 'Reactivate a portal user', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'User reactivated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function reactivate(string $id): PortalUserResource
    {
        $this->authorize('managePortalUsers', SupplierPortalUser::class);

        return new PortalUserResource($this->users->reactivate($this->find($id), null)->refresh());
    }

    #[OA\Post(path: '/api/v1/supplier-portal/portal-users/{id}/resend-invitation', operationId: 'resendSupplierPortalInvitation', description: 'Mails a new one-time code and magic link to a user who never logged in.', summary: 'Resend the invitation of a portal user', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Invitation sent', content: new OA\JsonContent(properties: [new OA\Property(property: 'sent', type: 'boolean')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function resendInvitation(Request $request, string $id): JsonResponse
    {
        $this->authorize('managePortalUsers', SupplierPortalUser::class);
        $this->users->resendInvitation($this->find($id), $request->ip());

        return response()->json(['sent' => true]);
    }

    private function find(string $id): SupplierPortalUser
    {
        return SupplierPortalUser::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
