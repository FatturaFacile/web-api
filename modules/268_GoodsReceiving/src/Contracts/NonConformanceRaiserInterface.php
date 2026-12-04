<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Contracts;

/**
 * Port of the goods receiving module towards the quality module: raises a supplier-defect Non-Conformity Report.
 */
interface NonConformanceRaiserInterface
{
    /**
     * @param  'minor'|'major'|'critical'  $severity
     * @return array{id: string, number: string, severity: string}
     */
    public function raiseSupplierDefect(
        string $title,
        string $severity,
        ?string $description,
        string $supplierId,
        ?string $stockItemId,
        string $quantity,
        ?string $unit,
        ?string $originLocationId,
        ?string $actorId,
    ): array;
}
