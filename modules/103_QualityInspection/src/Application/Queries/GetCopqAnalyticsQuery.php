<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Queries;

/**
 * Cost of poor quality by period, severity, source type, product, supplier and disposition, plus the KPIs of the dashboard.
 */
final readonly class GetCopqAnalyticsQuery
{
    public function __construct(
        public ?string $from = null,
        public ?string $to = null,
        public ?string $productId = null,
        public ?string $supplierId = null,
    ) {}
}
