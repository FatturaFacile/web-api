<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\ModelNotFoundException;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\ConversationalPortalAiBot\Application\Support\MessageSanitizer;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Domain\Enums\GuardrailStatus;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Enums\SenderType;
use Modules\ConversationalPortalAiBot\Domain\Enums\SessionStatus;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;

/**
 * Lifecycle of the chat sessions. A session is bound once, at creation, to the tenant and to the account of the verified portal session; a guest or an
 * omnichannel conversation is bound to a random access token instead. Every lookup re-checks that binding, so a session id alone never opens a chat.
 */
final class ChatSessionService
{
    public function __construct(private readonly MessageSanitizer $sanitizer) {}

    /**
     * Opens a conversation and posts the greeting of the bot. Returns the session and, for guests and omnichannel chats, the one-time plain access token.
     *
     * @return array{session: CustomerChatSession, access_token: string|null}
     */
    public function start(ActorSecurityContext $actor, ChannelType $channel, ?ChatbotChannelConfig $config, ?string $externalIdentity = null): array
    {
        $needsToken = ! $actor->isAuthenticated() || $channel === ChannelType::Whatsapp || $channel === ChannelType::Telegram;
        $token = $needsToken ? Str::random(48) : null;
        $locale = ChatLocales::isSupported($actor->locale) ? $actor->locale : ($config->default_locale ?? 'en');

        $session = CustomerChatSession::query()->create([
            'tenant_id' => $actor->tenantId,
            'channel_config_id' => $config?->id,
            'channel' => $channel->value,
            'party_role' => $actor->partyRole->value,
            'account_id' => $actor->accountId,
            'user_id' => $actor->userId,
            'external_identity' => $externalIdentity,
            'access_token_hash' => $token === null ? null : hash('sha256', $token),
            'locale' => $locale,
            'status' => SessionStatus::Active->value,
            'started_at' => now(),
            'last_activity_at' => now(),
        ]);

        $this->appendMessage($session, SenderType::Assistant, $this->greeting($actor->partyRole, $locale, $config));

        return ['session' => $session, 'access_token' => $token];
    }

    /**
     * Honours a language the user picked explicitly: the session switches to it (when the channel enables it) and detection from the text stops
     * overriding it for the rest of the conversation.
     */
    public function pinLocale(CustomerChatSession $session, string $locale, ?ChatbotChannelConfig $config): CustomerChatSession
    {
        $enabled = (array) ($config?->enabled_locales ?? ChatLocales::SUPPORTED);

        if (! ChatLocales::isSupported($locale) || ! in_array($locale, $enabled, true)) {
            return $session;
        }

        $session->forceFill(['locale' => $locale, 'metadata' => [...($session->metadata ?? []), 'locale_pinned' => true]])->save();

        return $session;
    }

    /**
     * The session of the actor: for an authenticated party the account must match, for a guest the access token must.
     */
    public function findForActor(string $sessionId, ActorSecurityContext $actor, ?string $accessToken = null): CustomerChatSession
    {
        $session = CustomerChatSession::query()->where('tenant_id', $actor->tenantId)->whereKey($sessionId)->first();

        $allowed = $session !== null && match (true) {
            $actor->isAuthenticated() => $session->party_role === $actor->partyRole->value && $session->account_id === $actor->accountId,
            default => $session->party_role === PartyRole::Guest->value && $this->tokenMatches($session, $accessToken),
        };

        if (! $allowed) {
            throw (new ModelNotFoundException)->setModel(CustomerChatSession::class, [$sessionId]);
        }

        return $session;
    }

    public function tokenMatches(CustomerChatSession $session, ?string $accessToken): bool
    {
        return $accessToken !== null && $accessToken !== '' && $session->access_token_hash !== null && hash_equals($session->access_token_hash, hash('sha256', $accessToken));
    }

    /**
     * @return Collection<int, ChatbotMessage>
     */
    public function messagesAfter(CustomerChatSession $session, int $afterSequence = 0): Collection
    {
        return ChatbotMessage::query()->where('session_id', $session->id)->where('sequence', '>', $afterSequence)->orderBy('sequence')->get();
    }

    /**
     * @param  array<string, mixed>  $extra  Optional message attributes: locale, cards, citations, verified_facts, guardrail_status, guardrail_notes, sentiment_score, tokens_in, tokens_out, latency_ms, sender_user_id.
     */
    public function appendMessage(CustomerChatSession $session, SenderType $sender, string $content, array $extra = []): ChatbotMessage
    {
        return DB::transaction(function () use ($session, $sender, $content, $extra): ChatbotMessage {
            $next = 1 + (int) ChatbotMessage::query()->where('session_id', $session->id)->max('sequence');
            $limit = (int) config('portal_chatbot.max_message_length', 4000);

            $message = ChatbotMessage::query()->create($extra + [
                'tenant_id' => $session->tenant_id,
                'session_id' => $session->id,
                'sequence' => $next,
                'sender_type' => $sender->value,
                'content' => mb_substr($content, 0, $limit),
                'sanitized_content' => $sender === SenderType::User ? $this->sanitizer->sanitize($content, $limit) : mb_substr($content, 0, $limit),
                'locale' => $session->locale,
                'guardrail_status' => GuardrailStatus::Verified->value,
            ]);

            $session->forceFill(['last_activity_at' => now()])->save();

            return $message;
        });
    }

    public function rate(CustomerChatSession $session, int $rating, ?string $comment): CustomerChatSession
    {
        $session->forceFill([
            'rating' => $rating,
            'rating_comment' => $comment,
            'status' => $session->status === SessionStatus::HandedOff->value ? $session->status : SessionStatus::Resolved->value,
        ])->save();

        return $session;
    }

    public function close(CustomerChatSession $session): CustomerChatSession
    {
        $session->forceFill(['status' => SessionStatus::Closed->value, 'closed_at' => now()])->save();

        return $session;
    }

    private function greeting(PartyRole $role, string $locale, ?ChatbotChannelConfig $config): string
    {
        $persona = (array) ($config?->persona ?? []);

        return (string) __('portal_chatbot.greeting.'.$role->value, ['name' => (string) ($persona['name'] ?? __('portal_chatbot.persona.default_name', [], ChatLocales::base($locale)))], ChatLocales::base($locale));
    }
}
