<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\VoiceAssistants\Application\Handlers\GetExecutiveVoiceMorningBriefingHandler;
use Modules\VoiceAssistants\Application\Queries\GetExecutiveVoiceMorningBriefingQuery;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Full executive briefing: liquidity, revenue, overdue receivables, payables and approvals. Behind the Voice PIN.
 */
final class ExecutiveMorningBriefingIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly GetExecutiveVoiceMorningBriefingHandler $briefing) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::ExecutiveMorningBriefing;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $result = $this->briefing->handle(new GetExecutiveVoiceMorningBriefingQuery($context->user));

        return new IntentResult($result['speech'], GetExecutiveVoiceMorningBriefingQuery::class, $result['data']);
    }
}
