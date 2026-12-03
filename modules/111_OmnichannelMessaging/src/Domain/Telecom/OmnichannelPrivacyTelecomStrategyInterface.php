<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * The telecom and privacy rules of one jurisdiction. The resolver picks the strategy from the country prefix of the recipient (+41, +39, others) and,
 * when there is no phone number (a Telegram chat), from the country of the company.
 */
interface OmnichannelPrivacyTelecomStrategyInterface
{
    /**
     * CH, IT or INTL.
     */
    public function jurisdiction(): string;

    /**
     * Stable code shown to the clients: ch_ufcom_lcsl, it_agcom or generic.
     */
    public function code(): string;

    public function supports(?string $phoneE164, string $tenantCountry): bool;

    public function evaluate(ComplianceContext $context): ComplianceDecision;

    /**
     * Whether an inbound text is an unsubscribe request (STOP, STOPP, ARRET ...), compared without case, accents or surrounding punctuation.
     *
     * @param  list<string>  $accountKeywords  keywords configured on the account, added to the ones of the jurisdiction
     */
    public function isOptOutKeyword(string $text, array $accountKeywords = []): bool;
}
