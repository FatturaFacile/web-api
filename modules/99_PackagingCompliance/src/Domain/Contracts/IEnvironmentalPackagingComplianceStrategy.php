<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Contracts;

use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\DepositRegime;
use Modules\PackagingCompliance\Domain\Exceptions\MissingTariffException;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceContext;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceResult;

/**
 * Country rules of the environmental packaging obligations (Strategy): how the contributions of a document are computed, how a returnable container deposit
 * is treated for VAT while the container is expected back and when it is sold, and which periodic declarations the country has.
 */
interface IEnvironmentalPackagingComplianceStrategy
{
    /** ISO code of the fiscal country the strategy serves (IT, CH). */
    public function country(): string;

    /**
     * @throws MissingTariffException when a material or tariff code of the lines has no tariff valid on the document date
     */
    public function compute(ComplianceContext $context): ComplianceResult;

    /** The VAT regime of a returnable container deposit (art. 15 DPR 633/72 in Italy, art. 18 LIVA in Switzerland). */
    public function depositRegime(): DepositRegime;

    /** Standard VAT rate (percent) applied when an unreturned container becomes a taxable sale. */
    public function taxableSaleVatRate(): string;

    /** Code of the legal notice printed beside a deposit line. */
    public function depositNoticeCode(): string;

    /**
     * @return list<DeclarationForm>
     */
    public function declarationForms(): array;
}
