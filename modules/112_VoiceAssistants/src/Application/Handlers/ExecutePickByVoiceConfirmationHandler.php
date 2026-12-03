<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use Modules\VoiceAssistants\Application\Commands\ExecutePickByVoiceConfirmationCommand;
use Modules\VoiceAssistants\Application\Services\PickByVoiceService;
use Modules\VoiceAssistants\Application\Support\IntentResult;

/**
 * Verifies the location check digit, the item barcode suffix and the picked quantity, confirms the pick (or records the shortage) through the warehouse
 * or production service, and returns the next instruction of the queue.
 */
final class ExecutePickByVoiceConfirmationHandler
{
    public function __construct(private readonly PickByVoiceService $pickByVoice) {}

    public function handle(ExecutePickByVoiceConfirmationCommand $command): IntentResult
    {
        return $this->pickByVoice->confirm($command->context);
    }
}
