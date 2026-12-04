<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Support;

/**
 * A prepaid return waybill: the carrier, its tracking number, the scannable barcode payload and the public tracking page.
 */
final readonly class ReturnLabel
{
    public function __construct(
        public string $carrierCode,
        public string $carrierName,
        public string $trackingNumber,
        public string $barcode,
        public ?string $trackingUrl,
    ) {}
}
