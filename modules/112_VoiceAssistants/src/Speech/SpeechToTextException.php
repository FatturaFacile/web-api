<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Speech;

use RuntimeException;

/**
 * The speech to text provider could not produce a transcript. The code is stable (not_configured, unreachable, rejected, empty) and is what the API returns.
 */
final class SpeechToTextException extends RuntimeException
{
    public function __construct(public readonly string $errorCode, string $message = '')
    {
        parent::__construct($message !== '' ? $message : $errorCode);
    }
}
