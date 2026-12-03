<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\VoiceAssistants\Application\Services\ExecutiveFinanceReader;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Overdue receivables: how many, how much, and the top debtors. Behind the Voice PIN.
 */
final class CheckOverdueInvoicesIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly ExecutiveFinanceReader $reader) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::CheckOverdueInvoices;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = 'ExecutiveFinanceReader::overdueReceivables';
        $overdue = $this->reader->overdueReceivables($context->user, (int) config('voice_assistant.briefing.top_debtors', 3));

        if ($overdue === null || $overdue['count'] === 0) {
            return IntentResult::say('overdue.none', $executed, [], ['overdue_receivables' => $overdue]);
        }

        $speech = [['overdue.summary', [
            'count' => SpokenValue::number($overdue['count']),
            'amount' => SpokenValue::money($overdue['total'], $overdue['currency']),
        ]]];

        foreach ($overdue['debtors'] as $index => $debtor) {
            $speech[] = ['overdue.debtor', [
                'rank' => $index + 1,
                'name' => $debtor['name'],
                'amount' => SpokenValue::money($debtor['amount'], $overdue['currency']),
            ]];
        }

        return new IntentResult($speech, $executed, ['overdue_receivables' => $overdue]);
    }
}
