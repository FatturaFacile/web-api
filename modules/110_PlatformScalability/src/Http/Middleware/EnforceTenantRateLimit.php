<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Middleware;

use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\RateLimiter;
use Modules\PlatformScalability\Services\ScaleLimits;
use Modules\PlatformScalability\Support\ScalabilityException;
use Symfony\Component\HttpFoundation\Response;

/**
 * Per tenant and per user API rate limit, from the plan of the tenant (requests per minute). Counters live in the shared cache store (Redis in
 * production), so every application instance counts together and a tenant cannot exceed its plan by being spread over containers. A noisy tenant
 * is refused with 429 + Retry-After while the other tenants are unaffected.
 */
final class EnforceTenantRateLimit
{
    public function __construct(private readonly TenantContext $tenants, private readonly ScaleLimits $limits) {}

    /**
     * @param  Closure(Request): Response  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        $tenantId = $this->tenants->getTenantId();

        if (! config('scalability.rate_limit.enabled', true) || $tenantId === null) {
            return $next($request);
        }

        $limits = $this->limits->forTenant($tenantId);
        $userId = $request->user()?->getAuthIdentifier();
        $tenantKey = 'scale:t:'.$tenantId;
        $userKey = $userId !== null ? 'scale:u:'.$tenantId.':'.$userId : null;

        if (RateLimiter::tooManyAttempts($tenantKey, $limits['api_requests_per_minute'])) {
            throw ScalabilityException::rateLimited(max(1, RateLimiter::availableIn($tenantKey)));
        }

        if ($userKey !== null && RateLimiter::tooManyAttempts($userKey, $limits['api_requests_per_user_per_minute'])) {
            throw ScalabilityException::rateLimited(max(1, RateLimiter::availableIn($userKey)));
        }

        RateLimiter::hit($tenantKey, 60);

        if ($userKey !== null) {
            RateLimiter::hit($userKey, 60);
        }

        $response = $next($request);
        $response->headers->set('X-RateLimit-Limit', (string) $limits['api_requests_per_minute']);
        $response->headers->set('X-RateLimit-Remaining', (string) RateLimiter::remaining($tenantKey, $limits['api_requests_per_minute']));

        return $response;
    }
}
