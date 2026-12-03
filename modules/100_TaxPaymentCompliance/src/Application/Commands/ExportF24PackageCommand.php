<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

/** Generates and stores the ministerial PDF and the CBI or Entratel telematic file. */
final readonly class ExportF24PackageCommand
{
    public function __construct(
        public string $f24Id,
        public ?string $locale = null,
    ) {}
}
