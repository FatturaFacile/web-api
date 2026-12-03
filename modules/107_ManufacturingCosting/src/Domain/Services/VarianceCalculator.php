<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Services;

use Modules\Manufacturing\Support\Money;

/**
 * Decomposes the difference between the actual cost of a production order and its flexed standard cost (the standard for the quantity actually
 * produced) into variances. A positive variance is unfavorable (actual above standard).
 *
 * - material: usage = (actual qty − standard qty) × standard price, split into scrap / yield = (actual scrap − planned scrap) × standard price and the
 *   remaining pure usage; price = actual cost − actual qty × standard price;
 * - labor and machine: efficiency = (actual hours − standard hours) × standard rate; rate = actual cost − actual hours × standard rate;
 * - subcontracting: actual − standard; overhead absorption: applied overhead − standard overhead of the output.
 *
 * Identity: standard + Σ variances = actual, to the cent: the rounding residue is added to the pure material usage (or, with no material line, to the
 * overhead absorption variance). Pure arithmetic on decimal strings, no persistence.
 */
final class VarianceCalculator
{
    /** Variance columns, summed into the total variance of a line. */
    public const array VarianceColumns = [
        'material_usage_variance', 'material_price_variance', 'scrap_yield_variance', 'labor_efficiency_variance', 'labor_rate_variance',
        'machine_efficiency_variance', 'machine_rate_variance', 'subcontracting_variance', 'overhead_absorption_variance',
    ];

    /**
     * @param  list<array{key: string, label?: string|null, item_id?: string|null, standard_quantity: string, standard_price: string, actual_quantity: string, actual_cost: string, planned_scrap_quantity?: string, actual_scrap_quantity?: string}>  $materials
     * @param  list<array{key: string, label?: string|null, work_center_id?: string|null, department_code?: string|null, standard_minutes: string, standard_rate: string, actual_minutes: string, actual_cost: string}>  $labor
     * @param  list<array{key: string, label?: string|null, work_center_id?: string|null, department_code?: string|null, standard_minutes: string, standard_rate: string, actual_minutes: string, actual_cost: string}>  $machines
     * @param  array{standard: string, actual: string}  $subcontracting
     * @param  array{standard: string, applied: string}  $overhead
     * @param  string|null  $expectedTotalVariance  total variance the order level figures give (actual − standard); the rounding residue of the lines is added to reach it
     * @return array{lines: list<array<string, mixed>>, totals: array<string, string>}
     */
    public function decompose(array $materials, array $labor, array $machines, array $subcontracting, array $overhead, ?string $expectedTotalVariance = null): array
    {
        $lines = [];

        foreach ($materials as $material) {
            $lines[] = $this->materialLine($material);
        }
        foreach ($labor as $operation) {
            $lines[] = $this->timeLine($operation, 'labor');
        }
        foreach ($machines as $operation) {
            $lines[] = $this->timeLine($operation, 'machine');
        }

        $lines[] = $this->emptyLine('subcontracting', 'subcontracting', null);
        $subIndex = count($lines) - 1;
        $subStandard = Money::round($subcontracting['standard'], 4);
        $subActual = Money::round($subcontracting['actual'], 4);
        $lines[$subIndex]['standard_cost'] = $subStandard;
        $lines[$subIndex]['actual_cost'] = $subActual;
        $lines[$subIndex]['subcontracting_variance'] = Money::round(Money::sub($subActual, $subStandard), 4);

        $lines[] = $this->emptyLine('overhead', 'overhead', null);
        $overheadIndex = count($lines) - 1;
        $overheadStandard = Money::round($overhead['standard'], 4);
        $overheadApplied = Money::round($overhead['applied'], 4);
        $lines[$overheadIndex]['standard_cost'] = $overheadStandard;
        $lines[$overheadIndex]['actual_cost'] = $overheadApplied;
        $lines[$overheadIndex]['overhead_absorption_variance'] = Money::round(Money::sub($overheadApplied, $overheadStandard), 4);

        $totals = $this->totals($lines);
        $expected = $expectedTotalVariance !== null ? Money::round($expectedTotalVariance, 4) : Money::sub($totals['actual_cost'], $totals['standard_cost']);
        $residue = Money::round(Money::sub($expected, $totals['total_variance']), 4);
        if (! Money::isZero($residue)) {
            $target = $this->firstMaterialIndex($lines) ?? $overheadIndex;
            $column = $target === $overheadIndex ? 'overhead_absorption_variance' : 'material_usage_variance';
            $lines[$target][$column] = Money::round(Money::add($lines[$target][$column], $residue), 4);
            $totals = $this->totals($lines);
        }

        foreach ($lines as $index => $line) {
            $lines[$index]['total_variance'] = $this->lineTotal($line);
        }

        return ['lines' => $lines, 'totals' => $totals];
    }

    /**
     * Whether standard + Σ variances equals actual (the identity of the decomposition).
     *
     * @param  array<string, string>  $totals
     */
    public function isBalanced(array $totals): bool
    {
        return Money::compare(Money::add($totals['standard_cost'], $totals['total_variance']), $totals['actual_cost']) === 0;
    }

