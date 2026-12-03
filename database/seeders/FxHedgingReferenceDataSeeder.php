<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\FxHedgingTreasury\Domain\Enums\FinancingCategory;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Enums\RateSource;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;
use Modules\FxHedgingTreasury\Models\AccountTemplate;
use Modules\FxHedgingTreasury\Models\EstvSafeHarbourRate;
use Modules\FxHedgingTreasury\Models\MarketRate;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Global reference data of the FX hedging and treasury module (Mod 166): the ESTV / AFC safe harbour interest rates of 2025 and 2026 (CHF, EUR, USD), the
 * baseline ECB / SNB spot rates and forward curve of EUR/CHF, USD/CHF, EUR/USD and GBP/CHF, and the OIC 32 / Swiss GAAP FER 27 default account mapping
 * templates. Rows have no company (visible to all) and are replaced by their natural key, so the seeder is idempotent. The rates are reference values to be
 * checked against the circular of the year and the market feed of the day: companies override them with their own rows.
 */
final class FxHedgingReferenceDataSeeder extends GlobalDataSeeder
{
    private const string CIRCULAR_2025 = 'ESTV circular on safe harbour interest rates 2025';

    private const string CIRCULAR_2026 = 'ESTV circular on safe harbour interest rates 2026';

    /** @var array<int, array<string, array{min: string, max: string}>> */
    private const array SAFE_HARBOUR = [
        2025 => ['CHF' => ['min' => '1.2500', 'max' => '3.5000'], 'EUR' => ['min' => '3.2500', 'max' => '4.5000'], 'USD' => ['min' => '4.5000', 'max' => '6.0000']],
        2026 => ['CHF' => ['min' => '0.7500', 'max' => '2.5000'], 'EUR' => ['min' => '2.5000', 'max' => '3.7500'], 'USD' => ['min' => '3.7500', 'max' => '5.2500']],
    ];

    /** Real estate financing of the circular, CHF only. */
    private const array REAL_ESTATE_MAX = [2025 => '3.0000', 2026 => '2.2500'];

    /** @var array<string, array{0: string, 1: string, 2: RateSource}> pair => [base, quote, source]; the spot is per base unit */
    private const array BASELINE_SPOTS = [
        'EUR/CHF' => ['EUR', 'CHF', RateSource::Snb],
        'USD/CHF' => ['USD', 'CHF', RateSource::Snb],
        'GBP/CHF' => ['GBP', 'CHF', RateSource::Snb],
        'EUR/USD' => ['EUR', 'USD', RateSource::Ecb],
    ];

    private const array SPOT_VALUES = ['EUR/CHF' => '0.93500000', 'USD/CHF' => '0.79500000', 'GBP/CHF' => '1.07500000', 'EUR/USD' => '1.17600000'];

    private const array TENORS = [30, 90, 180, 365];

    private const string BASELINE_DATE = '2026-01-02';

    protected function seedGlobalData(): void
    {
        $this->safeHarbourRates();
        $this->marketRates();
        $this->accountTemplates();
    }

    private function safeHarbourRates(): void
    {
        foreach (self::SAFE_HARBOUR as $year => $currencies) {
            $circular = $year === 2025 ? self::CIRCULAR_2025 : self::CIRCULAR_2026;

            foreach ($currencies as $currency => $limits) {
                $this->rate($year, $currency, SafeHarbourDirection::AdvanceToRelated, FinancingCategory::Operational, $limits['min'], null, $circular);
                $this->rate($year, $currency, SafeHarbourDirection::LoanFromRelated, FinancingCategory::Operational, null, $limits['max'], $circular);
            }

            $this->rate($year, 'CHF', SafeHarbourDirection::LoanFromRelated, FinancingCategory::RealEstate, null, self::REAL_ESTATE_MAX[$year], $circular);
        }
    }

    private function rate(int $year, string $currency, SafeHarbourDirection $direction, FinancingCategory $category, ?string $min, ?string $max, string $circular): void
    {
        EstvSafeHarbourRate::query()->updateOrCreate(
            ['tenant_id' => null, 'fiscal_year' => $year, 'currency' => $currency, 'direction' => $direction->value, 'category' => $category->value],
            ['min_lending_rate' => $min, 'max_borrowing_rate' => $max, 'circular_reference' => $circular, 'notes' => 'Reference value: verify against the circular of the year.'],
        );
    }

    private function marketRates(): void
    {
        foreach (self::BASELINE_SPOTS as $pair => [$base, $quote, $source]) {
            $spot = self::SPOT_VALUES[$pair];
            $this->marketRate($base, $quote, 0, $spot, '0.00000000', $source);

            foreach (self::TENORS as $days) {
                $time = Dec::div((string) $days, '365');
                $quoteGrowth = Dec::add('1', Dec::mul(Dec::div((string) config('fx_hedging.interest_rates.'.$quote, '0'), '100'), $time));
                $baseGrowth = Dec::add('1', Dec::mul(Dec::div((string) config('fx_hedging.interest_rates.'.$base, '0'), '100'), $time));
                $outright = Dec::round(Dec::div(Dec::mul($spot, $quoteGrowth), $baseGrowth), 8);
                $this->marketRate($base, $quote, $days, $outright, Dec::round(Dec::sub($outright, $spot), 8), $source);
            }
        }
    }

