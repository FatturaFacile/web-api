<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Every other destination (+49, +33, +43 and the rest): the common consent rules apply, with the keywords of the large European languages.
 */
final class GenericInternationalStrategy extends AbstractTelecomStrategy
{
    public function jurisdiction(): string
    {
        return 'INTL';
    }

    public function code(): string
    {
        return 'generic';
    }

    public function supports(?string $phoneE164, string $tenantCountry): bool
    {
        return true;
    }

    public function evaluate(ComplianceContext $context): ComplianceDecision
    {
        return $this->consentVerdict($context) ?? ComplianceDecision::allow();
    }

    protected function defaultOptOutKeywords(): array
    {
        return ['STOP', 'STOPP', 'ARRET', 'UNSUBSCRIBE', 'CANCEL', 'END', 'QUIT'];
    }

    protected function reasonPrefix(): string
    {
        return 'intl';
    }
}
