<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Support;

use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * The platform neutral answer: plain text for the screens and the browser speech synthesis, SSML for Alexa and Google, and the structured data.
 */
final readonly class VoiceResponse
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public string $speech,
        public string $ssml,
        public bool $endSession,
        public ?string $reprompt = null,
        public ?VoiceIntent $intent = null,
        public bool $success = true,
        public ?string $errorCode = null,
        public bool $pinRequired = false,
        public array $data = [],
        public ?string $logId = null,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'speech' => $this->speech,
            'ssml' => $this->ssml,
            'end_session' => $this->endSession,
            'reprompt' => $this->reprompt,
            'intent' => $this->intent?->value,
            'success' => $this->success,
            'error_code' => $this->errorCode,
            'pin_required' => $this->pinRequired,
            'data' => $this->data,
            'log_id' => $this->logId,
        ];
    }
}
