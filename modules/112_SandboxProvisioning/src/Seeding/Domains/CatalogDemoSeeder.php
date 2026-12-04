<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;

/**
 * Item catalog (products), the inventory item master (stock_items), the warehouse with its bin structure and the opening stock (stock_quants and
 * stock_movements). The blueprint's sample_catalog_count decides how many items exist; the first 40 follow a fixed mix of finished goods, raw materials,
 * consumables and services typical of the company, extra items are further size variants of the finished goods.
 */
final class CatalogDemoSeeder implements DemoDomainSeeder
{
    /**
     * family code, name, unit, cost, price, HS code, [sizes]
     *
     * @var list<array{0: string, 1: string, 2: string, 3: float, 4: float, 5: string, 6: list<string>}>
     */
    private const array CH_FINISHED = [
        ['AP', 'Albero di precisione in acciaio inox', 'PZ', 38.0, 96.0, '8483.1090', ['Ø12', 'Ø20', 'Ø32']],
        ['BB', 'Boccola autolubrificante in bronzo', 'PZ', 12.0, 34.0, '8483.3000', ['Ø16', 'Ø25', 'Ø40']],
        ['IC', 'Ingranaggio cilindrico modulo 2', 'PZ', 54.0, 138.0, '8483.4090', ['Z20', 'Z40', 'Z60']],
        ['FL', 'Flangia di fissaggio in alluminio', 'PZ', 28.0, 72.0, '7616.9990', ['80 mm', '120 mm', '160 mm']],
        ['PR', 'Perno rettificato temprato', 'PZ', 9.0, 26.0, '7318.2900', ['Ø8', 'Ø14', 'Ø22']],
        ['RA', 'Raccordo idraulico in ottone', 'PZ', 6.0, 19.0, '7412.2000', ['1/4"', '3/8"', '1/2"']],
    ];

    /** @var list<array{0: string, 1: string, 2: string, 3: float, 4: float, 5: string, 6: list<string>}> */
    private const array IT_FINISHED = [
        ['AT', 'Albero di trasmissione tornito', 'PZ', 46.0, 118.0, '8483.1095', ['Ø25', 'Ø40', 'Ø60']],
        ['ST', 'Staffa in carpenteria saldata', 'PZ', 21.0, 58.0, '7308.9098', ['S', 'M', 'L']],
        ['BS', 'Basamento saldato per macchina', 'PZ', 240.0, 620.0, '7308.9098', ['600', '900', '1200']],
        ['FT', 'Flangia tornita in acciaio', 'PZ', 17.0, 49.0, '7307.9190', ['DN50', 'DN80', 'DN125']],
        ['PU', 'Puleggia a gole trapezoidali', 'PZ', 31.0, 84.0, '8483.5080', ['2 gole', '3 gole', '4 gole']],
        ['CA', 'Carter di protezione in lamiera', 'PZ', 64.0, 165.0, '7326.9098', ['A', 'B', 'C']],
    ];

    /**
     * name, unit, cost
     *
     * @var list<array{0: string, 1: string, 2: float}>
     */
    private const array CH_RAW = [
        ['Barra acciaio inox AISI 304', 'KG', 6.8], ['Barra acciaio inox AISI 316L', 'KG', 9.6], ['Barra ottone CuZn39Pb3', 'KG', 8.9],
        ['Barra alluminio 6082', 'KG', 4.1], ['Barra bronzo CuSn12', 'KG', 14.5], ['Barra acciaio C45', 'KG', 2.2],
        ['Barra acciaio 42CrMo4 bonificato', 'KG', 3.1], ['Piatto alluminio 7075', 'KG', 9.4], ['Tubo inox AISI 304', 'M', 24.0],
        ['Barra tecnopolimero POM', 'KG', 12.0],
    ];

