<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Middleware;

use Closure;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

/**
 * Optional shared secret of the Google fulfillment webhook, sent in the X-Voice-Webhook-Secret header that the Actions console lets you set on the
 * webhook (voice_assistant.google.verify_secret). The Authorization header stays free for the access token of the linked account.
 */
final class VerifyGoogleAssistantWebhook
{
    public function handle(Request $request, Closure $next): Response
    {
        if (! (bool) config('voice_assistant.google.verify_secret', false)) {
            return $next($request);
        }

        $expected = (string) config('voice_assistant.google.webhook_secret', '');
        $given = (string) $request->header('X-Voice-Webhook-Secret', '');

        if ($expected === '' || ! hash_equals($expected, $given)) {
            return new JsonResponse(['type' => 'about:blank', 'title' => 'Unauthorized', 'status' => 401, 'detail' => 'webhook_secret'], 401, ['Content-Type' => 'application/problem+json']);
        }

        return $next($request);
    }
}
