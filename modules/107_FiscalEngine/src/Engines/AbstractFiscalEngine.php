<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Engines;

use App\Support\Money;
use Carbon\CarbonImmutable;
use Modules\FiscalEngine\Contracts\FiscalEngineInterface;
use Modules\FiscalEngine\Contracts\FiscalRuleLookupInterface;
use Modules\FiscalEngine\Exceptions\FiscalEngineException;
use Modules\FiscalEngine\Models\FiscalRule;

/**
 * What every country engine shares: the effective-dated rule lookup and the arithmetic of a withholding tax in integer cents.
 */
abstract class AbstractFiscalEngine implements FiscalEngineInterface
{
    public function __construct(protected readonly FiscalRuleLookupInterface $rules) {}

    public function rule(string $ruleType, string $code, CarbonImmutable $on): ?FiscalRule
    {
        return $this->rules->find($this->country(), $ruleType, $code, $on);
    }

    public function withholding(string $grossAmount, string $code, CarbonImmutable $on): array
    {
        $rule = $this->rule(FiscalRule::TypeWithholdingTax, $code, $on);
        $rate = $rule?->decimal(2);

        if ($rate === null) {
            throw FiscalEngineException::because('rule_not_found', ['country' => $this->country(), 'type' => FiscalRule::TypeWithholdingTax, 'code' => $code, 'date' => $on->toDateString()]);
        }

        $grossCents = Money::toCents($grossAmount);
        $withheldCents = Money::percentOf($grossCents, $rate);

        return [
            'code' => $code,
            'rate' => $rate,
            'gross' => Money::fromCents($grossCents),
            'withheld' => Money::fromCents($withheldCents),
            'net' => Money::fromCents($grossCents - $withheldCents),
        ];
    }

    /**
     * The VAT rates stored in the rule table for the date, as percentages with two decimals.
     *
     * @return array<string, string>
     */
    protected function tableVatRates(CarbonImmutable $on): array
    {
        $rates = [];

        foreach ($this->rules->forType($this->country(), FiscalRule::TypeVatRate, $on) as $code => $rule) {
            $rates[$code] = (string) $rule->decimal(2);
        }

        return $rates;
    }
}
