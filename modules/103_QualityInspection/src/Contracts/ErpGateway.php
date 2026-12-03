<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Contracts;

use Modules\QualityInspection\Models\QiNcr;

/**
 * Everything the quality module asks of the other ERP modules (inventory lots and locations, manufacturing, procurement). One
 * interface keeps the quality rules free of those modules and lets the tests replace them.
 */
interface ErpGateway
{
    /**
     * Blocks a lot (compliance status quarantine) so it cannot be used or shipped.
     */
    public function holdLot(string $lotId, string $reason, ?string $actorId): bool;

    /**
     * Releases a lot that was held for a quality inspection or NCR.
     */
    public function releaseLot(string $lotId, string $reason, ?string $actorId): bool;

    /**
     * Moves the quantity of the NCR from its origin bin to the quarantine bin of the warehouse.
     *
     * @return string|null id of the quarantine bin, null when the goods have no bin to move from
     */
    public function moveToQuarantine(QiNcr $ncr, ?string $actorId): ?string;

    /**
     * Plans a rework production order for the goods of the NCR (Mod 064).
     *
     * @return string id of the production order
     */
    public function createReworkOrder(QiNcr $ncr, ?string $actorId): string;

    /**
     * Writes the quantity of the NCR off the quarantine stock as an inventory adjustment (Mod 058).
     *
     * @return string id of the inventory adjustment
     */
    public function writeOffScrap(QiNcr $ncr, ?string $actorId): string;

    /**
     * Returns the goods of the NCR to the supplier (Mod 047).
     *
     * @return string id of the purchase return
     */
    public function createSupplierReturn(QiNcr $ncr, ?string $actorId): string;

    /**
     * Id of the stock lot of a product with a lot number, null when the lot is not booked (yet).
     */
    public function findLotId(?string $productId, string $lotCode): ?string;

    /**
     * Category of a product, for the plans that target a category.
     */
    public function productCategoryId(string $productId): ?string;

    /**
     * Attaches a generated document to an outbound delivery note (DDT, Mod 040).
     */
    public function attachToDeliveryNote(string $deliveryNoteId, string $path, string $originalName, string $mime, int $size, ?string $actorId): bool;
}
