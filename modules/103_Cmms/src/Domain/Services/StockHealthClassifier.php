<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Services;

use Modules\Cmms\Domain\Enums\StockHealth;

/**
 * Stock health of a spare part: critical when it is out of stock or at / under the safety stock, low at / under the reorder point (or the minimum stock),
 * otherwise ok.
 */
final class StockHealthClassifier
{
    public function classify(float $onHand, float $reorderPoint, float $minStock, float $safetyStock): StockHealth
    {
        if ($onHand <= 0.0 || ($safetyStock > 0.0 && $onHand <= $safetyStock)) {
            return StockHealth::Critical;
        }

        if (($reorderPoint > 0.0 && $onHand <= $reorderPoint) || ($minStock > 0.0 && $onHand < $minStock)) {
            return StockHealth::Low;
        }

        return StockHealth::Ok;
    }

    /** The reorder is due when the stock is at / under the reorder point (or the safety stock). */
    public function needsReorder(float $onHand, float $reorderPoint, float $minStock, float $safetyStock): bool
    {
        return $this->classify($onHand, $reorderPoint, $minStock, $safetyStock) !== StockHealth::Ok;
    }
}
