<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Queries;

/**
 * X-bar / R control chart and capability (Cp, Cpk) of a quantitative parameter over time and lots.
 */
final readonly class GetSpcControlChartQuery
{
    public function __construct(
        public string $parameterId,
        public ?string $productId = null,
        public ?string $from = null,
        public ?string $to = null,
        public int $limit = 100,
    ) {}
}
