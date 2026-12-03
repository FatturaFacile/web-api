<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Support;

use Modules\OmnichannelMessaging\Domain\Telecom\ComplianceDecision;
use Modules\OmnichannelMessaging\Domain\Telecom\OmnichannelPrivacyTelecomStrategyInterface;
use Modules\OmnichannelMessaging\Models\OmnichannelContactConsent;

/**
 * The verdict of the strategy of a recipient together with the strategy and the consent it was based on.
 */
final readonly class ComplianceReport
{
    public function __construct(
        public ComplianceDecision $decision,
        public OmnichannelPrivacyTelecomStrategyInterface $strategy,
        public ?OmnichannelContactConsent $consent,
        public ?string $phoneE164,
    ) {}

    public function allowed(): bool
    {
        return $this->decision->allowed;
    }
}
