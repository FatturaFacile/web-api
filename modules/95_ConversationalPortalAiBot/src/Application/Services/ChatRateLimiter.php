<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Illuminate\Cache\RateLimiter;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Symfony\Component\HttpKernel\Exception\TooManyRequestsHttpException;

/**
 * Per-session message rate limit of the channel (messages per minute), so a script cannot drive the model or the ERP tools in a loop.
 */
final class ChatRateLimiter
{
    public function __construct(private readonly RateLimiter $limiter) {}

    public function hit(CustomerChatSession $session, ?ChatbotChannelConfig $config): void
    {
        $key = 'portal-chatbot:'.$session->id;
        $max = (int) ($config->rate_limit_per_minute ?? config('portal_chatbot.default_rate_limit_per_minute', 20));

        if ($this->limiter->tooManyAttempts($key, $max)) {
            throw new TooManyRequestsHttpException($this->limiter->availableIn($key), (string) __('portal_chatbot.errors.rate_limited'));
        }

        $this->limiter->hit($key, 60);
    }
}
