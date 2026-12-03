<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Services;

use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Domain\Enums\AllocationMethod;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;

/**
 * Splits the joint cost of one BOM base quantity between its main product, its co-products and its by-products.
 *
 * By-products (and recoverable scrap) are credited first at their net realizable value (sales price minus further processing and selling costs); what is
 * left of the joint cost is shared between the main product and the co-products by relative sales value, net realizable value, physical quantity or a
 * fixed percentage. Fixed percentages are taken first, the remaining percentage goes to the other participants on their basis; when only fixed
 * percentages are given the main product carries the remainder. Pure arithmetic on decimal strings, no persistence.
 */
final class JointCostAllocator
{
    /**
     * @param  string  $jointCost  total joint cost of the base quantity
     * @param  list<array{product_item_id: string, product_type: ProductType, allocation_method: AllocationMethod, output_ratio_qty: string, unit_sales_price: string, further_processing_cost_unit: string, selling_cost_unit: string, physical_basis_unit: string, fixed_percentage: string|null}>  $outputs  one row per output, the main product included
     * @return array{joint_cost: string, by_product_credit: string, net_joint_cost: string, outputs: array<string, array{product_type: string, share_percentage: string, allocated_cost: string, unit_cost: string, credit: string}>}
     */
    public function allocate(string $jointCost, array $outputs): array
    {
        $joint = Money::round(Money::max($jointCost, '0'), 6);
        $result = [];
        $credit = '0';

        foreach ($outputs as $output) {
            if ($output['product_type'] !== ProductType::ByProduct) {
                continue;
            }
            $nrv = Money::mul($this->netRealizableUnit($output), $output['output_ratio_qty']);
            $recovered = Money::round(Money::max($nrv, '0'), 6);
            $credit = Money::add($credit, $recovered);
            $result[$output['product_item_id']] = ['product_type' => $output['product_type']->value, 'share_percentage' => '0.0000', 'allocated_cost' => '0.000000', 'unit_cost' => '0.000000', 'credit' => $recovered];
        }

        // A credit above the joint cost cannot make the main product cost negative.
        $credit = Money::min($credit, $joint);
        $net = Money::round(Money::sub($joint, $credit), 6);
        $participants = array_values(array_filter($outputs, static fn (array $output): bool => $output['product_type'] !== ProductType::ByProduct));
        $shares = $this->shares($participants);

        foreach ($participants as $output) {
            $share = $shares[$output['product_item_id']];
            $allocated = Money::round(Money::div(Money::mul($net, $share), '100'), 6);
            $quantity = Money::isPositive($output['output_ratio_qty']) ? $output['output_ratio_qty'] : '1';
            $result[$output['product_item_id']] = [
                'product_type' => $output['product_type']->value,
                'share_percentage' => Money::round($share, 4),
                'allocated_cost' => $allocated,
                'unit_cost' => Money::round(Money::div($allocated, $quantity), 6),
                'credit' => '0.000000',
            ];
        }

        $this->absorbRounding($result, $net, $participants);

        return ['joint_cost' => $joint, 'by_product_credit' => Money::round($credit, 6), 'net_joint_cost' => $net, 'outputs' => $result];
    }

    /**
     * Net realizable value of one unit: price minus the costs to complete and sell.
     *
     * @param  array{unit_sales_price: string, further_processing_cost_unit: string, selling_cost_unit: string}  $output
     */
    public function netRealizableUnit(array $output): string
    {
        return Money::sub($output['unit_sales_price'], Money::add($output['further_processing_cost_unit'], $output['selling_cost_unit']));
    }

