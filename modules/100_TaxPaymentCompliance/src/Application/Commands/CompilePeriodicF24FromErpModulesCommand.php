<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

/** Compiles the periodic F24 from the VAT settlement, withholding and payroll modules. */
final readonly class CompilePeriodicF24FromErpModulesCommand
{
    public function __construct(
        public int $year,
        public string $periodType,
        public int $period,
        public array $sources,
        public bool $applyCredits,
        public ?string $paymentDueDate = null,
        public ?string $modelType = null,
        public ?string $bankAccountId = null,
        public ?string $userId = null,
        public ?string $locale = null,
    ) {}
}
