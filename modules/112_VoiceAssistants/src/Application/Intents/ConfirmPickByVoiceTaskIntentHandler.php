<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\VoiceAssistants\Application\Commands\ExecutePickByVoiceConfirmationCommand;
use Modules\VoiceAssistants\Application\Handlers\ExecutePickByVoiceConfirmationHandler;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Confirms the current pick with the check digits and the quantity spoken by the operator, and reads the next instruction.
 */
final class ConfirmPickByVoiceTaskIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly ExecutePickByVoiceConfirmationHandler $confirmation) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::ConfirmPickByVoiceTask;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        return $this->confirmation->handle(new ExecutePickByVoiceConfirmationCommand($context));
    }
}
