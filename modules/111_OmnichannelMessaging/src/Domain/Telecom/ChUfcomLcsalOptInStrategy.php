<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Switzerland (+41): Art. 3 para. 1 let. o of the Federal Act against Unfair Competition (UCA / LCSl) allows mass advertising by telephone, SMS and
 * messenger only with the prior consent of the recipient, and the revised data protection act (nLPD) asks for a legitimate basis for the processing.
 * So marketing needs an explicit opt-in, while utility and authentication messages need an existing customer relationship (an invoice, an appointment)
 * or a transactional opt-in. SMS and WhatsApp go to Swiss mobile numbers (+41 75 to 79). STOP, STOPP and ARRET opt the number out.
 */
final class ChUfcomLcsalOptInStrategy extends AbstractTelecomStrategy
{
    public function __construct(private readonly E164PhoneNumberNormalizer $phones) {}

    public function jurisdiction(): string
    {
        return 'CH';
    }

    public function code(): string
    {
        return 'ch_ufcom_lcsl';
    }

    public function supports(?string $phoneE164, string $tenantCountry): bool
    {
        return $phoneE164 === null ? strtoupper($tenantCountry) === 'CH' : str_starts_with($phoneE164, '+41');
    }

    public function evaluate(ComplianceContext $context): ComplianceDecision
    {
        $warnings = [];

        if ($context->phoneE164 !== null && ! $context->channel->isTelegram() && ! $this->phones->isSwissMobile($context->phoneE164)) {
            return ComplianceDecision::block('ch_not_mobile');
        }

        if ($context->channel->isSms() && $context->alphanumericSenderId !== null && preg_match('/^[A-Za-z0-9 ]{1,11}$/', $context->alphanumericSenderId) !== 1) {
            $warnings[] = 'ch_sender_id_invalid';
        }

        $verdict = $this->consentVerdict($context);

        if ($verdict !== null) {
            return $verdict;
        }

        if (! $context->category->isTransactional()) {
            $warnings[] = 'ch_marketing_opt_in_recorded';
        }

        return ComplianceDecision::allow($warnings);
    }

    protected function defaultOptOutKeywords(): array
    {
        return ['STOP', 'STOPP', 'ARRET', 'UNSUBSCRIBE'];
    }

    protected function reasonPrefix(): string
    {
        return 'ch';
    }
}
