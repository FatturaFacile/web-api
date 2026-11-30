<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Middleware;

use App\Http\Responses\ApiResponse;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Application\Services\SessionRegistry;
use Symfony\Component\HttpFoundation\Response;
use Throwable;

/**
 * On every authenticated request: the access of the request is looked up in the session registry (a first request opens it), a revoked `jti` is
 * refused at once and the last activity is written, throttled, so the list of devices stays current.
 */
final class EnforceActiveSession
{
    use ApiResponse;

    public const REQUEST_ATTRIBUTE = 'siem.session_id';

    public function __construct(private readonly SessionRegistry $registry, private readonly TenantContext $tenantContext) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        $user = $request->user();

        if (! $user instanceof User || ! (bool) config('siem.enabled', true)) {
            return $next($request);
        }

        try {
            $session = $this->registry->resolve($user, $request, $this->tenantContext->getTenantId());
        } catch (Throwable $e) {
            // The registry is a control, not a dependency of the business: an outage of it is reported and the request goes on.
            report($e);

            return $next($request);
        }

        if ($session === null) {
            return $next($request);
        }

        if ($session->isRevoked()) {
            return $this->problemDetailsResponse(
                title: __('siem_access_logs.errors.session_revoked_title'),
                detail: __('siem_access_logs.errors.session_revoked_detail'),
                status: Response::HTTP_UNAUTHORIZED,
                type: 'session_revoked',
            );
        }

        $request->attributes->set(self::REQUEST_ATTRIBUTE, $session->id);
        $this->registry->touch($session);

        return $next($request);
    }
}
