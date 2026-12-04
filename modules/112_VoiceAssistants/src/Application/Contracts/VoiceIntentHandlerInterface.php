<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Contracts;

use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * One native intent of the voice assistants. The handler runs inside the tenant of the linking and talks to the real ERP services.
 */
interface VoiceIntentHandlerInterface
{
    public function intent(): VoiceIntent;

    public function handle(VoiceExecutionContext $context): IntentResult;
}
