<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Http\Middleware;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FiduciaryPortal\Domain\Enums\FiduciarySection;
use Modules\FiduciaryPortal\Services\FiduciaryAccessGrantService;
use Modules\FiduciaryPortal\Services\FiduciaryAuditService;
use Symfony\Component\HttpFoundation\Response;

/**
 * External accountants (roles in `fiduciary_portal.grant_required_roles`) reach a client's portal only through an active
 * access grant that covers the section, the read/write level and the requested period. Refusals are audited.
 */
final readonly class EnforceFiduciaryAccessGrant
{
    public function __construct(
        private TenantContext $tenantContext,
        private FiduciaryAccessGrantService $grants,
        private FiduciaryAuditService $audit,
    ) {}

    public function handle(Request $request, Closure $next): Response
    {
        $user = $request->user();
        $tenantId = $this->tenantContext->getTenantId();

        if (! $user instanceof User || $tenantId === null) {
            return $next($request);
        }

        $routeName = $request->route()?->getName();
        $reason = $this->grants->denialReason(
            $user, $tenantId, FiduciarySection::fromRouteName($routeName), $request->method(), $request->input(),
            $request->route('id') !== null ? (string) $request->route('id') : null, $routeName,
        );

        if ($reason === null) {
            return $next($request);
        }

        $this->audit->record($tenantId, 'access_denied', "Access refused: {$reason}.", $user, null, null, $routeName, ['reason' => $reason, 'method' => $request->method()]);

        return new JsonResponse([
            'type' => 'about:blank', 'title' => 'Fiduciary Access Grant Required', 'status' => 403,
            'detail' => 'No active access grant covers this request.', 'reason' => $reason,
        ], 403, ['Content-Type' => 'application/problem+json']);
    }
}
