<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\DisplayMode;

/**
 * Everything a compliance strategy needs to compute the contributions of a document: its date, the country and the environmental status of the customer,
 * the lines with their packaging profiles and the tariffs valid on the document date.
 */
final readonly class ComplianceContext
{
    /**
     * @param  list<ContextLine>  $lines
     */
    public function __construct(
        public string $date,
        public string $currency,
        public string $customerCountry,
        public CustomerEnvironmentalStatus $customer,
        public array $lines,
        public TariffBook $tariffs,
        public ?DisplayMode $defaultDisplayMode = null,
    ) {}
}
