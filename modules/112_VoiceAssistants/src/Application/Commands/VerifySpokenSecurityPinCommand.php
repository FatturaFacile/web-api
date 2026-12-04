<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Commands;

use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * A PIN as the speaker said it ("1 2 3 4"), to check against the hash of the linking, inside the conversation that holds the pending intent.
 */
final readonly class VerifySpokenSecurityPinCommand
{
    public function __construct(public VoiceAssistantAccountLinking $linking, public string $spokenPin, public string $sessionId) {}
}
