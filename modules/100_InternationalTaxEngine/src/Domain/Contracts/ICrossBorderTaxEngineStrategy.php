<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Contracts;

use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleMatch;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxTreatment;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;

/**
 * A national compliance strategy: turns the rule the decision matrix selected into the treatment the tax authority of the jurisdiction expects
 * (AFC / ESTV forms and service period split for Switzerland, SDI Natura, OSS and Intrastat for Italy).
 */
interface ICrossBorderTaxEngineStrategy
{
    /**
     * Stable identifier returned with the treatment (`ch_estv`, `it_sdi`).
     */
    public function key(): string;

    public function supports(TaxDeterminationInput $input, RuleMatch $match): bool;

    public function resolve(TaxDeterminationInput $input, RuleMatch $match, ThresholdState $state, VatRateCatalog $catalog): TaxTreatment;
}
