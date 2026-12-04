<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Illuminate\Support\Collection;
use Modules\VoiceAssistants\Application\Contracts\VoiceIntentHandlerInterface;
use Modules\VoiceAssistants\Application\Support\IntentResult;

/**
 * Shared answers of the intent handlers: asking for a missing slot, refusing an unknown record and listing the candidates of an ambiguous one.
 */
abstract class AbstractVoiceIntentHandler implements VoiceIntentHandlerInterface
{
    /**
     * The conversation goes on: the user is asked for what is missing.
     *
     * @param  array<string, mixed>  $params
     */
    protected function ask(string $key, string $executed, string $errorCode, array $params = []): IntentResult
    {
        return IntentResult::fail($key, $errorCode, $executed, $params, true, $key);
    }

    /**
     * @param  Collection<int, covariant object>  $candidates
     * @param  callable(object): string  $label
     * @return array<string, scalar>
     */
    protected function candidateParams(Collection $candidates, callable $label): array
    {
        return [
            'count' => $candidates->count(),
            'names' => $candidates->take(3)->map(static fn (object $candidate): string => $label($candidate))->implode(', '),
        ];
    }
}
