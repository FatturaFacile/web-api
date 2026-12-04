<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\WorkshopTireShop\Models\ChDisposalTariffRow;
use Modules\WorkshopTireShop\Models\PfuBracketRow;
use Modules\WorkshopTireShop\Models\StorageTariff;

/**
 * Global reference data of the workshop and tire shop vertical (Mod 124): the PFU contribution brackets (Italy, D.M. 82/2011), the Swiss advance disposal
 * fees (vRG) and default storage tariffs. The rows have no company (visible to all, read only) and are replaced by their code, so the seeder is idempotent.
 *
 * ALL AMOUNTS ARE INDICATIVE placeholders flagged is_indicative: verify them with the current Ecopneus / CONAI tariff (PFU) and the current Swiss
 * recycling fee schedule (vRG) before billing, and override them per company where needed.
 */
final class WorkshopTireShopReferenceDataSeeder extends GlobalDataSeeder
{
    private const string VALID_FROM = '2025-01-01';

    protected function seedGlobalData(): void
    {
        $note = 'Indicative value: verify with the current official tariff';

        foreach ([
            ['PFU_A', 0, 3, '0.46'], ['PFU_B', 3, 7, '1.56'], ['PFU_C', 7, 12, '2.87'], ['PFU_D', 12, 20, '5.10'], ['PFU_E', 20, 50, '9.80'], ['PFU_F', 50, 500, '26.00'],
        ] as [$code, $min, $max, $amount]) {
            PfuBracketRow::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $code, 'valid_from' => self::VALID_FROM],
                ['min_weight_kg' => $min, 'max_weight_kg' => $max, 'contribution_amount' => $amount, 'currency' => 'EUR', 'valid_to' => null, 'vat_regime' => 'standard', 'is_indicative' => true, 'reference_note' => $note.' (CONAI / Ecopneus, D.M. 82/2011).'],
            );
        }

        foreach ([
            ['VRG_PASSENGER', 'passenger', '3.00'], ['VRG_LIGHT_TRUCK', 'light_truck', '5.00'], ['VRG_TRUCK', 'truck', '12.00'], ['VRG_MOTORCYCLE', 'motorcycle', '1.50'],
        ] as [$code, $category, $amount]) {
            ChDisposalTariffRow::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $code, 'valid_from' => self::VALID_FROM],
                ['tire_category' => $category, 'amount_per_unit' => $amount, 'currency' => 'CHF', 'valid_to' => null, 'vat_regime' => 'standard', 'is_indicative' => true, 'reference_note' => $note.' (advance disposal fee, vRG).'],
            );
        }

        foreach ([
            ['HG_WINTER_CHF', 'winter', '60.00', 'CHF', 6], ['HG_SUMMER_CHF', 'summer', '60.00', 'CHF', 6], ['HG_ALL_SEASON_CHF', 'all_season', '90.00', 'CHF', 12],
            ['HG_WINTER_EUR', 'winter', '55.00', 'EUR', 6], ['HG_SUMMER_EUR', 'summer', '55.00', 'EUR', 6], ['HG_ALL_SEASON_EUR', 'all_season', '85.00', 'EUR', 12],
        ] as [$code, $season, $fee, $currency, $months]) {
            StorageTariff::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $code],
                ['season' => $season, 'fee_amount' => $fee, 'currency' => $currency, 'per_months' => $months, 'vat_rate_key' => 'standard', 'is_active' => true],
            );
        }
    }
}
