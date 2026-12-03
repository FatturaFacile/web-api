<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Support;

/**
 * The text a speech to text provider heard.
 */
final readonly class TranscriptionResult
{
    public function __construct(public string $text, public string $provider, public ?float $confidence = null, public ?string $language = null) {}
}
