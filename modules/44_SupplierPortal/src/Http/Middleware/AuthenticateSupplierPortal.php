<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Middleware;

use App\Http\Responses\ApiResponse;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\Request;
use Modules\SupplierPortal\Services\PortalAuthService;
use Modules\SupplierPortal\Services\SupplierPortalAccessService;
use Symfony\Component\HttpFoundation\Response;
use Symfony\Component\HttpKernel\Exception\HttpExceptionInterface;

/**
 * Supplier portal endpoints. Two ways in, both resolving the same request attributes:
 *  - the personal token of the invitation mail in the X-Supplier-Token header (legacy link), or
 *  - the bearer session token (Authorization: Bearer ...) of a passwordless login.
 * Both set `portalSupplier` (the Supplier of the portal) and make the tenant of the token the active company;
 * a bearer session also sets `portalUser` (the SupplierPortalUser) and `portalSession`; a legacy token leaves them null.
 * Tokens travel in headers so that they stay out of URLs and access logs. A suspended user, a suspended supplier, an
 * expired or revoked session are all refused with 401.
 */
final class AuthenticateSupplierPortal
{
    use ApiResponse;

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly SupplierPortalAccessService $access,
        private readonly PortalAuthService $sessions,
    ) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        $legacy = (string) $request->header('X-Supplier-Token');
        $bearer = (string) $request->bearerToken();

        if ($legacy === '' && $bearer === '') {
            return $this->refuse(__('supplier_qualification.errors.portal_credentials_required'), 'portal_credentials_required');
        }

        $previous = $this->tenantContext->isExplicit() ? $this->tenantContext->getTenant() : null;

        try {
            if ($legacy !== '') {
                return $this->legacySession($request, $next, $legacy);
            }

            $resolved = $this->sessions->resolveSession($bearer);
            $tenant = $resolved === null ? null : Tenant::query()->find($resolved['user']->tenant_id);

            // A session obtained by exchanging a magic link is a personal token: the portal sends it as a bearer too.
            if ($resolved === null && $this->access->isPersonalToken($bearer)) {
                return $this->legacySession($request, $next, $bearer);
            }

            if ($resolved === null || $tenant === null) {
                return $this->refuse(__('supplier_qualification.errors.portal_session_invalid'), 'portal_session_invalid');
            }

            $this->tenantContext->setTenant($tenant);
            $request->attributes->set('portalSupplier', $resolved['supplier']);
            $request->attributes->set('portalUser', $resolved['user']);
            $request->attributes->set('portalSession', $resolved['session']);

            return $next($request);
        } finally {
            $previous === null ? $this->tenantContext->clear() : $this->tenantContext->setTenant($previous);
        }
    }

    /**
     * Personal token of the supplier (invitation mail or magic link session): no portal user, the token is the identity.
     *
     * @param  Closure(Request): (Response)  $next
     */
    private function legacySession(Request $request, Closure $next, string $token): Response
    {
        try {
            $resolved = $this->access->resolve($token);
        } catch (HttpExceptionInterface) {
            return $this->refuse(__('supplier_qualification.errors.portal_token_invalid'), 'portal_token_invalid');
        }

        $request->attributes->set('portalSupplier', $resolved['supplier']);
        $request->attributes->set('portalAccess', $resolved['access']);
        $request->attributes->set('portalUser', null);
        $request->attributes->set('portalSession', null);

        return $next($request);
    }

    private function refuse(string $detail, string $code): Response
    {
        return $this->problemDetailsResponse(title: 'Unauthenticated', detail: $detail, status: Response::HTTP_UNAUTHORIZED, invalidParams: [['code' => $code, 'params' => []]]);
    }
}
