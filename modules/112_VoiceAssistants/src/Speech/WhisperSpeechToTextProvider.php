<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Speech;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Http;
use Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface;
use Modules\VoiceAssistants\Application\Support\TranscriptionResult;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;

/**
 * OpenAI Whisper transcription endpoint (multipart upload). The language hint speeds up and sharpens the recognition of the Swiss locales.
 */
final class WhisperSpeechToTextProvider implements SpeechToTextProviderInterface
{
    public function name(): string
    {
        return 'whisper';
    }

    public function transcribe(string $audioPath, string $mimeType, VoiceLocale $locale): TranscriptionResult
    {
        $config = (array) config('voice_assistant.speech_to_text.providers.whisper', []);
        $key = (string) ($config['api_key'] ?? '');

        if ($key === '') {
            throw new SpeechToTextException('not_configured');
        }

        $contents = file_get_contents($audioPath);

        if ($contents === false || $contents === '') {
            throw new SpeechToTextException('empty');
        }

        try {
            $response = Http::withToken($key)
                ->timeout((int) ($config['timeout_seconds'] ?? 30))
                ->attach('file', $contents, 'voice.'.$this->extension($mimeType), ['Content-Type' => $mimeType])
                ->post((string) $config['endpoint'], [
                    'model' => (string) ($config['model'] ?? 'whisper-1'),
                    'language' => $locale->language(),
                    'response_format' => 'json',
                ]);
        } catch (ConnectionException) {
            throw new SpeechToTextException('unreachable');
        }

        if (! $response->successful()) {
            throw new SpeechToTextException('rejected', 'HTTP '.$response->status());
        }

        $text = trim((string) $response->json('text', ''));

        if ($text === '') {
            throw new SpeechToTextException('empty');
        }

        return new TranscriptionResult($text, $this->name(), null, $locale->language());
    }

    private function extension(string $mime): string
    {
        return match (true) {
            str_contains($mime, 'webm') => 'webm',
            str_contains($mime, 'wav') => 'wav',
            str_contains($mime, 'mpeg'), str_contains($mime, 'mp3') => 'mp3',
            str_contains($mime, 'mp4'), str_contains($mime, 'm4a') => 'm4a',
            str_contains($mime, 'ogg') => 'ogg',
            str_contains($mime, 'flac') => 'flac',
            default => 'webm',
        };
    }
}
