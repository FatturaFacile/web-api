<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\VoiceAssistants\Application\Services\ExecutiveFinanceReader;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Current liquidity: the balance of the active bank accounts and cash registers. Behind the Voice PIN.
 */
final class CheckCashLiquidityIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly ExecutiveFinanceReader $reader) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::CheckCashLiquidity;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = 'ExecutiveFinanceReader::liquidity';
        $liquidity = $this->reader->liquidity($context->user);

        if ($liquidity === null) {
            return IntentResult::say('cash.none', $executed, [], ['liquidity' => null]);
        }

        return IntentResult::say('cash.balance', $executed, [
            'amount' => SpokenValue::money($liquidity['total'], $liquidity['currency']),
            'accounts' => SpokenValue::number($liquidity['accounts']),
        ], ['liquidity' => $liquidity]);
    }
}
