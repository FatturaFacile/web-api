<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Commands;

use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * Sets, changes or (with a null PIN) resets the personal Voice PIN of a linking.
 */
final readonly class SetOrUpdateVoicePinCommand
{
    public function __construct(public VoiceAssistantAccountLinking $linking, public ?string $pin) {}
}
