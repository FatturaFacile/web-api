<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\VoiceAssistants\Application\Services\PickByVoiceService;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Reads out the next warehouse pick line (Mod 056) or the next shop-floor operation (Mod 064).
 */
final class GetNextPickByVoiceTaskIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly PickByVoiceService $pickByVoice) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::GetNextPickByVoiceTask;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        return $this->pickByVoice->next($context);
    }
}
