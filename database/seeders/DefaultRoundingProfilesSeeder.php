<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\MultiCurrencyPricingCatalogTranslations;
use Modules\DynamicMultiCurrencyPricing\Models\RoundingProfile;

/**
 * Shipped rounding profiles of the dynamic multi-currency price lists (Issue #455): the Swiss 5 Rappen grid for CHF, the retail psychological
 * endings (.90 and .95), the industrial four decimals, the cent for the other currencies and a tiered retail profile. The rows have no company
 * (visible to all, read-only) and are replaced by their code, so the seeder is idempotent. The names are translation keys (FXP.ROUNDING.<CODE>)
 * of MultiCurrencyPricingCatalogTranslations in the four languages.
 */
final class DefaultRoundingProfilesSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $names = MultiCurrencyPricingCatalogTranslations::profileNameKeys();

        foreach ($this->profiles() as $code => $profile) {
            RoundingProfile::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $code],
                $profile + ['name_key' => $names[$code], 'name' => null, 'is_active' => true],
            );
        }
    }

    /**
     * @return array<string, array<string, mixed>>
     */
    private function profiles(): array
    {
        return [
            'CHF_5_RAPPEN' => ['currency_code' => 'CHF', 'strategy' => 'SWISS_5_RAPPEN', 'direction' => 'NEAREST', 'step_value' => '0.0500', 'decimal_places' => 2, 'price_tiers' => null, 'is_default' => true],
            'RETAIL_90' => ['currency_code' => '*', 'strategy' => 'PSYCHOLOGICAL_90', 'direction' => 'NEAREST', 'step_value' => null, 'decimal_places' => 2, 'price_tiers' => null, 'is_default' => false],
            'RETAIL_95' => ['currency_code' => '*', 'strategy' => 'PSYCHOLOGICAL_95', 'direction' => 'NEAREST', 'step_value' => null, 'decimal_places' => 2, 'price_tiers' => null, 'is_default' => false],
            'INDUSTRIAL_4' => ['currency_code' => '*', 'strategy' => 'INDUSTRIAL_4_DECIMALS', 'direction' => 'NEAREST', 'step_value' => '0.0001', 'decimal_places' => 4, 'price_tiers' => null, 'is_default' => false],
            'EU_CENT' => ['currency_code' => '*', 'strategy' => 'HALF_UP_2_DECIMALS', 'direction' => 'NEAREST', 'step_value' => '0.0100', 'decimal_places' => 2, 'price_tiers' => null, 'is_default' => true],
            'TIERED_RETAIL' => [
                'currency_code' => '*',
                'strategy' => 'HALF_UP_2_DECIMALS',
                'direction' => 'NEAREST',
                'step_value' => null,
                'decimal_places' => 2,
                'price_tiers' => [
                    ['from' => '0.0000', 'to' => '10.0000', 'strategy' => 'HALF_UP_2_DECIMALS', 'step_value' => null, 'decimal_places' => 2, 'direction' => null],
                    ['from' => '10.0000', 'to' => '100.0000', 'strategy' => 'PSYCHOLOGICAL_90', 'step_value' => null, 'decimal_places' => 2, 'direction' => null],
                    ['from' => '100.0000', 'to' => null, 'strategy' => 'CUSTOM_STEP', 'step_value' => '5.0000', 'decimal_places' => 2, 'direction' => null],
                ],
                'is_default' => false,
            ],
        ];
    }
}
