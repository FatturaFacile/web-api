<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\ValueObjects;

use Modules\StatisticalSurveys\Domain\Enums\CheckSeverity;

/**
 * Result of one plausibility cross check: the executed rule, the expected and the actual value, its severity (OK when the check passed), the translation
 * keys of the message and of the resolution hint, and the fields to jump to.
 */
final readonly class CheckResult
{
    /**
     * @param  list<string>  $fieldCodes
     */
    public function __construct(
        public string $code,
        public CheckSeverity $severity,
        public string $messageKey,
        public float $expected,
        public float $actual,
        public array $fieldCodes,
        public string $hintKey,
    ) {}

    public function isBlocking(): bool
    {
        return $this->severity === CheckSeverity::ERROR;
    }

    /**
     * @return array{code: string, severity: string, message_key: string, expected: float, actual: float, field_codes: list<string>, hint_key: string}
     */
    public function toArray(): array
    {
        return [
            'code' => $this->code,
            'severity' => $this->severity->value,
            'message_key' => $this->messageKey,
            'expected' => $this->expected,
            'actual' => $this->actual,
            'field_codes' => $this->fieldCodes,
            'hint_key' => $this->hintKey,
        ];
    }
}
