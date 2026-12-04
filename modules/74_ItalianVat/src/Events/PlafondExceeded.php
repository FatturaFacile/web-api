<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Events;

/**
 * The purchases without VAT of the company as a habitual exporter exceed its plafond (splafonamento): the excess has to be
 * regularized with a self-invoice (TD21) and the payment of the VAT by the regularization deadline.
 */
final readonly class PlafondExceeded
{
    public function __construct(
        public string $tenantId,
        public string $mode,
        public string $periodKey,
        public string $plafond,
        public string $used,
        public string $excess,
        public string $asOf,
        public string $regularizationDeadline,
    ) {}
}
