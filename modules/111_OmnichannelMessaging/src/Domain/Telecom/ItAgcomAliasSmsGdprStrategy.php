<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Italy (+39): AGCOM Delibera 42/13/CIR lets a company send SMS under an alphanumeric alias only after registering it; an unregistered alias is
 * replaced by a certified numeric sender, and without one the SMS is blocked rather than sent under a spoofed name. The GDPR and the Codice Privacy
 * (art. 130) keep transactional messages (performance of the contract) apart from marketing, which needs a specific consent.
 */
final class ItAgcomAliasSmsGdprStrategy extends AbstractTelecomStrategy
{
    public function __construct(private readonly E164PhoneNumberNormalizer $phones) {}

    public function jurisdiction(): string
    {
        return 'IT';
    }

    public function code(): string
    {
        return 'it_agcom';
    }

    public function supports(?string $phoneE164, string $tenantCountry): bool
    {
        return $phoneE164 === null ? strtoupper($tenantCountry) === 'IT' : str_starts_with($phoneE164, '+39');
    }

    public function evaluate(ComplianceContext $context): ComplianceDecision
    {
        if ($context->phoneE164 !== null && ! $context->channel->isTelegram() && ! $this->phones->isItalianMobile($context->phoneE164)) {
            return ComplianceDecision::block('it_not_mobile');
        }

        $verdict = $this->consentVerdict($context);

        if ($verdict !== null) {
            return $verdict;
        }

        if (! $context->channel->isSms() || $context->alphanumericSenderId === null || $context->alphanumericSenderId === '') {
            return ComplianceDecision::allow();
        }

        return $this->aliasVerdict($context);
    }

    public function isAliasRegistered(?string $registrationCode): bool
    {
        return $registrationCode !== null && preg_match('/^[A-Za-z0-9][A-Za-z0-9\-_\/]{5,39}$/', trim($registrationCode)) === 1;
    }

    protected function defaultOptOutKeywords(): array
    {
        return ['STOP', 'ANNULLA', 'CANCELLA', 'DISISCRIVI', 'UNSUBSCRIBE'];
    }

    protected function reasonPrefix(): string
    {
        return 'it';
    }

    private function aliasVerdict(ComplianceContext $context): ComplianceDecision
    {
        if ($this->isAliasRegistered($context->agcomRegistrationCode)) {
            return ComplianceDecision::allow([], $context->alphanumericSenderId);
        }

        $numeric = $context->certifiedNumericSender;

        if ($numeric !== null && $numeric !== '') {
            return ComplianceDecision::allow(['it_alias_unregistered_numeric_fallback'], $numeric, true);
        }

        return ComplianceDecision::block('it_alias_spoofing_blocked', ['it_alias_unregistered']);
    }
}