    /** @var list<array{0: string, 1: string, 2: float}> */
    private const array IT_RAW = [
        ['Lamiera acciaio S235 sp. 2 mm', 'KG', 1.15], ['Lamiera acciaio S235 sp. 5 mm', 'KG', 1.10], ['Tubolare quadro S355', 'KG', 1.45],
        ['Barra tonda acciaio C45', 'KG', 1.60], ['Barra tonda 42CrMo4', 'KG', 2.35], ['Profilato IPE 120', 'M', 14.0],
        ['Lamiera inox AISI 304 sp. 3 mm', 'KG', 4.20], ['Piatto acciaio S275', 'KG', 1.30], ['Tubo trafilato E355', 'M', 9.50],
        ['Barra alluminio 6060', 'KG', 3.40],
    ];

    /** @var list<array{0: string, 1: string, 2: float}> */
    private const array CH_CONSUMABLES = [
        ['Olio da taglio emulsionabile', 'KG', 4.5], ['Inserti metallo duro (conf.)', 'SET', 38.0], ['Frese a candela HSS', 'PZ', 22.0], ['Refrigerante concentrato', 'KG', 6.2],
    ];

    /** @var list<array{0: string, 1: string, 2: float}> */
    private const array IT_CONSUMABLES = [
        ['Filo di saldatura SG2 (bobina)', 'PZ', 42.0], ['Dischi da taglio e smerigliatura (conf.)', 'SET', 28.0], ['Miscela gas di saldatura', 'PZ', 55.0], ['Olio da taglio', 'KG', 4.2],
    ];

    /**
     * name, unit, price (cost is the internal hourly cost)
     *
     * @var list<array{0: string, 1: string, 2: float, 3: float}>
     */
    private const array CH_SERVICES = [
        ['Lavorazione CNC conto terzi', 'H', 128.0, 74.0], ['Progettazione e programmazione CAM', 'H', 145.0, 88.0], ['Misurazione e controllo 3D', 'H', 118.0, 70.0],
        ['Trattamento termico conto terzi', 'KG', 7.5, 4.6], ['Rettifica di precisione conto terzi', 'H', 135.0, 80.0], ['Prototipazione rapida', 'PZ', 420.0, 260.0],
        ['Trasporto e imballo', 'PZ', 65.0, 40.0], ['Assistenza e manutenzione', 'H', 112.0, 66.0],
    ];

    /** @var list<array{0: string, 1: string, 2: float, 3: float}> */
    private const array IT_SERVICES = [
        ['Lavorazione meccanica conto terzi', 'H', 58.0, 34.0], ['Saldatura in officina', 'H', 52.0, 31.0], ['Montaggio e installazione in cantiere', 'H', 62.0, 38.0],
        ['Progettazione e disegno tecnico', 'H', 78.0, 46.0], ['Collaudo e certificazione', 'H', 90.0, 54.0], ['Trasporto e imballo', 'PZ', 85.0, 52.0],
        ['Manutenzione programmata', 'H', 60.0, 36.0], ['Verniciatura e finitura conto terzi', 'KG', 3.2, 1.9],
    ];

