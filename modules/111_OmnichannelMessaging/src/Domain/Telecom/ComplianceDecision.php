<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Verdict of a telecom and privacy strategy. A refusal carries a reason (the suffix of a key in lang/*\/omnichannel_errors.php under "compliance");
 * warnings are suffixes of the frontend keys "omnichannel.compliance.*". senderOverride replaces the sender of an SMS (a certified numeric sender
 * instead of an unregistered alphanumeric alias).
 */
final readonly class ComplianceDecision
{
    /**
     * @param  list<string>  $warnings
     */
    private function __construct(
        public bool $allowed,
        public ?string $reason,
        public array $warnings,
        public ?string $senderOverride,
        public bool $useNumericSender,
    ) {}

    /**
     * @param  list<string>  $warnings
     */
    public static function allow(array $warnings = [], ?string $senderOverride = null, bool $useNumericSender = false): self
    {
        return new self(true, null, $warnings, $senderOverride, $useNumericSender);
    }

    /**
     * @param  list<string>  $warnings
     */
    public static function block(string $reason, array $warnings = []): self
    {
        return new self(false, $reason, $warnings, null, false);
    }
}
