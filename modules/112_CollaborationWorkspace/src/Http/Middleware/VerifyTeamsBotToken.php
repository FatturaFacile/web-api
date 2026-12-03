<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Middleware;

use App\Http\Responses\ApiResponse;
use Closure;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Modules\CollaborationWorkspace\Infrastructure\Security\BotFrameworkTokenVerifier;
use Modules\CollaborationWorkspace\Infrastructure\Security\InvalidJwtException;
use Symfony\Component\HttpFoundation\Response;

/**
 * Authenticates the activities the Bot Framework posts for Microsoft Teams by their bearer JWT (signature, issuer, audience, expiry, service URL).
 */
final class VerifyTeamsBotToken
{
    use ApiResponse;

    public function __construct(private readonly BotFrameworkTokenVerifier $verifier) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        try {
            $serviceUrl = $request->input('serviceUrl');
            $this->verifier->verify($request->header('Authorization'), is_string($serviceUrl) ? $serviceUrl : null);
        } catch (InvalidJwtException $exception) {
            Log::warning('Teams bot call refused.', ['reason' => $exception->getMessage()]);

            return $this->problemDetailsResponse('Unauthorized', 'The bearer token of the request is not valid.', Response::HTTP_UNAUTHORIZED);
        }

        return $next($request);
    }
}