    public function code(): string
    {
        return 'catalog';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ch = $context->isSwiss();
        $tenantId = $context->tenantId();
        $vatCodes = (array) $context->get('vat_codes', []);
        $stdCode = $ch ? 'CH_MWST_81' : 'IVA22';
        $stdRate = $ch ? 8.1 : 22.0;
        $stdVatId = $vatCodes[$stdCode]['id'] ?? null;
        $ledger = DemoLedger::of($context);

        $finishedFamilies = $ch ? self::CH_FINISHED : self::IT_FINISHED;
        $items = [];
        foreach ($finishedFamilies as [$prefix, $name, $unit, $cost, $price, $hs, $sizes]) {
            foreach ($sizes as $i => $size) {
                $factor = 1 + 0.55 * $i;
                $items[] = ['kind' => 'finished', 'sku' => sprintf('%s-%02d', $prefix, $i + 1), 'name' => $name.' '.$size, 'unit' => $unit, 'cost' => round($cost * $factor, 2), 'price' => round($price * $factor, 0), 'hs' => $hs];
            }
        }
        foreach ($ch ? self::CH_RAW : self::IT_RAW as $i => [$name, $unit, $cost]) {
            $items[] = ['kind' => 'raw', 'sku' => sprintf('MP-%02d', $i + 1), 'name' => $name, 'unit' => $unit, 'cost' => $cost, 'price' => round($cost * 1.35, 2), 'hs' => null];
        }
        foreach ($ch ? self::CH_CONSUMABLES : self::IT_CONSUMABLES as $i => [$name, $unit, $cost]) {
            $items[] = ['kind' => 'consumable', 'sku' => sprintf('CO-%02d', $i + 1), 'name' => $name, 'unit' => $unit, 'cost' => $cost, 'price' => round($cost * 1.4, 2), 'hs' => null];
        }
        foreach ($ch ? self::CH_SERVICES : self::IT_SERVICES as $i => [$name, $unit, $price, $cost]) {
            $items[] = ['kind' => 'service', 'sku' => sprintf('SV-%02d', $i + 1), 'name' => $name, 'unit' => $unit, 'cost' => $cost, 'price' => $price, 'hs' => null];
        }

        $target = max(1, $context->blueprint->sample_catalog_count);
        for ($extra = 1; count($items) < $target; $extra++) {
            [$prefix, $name, $unit, $cost, $price, $hs] = $finishedFamilies[($extra - 1) % count($finishedFamilies)];
            $factor = 2.4 + 0.4 * intdiv($extra - 1, count($finishedFamilies));
            $items[] = ['kind' => 'finished', 'sku' => sprintf('%s-%02d', $prefix, 3 + $extra), 'name' => $name.' (variante speciale '.$extra.')', 'unit' => $unit, 'cost' => round($cost * $factor, 2), 'price' => round($price * $factor, 0), 'hs' => $hs];
        }
        $items = array_slice($items, 0, $target);

        $categories = [
            'FG' => ['Prodotti finiti', $ch ? '1200' : '20.03', $ch ? '4000' : '50.02'],
            'RM' => ['Materie prime', $ch ? '1210' : '20.02', $ch ? '4000' : '50.02'],
            'CONS' => ['Materiali di consumo', $ch ? '1210' : '20.02', $ch ? '4000' : '50.02'],
        ];
        $categoryRows = [];
        $productCategoryRows = [];
        foreach ($categories as $code => [$name, $inventoryAccount, $cogsAccount]) {
            $categoryRows[] = [
                'id' => $context->id('stock-category-'.$code),
                'tenant_id' => $tenantId,
                'code' => $code,
                'name' => $name,
                'valuation_method' => 'weighted_average',
                'inventory_account_id' => $ledger->account($inventoryAccount),
                'cogs_account_id' => $ledger->account($cogsAccount),
            ];
        }
        foreach (['finished' => 'Prodotti finiti', 'raw' => 'Materie prime', 'consumable' => 'Materiali di consumo', 'service' => 'Servizi'] as $kind => $name) {
            $productCategoryRows[] = ['id' => $context->id('product-category-'.$kind), 'tenant_id' => $tenantId, 'name' => $name];
        }

        $products = [];
        $stockItems = [];
        $bag = [];
        foreach ($items as $item) {
            $kind = $item['kind'];
            $productId = $context->id('product-'.$item['sku']);
            $isService = $kind === 'service';
            $stockId = $isService ? null : $context->id('stock-item-'.$item['sku']);
            $products[] = [
                'id' => $productId,
                'tenant_id' => $tenantId,
                'sku' => $item['sku'],
                'barcode' => $isService ? null : '76'.str_pad((string) (abs(crc32($tenantId.$item['sku'])) % 100_000_000_000), 11, '0', STR_PAD_LEFT),
                'name' => $item['name'],
                'description' => $item['name'].($isService ? ' - prestazione a consuntivo' : ''),
                'unit_measure' => $item['unit'],
                'unit_of_measure_id' => $context->get('uom.'.$item['unit']),
                'cost_price' => $item['cost'],
                'sale_price' => $item['price'],
                'tax_rate' => $stdRate,
                'hs_code' => $item['hs'],
                'swiss_hs_code' => $ch ? $item['hs'] : null,
                'track_inventory' => ! $isService,
                'is_active' => true,
                'category_id' => $context->id('product-category-'.$kind),
                'product_type' => $isService ? 'service' : ($kind === 'consumable' ? 'consumable' : 'storable'),
                'country_of_origin' => $kind === 'finished' ? $context->country() : null,
                'origin_type' => $kind === 'finished' ? 'manufactured' : null,
                'min_stock' => $isService ? null : ($kind === 'finished' ? 20 : 100),
                'vat_code_ch_id' => $ch ? $stdVatId : null,
                'vat_code_it_id' => $ch ? null : $stdVatId,
            ];

            if (! $isService) {
                $categoryCode = $kind === 'finished' ? 'FG' : ($kind === 'raw' ? 'RM' : 'CONS');
                $stockItems[] = [
                    'id' => $stockId,
                    'tenant_id' => $tenantId,
                    'category_id' => $context->id('stock-category-'.$categoryCode),
                    'sku' => $item['sku'],
                    'name' => $item['name'],
                    'uom' => $item['unit'],
                    'tracking_type' => 'none',
                    'standard_cost' => $item['cost'],
                    'current_moving_average_cost' => $item['cost'],
                    'weight_kg' => $kind === 'finished' ? round($item['cost'] / 30 + 0.2, 3) : null,
                    'is_active' => true,
                    'product_id' => $productId,
                    'valuation_method' => 'weighted_average',
                    'abc_class' => ['A', 'B', 'C'][abs(crc32($item['sku'])) % 3],
                    'shelf_life_tracking_mode' => 'none',
                    'expiry_basis' => 'expiry_date',
                ];
            }

            $bag[] = [
                'id' => $productId,
                'stock_item_id' => $stockId,
                'sku' => $item['sku'],
                'name' => $item['name'],
                'kind' => $kind,
                'unit' => $item['unit'],
                'cost' => $item['cost'],
                'price' => $item['price'],
                'tax_rate' => $stdRate,
                'vat_code_id' => $stdVatId,
            ];
        }
        $context->put('products', $bag);

        $rows = DemoDb::insert($context, 'product_categories', $productCategoryRows)
            + DemoDb::insert($context, 'products', $products)
            + DemoDb::insert($context, 'stock_item_categories', $categoryRows)
            + DemoDb::insert($context, 'stock_items', $stockItems);

        return $rows + $this->warehouse($context, $bag);
    }

