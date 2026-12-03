<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Services;

use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleMatch;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleSpec;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;

/**
 * Walks the prioritised decision matrix in ascending order and returns the first rule whose criteria all hold, together with the decision trace: every
 * rule looked at and, for each, the criteria that passed or failed. The trace is what the visual simulator shows ("why was this VAT code applied?").
 */
final class DecisionMatrixEvaluator
{
    /** Swiss mail-order regime: the import tax of the consignment may not exceed CHF 5 (Art. 7 para. 3 lit. b MWSTG). */
    private const int LOW_VALUE_CONSIGNMENT_TAX_MINOR = 500;

    /**
     * @param  list<RuleSpec>  $rules  active rules ordered by priority
     */
    public function evaluate(TaxDeterminationInput $input, array $rules, ThresholdState $state): RuleMatch
    {
        $trace = [];

        foreach ($rules as $rule) {
            $criteria = $this->criteria($rule, $input, $state);
            $matched = array_all($criteria, static fn (array $criterion): bool => $criterion['passed']);

            $trace[] = [
                'rule_id' => $rule->id,
                'rule_key' => $rule->key,
                'priority' => $rule->priority,
                'rule_name' => $rule->name($input->locale),
                'matched' => $matched,
                'criteria' => $criteria,
            ];

            if ($matched) {
                return new RuleMatch($rule, $trace);
            }
        }

        throw TaxEngineException::because('no_rule_matched', ['seller' => $input->sellerCountry, 'ship_to' => $input->shipToCountry, 'buyer' => $input->buyerType->value]);
    }

    /**
     * @return list<array{criterion: string, expected: string, actual: string, passed: bool}>
     */
    private function criteria(RuleSpec $rule, TaxDeterminationInput $input, ThresholdState $state): array
    {
        $criteria = [
            $this->criterion('seller_fiscal_country', $rule->sellerCountry, $input->sellerCountry, EuCountries::matches($rule->sellerCountry, $input->sellerCountry)),
            $this->criterion('ship_from_country', $rule->shipFromCountry, $input->shipFromCountry, EuCountries::matches($rule->shipFromCountry, $input->shipFromCountry)),
            $this->criterion('ship_to_country', $rule->shipToCountry, $input->shipToCountry, EuCountries::matches($rule->shipToCountry, $input->shipToCountry, $input->sellerCountry)),
        ];

        if ($rule->buyerType !== null) {
            $criteria[] = $this->criterion('buyer_type', $rule->buyerType, $input->buyerType->value, $rule->buyerType === $input->buyerType->value);
        }

        if ($rule->productGroup !== null) {
            $criteria[] = $this->criterion('product_tax_group', $rule->productGroup, $input->productGroup->value, $rule->productGroup === $input->productGroup->value);
        }

        if ($rule->requiresValidVies !== null) {
            $criteria[] = $this->criterion('valid_vies', $this->flag($rule->requiresValidVies), $this->flag($input->hasValidVies()), $rule->requiresValidVies === $input->hasValidVies());
        }

        if ($rule->requiresOssExceeded !== null) {
            $criteria[] = $this->criterion('oss_threshold_exceeded', $this->flag($rule->requiresOssExceeded), $this->flag($state->ossExceeded), $rule->requiresOssExceeded === $state->ossExceeded);
        }

        if ($rule->requiresMailOrderExceeded !== null) {
            $criteria[] = $this->criterion('ch_mail_order_threshold_exceeded', $this->flag($rule->requiresMailOrderExceeded), $this->flag($state->mailOrderExceeded), $rule->requiresMailOrderExceeded === $state->mailOrderExceeded);
        }

        if ($rule->maxConsignmentValueEur !== null) {
            $actual = $input->consignmentValueEur;
            $passed = $actual !== null && Money::toMinor($actual) <= Money::toMinor($rule->maxConsignmentValueEur);
            $criteria[] = $this->criterion('consignment_value_eur', '<= '.$rule->maxConsignmentValueEur, $actual ?? 'n/a', $passed);
        }

        if ($rule->regime === 'ch_mail_order') {
            $actual = $input->consignmentTaxChf;
            $passed = $actual === null || Money::toMinor($actual) <= self::LOW_VALUE_CONSIGNMENT_TAX_MINOR;
            $criteria[] = $this->criterion('consignment_tax_chf', '<= 5.00', $actual ?? 'n/a', $passed);
        }

        return $criteria;
    }

    /**
     * @return array{criterion: string, expected: string, actual: string, passed: bool}
     */
    private function criterion(string $name, string $expected, string $actual, bool $passed): array
    {
        return ['criterion' => $name, 'expected' => $expected, 'actual' => $actual, 'passed' => $passed];
    }

    private function flag(bool $value): string
    {
        return $value ? 'true' : 'false';
    }
}
