<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Manufacturing\DTOs\RunMrpDTO;
use Modules\Manufacturing\Services\MrpService;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;

/**
 * Manufacturing of the demo company: work centres, manufacturing items linked to the catalog and the inventory, active bills of materials with routings
 * and operations, a history of production orders (completed with their material consumption, some released or in progress), the open customer orders that
 * drive the demand, and a real MRP run (the ERP MRP service nets demand, stock and open orders and writes the planned orders and the shortages).
 */
final class ManufacturingDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'manufacturing';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $tenantId = $context->tenantId();
        $random = $context->random();
        $ch = $context->isSwiss();
        $currency = $context->currency();

        /** @var list<array<string, mixed>> $products */
        $products = (array) $context->get('products', []);
        $finished = array_values(array_filter($products, static fn (array $p): bool => $p['kind'] === 'finished'));
        $raw = array_values(array_filter($products, static fn (array $p): bool => in_array($p['kind'], ['raw', 'consumable'], true)));

        // Work centres
        $centers = $ch
            ? [['TOR', 'Tornitura CNC', 78.0], ['FRE', 'Fresatura CNC a 5 assi', 92.0], ['RET', 'Rettifica di precisione', 85.0], ['QUA', 'Controllo qualità e montaggio', 64.0]]
            : [['TAG', 'Taglio laser lamiera', 70.0], ['SAL', 'Saldatura e carpenteria', 55.0], ['CNC', 'Lavorazioni CNC', 62.0], ['VER', 'Verniciatura e finitura', 48.0]];
        $centerRows = [];
        foreach ($centers as [$code, $name, $rate]) {
            $centerRows[] = [
                'id' => $context->id('work-center-'.$code),
                'tenant_id' => $tenantId,
                'work_center_code' => $code,
                'name' => $name,
                'department_code' => 'PROD',
                'capacity_hours_per_day' => 8,
                'efficiency_rate' => 92,
                'availability_rate' => 95,
                'hourly_cost_rate' => $rate,
                'hourly_overhead_rate' => round($rate * 0.25, 2),
                'status' => 'active',
                'cost_center_id' => $context->get('cost_center.PROD'),
                'currency_code' => $currency,
                'hourly_machine_run_cost_rate' => round($rate * 0.6, 2),
                'hourly_setup_cost_rate' => round($rate * 0.8, 2),
            ];
        }

        // Items
        $itemRows = [];
        $itemIds = [];
        foreach (array_merge($finished, $raw) as $p) {
            $isFinished = $p['kind'] === 'finished';
            $id = $context->id('mfg-item-'.$p['sku']);
            $itemIds[$p['sku']] = $id;
            $itemRows[] = [
                'id' => $id,
                'tenant_id' => $tenantId,
                'item_code' => $p['sku'],
                'name' => $p['name'],
                'item_type' => $isFinished ? 'finished_good' : 'raw_material',
                'stock_item_id' => $p['stock_item_id'],
                'product_id' => $p['id'],
                'default_bom_id' => $isFinished ? $context->id('mfg-bom-'.$p['sku']) : null,
                'default_routing_id' => $isFinished ? $context->id('mfg-routing-'.$p['sku']) : null,
                'uom' => $p['unit'],
                'standard_cost' => $p['cost'],
                'current_cost' => $p['cost'],
                'scrap_rate' => $isFinished ? 1.5 : 0,
                'safety_stock' => $isFinished ? 20 : 100,
                'min_lot_size' => $isFinished ? 10 : 1,
                'lead_time_days' => $isFinished ? 7 : 10,
                'is_active' => true,
                'procurement_type' => $isFinished ? 'make' : 'buy',
                'standard_material_cost' => $isFinished ? round((float) $p['cost'] * 0.55, 2) : (float) $p['cost'],
                'standard_labor_cost' => $isFinished ? round((float) $p['cost'] * 0.3, 2) : 0,
                'standard_overhead_cost' => $isFinished ? round((float) $p['cost'] * 0.15, 2) : 0,
            ];
        }

        // BOMs, routings, operations
        $bomRows = [];
        $componentRows = [];
        $routingRows = [];
        $operationRows = [];
        $bomComponents = [];
        foreach ($finished as $i => $p) {
            $sku = $p['sku'];
            $bomId = $context->id('mfg-bom-'.$sku);
            $bomRows[] = [
                'id' => $bomId,
                'tenant_id' => $tenantId,
                'bom_number' => 'BOM-'.$sku,
                'mfg_item_id' => $itemIds[$sku],
                'name' => 'Distinta base '.$p['name'],
                'revision' => 'A',
                'version' => 1,
                'bom_type' => 'standard',
                'status' => 'active',
                'base_quantity' => 1,
                'uom' => $p['unit'],
                'effective_from' => $context->historyStart()->toDateString(),
                'approved_by' => $context->personaUserId('CEO'),
                'approved_at' => $context->historyStart()->setTime(9, 0)->toDateTimeString(),
            ];
            $componentCount = 1 + $i % 3;
            for ($c = 0; $c < $componentCount; $c++) {
                $component = $raw[($i * 3 + $c * 2) % count($raw)];
                $qty = round(0.25 + (($i * 7 + $c * 5) % 20) / 10, 3);
                $componentId = $context->id('mfg-bom-component-'.$sku.'-'.($c + 1));
                $componentRows[] = [
                    'id' => $componentId,
                    'tenant_id' => $tenantId,
                    'bom_id' => $bomId,
                    'component_item_id' => $itemIds[$component['sku']],
                    'sequence' => ($c + 1) * 10,
                    'quantity_per' => $qty,
                    'uom' => $component['unit'],
                    'scrap_percentage' => 2,
                    'issue_method' => 'backflush',
                ];
                $bomComponents[$sku][] = ['id' => $componentId, 'item_id' => $itemIds[$component['sku']], 'qty' => $qty, 'unit' => $component['unit'], 'cost' => (float) $component['cost']];
            }

            $routingId = $context->id('mfg-routing-'.$sku);
            $routingRows[] = [
                'id' => $routingId,
                'tenant_id' => $tenantId,
                'routing_number' => 'RTG-'.$sku,
                'mfg_item_id' => $itemIds[$sku],
                'name' => 'Ciclo di lavorazione '.$p['name'],
                'revision' => 'A',
                'status' => 'active',
                'is_default' => true,
                'effective_from' => $context->historyStart()->toDateString(),
                'bom_id' => $bomId,
            ];
            $opCount = 2 + $i % 2;
            for ($o = 0; $o < $opCount; $o++) {
                [$centerCode, , $rate] = $centers[($i + $o) % count($centers)];
                $operationRows[] = [
                    'id' => $context->id('mfg-operation-'.$sku.'-'.($o + 1)),
                    'tenant_id' => $tenantId,
                    'routing_id' => $routingId,
                    'sequence' => ($o + 1) * 10,
                    'operation_code' => 'OP'.($o + 1) * 10,
                    'name' => 'Operazione '.($o + 1).' '.$centerCode,
                    'work_center_id' => $context->id('work-center-'.$centerCode),
                    'setup_time_minutes' => 20 + $o * 10,
                    'run_time_minutes_per_unit' => 6 + (($i + $o) % 5) * 2,
                    'labor_time_minutes_per_unit' => 6 + (($i + $o) % 5) * 2,
                    'standard_labor_rate' => round($rate * 0.55, 2),
                    'standard_machine_rate' => round($rate * 0.45, 2),
                    'operation_type' => 'internal_machining',
                ];
            }
        }

        // Production orders: history and the current ones.
        $orderRows = [];
        $lineRows = [];
        $n = 0;
        $month = $context->historyStart();
        $anchor = $context->anchorDate;
        while ($month <= $anchor) {
            for ($k = 0, $count = $random->int(2, 4); $k < $count; $k++) {
                $n++;
                $p = $finished[$random->int(0, count($finished) - 1)];
                $sku = $p['sku'];
                $start = $month->addDays($random->int(0, 18));
                $end = $start->addDays($random->int(4, 9));
                $target = $random->int(5, 25) * 10;
                $status = $end < $anchor->subDays(7) ? 'completed' : ($start <= $anchor ? ($random->chance(60) ? 'in_progress' : 'released') : 'planned');
                $done = $status === 'completed' ? $target : ($status === 'in_progress' ? (int) round($target * 0.4) : 0);
                $scrapped = $status === 'completed' ? (int) round($target * 0.015) : 0;
                $materialUnit = round(array_sum(array_map(static fn (array $c): float => $c['qty'] * $c['cost'], $bomComponents[$sku])), 2);
                $laborUnit = round((float) $p['cost'] * 0.3, 2);
                $overheadUnit = round((float) $p['cost'] * 0.15, 2);
                $orderId = $context->id('mfg-production-order-'.$n);
                $orderRows[] = [
                    'id' => $orderId,
                    'tenant_id' => $tenantId,
                    'order_number' => sprintf('OP-%s-%04d', $start->format('Y'), $n),
                    'mfg_item_id' => $itemIds[$sku],
                    'bom_id' => $context->id('mfg-bom-'.$sku),
                    'routing_id' => $context->id('mfg-routing-'.$sku),
                    'status' => $status,
                    'target_quantity' => $target,
                    'completed_quantity' => $done,
                    'scrapped_quantity' => $scrapped,
                    'uom' => $p['unit'],
                    'planned_start_date' => $start->toDateString(),
                    'planned_end_date' => $end->toDateString(),
                    'actual_start_date' => $status === 'planned' ? null : $start->setTime(7, 30)->toDateTimeString(),
                    'actual_end_date' => $status === 'completed' ? $end->setTime(16, 0)->toDateTimeString() : null,
                    'standard_cost_total' => round(($materialUnit + $laborUnit + $overheadUnit) * $target, 2),
                    'actual_cost_total' => $status === 'completed' ? round(($materialUnit + $laborUnit + $overheadUnit) * $target * 1.012, 2) : 0,
                    'warehouse_id' => $context->id('warehouse-main'),
                    'receipt_warehouse_id' => $context->id('warehouse-main'),
                    'released_at' => $status === 'planned' ? null : $start->setTime(7, 0)->toDateTimeString(),
                    'released_by' => $status === 'planned' ? null : $context->personaUserId('WarehouseManager'),
                    'std_unit_material_cost' => $materialUnit,
                    'std_unit_labor_cost' => $laborUnit,
                    'std_unit_overhead_cost' => $overheadUnit,
                    'actual_material_cost' => $status === 'completed' ? round($materialUnit * $target * 1.01, 2) : 0,
                    'actual_labor_cost' => $status === 'completed' ? round($laborUnit * $target * 1.02, 2) : 0,
                    'actual_overhead_cost' => $status === 'completed' ? round($overheadUnit * $target * 1.0, 2) : 0,
                    'received_value' => $status === 'completed' ? round($done * ($materialUnit + $laborUnit + $overheadUnit), 2) : 0,
                    'production_strategy' => 'make_to_stock',
                ];
                foreach ($bomComponents[$sku] as $c => $component) {
                    $required = round($component['qty'] * $target, 3);
                    $lineRows[] = [
                        'id' => $context->id('mfg-production-line-'.$n.'-'.($c + 1)),
                        'tenant_id' => $tenantId,
                        'production_order_id' => $orderId,
                        'mfg_item_id' => $component['item_id'],
                        'required_quantity' => $required,
                        'allocated_quantity' => $status === 'planned' ? 0 : $required,
                        'consumed_quantity' => $status === 'completed' ? $required : ($status === 'in_progress' ? round($required * 0.4, 3) : 0),
                        'uom' => $component['unit'],
                        'unit_cost' => $component['cost'],
                        'total_cost' => round($required * $component['cost'], 2),
                        'bom_component_id' => $component['id'],
                        'quantity_per_unit' => $component['qty'],
                        'issue_method' => 'backflush',
                    ];
                }
            }
            $month = $month->addMonthNoOverflow()->startOfMonth();
        }

        $rows = DemoDb::insert($context, 'mfg_work_centers', $centerRows)
            + DemoDb::insert($context, 'mfg_items', $itemRows)
            + DemoDb::insert($context, 'mfg_boms', $bomRows)
            + DemoDb::insert($context, 'mfg_bom_components', $componentRows)
            + DemoDb::insert($context, 'mfg_routings', $routingRows)
            + DemoDb::insert($context, 'mfg_operations', $operationRows)
            + DemoDb::insert($context, 'mfg_production_orders', $orderRows)
            + DemoDb::insert($context, 'mfg_production_order_lines', $lineRows);

        $rows += $this->openCustomerOrders($context, $finished);
        $rows += $this->mrpRun($context);

        return $rows;
    }

    /**
     * Confirmed customer orders due in the coming weeks: the independent demand of the MRP run.
     *
     * @param  list<array<string, mixed>>  $finished
     */
    private function openCustomerOrders(DemoSeedContext $context, array $finished): int
    {
        $random = $context->random();
        $customers = (array) $context->get('customers', []);
        $orders = [];
        $items = [];
        $ch = $context->isSwiss();
        $stdRate = $ch ? 8.1 : 22.0;

        for ($i = 1; $i <= 9; $i++) {
            $customer = $customers[$random->int(0, min(7, count($customers) - 1))];
            $date = $context->anchorDate->subDays($random->int(2, 24));
            $due = $context->anchorDate->addDays($random->int(6, 45));
            $orderId = $context->id('sales-order-'.$i);
            $net = 0.0;
            $lines = $random->int(1, 3);
            for ($l = 1; $l <= $lines; $l++) {
                $product = $finished[$random->int(0, count($finished) - 1)];
                $qty = $random->int(30, 180);
                $price = $customer['currency'] === 'EUR' && $ch ? round((float) $product['price'] / 0.94, 1) : (float) $product['price'];
                $total = round($qty * $price, 2);
                $net += $total;
                $items[] = [
                    'id' => $context->id('sales-order-item-'.$i.'-'.$l),
                    'sales_order_id' => $orderId,
                    'tenant_id' => $context->tenantId(),
                    'product_id' => $product['id'],
                    'description' => $product['name'],
                    'quantity' => $qty,
                    'unit_price' => $price,
                    'tax_rate' => $customer['currency'] === 'EUR' && $ch ? 0 : $stdRate,
                    'line_total' => $total,
                    'cost_price' => $product['cost'],
                    'uom' => $product['unit'],
                    'requested_date' => $due->toDateString(),
                ];
            }
            $net = round($net, 2);
            $tax = $customer['currency'] === 'EUR' && $ch ? 0.0 : round($net * $stdRate / 100, 2);
            $orders[] = [
                'id' => $orderId,
                'tenant_id' => $context->tenantId(),
                'contact_id' => $customer['id'],
                'order_number' => sprintf('OC-%s-%04d', $date->format('Y'), $i),
                'date' => $date->toDateString(),
                'due_date' => $due->toDateString(),
                'currency' => $customer['currency'],
                'total_net' => $net,
                'total_tax' => $tax,
                'total_gross' => round($net + $tax, 2),
                'subtotal' => $net,
                'status' => $i <= 2 ? 'in_production' : 'confirmed',
                'credit_status' => 'approved',
                'inventory_status' => 'pending',
                'fulfillment_status' => 'unfulfilled',
                'billing_status' => 'unbilled',
                'payment_terms' => $customer['terms_days'].' giorni',
                'confirmed_at' => $date->setTime(11, 0)->toDateTimeString(),
                'requested_delivery_date' => $due->toDateString(),
                'warehouse_id' => $context->id('warehouse-main'),
            ];
        }

        return DemoDb::insert($context, 'sales_orders', $orders) + DemoDb::insert($context, 'sales_order_items', $items);
    }

    /**
     * The real MRP service over the next 60 days; the run number is made deterministic afterwards.
     */
    private function mrpRun(DemoSeedContext $context): int
    {
        $horizonStart = $context->anchorDate->toDateString();
        $horizonEnd = $context->anchorDate->addDays(60)->toDateString();
        $run = app(MrpService::class)->executeMrpRun(new RunMrpDTO(
            tenantId: $context->tenantId(),
            horizonStartDate: $horizonStart,
            horizonEndDate: $horizonEnd,
            runType: 'regenerative',
            executedBy: $context->personaUserId('WarehouseManager'),
        ));
        DB::table('mfg_mrp_runs')->where('id', $run->id)->update([
            'run_number' => 'MRP-'.$context->anchorDate->format('Ymd').'-001',
            'executed_at' => $context->anchorDate->setTime(6, 0)->toDateTimeString(),
        ]);
        $context->put('mrp.planned_orders', (int) $run->total_planned_orders);
        $context->put('mrp.shortages', (int) $run->total_shortages);

        return 1 + (int) $run->total_planned_orders + (int) $run->total_shortages;
    }
}