    /**
     * @param  list<array<string, mixed>>  $products
     */
    private function warehouse(DemoSeedContext $context, array $products): int
    {
        $tenantId = $context->tenantId();
        $ch = $context->isSwiss();
        $city = $ch ? 'Lugano' : 'Milano';

        $warehouses = [[
            'id' => $context->id('warehouse-main'),
            'tenant_id' => $tenantId,
            'code' => 'MAIN',
            'name' => $ch ? 'Magazzino centrale Lugano' : 'Magazzino centrale Milano',
            'address' => $ch ? 'Via Industria 14' : 'Via Gaetano De Castillia 8',
            'is_primary' => true,
            'warehouse_type' => 'standard',
            'is_active' => true,
            'city' => $city,
            'postal_code' => $ch ? '6900' : '20124',
            'country' => $context->country(),
            'legal_owner_type' => 'company',
            'picking_strategy' => 'fifo',
        ]];
        if ($ch) {
            $warehouses[] = [
                'id' => $context->id('warehouse-zurich'),
                'tenant_id' => $tenantId,
                'code' => 'ZH',
                'name' => 'Deposito filiale di Zurigo',
                'address' => 'Hardstrasse 201',
                'is_primary' => false,
                'warehouse_type' => 'standard',
                'is_active' => true,
                'city' => 'Zürich',
                'postal_code' => '8005',
                'country' => 'CH',
                'legal_owner_type' => 'company',
            ];
        }

        $zones = [];
        $aisles = [];
        $racks = [];
        $bins = [];
        $binIds = [];
        foreach ($warehouses as $w) {
            $code = $w['code'];
            $zoneId = $context->id('zone-'.$code);
            $zones[] = ['id' => $zoneId, 'tenant_id' => $tenantId, 'warehouse_id' => $w['id'], 'code' => 'Z1', 'name' => 'Zona stoccaggio', 'zone_type' => 'storage', 'temperature_control' => 'ambient'];
            foreach (['A', 'B'] as $a) {
                $aisleId = $context->id("aisle-$code-$a");
                $aisles[] = ['id' => $aisleId, 'tenant_id' => $tenantId, 'warehouse_zone_id' => $zoneId, 'code' => $a];
                foreach (['R1', 'R2'] as $r) {
                    $rackId = $context->id("rack-$code-$a-$r");
                    $racks[] = ['id' => $rackId, 'tenant_id' => $tenantId, 'warehouse_aisle_id' => $aisleId, 'code' => $r];
                    foreach ([1, 2, 3] as $level) {
                        $binCode = "$code-$a-$r-0$level";
                        $binId = $context->id('bin-'.$binCode);
                        $bins[] = [
                            'id' => $binId,
                            'tenant_id' => $tenantId,
                            'warehouse_rack_id' => $rackId,
                            'code' => $binCode,
                            'barcode' => 'BIN-'.strtoupper(substr(md5($tenantId.$binCode), 0, 10)),
                            'bin_type' => 'storage',
                            'full_path_code' => $binCode,
                            'aisle_code' => $a,
                            'level_number' => $level,
                            'is_pickable' => true,
                            'storage_type' => 'pallet_rack',
                        ];
                        $binIds[$code][] = $binId;
                    }
                }
            }
        }

        $random = $context->random();
        $quants = [];
        $movements = [];
        $stockValue = ['finished' => 0.0, 'raw' => 0.0, 'consumable' => 0.0];
        $n = 0;
        $openingAt = $context->historyStart()->setTime(7, 0)->toDateTimeString();
        foreach ($products as $p) {
            if ($p['stock_item_id'] === null) {
                continue;
            }
            $quantity = match ($p['kind']) {
                'finished' => $random->int(40, 260),
                'raw' => $random->int(300, 2400),
                default => $random->int(20, 120),
            };
            $bin = $binIds['MAIN'][$n % count($binIds['MAIN'])];
            $quants[] = [
                'id' => $context->id('quant-'.$p['sku']),
                'tenant_id' => $tenantId,
                'warehouse_bin_id' => $bin,
                'stock_item_id' => $p['stock_item_id'],
                'quantity_on_hand' => $quantity,
                'quantity_reserved' => 0,
            ];
            $movements[] = [
                'id' => $context->id('stock-movement-opening-'.$p['sku']),
                'tenant_id' => $tenantId,
                'product_id' => $p['id'],
                'warehouse_id' => $context->id('warehouse-main'),
                'type' => 'in',
                'quantity' => $quantity,
                'unit_cost' => $p['cost'],
                'reference_type' => 'opening_balance',
                'notes' => 'Giacenza iniziale',
                'stock_item_id' => $p['stock_item_id'],
                'destination_location_id' => $bin,
                'uom' => $p['unit'],
                'total_valuation' => round($quantity * (float) $p['cost'], 2),
                'movement_type' => 'receipt',
                'origin_document_type' => 'opening_balance',
                'executed_at' => $openingAt,
                'ownership_type' => 'owned',
            ];
            $stockValue[$p['kind']] += round($quantity * (float) $p['cost'], 2);
            $n++;
        }
        $context->put('stock_value', $stockValue);

        return DemoDb::insert($context, 'warehouses', $warehouses)
            + DemoDb::insert($context, 'warehouse_zones', $zones)
            + DemoDb::insert($context, 'warehouse_aisles', $aisles)
            + DemoDb::insert($context, 'warehouse_racks', $racks)
            + DemoDb::insert($context, 'warehouse_bins', $bins)
            + DemoDb::insert($context, 'stock_quants', $quants)
            + DemoDb::insert($context, 'stock_movements', $movements);
    }
}
