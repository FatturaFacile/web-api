<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Services;

use Modules\NotaryVertical\Domain\Enums\PropertyScenario;

/**
 * Taxes of an Italian deed, in euro cents (pure rules, parameters injected from config notary_vertical.italy).
 *
 * Cadastral value = cadastral income x 1.05 x multiplier (110 -> 115.5 for the first home, 120 -> 126 for the other residential properties, 80 for A/10
 * and D/5, 60 for D, 40.8 for C/1). With the prezzo-valore option the registration tax is computed on the cadastral value instead of the declared price.
 * The proportional registration tax has a floor (1000 euro); the substitute tax is computed on the mortgage amount (0.25 % first home, 2 % otherwise);
 * the first-home repurchase credit cannot exceed the registration tax due.
 */
final class ItalianTaxRules
{
    /**
     * @param  array<string, mixed>  $config
     */
    public function __construct(private readonly array $config) {}

    /**
     * @param  array{scenario: string, price: float|int, prezzo_valore?: bool, cadastral_income?: float|int, cadastral_category?: string, appurtenances?: list<array{category: string, income: float|int}>, mortgage_amount?: float|int, previous_home_tax_paid?: float|int, substitute_prima_casa?: bool}  $input
     * @return array{scenario: string, taxable_base_cents: int, cadastral_value_cents: int, cadastral_multiplier: float, appurtenance_value_cents: int, registration_tax_cents: int, mortgage_tax_cents: int, cadastral_tax_cents: int, stamp_duty_cents: int, mortgage_fee_cents: int, substitute_tax_cents: int, first_home_credit_cents: int, total_cents: int, prezzo_valore: bool}
     */
    public function liquidate(array $input): array
    {
        $scenario = PropertyScenario::from($input['scenario']);
        $rules = $this->config['scenarios'][$scenario->value];
        $priceCents = $this->cents($input['price']);
        $category = strtoupper((string) ($input['cadastral_category'] ?? 'A/2'));
        $multiplier = $this->multiplier($category, $scenario);
        $cadastralCents = (int) round($this->cents($input['cadastral_income'] ?? 0) * $multiplier);

        // Appurtenances (C/2, C/6, C/7) take the multiplier of the residential group of the main property.
        $appurtenanceGroup = $scenario === PropertyScenario::PRIMA_CASA ? 'prima_casa' : 'residential';
        $appurtenanceMultiplier = round((float) $this->config['revaluation_factor'] * (float) $this->config['multipliers'][$appurtenanceGroup], 4);
        $appurtenanceCents = 0;

        foreach ($input['appurtenances'] ?? [] as $appurtenance) {
            $appurtenanceCents += (int) round($this->cents($appurtenance['income']) * $appurtenanceMultiplier);
        }

        $residential = in_array($scenario, [PropertyScenario::PRIMA_CASA, PropertyScenario::SECONDA_CASA], true);
        $prezzoValore = ($input['prezzo_valore'] ?? false) && $residential && ($cadastralCents + $appurtenanceCents) > 0;
        $base = $prezzoValore ? $cadastralCents + $appurtenanceCents : $priceCents;

        if ($rules['registration_rate'] !== null) {
            $registration = max((int) round($base * (float) $rules['registration_rate'] / 100), $this->cents($this->config['registration_minimum']));
        } else {
            $registration = $this->cents($rules['registration_fixed']);
        }

        $transcribed = ! in_array($scenario, [PropertyScenario::FIXED_DEED, PropertyScenario::FIXED_DEED_LOW], true);
        $mortgageCents = $this->cents($input['mortgage_amount'] ?? 0);
        $substituteRate = ($input['substitute_prima_casa'] ?? false) ? (float) $this->config['scenarios']['prima_casa']['substitute_tax_rate'] : (float) $rules['substitute_tax_rate'];
        $substitute = $mortgageCents > 0 ? (int) round($mortgageCents * $substituteRate / 100) : 0;
        $credit = $scenario === PropertyScenario::PRIMA_CASA ? min($this->cents($input['previous_home_tax_paid'] ?? 0), $registration) : 0;
        $mortgageTax = $this->cents($rules['mortgage_tax']);
        $cadastralTax = $this->cents($rules['cadastral_tax']);
        $stamp = $transcribed ? $this->cents($this->config['stamp_duty']) : 0;
        $fee = $transcribed ? $this->cents($this->config['mortgage_fee']) : 0;

        return [
            'scenario' => $scenario->value,
            'taxable_base_cents' => $base,
            'cadastral_value_cents' => $cadastralCents,
            'cadastral_multiplier' => $multiplier,
            'appurtenance_value_cents' => $appurtenanceCents,
            'registration_tax_cents' => $registration,
            'mortgage_tax_cents' => $mortgageTax,
            'cadastral_tax_cents' => $cadastralTax,
            'stamp_duty_cents' => $stamp,
            'mortgage_fee_cents' => $fee,
            'substitute_tax_cents' => $substitute,
            'first_home_credit_cents' => $credit,
            'total_cents' => $registration + $mortgageTax + $cadastralTax + $stamp + $fee + $substitute - $credit,
            'prezzo_valore' => $prezzoValore,
        ];
    }

    /** Cadastral value (euro cents) of a property from its cadastral income. */
    public function cadastralValueCents(float|int $income, string $category, PropertyScenario $scenario): int
    {
        return (int) round($this->cents($income) * $this->multiplier(strtoupper($category), $scenario));
    }

    /** Revaluation (1.05) times the legal multiplier: 115.5 first home, 126 other residential, 84 A/10 and D/5, 63 D, 42.84 C/1. */
    private function multiplier(string $category, PropertyScenario $scenario): float
    {
        $rules = $this->config['scenarios'][$scenario->value];
        $group = $scenario === PropertyScenario::PRIMA_CASA ? 'prima_casa' : ($this->config['category_groups'][$category] ?? $rules['cadastral_group']);

        return round((float) $this->config['revaluation_factor'] * (float) $this->config['multipliers'][$group], 4);
    }

    private function cents(float|int|string $amount): int
    {
        return (int) round((float) $amount * 100);
    }
}
