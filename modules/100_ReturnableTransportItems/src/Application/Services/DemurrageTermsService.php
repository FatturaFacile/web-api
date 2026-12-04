<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use Carbon\CarbonInterface;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageRuleResolver;
use Modules\ReturnableTransportItems\Domain\ValueObjects\DemurrageTerms;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiDemurrageRule;

/**
 * Loads the active free-days rules of the company and resolves the terms of a custody (see DemurrageRuleResolver for the order of precedence). The rules are read
 * once per request and kept in memory: a movement batch resolves its terms many times.
 */
final class DemurrageTermsService
{
    /** @var array<string, list<RtiDemurrageRule>> */
    private array $rules = [];

    public function __construct(private readonly DemurrageRuleResolver $resolver) {}

    public function termsFor(RtiContainerType $type, CounterpartyType $counterpartyType, ?string $counterpartyId, CarbonInterface $on): DemurrageTerms
    {
        return $this->resolver->resolve($this->rulesOf($counterpartyType), $type, $counterpartyType, $counterpartyId, $on);
    }

    /** Forget the cached rules (after a rule was saved in the same request). */
    public function flush(): void
    {
        $this->rules = [];
    }

    /**
     * @return list<RtiDemurrageRule>
     */
    private function rulesOf(CounterpartyType $counterpartyType): array
    {
        return $this->rules[$counterpartyType->value] ??= RtiDemurrageRule::query()
            ->where('counterparty_type', $counterpartyType->value)
            ->where('is_active', true)
            ->get()
            ->all();
    }
}
