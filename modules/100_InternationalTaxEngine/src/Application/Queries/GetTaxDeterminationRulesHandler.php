<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

use Modules\InternationalTaxEngine\Application\Services\TaxEngineDictionary;
use Modules\InternationalTaxEngine\Models\TaxDeterminationRule;

final readonly class GetTaxDeterminationRulesHandler
{
    public function __construct(private TaxEngineDictionary $dictionary) {}

    /**
     * @return list<array<string, mixed>>
     */
    public function handle(GetTaxDeterminationRulesQuery $query): array
    {
        $locale = $this->dictionary->language($query->locale);
        $rules = TaxDeterminationRule::query()->with(['translations', 'resolvedVatCode'])->orderBy('priority_order')->orderBy('rule_key');

        if (! $query->includeInactive) {
            $rules->where('is_active', true);
        }

        return $rules->get()->map(static function (TaxDeterminationRule $rule) use ($locale): array {
            $translation = $rule->translations->firstWhere('locale', $locale) ?? $rule->translations->firstWhere('locale', 'en');

            return [
                'id' => (string) $rule->id,
                'rule_key' => $rule->rule_key,
                'priority_order' => $rule->priority_order,
                'seller_fiscal_country' => $rule->seller_fiscal_country,
                'ship_from_country' => $rule->ship_from_country,
                'ship_to_country' => $rule->ship_to_country,
                'buyer_type' => $rule->buyer_type,
                'product_tax_group' => $rule->product_tax_group,
                'requires_oss_threshold_exceeded' => $rule->requires_oss_threshold_exceeded,
                'requires_ch_mail_order_threshold_exceeded' => $rule->requires_ch_mail_order_threshold_exceeded,
                'requires_valid_vies' => $rule->requires_valid_vies,
                'max_consignment_value_eur' => $rule->max_consignment_value_eur === null ? null : (string) $rule->max_consignment_value_eur,
                'resolved_vat_code' => $rule->resolvedVatCode?->code,
                'rate_resolution' => $rule->rate_resolution->value,
                'regime' => $rule->regime,
                'handling_flags' => $rule->handling_flags ?? [],
                'is_active' => $rule->is_active,
                'is_global' => $rule->tenant_id === null,
                'rule_name' => $translation?->rule_name ?? $rule->rule_key,
                'explanation_template' => $translation?->explanation_template ?? '',
            ];
        })->values()->all();
    }
}