    private function marketRate(string $base, string $quote, int $tenor, string $rate, string $points, RateSource $source): void
    {
        // The date column is compared as a date: a plain equality would miss the stored date-time on SQLite and the seeder would duplicate the rows.
        $existing = MarketRate::query()
            ->whereNull('tenant_id')->whereDate('rate_date', self::BASELINE_DATE)
            ->where(['base_currency' => $base, 'quote_currency' => $quote, 'tenor_days' => $tenor, 'source' => $source->value])
            ->first();

        if ($existing !== null) {
            $existing->forceFill(['rate' => $rate, 'swap_points' => $points, 'is_manual' => false])->save();

            return;
        }

        MarketRate::query()->create([
            'tenant_id' => null, 'rate_date' => self::BASELINE_DATE, 'base_currency' => $base, 'quote_currency' => $quote, 'tenor_days' => $tenor, 'source' => $source->value,
            'rate' => $rate, 'swap_points' => $points, 'is_manual' => false,
        ]);
    }

    private function accountTemplates(): void
    {
        foreach ($this->templates() as $jurisdiction => $roles) {
            foreach ($roles as $role => [$reference, $code]) {
                AccountTemplate::query()->updateOrCreate(
                    ['tenant_id' => null, 'jurisdiction' => $jurisdiction, 'role' => $role],
                    ['statement_reference' => $reference, 'suggested_code' => $code, 'label_key' => 'FXH.ACCOUNT_ROLE.'.$role],
                );
            }
        }
    }

    /**
     * @return array<string, array<string, array{0: string, 1: string}>> jurisdiction => role => [statement line, suggested code]
     */
    private function templates(): array
    {
        $r = static fn (HedgingAccountRole $role): string => $role->value;

        return [
            'IT' => [
                $r(HedgingAccountRole::DerivativeAsset) => ['SP C.III.5 — strumenti finanziari derivati attivi', '1380'],
                $r(HedgingAccountRole::DerivativeLiability) => ['SP B.3 — strumenti finanziari derivati passivi', '2480'],
                $r(HedgingAccountRole::CashFlowHedgeReserve) => ['SP A.VII — riserva per operazioni di copertura dei flussi finanziari attesi', '2180'],
                $r(HedgingAccountRole::DeferredTaxLiability) => ['SP B.2 — fondo imposte differite', '2470'],
                $r(HedgingAccountRole::DerivativeGain) => ['CE D.18.d — rivalutazioni di strumenti finanziari derivati', '4890'],
                $r(HedgingAccountRole::DerivativeLoss) => ['CE D.19.d — svalutazioni di strumenti finanziari derivati', '6890'],
                $r(HedgingAccountRole::HedgedItemAdjustment) => ['Rettifica della voce coperta (OIC 32, copertura di fair value)', '1385'],
                $r(HedgingAccountRole::RealizedFxResult) => ['CE C.17-bis — utili e perdite su cambi', '6895'],
                $r(HedgingAccountRole::BankClearing) => ['SP C.IV.1 — depositi bancari', '1001'],
                $r(HedgingAccountRole::InterestIncomeIntercompany) => ['CE C.16.d — proventi finanziari da imprese del gruppo', '4810'],
                $r(HedgingAccountRole::InterestExpenseIntercompany) => ['CE C.17 — interessi passivi verso imprese del gruppo', '6510'],
                $r(HedgingAccountRole::WithholdingTaxReceivable) => ['SP C.II.5-bis — crediti tributari (ritenute subite)', '1340'],
                $r(HedgingAccountRole::WithholdingTaxPayable) => ['SP D.12 — debiti tributari (ritenute operate)', '2640'],
            ],
            'CH' => [
                $r(HedgingAccountRole::DerivativeAsset) => ['Positive Wiederbeschaffungswerte (Art. 960b OR)', '1180'],
                $r(HedgingAccountRole::DerivativeLiability) => ['Negative Wiederbeschaffungswerte (Art. 960b OR)', '2380'],
                $r(HedgingAccountRole::DeferredHedgeResult) => ['Abgegrenztes Sicherungsergebnis (Swiss GAAP FER 27)', '1399'],
                $r(HedgingAccountRole::DeferredTaxLiability) => ['Latente Steuerverbindlichkeiten', '2600'],
                $r(HedgingAccountRole::DerivativeGain) => ['Finanzertrag (Art. 959b OR)', '6890'],
                $r(HedgingAccountRole::DerivativeLoss) => ['Finanzaufwand (Art. 959b OR)', '6990'],
                $r(HedgingAccountRole::HedgedItemAdjustment) => ['Anpassung des Grundgeschäfts (Swiss GAAP FER 27)', '1185'],
                $r(HedgingAccountRole::RealizedFxResult) => ['Finanzergebnis aus Fremdwährungen (Art. 959b OR)', '6895'],
                $r(HedgingAccountRole::BankClearing) => ['Flüssige Mittel (Art. 959a OR)', '1020'],
                $r(HedgingAccountRole::InterestIncomeIntercompany) => ['Finanzertrag Konzerngesellschaften', '6850'],
                $r(HedgingAccountRole::InterestExpenseIntercompany) => ['Finanzaufwand Konzerngesellschaften', '6950'],
                $r(HedgingAccountRole::WithholdingTaxReceivable) => ['Guthaben Verrechnungssteuer', '1176'],
                $r(HedgingAccountRole::WithholdingTaxPayable) => ['Verbindlichkeit Verrechnungssteuer', '2206'],
            ],
        ];
    }
}
