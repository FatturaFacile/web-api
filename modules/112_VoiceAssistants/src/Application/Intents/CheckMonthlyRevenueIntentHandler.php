<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\VoiceAssistants\Application\Services\ExecutiveFinanceReader;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Revenue of the current month against the same stretch of the previous month. Behind the Voice PIN.
 */
final class CheckMonthlyRevenueIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly ExecutiveFinanceReader $reader) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::CheckMonthlyRevenue;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = 'ExecutiveFinanceReader::monthlyRevenue';
        $revenue = $this->reader->monthlyRevenue($context->user);

        if ($revenue === null) {
            return IntentResult::say('revenue.none', $executed, [], ['revenue' => null]);
        }

        $params = [
            'amount' => SpokenValue::money($revenue['current'], $revenue['currency']),
            'previous' => SpokenValue::money($revenue['previous'], $revenue['currency']),
            'percent' => $revenue['percent'] === null ? '' : SpokenValue::number(abs($revenue['percent'])),
        ];

        $key = $revenue['previous'] <= 0.0 ? 'revenue.no_comparison' : 'revenue.'.$revenue['trend'];

        return IntentResult::say($key, $executed, $params, ['revenue' => $revenue]);
    }
}
