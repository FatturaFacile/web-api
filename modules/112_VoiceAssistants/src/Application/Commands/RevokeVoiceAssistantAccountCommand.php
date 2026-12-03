<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Commands;

use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * Unlinks a voice surface: its tokens stop working at once.
 */
final readonly class RevokeVoiceAssistantAccountCommand
{
    public function __construct(public VoiceAssistantAccountLinking $linking, public string $actorId) {}
}
