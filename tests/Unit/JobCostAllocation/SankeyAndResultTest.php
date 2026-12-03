<?php

declare(strict_types=1);

use Modules\JobCostAllocation\Application\Services\SankeyBuilder;
use Modules\JobCostAllocation\Application\Support\AllocationResult;
use Modules\JobCostAllocation\Application\Support\JobInfo;
use Modules\JobCostAllocation\Application\Support\PoolAllocation;
use Modules\JobCostAllocation\Domain\Enums\CostTier;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Domain\Enums\PostingType;

/**
 * @param  array<string, string>  $amounts
 */
function jcaAllocation(?string $poolId, string $code, PostingType $type, DriverType $driver, string $poolAmount, array $amounts): PoolAllocation
{
    return new PoolAllocation(
        $poolId,
        $code,
        $code,
        $poolId === null ? null : CostTier::IndustrialOverhead,
        $type,
        $driver,
        false,
        false,
        $poolAmount,
        array_fill_keys(array_keys($amounts), '1.0000'),
        $amounts === [] ? [] : array_fill_keys(array_keys($amounts), '50.000000'),
        $amounts,
    );
}

function jcaResult(): AllocationResult
{
    $jobs = [
        new JobInfo('job-a', 'J-1', 'Alpha', null, null, 'in_progress', null),
        new JobInfo('job-b', 'J-2', 'Beta', null, null, 'in_progress', null),
    ];

    return new AllocationResult(2026, 3, $jobs, [
        jcaAllocation('pool-1', 'WORKSHOP', PostingType::IndustrialOverhead, DriverType::DirectLaborHours, '100.00', ['job-a' => '60.00', 'job-b' => '40.00']),
        jcaAllocation(null, 'INDIRECT_LABOR', PostingType::IndirectLabor, DriverType::DirectLaborHours, '20.00', ['job-a' => '10.00', 'job-b' => '10.00']),
        jcaAllocation('pool-2', 'ORPHAN', PostingType::GeneralAdmin, DriverType::ProductionValue, '30.00', []),
    ], [], '12.50', []);
}

it('builds nodes and links from pool to driver to job and conserves the flow', function (): void {
    $sankey = (new SankeyBuilder)->build(jcaResult())->toArray();
    $nodes = collect($sankey['nodes']);
    $links = collect($sankey['links']);

    expect($nodes->pluck('id')->all())->toContain('pool:pool-1', 'pool:indirect_labor', 'driver:direct_labor_hours', 'job:job-a', 'job:job-b')
        ->and($nodes->firstWhere('id', 'driver:direct_labor_hours')['label_key'])->toBe('JOBCOST.V.DRIVER.direct_labor_hours')
        ->and($nodes->firstWhere('id', 'pool:indirect_labor')['label_key'])->toBe('JOBCOST.V.POOL.INDIRECT_LABOR')
        ->and($nodes->firstWhere('id', 'job:job-a')['label'])->toBe('J-1 — Alpha')
        // the two pools share the driver: 100 + 20 flow in, 120 flow out
        ->and($links->first(fn (array $link): bool => $link['source'] === 'pool:pool-1')['value'])->toBe('100.00')
        ->and($links->where('target', 'job:job-a')->first()['value'])->toBe('70.00')
        ->and($links->where('target', 'job:job-b')->first()['value'])->toBe('50.00');
});

it('leaves a pool that could not be allocated out of the diagram', function (): void {
    $ids = collect((new SankeyBuilder)->build(jcaResult())->toArray()['nodes'])->pluck('id')->all();

    expect($ids)->not->toContain('pool:pool-2')->and($ids)->not->toContain('driver:production_value');
});

it('skips credits and zero flows', function (): void {
    $result = new AllocationResult(2026, 3, [new JobInfo('job-a', 'J-1', 'Alpha', null, null, 'in_progress', null)], [
        jcaAllocation('pool-1', 'CREDIT', PostingType::IndustrialOverhead, DriverType::DirectLaborHours, '-5.00', ['job-a' => '-5.00']),
    ], [], '0.00', []);

    expect((new SankeyBuilder)->build($result)->toArray())->toBe(['nodes' => [], 'links' => []]);
});

it('totals the pools, the indirect labour and the allocated amount of a result', function (): void {
    $result = jcaResult();

    expect($result->totalPoolAmount())->toBe('130.00')
        ->and($result->totalIndirectLaborAmount())->toBe('20.00')
        ->and($result->totalAllocatedAmount())->toBe('120.00')
        ->and($result->allocatedTo('job-a', PostingType::IndirectLabor))->toBe('10.00')
        ->and($result->allocatedTo('job-a', PostingType::IndustrialOverhead))->toBe('60.00')
        ->and($result->allocatedTo('job-b', PostingType::GeneralAdmin))->toBe('0.00');
});

it('reports the pools that carry an amount without having been allocated', function (): void {
    $unallocated = jcaResult()->unallocatedPools();

    expect($unallocated)->toHaveCount(1)->and($unallocated[0]->code)->toBe('ORPHAN');
});
