<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Enums\SenderType;
use Modules\ConversationalPortalAiBot\Domain\Enums\SessionStatus;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;

/**
 * Inbound messages of the WhatsApp Business bridge (Mod 143) and of Telegram, mapped to chat sessions. An external chat identity is never trusted to be a
 * customer or a supplier: these conversations run as guests (public knowledge and catalogue only) until the person signs in to the portal, and can always
 * ask for an operator.
 */
final class OmnichannelService
{
    public function __construct(
        private readonly ChatSessionService $sessions,
        private readonly ChatOrchestrator $orchestrator,
        private readonly ChatRateLimiter $limiter,
        private readonly ChannelDispatcher $dispatcher,
    ) {}

    /**
     * Handles one inbound text message and relays the answer back to the external chat.
     */
    public function receive(ChatbotChannelConfig $config, string $identity, string $text): CustomerChatSession
    {
        $channel = ChannelType::from($config->channel);
        $actor = new ActorSecurityContext((string) $config->tenant_id, null, PartyRole::Guest, null, $config->default_locale);

        $session = CustomerChatSession::query()
            ->where('tenant_id', $config->tenant_id)
            ->where('channel_config_id', $config->id)
            ->where('external_identity', $identity)
            ->whereNotIn('status', [SessionStatus::Closed->value])
            ->latest('created_at')
            ->first();

        $isNew = $session === null;

        if ($session === null) {
            $session = $this->sessions->start($actor, $channel, $config, $identity)['session'];
        }

        $this->limiter->hit($session, $config);
        $before = $isNew ? 0 : (int) $session->messages()->max('sequence');
        $this->orchestrator->handle($session, $actor->withLocale($session->locale), $text, $config);

        foreach ($this->sessions->messagesAfter($session, $before) as $message) {
            if (in_array($message->sender_type, [SenderType::Assistant->value, SenderType::System->value], true)) {
                $this->dispatcher->deliver($session, $message->sanitized_content);
            }
        }

        return $session;
    }
}
