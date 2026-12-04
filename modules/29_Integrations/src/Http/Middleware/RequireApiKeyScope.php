<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Middleware;

use App\Http\Responses\ApiResponse;
use Closure;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

/**
 * On the public API: lets the request through only when the API key (see AuthenticateApiKey, which must run first)
 * holds the resource scope, e.g. api.scope:invoices:read. A key with ":write" also reads that resource.
 */
final class RequireApiKeyScope
{
    use ApiResponse;

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next, string $scope): Response
    {
        $granted = $request->attributes->get('api_key_scopes');

        if (! is_array($granted)) {
            return $this->problemDetailsResponse(title: 'Invalid API Key', detail: 'This endpoint needs an API key.', status: Response::HTTP_UNAUTHORIZED);
        }

        [$resource, $access] = array_pad(explode(':', $scope, 2), 2, 'read');
        $accepted = $access === 'read' ? [$scope, "{$resource}:write"] : [$scope];

        if (array_intersect($accepted, $granted) === []) {
            return $this->problemDetailsResponse(
                title: 'Forbidden Scope',
                detail: "This API key does not have the {$scope} scope.",
                status: Response::HTTP_FORBIDDEN,
            );
        }

        return $next($request);
    }
}
