<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\StrategicFinancialPlanning\Domain\Data\CapexItem;
use Modules\StrategicFinancialPlanning\Domain\Data\DebtFacility;
use Modules\StrategicFinancialPlanning\Domain\Data\DriverSet;
use Modules\StrategicFinancialPlanning\Domain\Data\EngineInput;
use Modules\StrategicFinancialPlanning\Domain\Data\HeadcountLine;
use Modules\StrategicFinancialPlanning\Domain\Data\OpeningBalance;
use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;
use Modules\StrategicFinancialPlanning\Domain\Services\ThreeStatementEngine;

/**
 * A mid-size company: 12 M of yearly revenue, 35% gross margin, an existing term loan, some cash and a credit line.
 *
 * @param  array<string, float>  $overrides
 */
function sfpOpening(array $overrides = []): OpeningBalance
{
    return OpeningBalance::fromAmounts(array_merge([
        'cash' => 400000, 'receivables' => 900000, 'inventory' => 500000, 'fixed_assets_net' => 1500000, 'payables' => 700000, 'vat_payable' => 50000,
        'tax_payable' => 30000, 'provision' => 200000, 'term_debt' => 800000, 'share_capital' => 100000, 'legal_reserves' => 20000, 'current_result' => 60000,
        'ltm_revenue' => 12000000, 'ltm_cogs' => 7800000, 'ltm_personnel' => 2400000, 'ltm_opex' => 1200000, 'credit_line_limit' => 500000,
        'overdue_fiscal_social_debt' => 20000,
    ], $overrides));
}

/**
 * Engine input of a scenario of the standard company, with a hire, a machine, a term loan and a lease.
 *
 * @param  array<string, float>  $driverChanges
 */
function sfpInput(Jurisdiction $jurisdiction = Jurisdiction::IT_OIC, ScenarioKind $kind = ScenarioKind::BASE, int $horizon = 36, array $driverChanges = [], bool $withPlans = true, ?OpeningBalance $opening = null): EngineInput
{
    $opening ??= sfpOpening();
    $values = DriverCatalog::defaults($jurisdiction, $opening);

    foreach (DriverCatalog::presetDeltas($kind) as $key => $delta) {
        $values[$key] += $delta;
    }

    $values = array_replace($values, $driverChanges);

    return new EngineInput(
        $jurisdiction,
        $horizon,
        CarbonImmutable::parse('2027-01-01'),
        $opening,
        new DriverSet($values),
        [],
        $withPlans ? [new HeadcountLine('Sales', 3, 60000, 4)] : [],
        $withPlans ? [new CapexItem('Machinery', 600000, 6, 60, 7)] : [],
        $withPlans ? [
            new DebtFacility('Term loan', 500000, 6, 48, AmortizationType::FRENCH, $jurisdiction === Jurisdiction::IT_OIC ? RateBenchmark::EURIBOR : RateBenchmark::SARON, 0, 250),
            new DebtFacility('Lease', 200000, 3, 24, AmortizationType::ITALIAN, RateBenchmark::FIXED, 4.0, 0),
        ] : [],
    );
}

/**
 * @return array{months: list<array<string, mixed>>, meta: array<string, mixed>}
 */
function sfpProject(?EngineInput $input = null): array
{
    return (new ThreeStatementEngine)->project($input ?? sfpInput());
}

/**
 * @param  list<array<string, mixed>>  $months
 * @return list<float>
 */
function sfpColumn(array $months, string $section, string $line): array
{
    return array_map(static fn (array $month): float => (float) $month[$section][$line], $months);
}
