<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

/** Records a payment on an installment (optionally with the QR-bill of the invoice) and recomputes the interest. */
final readonly class RecordSwissTaxInstallmentPaymentCommand
{
    public function __construct(
        public string $scheduleId,
        public array $input,
    ) {}
}
