<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

/**
 * The receipt a void (Annullo) or a return (Reso) refers to: the serial number of the RT that issued it, its date, the Z closure number and its
 * progressive number. The Italian RT prints and transmits exactly this tuple.
 */
final readonly class OriginalReceiptReference
{
    public function __construct(
        public ?string $emissionId,
        public ?string $matricolaRt,
        public ?string $emissionDate,
        public ?int $zClosureNumber,
        public ?int $receiptNumber,
    ) {}

    public function isComplete(): bool
    {
        return $this->matricolaRt !== null && $this->matricolaRt !== ''
            && $this->emissionDate !== null && $this->zClosureNumber !== null && $this->receiptNumber !== null;
    }
}
