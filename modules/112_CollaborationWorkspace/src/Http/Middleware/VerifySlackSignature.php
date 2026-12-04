<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Middleware;

use App\Http\Responses\ApiResponse;
use Closure;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Modules\CollaborationWorkspace\Infrastructure\Security\SlackSignatureVerifier;
use Symfony\Component\HttpFoundation\Response;

/**
 * Authenticates the callbacks of Slack (events and interactions) by the X-Slack-Signature of the raw body and the replay window of X-Slack-Request-Timestamp.
 * Nothing is read from the body before the signature is checked.
 */
final class VerifySlackSignature
{
    use ApiResponse;

    public function __construct(private readonly SlackSignatureVerifier $verifier) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        $failure = $this->verifier->failure(
            $request->header('X-Slack-Signature'),
            $request->header('X-Slack-Request-Timestamp'),
            $request->getContent(),
        );

        if ($failure !== null) {
            Log::warning('Slack callback refused.', ['reason' => $failure, 'path' => $request->path()]);

            return $this->problemDetailsResponse('Unauthorized', 'The signature of the request is not valid.', Response::HTTP_UNAUTHORIZED);
        }

        return $next($request);
    }
}
