<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Commands;

use Modules\VoiceAssistants\Application\Support\VoiceRequest;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * A normalised voice request of a linked surface: orchestrates intent routing, Zero-Trust PIN enforcement, execution, the spoken answer, the log and
 * the audit trail.
 */
final readonly class ProcessVoiceAssistantWebhookIntentCommand
{
    public function __construct(public VoiceRequest $request, public VoiceAssistantAccountLinking $linking) {}
}
