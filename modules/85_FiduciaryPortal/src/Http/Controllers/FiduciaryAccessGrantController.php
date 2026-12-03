<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\FiduciaryPortal\Domain\Exceptions\FiduciaryAccessException;
use Modules\FiduciaryPortal\Http\Requests\AcceptFiduciaryInvitationRequest;
use Modules\FiduciaryPortal\Http\Requests\InviteFiduciaryRequest;
use Modules\FiduciaryPortal\Http\Requests\RevokeFiduciaryGrantRequest;
use Modules\FiduciaryPortal\Http\Resources\FiduciaryAccessGrantResource;
use Modules\FiduciaryPortal\Models\FiduciaryAccessGrant;
use Modules\FiduciaryPortal\Policies\FiduciaryPortalPolicy;
use Modules\FiduciaryPortal\Services\FiduciaryAccessGrantService;
use Modules\FiduciaryPortal\Services\FiduciaryAuditChainVerifier;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Client-scoped access grants of external accountants and verification of the fiduciary audit chain.
 */
final class FiduciaryAccessGrantController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly TenantContext $tenantContext, private readonly FiduciaryAccessGrantService $grants) {}

    #[OA\Get(
        path: '/api/v1/fiduciary-portal/access-grants',
        operationId: 'fiduciaryPortalAccessGrantsIndex',
        summary: 'List the access grants of external accountants of the active client',
        security: self::SECURITY,
        tags: ['Fiduciary Portal'],
        responses: [new OA\Response(response: 200, description: 'The grants')]
    )]
    public function index(): JsonResponse
    {
        Gate::authorize(FiduciaryPortalPolicy::ABILITY_MANAGE_GRANTS);

        return $this->successResponse(FiduciaryAccessGrantResource::collection(FiduciaryAccessGrant::query()->orderByDesc('created_at')->get())->resolve());
    }

    #[OA\Post(
        path: '/api/v1/fiduciary-portal/access-grants',
        operationId: 'fiduciaryPortalAccessGrantsStore',
        summary: 'Invite an external accountant with a scoped, expiring access grant',
        description: 'The invitation token is returned once in `invitation_token`; only its SHA-256 is stored. Delivering it to the invitee is the caller\'s responsibility.',
        security: self::SECURITY,
        tags: ['Fiduciary Portal'],
        responses: [new OA\Response(response: 201, description: 'The grant and its one-time token'), new OA\Response(response: 403, description: 'Not allowed to manage grants')]
    )]
    public function store(InviteFiduciaryRequest $request): JsonResponse
    {
        Gate::authorize(FiduciaryPortalPolicy::ABILITY_MANAGE_GRANTS);

        /** @var User $user */
        $user = $request->user();
        /** @var array{invitee_email: string, invitee_name?: string|null, role: string, access_level: string, scopes?: list<string>|null, period_from?: string|null, period_to?: string|null, expires_at: string} $data */
        $data = $request->validated();
        $result = $this->grants->invite((string) $this->tenantContext->getTenantId(), $user, $data);

        return $this->successResponse(
            (new FiduciaryAccessGrantResource($result['grant']))->resolve() + ['invitation_token' => $result['token']],
            __('fiduciary_portal.grant_invited'),
            Response::HTTP_CREATED,
        );
    }

    #[OA\Post(
        path: '/api/v1/fiduciary-portal/access-grants/{id}/revoke',
        operationId: 'fiduciaryPortalAccessGrantsRevoke',
        summary: 'Revoke an access grant',
        security: self::SECURITY,
        tags: ['Fiduciary Portal'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'The revoked grant'), new OA\Response(response: 404, description: 'Not found for this client')]
    )]
    public function revoke(RevokeFiduciaryGrantRequest $request, string $id): JsonResponse
    {
        Gate::authorize(FiduciaryPortalPolicy::ABILITY_MANAGE_GRANTS);

        /** @var User $user */
        $user = $request->user();
        $reason = $request->validated('reason');

        return $this->successResponse(
            (new FiduciaryAccessGrantResource($this->grants->revoke($id, $user, is_string($reason) ? $reason : null)))->resolve(),
            __('fiduciary_portal.grant_revoked'),
        );
    }

    #[OA\Post(
        path: '/api/v1/fiduciary-portal/access-grants/accept',
        operationId: 'fiduciaryPortalAccessGrantsAccept',
        summary: 'Accept an invitation with its one-time token',
        description: 'The authenticated user must be the invited e-mail. The user becomes a member of the client with the granted role.',
        security: [['bearerAuth' => []]],
        tags: ['Fiduciary Portal'],
        responses: [new OA\Response(response: 200, description: 'The accepted grant'), new OA\Response(response: 422, description: 'Invalid or expired invitation')]
    )]
    public function accept(AcceptFiduciaryInvitationRequest $request): JsonResponse
    {
        /** @var User $user */
        $user = $request->user();

        try {
            $grant = $this->grants->accept($user, (string) $request->validated('token'));
        } catch (FiduciaryAccessException $exception) {
            return $this->problemDetailsResponse('Invalid Invitation', $exception->getMessage(), Response::HTTP_UNPROCESSABLE_ENTITY);
        }

        return $this->successResponse((new FiduciaryAccessGrantResource($grant))->resolve() + ['tenant_id' => $grant->tenant_id], __('fiduciary_portal.grant_accepted'));
    }

    #[OA\Get(
        path: '/api/v1/fiduciary-portal/audit-chain/verify',
        operationId: 'fiduciaryPortalAuditChainVerify',
        summary: 'Verify the SHA-256 hash chain of the fiduciary audit log of the active client',
        security: self::SECURITY,
        tags: ['Fiduciary Portal'],
        responses: [new OA\Response(response: 200, description: 'The verification result')]
    )]
    public function verifyAuditChain(Request $request, FiduciaryAuditChainVerifier $verifier): JsonResponse
    {
        Gate::authorize(FiduciaryPortalPolicy::ABILITY_VIEW);

        return $this->successResponse($verifier->verify((string) $this->tenantContext->getTenantId()));
    }
}
