<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\ValueObjects;

use Modules\Procurement\Models\Supplier;

/**
 * Everything a KPI calculator needs: the supplier, the rolling window (inclusive dates, Y-m-d), the as-of date (deliveries
 * not yet due on that date are not judged) and the procurement performance metrics of the window, computed once.
 */
final readonly class KpiContext
{
    /**
     * @param  array{on_time_delivery_rate: ?string, quality_acceptance_rate: ?string, price_competitiveness_score: ?string, overall_score: ?string, overall_rating: ?string, receipt_lines: int, order_lines: int}  $performance
     */
    public function __construct(
        public string $tenantId,
        public Supplier $supplier,
        public string $from,
        public string $to,
        public string $asOf,
        public array $performance,
    ) {}

    public function supplierId(): string
    {
        return (string) $this->supplier->id;
    }
}
