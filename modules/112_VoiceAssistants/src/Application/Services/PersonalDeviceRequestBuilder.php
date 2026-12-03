<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use Illuminate\Support\Str;
use Modules\VoiceAssistants\Application\Support\VoiceRequest;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * Builds the normalised request of a personal surface (Siri Shortcuts, App Actions, the phone app, the browser console) from the JSON it posts: either
 * the intent with its slots, or a free utterance that is matched against the sample utterances of the locale.
 */
final class PersonalDeviceRequestBuilder
{
    public function __construct(private readonly VoiceUtteranceInterpreter $interpreter, private readonly PendingVoiceIntentStore $pending) {}

    /**
     * @param  array<string, mixed>  $data  the validated body of ExecuteIntentRequest
     */
    public function build(array $data, VoiceAssistantAccountLinking $linking): VoiceRequest
    {
        $locale = isset($data['locale']) ? VoiceLocale::from((string) $data['locale']) : $linking->locale;
        $sessionId = (string) ($data['session_id'] ?? 'app-'.Str::uuid());
        $utterance = isset($data['utterance']) && is_string($data['utterance']) ? trim($data['utterance']) : null;
        $slots = $this->slots((array) ($data['slots'] ?? []));
        $intent = isset($data['intent']) && is_string($data['intent']) && $data['intent'] !== '' ? VoiceIntent::resolve($data['intent']) : null;

        if ($intent === null && $utterance !== null && $utterance !== '') {
            $interpreted = $this->interpreter->interpret($utterance, $locale, $this->pending->has((string) $linking->id, $sessionId));

            if ($interpreted !== null) {
                $intent = $interpreted['intent'];
                $slots = array_merge($interpreted['slots'], $slots);
            }
        }

        return new VoiceRequest(
            platform: $linking->voice_platform,
            locale: $locale,
            sessionId: $sessionId,
            type: $intent === null ? VoiceRequest::TYPE_FALLBACK : VoiceRequest::TYPE_INTENT,
            intent: $intent,
            intentName: $intent?->value,
            slots: $slots,
            utterance: $utterance,
            deviceId: isset($data['device_id']) ? (string) $data['device_id'] : null,
            correlationId: isset($data['correlation_id']) ? (string) $data['correlation_id'] : null,
        );
    }

    /**
     * @param  array<array-key, mixed>  $slots
     * @return array<string, string|int|float|bool|null>
     */
    private function slots(array $slots): array
    {
        $clean = [];

        foreach ($slots as $name => $value) {
            if (is_scalar($value) || $value === null) {
                $clean[(string) $name] = $value;
            }
        }

        return $clean;
    }
}
