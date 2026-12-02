<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

/** Generates the ISO 20022 pain.001 payment order of the installments with a QR-bill. */
final readonly class GenerateSwissTaxPain001Command
{
    public function __construct(
        public string $scheduleId,
        public string $version,
        public ?array $installmentIds = null,
        public ?string $executionDate = null,
        public ?string $userId = null,
        public ?string $locale = null,
    ) {}
}
