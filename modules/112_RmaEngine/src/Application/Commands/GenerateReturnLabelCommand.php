<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Commands;

/**
 * Book the prepaid return waybill of an already approved return (for instance after the customer chose another carrier).
 */
final readonly class GenerateReturnLabelCommand
{
    public function __construct(
        public string $tenantId,
        public string $rmaId,
        public string $carrierCode,
        public ?string $userId,
    ) {}
}
