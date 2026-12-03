<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Rules every jurisdiction shares: an opted out number is never contacted, marketing needs an explicit opt-in and transactional messages (utility,
 * authentication) need an existing customer relationship or a transactional opt-in. The jurisdictions add number validation, sender rules and keywords.
 */
abstract class AbstractTelecomStrategy implements OmnichannelPrivacyTelecomStrategyInterface
{
    /**
     * Unsubscribe words of the jurisdiction (upper case, no accents).
     *
     * @return list<string>
     */
    abstract protected function defaultOptOutKeywords(): array;

    /**
     * Prefix of the refusal reasons of the jurisdiction: ch, it or intl.
     */
    abstract protected function reasonPrefix(): string;

    final public function isOptOutKeyword(string $text, array $accountKeywords = []): bool
    {
        $normalized = $this->normalizeWord($text);

        if ($normalized === '') {
            return false;
        }

        $keywords = array_map($this->normalizeWord(...), [...$this->defaultOptOutKeywords(), ...$accountKeywords]);

        return in_array($normalized, array_filter($keywords), true);
    }

    /**
     * Consent and relationship checks common to every jurisdiction; null when they pass.
     */
    final protected function consentVerdict(ComplianceContext $context): ?ComplianceDecision
    {
        $prefix = $this->reasonPrefix();

        if ($context->optedOut) {
            return ComplianceDecision::block('opted_out');
        }

        if (! $context->category->isTransactional()) {
            return $context->marketingOptIn ? null : ComplianceDecision::block($prefix.'_marketing_opt_in_required');
        }

        if (! $context->hasTransactionalRelationship && ! $context->utilityOptIn && ! $context->marketingOptIn) {
            return ComplianceDecision::block($prefix.'_no_relationship');
        }

        return null;
    }

    private function normalizeWord(string $text): string
    {
        $text = trim($text);
        $text = preg_replace('/^[\p{P}\p{Z}\s]+|[\p{P}\p{Z}\s]+$/u', '', $text) ?? '';
        $text = strtr($text, ['Ê' => 'E', 'ê' => 'e', 'É' => 'E', 'é' => 'e', 'È' => 'E', 'è' => 'e', 'À' => 'A', 'à' => 'a', 'Ü' => 'U', 'ü' => 'u']);

        return mb_strtoupper($text);
    }
}
