<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

use Illuminate\Http\UploadedFile;

/** Registers the quietanza of an exported F24 and posts the bank settlement. */
final readonly class ReconcileF24QuietanzaCommand
{
    public function __construct(
        public string $f24Id,
        public ?string $protocolNumber = null,
        public ?string $paidOn = null,
        public ?UploadedFile $receipt = null,
        public ?string $locale = null,
    ) {}
}
