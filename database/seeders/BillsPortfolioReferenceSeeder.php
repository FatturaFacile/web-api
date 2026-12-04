<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Enums\PortfolioAccountRole;
use Modules\BillsPortfolio\Models\AccountDefault;
use Modules\BillsPortfolio\Models\StampRule;

/**
 * Global reference data of the bills and checks portfolio (Mod 229): the stamp duty rules (Italy: 12 per mille on the pagherò and the payable bills,
 * 11 per mille on the accepted drafts, on every 100 euro or fraction; Switzerland: a configurable rule, set to no duty until the company or the law
 * fixes one, Art. 990 ff. CO) and the ledger account of every posting role. The rows have no company (visible to all, read-only); a company overrides
 * them with its own rows. The seeder is idempotent.
 */
final class BillsPortfolioReferenceSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $rules = [
            ['IT', EffectType::PAGHERO, '12.000', 'DPR 642/1972, tariffa allegata: cambiale pagherò, 12 per mille'],
            ['IT', EffectType::TRATTA_ACCETTATA, '11.000', 'DPR 642/1972, tariffa allegata: cambiale tratta, 11 per mille'],
            ['IT', EffectType::CAMBIALE_PASSIVA, '12.000', 'DPR 642/1972, tariffa allegata: pagherò cambiario emesso, 12 per mille'],
            ['CH', EffectType::PAGHERO, '0.000', 'Art. 990 ff. CO: nessuna imposta federale prevista, regola configurabile'],
            ['CH', EffectType::TRATTA_ACCETTATA, '0.000', 'Art. 990 ff. CO: nessuna imposta federale prevista, regola configurabile'],
            ['CH', EffectType::CAMBIALE_PASSIVA, '0.000', 'Art. 990 ff. CO: nessuna imposta federale prevista, regola configurabile'],
        ];

        foreach ($rules as [$country, $type, $rate, $reference]) {
            StampRule::query()->updateOrCreate(
                ['tenant_id' => null, 'country' => $country, 'effect_type' => $type->value],
                ['rate_per_mille' => $rate, 'rounding_unit' => $country === 'IT' ? '100.00' : '0.00', 'min_amount' => '0.00', 'is_active' => true, 'legal_reference' => $reference],
            );
        }

        foreach (PortfolioAccountRole::cases() as $role) {
            $defaults = $role->defaults();

            AccountDefault::query()->updateOrCreate(
                ['tenant_id' => null, 'role' => $role->value],
                ['account_code' => $defaults['code'], 'account_name' => $defaults['name'], 'account_type' => $defaults['type'], 'normal_balance' => $defaults['balance'], 'is_active' => true],
            );
        }
    }
}
