<?php

declare(strict_types=1);

use Modules\ManufacturingCosting\Domain\Enums\AllocationMethod;
use Modules\ManufacturingCosting\Domain\Enums\ProductType;
use Modules\ManufacturingCosting\Domain\Services\JointCostAllocator;

/**
 * One output of a BOM for the allocator.
 *
 * @return array{product_item_id: string, product_type: ProductType, allocation_method: AllocationMethod, output_ratio_qty: string, unit_sales_price: string, further_processing_cost_unit: string, selling_cost_unit: string, physical_basis_unit: string, fixed_percentage: string|null}
 */
function mfcOutput(string $id, ProductType $type, AllocationMethod $method, string $quantity = '1', string $price = '0', string $further = '0', string $selling = '0', string $physical = '0', ?string $fixed = null): array
{
    return [
        'product_item_id' => $id, 'product_type' => $type, 'allocation_method' => $method, 'output_ratio_qty' => $quantity, 'unit_sales_price' => $price,
        'further_processing_cost_unit' => $further, 'selling_cost_unit' => $selling, 'physical_basis_unit' => $physical, 'fixed_percentage' => $fixed,
    ];
}

test('the joint cost is shared between main product and co-product by relative sales value', function (): void {
    $result = (new JointCostAllocator)->allocate('1000', [
        mfcOutput('main', ProductType::MainProduct, AllocationMethod::RelativeSalesValue, '1', '6'),
        mfcOutput('co', ProductType::CoProduct, AllocationMethod::RelativeSalesValue, '1', '4'),
    ]);

    expect($result['outputs']['main']['allocated_cost'])->toBe('600.000000')
        ->and($result['outputs']['co']['allocated_cost'])->toBe('400.000000')
        ->and($result['outputs']['main']['share_percentage'])->toBe('60.0000')
        ->and($result['outputs']['co']['share_percentage'])->toBe('40.0000');
});

test('a by-product is credited at its net realizable value before the joint cost is shared', function (): void {
    $result = (new JointCostAllocator)->allocate('1000', [
        mfcOutput('main', ProductType::MainProduct, AllocationMethod::RelativeSalesValue, '1', '6'),
        mfcOutput('co', ProductType::CoProduct, AllocationMethod::RelativeSalesValue, '1', '4'),
        mfcOutput('by', ProductType::ByProduct, AllocationMethod::NetRealizableValue, '10', '1', '0.2', '0.1'),
    ]);

    expect($result['by_product_credit'])->toBe('7.000000')
        ->and($result['net_joint_cost'])->toBe('993.000000')
        ->and($result['outputs']['by']['credit'])->toBe('7.000000')
        ->and($result['outputs']['main']['allocated_cost'])->toBe('595.800000')
        ->and($result['outputs']['co']['allocated_cost'])->toBe('397.200000');
});

test('fixed percentages are taken first and the main product carries the remainder', function (): void {
    $result = (new JointCostAllocator)->allocate('1000', [
        mfcOutput('main', ProductType::MainProduct, AllocationMethod::FixedPercentage),
        mfcOutput('co', ProductType::CoProduct, AllocationMethod::FixedPercentage, '1', '0', '0', '0', '0', '25'),
    ]);

    expect($result['outputs']['co']['allocated_cost'])->toBe('250.000000')->and($result['outputs']['main']['allocated_cost'])->toBe('750.000000');
});

test('the physical quantity basis allocates by weight or volume', function (): void {
    $result = (new JointCostAllocator)->allocate('1000', [
        mfcOutput('main', ProductType::MainProduct, AllocationMethod::PhysicalQuantity, '1', '0', '0', '0', '3'),
        mfcOutput('co', ProductType::CoProduct, AllocationMethod::PhysicalQuantity, '1', '0', '0', '0', '1'),
    ]);

    expect($result['outputs']['main']['allocated_cost'])->toBe('750.000000')->and($result['outputs']['co']['allocated_cost'])->toBe('250.000000');
});

test('the net realizable value method deducts the costs to complete and sell', function (): void {
    $result = (new JointCostAllocator)->allocate('900', [
        mfcOutput('main', ProductType::MainProduct, AllocationMethod::NetRealizableValue, '1', '10', '1', '1'),
        mfcOutput('co', ProductType::CoProduct, AllocationMethod::NetRealizableValue, '1', '5', '1', '0'),
    ]);

    // NRV 8 against 4: two thirds against one third.
    expect($result['outputs']['main']['allocated_cost'])->toBe('600.000000')->and($result['outputs']['co']['allocated_cost'])->toBe('300.000000');
});

test('a by-product credit above the joint cost cannot make the main product negative', function (): void {
    $result = (new JointCostAllocator)->allocate('5', [
        mfcOutput('main', ProductType::MainProduct, AllocationMethod::FixedPercentage),
        mfcOutput('by', ProductType::ByProduct, AllocationMethod::NetRealizableValue, '1', '100'),
    ]);

    expect($result['by_product_credit'])->toBe('5.000000')->and($result['net_joint_cost'])->toBe('0.000000')->and($result['outputs']['main']['allocated_cost'])->toBe('0.000000');
});

test('the allocated costs always total the net joint cost, the cent of rounding goes to the main product', function (): void {
    $result = (new JointCostAllocator)->allocate('100', [
        mfcOutput('main', ProductType::MainProduct, AllocationMethod::PhysicalQuantity, '1', '0', '0', '0', '1'),
        mfcOutput('a', ProductType::CoProduct, AllocationMethod::PhysicalQuantity, '1', '0', '0', '0', '1'),
        mfcOutput('b', ProductType::CoProduct, AllocationMethod::PhysicalQuantity, '1', '0', '0', '0', '1'),
    ]);

    $sum = bcadd(bcadd($result['outputs']['main']['allocated_cost'], $result['outputs']['a']['allocated_cost'], 6), $result['outputs']['b']['allocated_cost'], 6);

    expect($sum)->toBe('100.000000')->and($result['outputs']['main']['allocated_cost'])->toBe('33.333334');
});
