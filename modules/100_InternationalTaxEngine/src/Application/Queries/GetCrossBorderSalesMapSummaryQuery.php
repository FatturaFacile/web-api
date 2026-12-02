<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

/**
 * Cross-border revenue of a year (or one quarter of it) by destination country, with the threshold progress of the EU OSS and the Swiss mail-order regime.
 */
final readonly class GetCrossBorderSalesMapSummaryQuery
{
    public function __construct(public int $year, public ?int $quarter = null) {}
}
