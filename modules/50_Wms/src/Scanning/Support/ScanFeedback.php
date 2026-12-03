<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Support;

use Modules\Wms\Scanning\Enums\FeedbackSignal;

/**
 * The directive a terminal follows after a scan: the colour (signal), the vibration pattern and tone, an error code a client
 * can switch on, a text in the language of the user and the scan the operator must do next.
 */
final readonly class ScanFeedback
{
    /**
     * @param  array<string, mixed>  $details
     */
    public function __construct(
        public FeedbackSignal $signal,
        public string $code,
        public string $message,
        public ?string $nextExpectedScan = null,
        public array $details = [],
    ) {}

    /**
     * @param  array<string, mixed>  $replace
     * @param  array<string, mixed>  $details
     */
    public static function success(string $code, ?string $next = null, array $replace = [], array $details = []): self
    {
        return new self(FeedbackSignal::Success, $code, self::text($code, $replace), $next, $details);
    }

    /**
     * @param  array<string, mixed>  $replace
     * @param  array<string, mixed>  $details
     */
    public static function warning(string $code, ?string $next = null, array $replace = [], array $details = []): self
    {
        return new self(FeedbackSignal::Warning, $code, self::text($code, $replace), $next, $details);
    }

    /**
     * @param  array<string, mixed>  $replace
     * @param  array<string, mixed>  $details
     */
    public static function error(string $code, ?string $next = null, array $replace = [], array $details = []): self
    {
        return new self(FeedbackSignal::Error, $code, self::text($code, $replace), $next, $details);
    }

    public function isError(): bool
    {
        return $this->signal === FeedbackSignal::Error;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'feedback_signal' => $this->signal->value,
            'haptic_pattern' => $this->signal->hapticPattern(),
            'audio_cue' => $this->signal->audioCue(),
            'error_code' => $this->signal === FeedbackSignal::Success ? null : $this->code,
            'code' => $this->code,
            'message' => $this->message,
            'next_expected_scan' => $this->nextExpectedScan,
            'details' => $this->details === [] ? (object) [] : $this->details,
        ];
    }

    /**
     * @param  array<string, mixed>  $replace
     */
    private static function text(string $code, array $replace): string
    {
        $key = 'wms_scanning.feedback.'.$code;
        $text = __($key, $replace);

        return $text === $key ? $code : $text;
    }
}
