<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\OpenApi;

use OpenApi\Attributes as OA;

/**
 * Multi-echelon inventory optimization (Mod 235): ABC x XYZ matrix, dynamic safety stock / reorder point / EOQ with seasonal indices, transfer vs. buy
 * balancing between warehouses, working capital (ITR, DSI, SLOB) and the service level what-if.
 */
#[OA\Tag(name: 'Inventory Optimization', description: 'ABC x XYZ 9-quadrant classification (Croston for intermittent demand), seasonal demand indices, safety stock with combined demand and lead time uncertainty, reorder point, Wilson EOQ, inter-branch transfer suggestions (transfer vs. buy) with approval, working capital, inventory turnover, SLOB ageing and the service level what-if simulator')]
final class InventoryOptimizationOpenApi {}