    /**
     * Percentage of the net joint cost of every participant (main product and co-products), totalling 100.
     *
     * @param  list<array{product_item_id: string, product_type: ProductType, allocation_method: AllocationMethod, output_ratio_qty: string, unit_sales_price: string, further_processing_cost_unit: string, selling_cost_unit: string, physical_basis_unit: string, fixed_percentage: string|null}>  $participants
     * @return array<string, string>
     */
    private function shares(array $participants): array
    {
        $shares = [];
        $fixedTotal = '0';
        $variable = [];

        foreach ($participants as $output) {
            if ($output['allocation_method'] === AllocationMethod::FixedPercentage && $output['fixed_percentage'] !== null) {
                $shares[$output['product_item_id']] = Money::of($output['fixed_percentage']);
                $fixedTotal = Money::add($fixedTotal, $output['fixed_percentage']);

                continue;
            }
            $variable[] = $output;
        }

        $remaining = Money::max(Money::sub('100', $fixedTotal), '0');
        if ($variable === []) {
            // Only fixed percentages: the main product carries what the co-products do not.
            foreach ($participants as $output) {
                if ($output['product_type'] === ProductType::MainProduct) {
                    $shares[$output['product_item_id']] = Money::add($shares[$output['product_item_id']] ?? '0', $remaining);

                    return $shares;
                }
            }

            return $this->normalize($shares);
        }

        $bases = [];
        $total = '0';
        foreach ($variable as $output) {
            $base = Money::max($this->basis($output), '0');
            $bases[$output['product_item_id']] = $base;
            $total = Money::add($total, $base);
        }

        foreach ($variable as $output) {
            $id = $output['product_item_id'];
            $shares[$id] = Money::isPositive($total)
                ? Money::div(Money::mul($remaining, $bases[$id]), $total)
                : Money::div($remaining, (string) count($variable));
        }

        return $shares;
    }

    /**
     * Allocation basis of a participant under its method.
     *
     * @param  array{allocation_method: AllocationMethod, output_ratio_qty: string, unit_sales_price: string, further_processing_cost_unit: string, selling_cost_unit: string, physical_basis_unit: string}  $output
     */
    private function basis(array $output): string
    {
        return match ($output['allocation_method']) {
            AllocationMethod::RelativeSalesValue => Money::mul($output['unit_sales_price'], $output['output_ratio_qty']),
            AllocationMethod::NetRealizableValue => Money::mul($this->netRealizableUnit($output), $output['output_ratio_qty']),
            AllocationMethod::PhysicalQuantity => Money::mul(Money::isPositive($output['physical_basis_unit']) ? $output['physical_basis_unit'] : '1', $output['output_ratio_qty']),
            AllocationMethod::FixedPercentage => '0',
        };
    }

    /**
     * Scales fixed shares that do not total 100 so that the whole net joint cost is allocated.
     *
     * @param  array<string, string>  $shares
     * @return array<string, string>
     */
    private function normalize(array $shares): array
    {
        $sum = array_reduce($shares, static fn (string $carry, string $share): string => Money::add($carry, $share), '0');
        if (! Money::isPositive($sum)) {
            return $shares;
        }

        return array_map(static fn (string $share): string => Money::div(Money::mul($share, '100'), $sum), $shares);
    }

    /**
     * Puts the cent left by rounding on the main product so that the allocated costs total the net joint cost.
     *
     * @param  array<string, array{product_type: string, share_percentage: string, allocated_cost: string, unit_cost: string, credit: string}>  $result
     * @param  list<array{product_item_id: string, product_type: ProductType, output_ratio_qty: string}>  $participants
     */
    private function absorbRounding(array &$result, string $net, array $participants): void
    {
        $allocated = '0';
        foreach ($participants as $output) {
            $allocated = Money::add($allocated, $result[$output['product_item_id']]['allocated_cost']);
        }
        $difference = Money::sub($net, $allocated);
        if (Money::isZero($difference)) {
            return;
        }

        foreach ($participants as $output) {
            if ($output['product_type'] === ProductType::MainProduct) {
                $id = $output['product_item_id'];
                $result[$id]['allocated_cost'] = Money::round(Money::add($result[$id]['allocated_cost'], $difference), 6);
                $quantity = Money::isPositive($output['output_ratio_qty']) ? $output['output_ratio_qty'] : '1';
                $result[$id]['unit_cost'] = Money::round(Money::div($result[$id]['allocated_cost'], $quantity), 6);

                return;
            }
        }
    }
}
