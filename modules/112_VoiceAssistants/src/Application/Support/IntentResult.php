<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Support;

/**
 * What an intent handler produced: the text keys to speak (each with its parameters), the structured data for the JSON clients, and whether the
 * conversation goes on (a missing slot, a pick loop) or ends.
 */
final readonly class IntentResult
{
    /**
     * @param  list<array{0: string, 1: array<string, mixed>}>  $speech
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public array $speech,
        public string $executed,
        public array $data = [],
        public bool $success = true,
        public ?string $errorCode = null,
        public bool $continueSession = false,
        public ?string $repromptKey = null,
    ) {}

    /**
     * @param  array<string, mixed>  $params
     * @param  array<string, mixed>  $data
     */
    public static function say(string $key, string $executed, array $params = [], array $data = [], bool $continueSession = false): self
    {
        return new self([[$key, $params]], $executed, $data, true, null, $continueSession);
    }

    /**
     * A spoken failure: the user is told what is wrong, the command is logged as failed.
     *
     * @param  array<string, mixed>  $params
     */
    public static function fail(string $key, string $errorCode, string $executed, array $params = [], bool $continueSession = false, ?string $repromptKey = null): self
    {
        return new self([[$key, $params]], $executed, [], false, $errorCode, $continueSession, $repromptKey);
    }
}
