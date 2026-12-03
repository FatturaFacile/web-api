<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use Modules\VoiceAssistants\Application\Commands\ProcessVoiceAssistantWebhookIntentCommand;
use Modules\VoiceAssistants\Application\Commands\TranscribeAndProcessVoiceAudioCommand;
use Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface;
use Modules\VoiceAssistants\Application\Services\PendingVoiceIntentStore;
use Modules\VoiceAssistants\Application\Services\VoiceUtteranceInterpreter;
use Modules\VoiceAssistants\Application\Support\VoiceRequest;
use Modules\VoiceAssistants\Application\Support\VoiceResponse;

/**
 * Speech to text, then the normal pipeline: the transcript is matched to an intent (or, while a PIN challenge is open, read as the spoken PIN) and run
 * by the same handler that serves Alexa, Google and Siri. The audio is never stored; only the transcript reaches the execution log.
 */
final class TranscribeAndProcessVoiceAudioHandler
{
    public function __construct(
        private readonly SpeechToTextProviderInterface $speech,
        private readonly VoiceUtteranceInterpreter $interpreter,
        private readonly PendingVoiceIntentStore $pending,
        private readonly ProcessVoiceAssistantWebhookIntentHandler $processor,
    ) {}

    /**
     * @return array{transcript: string, provider: string, response: VoiceResponse}
     */
    public function handle(TranscribeAndProcessVoiceAudioCommand $command): array
    {
        $path = (string) $command->audio->getRealPath();
        $mime = (string) ($command->audio->getMimeType() ?: $command->audio->getClientMimeType() ?: 'audio/webm');

        $transcription = $this->speech->transcribe($path, $mime, $command->locale);
        $linking = $command->linking;

        $interpreted = $this->interpreter->interpret(
            $transcription->text,
            $command->locale,
            $this->pending->has((string) $linking->id, $command->sessionId),
        );

        $request = new VoiceRequest(
            platform: $linking->voice_platform,
            locale: $command->locale,
            sessionId: $command->sessionId,
            type: $interpreted === null ? VoiceRequest::TYPE_FALLBACK : VoiceRequest::TYPE_INTENT,
            intent: $interpreted['intent'] ?? null,
            intentName: $interpreted['intent']->value ?? null,
            slots: $interpreted['slots'] ?? [],
            utterance: $transcription->text,
            correlationId: $command->correlationId,
        );

        return [
            'transcript' => $transcription->text,
            'provider' => $transcription->provider,
            'response' => $this->processor->handle(new ProcessVoiceAssistantWebhookIntentCommand($request, $linking)),
        ];
    }
}
