<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Data\TaxPaymentReferenceData;
use Modules\TaxPaymentCompliance\Models\LegalInterestRate;
use Modules\TaxPaymentCompliance\Models\RavvedimentoTierRule;
use Modules\TaxPaymentCompliance\Models\SwissAuthorityRule;
use Modules\TaxPaymentCompliance\Models\TaxCode;

/**
 * Reference data of Mod 165 (F24, ravvedimento operoso, Swiss tax installments): the codici tributo with their compilation rules, the legal interest rates, the
 * sanction bands and the Swiss authority rules. The texts live in the translation group TAXPAY (TaxPaymentTranslationsSeeder). Idempotent.
 */
final class TaxPaymentComplianceReferenceSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $this->taxCodes();
        $this->legalInterestRates();
        $this->tiers();
        $this->swissRules();
    }

    private function taxCodes(): void
    {
        foreach (TaxPaymentReferenceData::taxCodes() as $row) {
            $flags = $row['flags'];

            TaxCode::updateOrCreate(
                ['tenant_id' => null, 'section' => $row['section'], 'code' => $row['code']],
                [
                    'tax_group' => $row['group'],
                    'translation_key' => 'TAXPAY.CODE.'.$row['code'],
                    'requires_rateazione' => str_contains($flags, 'R'),
                    'requires_mese' => str_contains($flags, 'M'),
                    'requires_anno' => str_contains($flags, 'A'),
                    'requires_codice_ente' => str_contains($flags, 'E'),
                    'requires_matricola' => str_contains($flags, 'X'),
                    'allowed_debit' => str_contains($flags, 'D'),
                    'allowed_credit' => str_contains($flags, 'C'),
                    'penalty_tax_code' => $row['penalty'],
                    'interest_tax_code' => $row['interest'],
                    'is_ravvedimento_code' => $row['ravvedimento'],
                    'is_active' => true,
                ],
            );
        }
    }

    private function legalInterestRates(): void
    {
        foreach (TaxPaymentReferenceData::legalInterestRates() as $row) {
            LegalInterestRate::updateOrCreate(
                ['tenant_id' => null, 'valid_from' => $row['from']],
                ['valid_to' => $row['to'], 'annual_percent' => $row['percent'], 'legal_reference' => $row['reference']],
            );
        }
    }

    private function tiers(): void
    {
        foreach (TaxPaymentReferenceData::ravvedimentoTiers() as $row) {
            RavvedimentoTierRule::updateOrCreate(
                ['tenant_id' => null, 'regime' => $row['regime'], 'code' => $row['code']],
                [
                    'tier' => $row['tier'],
                    'violation_from' => $row['from'],
                    'violation_to' => $row['to'],
                    'min_days' => $row['min'],
                    'max_days' => $row['max'],
                    'percent_per_day' => $row['per_day'],
                    'fixed_percent' => $row['fixed'],
                    'base_sanction_percent' => $row['base'],
                    'translation_key' => 'TAXPAY.TIER.'.strtoupper($row['code']),
                    'legal_reference' => $row['reference'],
                ],
            );
        }
    }

    private function swissRules(): void
    {
        foreach (TaxPaymentReferenceData::swissRules() as $row) {
            SwissAuthorityRule::updateOrCreate(
                ['tenant_id' => null, 'authority_level' => $row['authority'], 'canton_code' => $row['canton'], 'vat_method' => $row['vat_method'], 'tax_year_from' => $row['year_from']],
                [
                    'tax_year_to' => null,
                    'installment_count' => $row['installments'],
                    'due_dates' => $row['due_dates'],
                    'remunerative_rate' => $row['remunerative'],
                    'default_rate' => $row['default'],
                    'grace_days' => $row['grace'],
                    'day_basis' => $row['basis'],
                    'profit_tax_rate' => $row['profit'],
                    'capital_tax_permille' => $row['capital'],
                    'translation_key' => $row['key'],
                ],
            );
        }
    }
}
