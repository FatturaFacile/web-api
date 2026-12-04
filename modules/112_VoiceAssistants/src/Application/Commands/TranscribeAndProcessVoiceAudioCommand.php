<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Commands;

use Illuminate\Http\UploadedFile;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * An audio clip of the in-app console or of the mobile client: transcribe it with the configured provider, resolve the intent and slots, and run it
 * through the same pipeline as any other voice command.
 */
final readonly class TranscribeAndProcessVoiceAudioCommand
{
    public function __construct(
        public UploadedFile $audio,
        public VoiceAssistantAccountLinking $linking,
        public VoiceLocale $locale,
        public string $sessionId,
        public ?string $correlationId = null,
    ) {}
}
