<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;

/**
 * Determine the VAT treatment of one document line: matched rule and decision trace, VAT code and rate on the supply date, SDI Natura or ESTV cipher,
 * invoice wording and the allocated line items (two or more when the service period crosses a rate change).
 */
final readonly class DetermineLineTaxTreatmentCommand
{
    public function __construct(public TaxDeterminationInput $input) {}
}
