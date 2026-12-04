<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use Illuminate\Contracts\Encryption\DecryptException;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Crypt;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * The intent that waits for the spoken PIN. It is kept encrypted in the cache for a couple of minutes, keyed by the link and the conversation, and is
 * consumed exactly once: the PIN either resumes it or the challenge expires.
 */
final class PendingVoiceIntentStore
{
    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     */
    public function put(string $linkingId, string $sessionId, VoiceIntent $intent, array $slots, ?string $utterance): void
    {
        $payload = json_encode(['intent' => $intent->value, 'slots' => $slots, 'utterance' => $utterance], JSON_THROW_ON_ERROR);

        Cache::put($this->key($linkingId, $sessionId), Crypt::encryptString($payload), now()->addSeconds((int) config('voice_assistant.pin.pending_intent_ttl_seconds', 120)));
    }

    /**
     * @return array{intent: VoiceIntent, slots: array<string, string|int|float|bool|null>, utterance: ?string}|null
     */
    public function pull(string $linkingId, string $sessionId): ?array
    {
        $encrypted = Cache::pull($this->key($linkingId, $sessionId));

        if (! is_string($encrypted)) {
            return null;
        }

        try {
            /** @var array{intent: string, slots: array<string, string|int|float|bool|null>, utterance: ?string} $payload */
            $payload = json_decode(Crypt::decryptString($encrypted), true, 512, JSON_THROW_ON_ERROR);
        } catch (DecryptException) {
            return null;
        }

        $intent = VoiceIntent::tryFrom($payload['intent']);

        return $intent === null ? null : ['intent' => $intent, 'slots' => $payload['slots'], 'utterance' => $payload['utterance']];
    }

    public function has(string $linkingId, string $sessionId): bool
    {
        return Cache::has($this->key($linkingId, $sessionId));
    }

    public function forget(string $linkingId, string $sessionId): void
    {
        Cache::forget($this->key($linkingId, $sessionId));
    }

    private function key(string $linkingId, string $sessionId): string
    {
        return 'voice:pending:'.$linkingId.':'.hash('sha256', $sessionId);
    }
}
