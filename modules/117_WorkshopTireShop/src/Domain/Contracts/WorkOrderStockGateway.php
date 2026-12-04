<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

/**
 * What the work orders need from stock, through the workshop module gateway (reservations) and the application stock service (issues). Implementations
 * work on the application database only and call no external system, so the work order handlers may call them inside their transactions.
 */
interface WorkOrderStockGateway
{
    public function isTracked(string $productId): bool;

    /**
     * Reserves the quantity for a part line and returns the reservation reference.
     */
    public function reserve(string $productId, string $quantity, string $partLineId): string;

    public function release(string $reservationReference): void;

    /**
     * Issues the quantity out of stock for the work order (the reservation, when given, is released first) and returns the movement reference.
     */
    public function issue(string $productId, string $quantity, string $workOrderId, ?string $reservationReference): string;
}
