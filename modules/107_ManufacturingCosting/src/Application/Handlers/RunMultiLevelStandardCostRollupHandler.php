<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Manufacturing\Contracts\BillOfMaterialsServiceInterface;
use Modules\Manufacturing\Contracts\RoutingServiceInterface;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Application\Commands\RunMultiLevelStandardCostRollupCommand;
use Modules\ManufacturingCosting\Application\Services\BomOutputRules;
use Modules\ManufacturingCosting\Application\Services\StandardCostRollupEngine;
use Modules\ManufacturingCosting\Domain\Enums\RollupStatus;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Domain\Services\JointCostAllocator;
use Modules\ManufacturingCosting\Models\StandardCostItemBreakdown;
use Modules\ManufacturingCosting\Models\StandardCostRollupNode;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;

/**
 * Creates (or recalculates) a simulated standard cost rollup version: explodes the BOMs bottom-up, stores the item summaries and the cost tree.
 */
final readonly class RunMultiLevelStandardCostRollupHandler
{
    private const int InsertChunk = 400;

    public function __construct(
        private BillOfMaterialsServiceInterface $boms,
        private RoutingServiceInterface $routings,
        private JointCostAllocator $allocator,
        private BomOutputRules $rules,
        private TenantContext $tenants,
    ) {}

    public function handle(RunMultiLevelStandardCostRollupCommand $command): StandardCostRollupVersion
    {
        $tenantId = (string) $this->tenants->getTenantId();

        return DB::transaction(function () use ($command, $tenantId): StandardCostRollupVersion {
            $version = $this->version($command, $tenantId);
            $engine = new StandardCostRollupEngine($this->boms, $this->routings, $this->allocator, $this->rules);
            $result = $engine->rollup($tenantId, $command->effectiveFrom, $command->itemIds);

            $now = now();
            $items = [];
            foreach ($result['items'] as $summary) {
                $items[] = [
                    'id' => (string) Str::uuid7(), 'tenant_id' => $tenantId, 'rollup_version_id' => (string) $version->id, 'mfg_item_id' => $summary['mfg_item_id'],
                    'bom_id' => $summary['bom_id'], 'routing_id' => $summary['routing_id'], 'low_level' => $summary['low_level'], 'is_manufactured' => $summary['is_manufactured'],
                    'base_quantity' => $summary['base_quantity'], 'component_material_cost' => $summary['component_material_cost'], 'direct_labor_cost' => $summary['direct_labor_cost'],
                    'machine_run_and_setup_cost' => $summary['machine_run_and_setup_cost'], 'subcontracting_cost' => $summary['subcontracting_cost'],
                    'manufacturing_overhead_surcharge' => $summary['manufacturing_overhead_surcharge'], 'co_product_by_product_credit' => $summary['co_product_by_product_credit'],
                    'total_standard_unit_cost' => $summary['total_standard_unit_cost'], 'excluded_non_production_cost' => $summary['excluded_non_production_cost'],
                    'created_at' => $now, 'updated_at' => $now,
                ];
            }
            foreach (array_chunk($items, self::InsertChunk) as $chunk) {
                StandardCostItemBreakdown::query()->insert($chunk);
            }

            $nodeCount = $this->storeTrees($engine, $result['roots'], (string) $version->id, $tenantId, $now);
            $total = '0';
            foreach ($result['roots'] as $rootId) {
                $total = Money::add($total, $result['items'][$rootId]['total_standard_unit_cost']);
            }

            $version->forceFill([
                'root_item_ids' => $result['roots'],
                'items_count' => count($items),
                'nodes_count' => $nodeCount,
                'total_standard_value' => Money::round($total, 4),
                'calculated_at' => $now,
            ])->save();

            return $version->refresh();
        });
    }

    private function version(RunMultiLevelStandardCostRollupCommand $command, string $tenantId): StandardCostRollupVersion
    {
        if ($command->versionId !== null) {
            /** @var StandardCostRollupVersion $version */
            $version = StandardCostRollupVersion::query()->whereKey($command->versionId)->lockForUpdate()->first()
                ?? throw ManufacturingCostingException::notFound('version_not_found');
            if ($version->status !== RollupStatus::Simulated) {
                throw ManufacturingCostingException::conflict('version_frozen', ['code' => $version->code]);
            }

            $version->fill([
                'name' => $command->name, 'fiscal_year' => $command->fiscalYear, 'effective_from' => $command->effectiveFrom, 'effective_to' => $command->effectiveTo,
                'valuation_standard' => $command->valuationStandard, 'notes' => $command->notes,
            ])->save();
            StandardCostRollupNode::query()->where('rollup_version_id', $version->id)->forceDelete();
            StandardCostItemBreakdown::query()->where('rollup_version_id', $version->id)->forceDelete();

            return $version;
        }

        if (StandardCostRollupVersion::query()->where('code', $command->code)->exists()) {
            throw ManufacturingCostingException::conflict('version_code_taken', ['code' => $command->code]);
        }

        return StandardCostRollupVersion::create([
            'code' => $command->code,
            'name' => $command->name,
            'fiscal_year' => $command->fiscalYear,
            'effective_from' => $command->effectiveFrom,
            'effective_to' => $command->effectiveTo,
            'status' => RollupStatus::Simulated,
            'valuation_standard' => $command->valuationStandard,
            'currency_code' => $command->currencyCode ?? TenantAccountingCurrency::of($tenantId),
            'notes' => $command->notes,
            'created_by' => $command->createdBy,
        ]);
    }

    /**
     * @param  list<string>  $roots
     */
    private function storeTrees(StandardCostRollupEngine $engine, array $roots, string $versionId, string $tenantId, \DateTimeInterface $now): int
    {
        $count = 0;
        $maxNodes = (int) config('manufacturing_costing.max_tree_nodes', 20000);

        foreach ($roots as $rootId) {
            $rows = $engine->tree($rootId, $maxNodes);
            $count += count($rows);
            if ($count > $maxNodes * 5) {
                throw ManufacturingCostingException::unprocessable('tree_too_large', ['max' => $maxNodes]);
            }

            $ids = [];
            foreach ($rows as $row) {
                $ids[$row['key']] = (string) Str::uuid7();
            }

            $records = [];
            foreach ($rows as $sequence => $row) {
                $records[] = [
                    'id' => $ids[$row['key']], 'tenant_id' => $tenantId, 'rollup_version_id' => $versionId, 'root_item_id' => $rootId,
                    'parent_node_id' => $row['parent_key'] !== null ? $ids[$row['parent_key']] : null, 'node_type' => $row['node_type'], 'level' => $row['level'],
                    'sequence' => $sequence, 'item_id' => $row['item_id'], 'bom_id' => $row['bom_id'], 'routing_id' => $row['routing_id'],
                    'subcontracting_phase_id' => $row['subcontracting_phase_id'], 'cost_center_id' => $row['cost_center_id'], 'label' => Str::limit((string) $row['label'], 190, ''),
                    'quantity_per_parent' => $row['quantity_per_parent'], 'scrap_factor' => $row['scrap_factor'],
                    'component_material_cost' => $row['component_material_cost'], 'direct_labor_cost' => $row['direct_labor_cost'],
                    'machine_run_and_setup_cost' => $row['machine_run_and_setup_cost'], 'subcontracting_cost' => $row['subcontracting_cost'],
                    'manufacturing_overhead_surcharge' => $row['manufacturing_overhead_surcharge'], 'co_product_by_product_credit' => $row['co_product_by_product_credit'],
                    'total_standard_unit_cost' => $row['total_standard_unit_cost'], 'extended_cost' => $row['extended_cost'], 'created_at' => $now, 'updated_at' => $now,
                ];
            }
            foreach (array_chunk($records, self::InsertChunk) as $chunk) {
                StandardCostRollupNode::query()->insert($chunk);
            }
        }

        return $count;
    }
}