    /**
     * @param  array<string, mixed>  $material
     * @return array<string, mixed>
     */
    private function materialLine(array $material): array
    {
        $price = $material['standard_price'];
        $standard = Money::round(Money::mul($material['standard_quantity'], $price), 4);
        $actual = Money::round($material['actual_cost'], 4);
        $usageTotal = Money::mul(Money::sub($material['actual_quantity'], $material['standard_quantity']), $price);
        $scrap = Money::mul(Money::sub($material['actual_scrap_quantity'] ?? '0', $material['planned_scrap_quantity'] ?? '0'), $price);
        $priceVariance = Money::sub($material['actual_cost'], Money::mul($material['actual_quantity'], $price));

        $line = $this->emptyLine($material['key'], 'material', $material['label'] ?? null);
        $line['item_id'] = $material['item_id'] ?? null;
        $line['standard_cost'] = $standard;
        $line['actual_cost'] = $actual;
        $line['scrap_yield_variance'] = Money::round($scrap, 4);
        $line['material_usage_variance'] = Money::round(Money::sub($usageTotal, $scrap), 4);
        $line['material_price_variance'] = Money::round($priceVariance, 4);

        // The three parts are rounded one by one: the line keeps its own balance to the cent.
        $residue = Money::sub(Money::sub($actual, $standard), $this->lineTotal($line));
        $line['material_usage_variance'] = Money::round(Money::add($line['material_usage_variance'], $residue), 4);

        return $line;
    }

    /**
     * @param  array<string, mixed>  $operation
     * @return array<string, mixed>
     */
    private function timeLine(array $operation, string $kind): array
    {
        $standardHours = Money::div($operation['standard_minutes'], '60');
        $actualHours = Money::div($operation['actual_minutes'], '60');
        $standard = Money::round(Money::mul($standardHours, $operation['standard_rate']), 4);
        $actual = Money::round($operation['actual_cost'], 4);
        $efficiency = Money::mul(Money::sub($actualHours, $standardHours), $operation['standard_rate']);
        $rate = Money::sub($operation['actual_cost'], Money::mul($actualHours, $operation['standard_rate']));

        $line = $this->emptyLine($operation['key'], $kind, $operation['label'] ?? null);
        $line['work_center_id'] = $operation['work_center_id'] ?? null;
        $line['department_code'] = $operation['department_code'] ?? null;
        $line['standard_cost'] = $standard;
        $line['actual_cost'] = $actual;
        $line[$kind.'_efficiency_variance'] = Money::round($efficiency, 4);
        $line[$kind.'_rate_variance'] = Money::round($rate, 4);

        $residue = Money::sub(Money::sub($actual, $standard), $this->lineTotal($line));
        $line[$kind.'_rate_variance'] = Money::round(Money::add($line[$kind.'_rate_variance'], $residue), 4);

        return $line;
    }

    /**
     * @return array<string, mixed>
     */
    private function emptyLine(string $key, string $kind, ?string $label): array
    {
        return [
            'key' => $key, 'kind' => $kind, 'label' => $label, 'item_id' => null, 'work_center_id' => null, 'department_code' => null,
            'standard_cost' => '0.0000', 'actual_cost' => '0.0000',
            'material_usage_variance' => '0.0000', 'material_price_variance' => '0.0000', 'scrap_yield_variance' => '0.0000',
            'labor_efficiency_variance' => '0.0000', 'labor_rate_variance' => '0.0000', 'machine_efficiency_variance' => '0.0000',
            'machine_rate_variance' => '0.0000', 'subcontracting_variance' => '0.0000', 'overhead_absorption_variance' => '0.0000', 'total_variance' => '0.0000',
        ];
    }

    /**
     * @param  array<string, mixed>  $line
     */
    private function lineTotal(array $line): string
    {
        $sum = '0';
        foreach (self::VarianceColumns as $column) {
            $sum = Money::add($sum, (string) $line[$column]);
        }

        return Money::round($sum, 4);
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @return array<string, string>
     */
    private function totals(array $lines): array
    {
        $totals = ['standard_cost' => '0', 'actual_cost' => '0'];
        foreach (self::VarianceColumns as $column) {
            $totals[$column] = '0';
        }

        foreach ($lines as $line) {
            foreach (array_keys($totals) as $column) {
                if ($column === 'total_variance') {
                    continue;
                }
                $totals[$column] = Money::add($totals[$column], (string) $line[$column]);
            }
        }

        $total = '0';
        foreach (self::VarianceColumns as $column) {
            $total = Money::add($total, $totals[$column]);
        }
        $totals['total_variance'] = $total;

        return array_map(static fn (string $value): string => Money::round($value, 4), $totals);
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    private function firstMaterialIndex(array $lines): ?int
    {
        foreach ($lines as $index => $line) {
            if ($line['kind'] === 'material') {
                return $index;
            }
        }

        return null;
    }
}
