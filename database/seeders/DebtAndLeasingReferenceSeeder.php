<?php

declare(strict_types=1);

namespace Database\Seeders;

use DateTimeImmutable;
use Illuminate\Database\Seeder;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;
use Modules\DebtAndLeasing\Models\ReferenceInterestRate;

/**
 * Benchmark fixings of the debt and leasing module (Mod 147), shared by every company (no tenant): a daily SARON series, monthly
 * EURIBOR 3M / 6M fixings and the quarterly TEGM (Banca d'Italia, average global effective rates) of the mortgage and loan categories.
 * The values are illustrative reference data for demo and onboarding: real fixings are imported through the reference rates API.
 * Idempotent: a fixing already present is left as it is.
 */
final class DebtAndLeasingReferenceSeeder extends Seeder
{
    /** @var array<string, string> month (Y-m) => EURIBOR 3M percent */
    private const array Euribor3M = [
        '2026-01' => '2.0300', '2026-02' => '2.0100', '2026-03' => '1.9800', '2026-04' => '1.9600', '2026-05' => '1.9400', '2026-06' => '1.9300',
        '2026-07' => '1.9300', '2026-08' => '1.9500', '2026-09' => '1.9700', '2026-10' => '1.9900', '2026-11' => '2.0100', '2026-12' => '2.0200',
        '2027-01' => '2.0300', '2027-02' => '2.0400',
    ];

    /** @var array<string, array{0: string, 1: string}> quarter start (Y-m-d) => [mortgage, loan] TEGM percent */
    private const array Tegm = [
        '2026-01-01' => ['3.6100', '9.4200'],
        '2026-04-01' => ['3.5200', '9.3100'],
        '2026-07-01' => ['3.4800', '9.2500'],
        '2026-10-01' => ['3.4500', '9.2000'],
        '2027-01-01' => ['3.4300', '9.1800'],
    ];

    public function run(): void
    {
        $this->saron();
        $this->euribor();
        $this->tegm();
    }

    private function saron(): void
    {
        $day = new DateTimeImmutable('2026-01-01');
        $end = new DateTimeImmutable('2027-03-31');
        $step = 0;
        while ($day <= $end) {
            if ((int) $day->format('N') < 6) {
                // Gentle, deterministic wave around 0.05 % (the SNB policy rate is 0 %).
                $rate = number_format(0.05 + 0.02 * sin($step / 17), 6, '.', '');
                $this->store(ReferenceBenchmark::SARON, '', $day->format('Y-m-d'), $rate, 'SIX (illustrative)');
                $step++;
            }
            $day = $day->modify('+1 day');
        }
    }

    private function euribor(): void
    {
        foreach (self::Euribor3M as $month => $rate) {
            $first = $month.'-01';
            $this->store(ReferenceBenchmark::EURIBOR_3M, '', $first, $rate, 'EMMI (illustrative)');
            $this->store(ReferenceBenchmark::EURIBOR_6M, '', $first, bcadd($rate, '0.1000', 4), 'EMMI (illustrative)');
        }
    }

    private function tegm(): void
    {
        foreach (self::Tegm as $date => [$mortgage, $loan]) {
            $this->store(ReferenceBenchmark::TEGM_IT, 'mortgage', $date, $mortgage, 'Banca d\'Italia (illustrative)');
            $this->store(ReferenceBenchmark::TEGM_IT, 'loan', $date, $loan, 'Banca d\'Italia (illustrative)');
        }
    }

    private function store(ReferenceBenchmark $benchmark, string $category, string $date, string $rate, string $source): void
    {
        ReferenceInterestRate::firstOrCreateGlobal(
            ['benchmark' => $benchmark->value, 'category' => $category, 'fixing_date' => $date],
            ['rate_percent' => $rate, 'source' => $source],
        );
    }
}
