<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Speech;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Http;
use Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface;
use Modules\VoiceAssistants\Application\Support\TranscriptionResult;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;

/**
 * Gemini audio understanding (generateContent with inline audio): the model is asked for the verbatim transcript only.
 */
final class GeminiSpeechToTextProvider implements SpeechToTextProviderInterface
{
    public function name(): string
    {
        return 'gemini';
    }

    public function transcribe(string $audioPath, string $mimeType, VoiceLocale $locale): TranscriptionResult
    {
        $config = (array) config('voice_assistant.speech_to_text.providers.gemini', []);
        $key = (string) ($config['api_key'] ?? '');

        if ($key === '') {
            throw new SpeechToTextException('not_configured');
        }

        $contents = file_get_contents($audioPath);

        if ($contents === false || $contents === '') {
            throw new SpeechToTextException('empty');
        }

        $url = rtrim((string) $config['endpoint'], '/').'/'.(string) ($config['model'] ?? 'gemini-2.0-flash').':generateContent';

        try {
            $response = Http::withHeaders(['x-goog-api-key' => $key])
                ->timeout((int) ($config['timeout_seconds'] ?? 30))
                ->post($url, ['contents' => [[
                    'parts' => [
                        ['text' => 'Transcribe the speech of this audio verbatim in the language "'.$locale->speechTag().'". Answer with the transcript only, without quotes or comments.'],
                        ['inline_data' => ['mime_type' => $mimeType, 'data' => base64_encode($contents)]],
                    ],
                ]]]);
        } catch (ConnectionException) {
            throw new SpeechToTextException('unreachable');
        }

        if (! $response->successful()) {
            throw new SpeechToTextException('rejected', 'HTTP '.$response->status());
        }

        $text = trim((string) $response->json('candidates.0.content.parts.0.text', ''));

        if ($text === '') {
            throw new SpeechToTextException('empty');
        }

        return new TranscriptionResult($text, $this->name(), null, $locale->language());
    }
}
