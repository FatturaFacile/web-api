<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Speech;

use Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface;

/**
 * Picks the configured speech to text provider (config voice_assistant.speech_to_text.default). Tests bind their own SpeechToTextProviderInterface.
 */
final class SpeechToTextManager
{
    public function __construct(private readonly WhisperSpeechToTextProvider $whisper, private readonly GeminiSpeechToTextProvider $gemini) {}

    public function provider(?string $name = null): SpeechToTextProviderInterface
    {
        return match ($name ?? (string) config('voice_assistant.speech_to_text.default', 'whisper')) {
            'gemini' => $this->gemini,
            default => $this->whisper,
        };
    }
}
