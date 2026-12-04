<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Gateways;

use App\Exceptions\BusinessRuleException;
use App\Models\Product;
use App\Services\Inventory\StockService;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Workshop\Contracts\WorkshopStockGateway;
use Modules\WorkshopTireShop\Domain\Contracts\WorkOrderStockGateway;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Stock of the work orders: reservations go through the stock gateway of the workshop module (inventory reservation contract), issues through the
 * application stock service, which writes the double-entry movement referenced to the work order.
 */
final readonly class InventoryWorkOrderStockGateway implements WorkOrderStockGateway
{
    public function __construct(private WorkshopStockGateway $reservations, private StockService $stock)
    {
    }

    public function isTracked(string $productId): bool
    {
        return $this->reservations->isTracked($productId);
    }

    public function reserve(string $productId, string $quantity, string $partLineId): string
    {
        return $this->reservations->reserve($productId, $quantity, $partLineId);
    }

    public function release(string $reservationReference): void
    {
        $this->reservations->release($reservationReference);
    }

    public function issue(string $productId, string $quantity, string $workOrderId, ?string $reservationReference): string
    {
        if ($reservationReference !== null) {
            $this->reservations->release($reservationReference);
        }

        Product::query()->findOrFail($productId);

        try {
            $movement = $this->stock->record($productId, 'out', (float) $quantity, WorkOrder::query()->findOrFail($workOrderId), null, 0.0, 'Workshop work order');
        } catch (StockRuleViolation $violation) {
            throw new BusinessRuleException($violation->getMessage());
        }

        if ($movement === null) {
            throw new BusinessRuleException('The company has no warehouse to issue stock from.');
        }

        return (string) $movement->id;
    }
}
