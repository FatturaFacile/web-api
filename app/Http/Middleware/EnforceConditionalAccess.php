<?php

declare(strict_types=1);

namespace App\Http\Middleware;

use App\Enums\Auth\AuthProblem;
use App\Http\Responses\ApiResponse;
use App\Models\User;
use App\Services\Auth\RegistrationAudit;
use App\Services\Auth\Security\ConditionalAccess;
use App\Services\Auth\Security\ConditionalAccessDecision;
use App\Services\Auth\Security\TenantSecurityPolicies;
use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

/**
 * Refuses, on every authenticated request, a client whose address or country is outside the allow lists of the tenant
 * security policy (Mod 114). Platform administrators are exempt (support); API keys are not users and are not affected.
 */
final class EnforceConditionalAccess
{
    use ApiResponse;

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly TenantSecurityPolicies $policies,
        private readonly ConditionalAccess $access,
        private readonly RegistrationAudit $audit,
    ) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        $user = $request->user();
        $tenant = $this->tenantContext->getTenant();

        if (! $user instanceof User || $tenant === null || $user->is_platform_admin || is_array($request->attributes->get('api_key_scopes'))) {
            return $next($request);
        }

        $decision = $this->access->evaluate($this->policies->forTenant($tenant), $request);

        if ($decision->allowed) {
            return $next($request);
        }

        $this->audit->record(RegistrationAudit::CONDITIONAL_ACCESS_DENIED, (string) $user->id, [
            'reason' => $decision->reason,
            'ip' => $decision->ip,
            'country' => $decision->country,
        ], (string) $tenant->id);

        return $this->denied($decision);
    }

    /**
     * The 403 problem returned for a denied request, at login and on every later request.
     */
    public function denied(ConditionalAccessDecision $decision): JsonResponse
    {
        $byCountry = $decision->reason === ConditionalAccessDecision::REASON_COUNTRY;
        $response = $this->problemDetailsResponse(
            title: __('enterprise_auth.errors.conditional_access_denied_title'),
            detail: __($byCountry ? 'enterprise_auth.errors.conditional_access_country_detail' : 'enterprise_auth.errors.conditional_access_ip_detail'),
            status: Response::HTTP_FORBIDDEN,
            type: AuthProblem::ConditionalAccessDenied->value,
        );
        $response->setData([...(array) $response->getData(true), 'code' => AuthProblem::ConditionalAccessDenied->code(), 'reason' => $decision->reason]);

        return $response;
    }
}
