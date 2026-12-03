<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Contracts;

use Modules\VoiceAssistants\Application\Support\TranscriptionResult;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Speech\SpeechToTextException;

/**
 * A speech to text engine behind the in-app voice endpoint (OpenAI Whisper, Gemini audio, or a test double). The audio is read from a temporary file
 * that the caller deletes afterwards; the implementation never stores it.
 */
interface SpeechToTextProviderInterface
{
    /**
     * @throws SpeechToTextException when the provider is not configured, unreachable or answers with an error
     */
    public function transcribe(string $audioPath, string $mimeType, VoiceLocale $locale): TranscriptionResult;

    public function name(): string;
}
