<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleSpec;
use Modules\InternationalTaxEngine\Models\TaxDeterminationRule;

/**
 * The active rules of the decision matrix in evaluation order, with their translations.
 */
final class RuleRepository
{
    /** @var list<RuleSpec>|null */
    private ?array $rules = null;

    /**
     * @return list<RuleSpec>
     */
    public function active(): array
    {
        return $this->rules ??= $this->load(true);
    }

    /**
     * Every rule, the inactive ones included (administration view).
     *
     * @return list<RuleSpec>
     */
    public function all(): array
    {
        return $this->load(false);
    }

    /**
     * @return list<RuleSpec>
     */
    private function load(bool $activeOnly): array
    {
        $query = TaxDeterminationRule::query()->with(['translations', 'resolvedVatCode'])->orderBy('priority_order')->orderBy('rule_key');

        if ($activeOnly) {
            $query->where('is_active', true);
        }

        return $query->get()->map(static function (TaxDeterminationRule $rule): RuleSpec {
            $names = [];
            $explanations = [];

            foreach ($rule->translations as $translation) {
                $names[$translation->locale] = $translation->rule_name;
                $explanations[$translation->locale] = $translation->explanation_template;
            }

            return new RuleSpec(
                (string) $rule->id,
                $rule->rule_key,
                $rule->priority_order,
                $rule->seller_fiscal_country,
                $rule->ship_from_country,
                $rule->ship_to_country,
                $rule->buyer_type,
                $rule->product_tax_group,
                $rule->requires_oss_threshold_exceeded,
                $rule->requires_ch_mail_order_threshold_exceeded,
                $rule->requires_valid_vies,
                $rule->max_consignment_value_eur === null ? null : (string) $rule->max_consignment_value_eur,
                $rule->resolvedVatCode?->code,
                $rule->rate_resolution,
                $rule->regime,
                array_values($rule->handling_flags ?? []),
                $names,
                $explanations,
            );
        })->values()->all();
    }
}
