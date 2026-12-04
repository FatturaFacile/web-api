<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Picks the strategy of a recipient: the first one that supports the country prefix of the number (or, without a number, the country of the company),
 * ending with the generic international rules.
 */
final class TelecomStrategyResolver
{
    /** @var list<OmnichannelPrivacyTelecomStrategyInterface> */
    private array $strategies;

    public function __construct(ChUfcomLcsalOptInStrategy $swiss, ItAgcomAliasSmsGdprStrategy $italian, GenericInternationalStrategy $generic)
    {
        $this->strategies = [$swiss, $italian, $generic];
    }

    public function resolve(?string $phoneE164, string $tenantCountry): OmnichannelPrivacyTelecomStrategyInterface
    {
        foreach ($this->strategies as $strategy) {
            if ($strategy->supports($phoneE164, $tenantCountry)) {
                return $strategy;
            }
        }

        return $this->strategies[array_key_last($this->strategies)];
    }
}
