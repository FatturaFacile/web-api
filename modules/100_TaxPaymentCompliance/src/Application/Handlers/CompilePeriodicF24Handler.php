<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Commands\CompilePeriodicF24FromErpModulesCommand;
use Modules\TaxPaymentCompliance\Application\Services\F24CompilerService;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/** Handles CompilePeriodicF24FromErpModulesCommand. */
final readonly class CompilePeriodicF24Handler
{
    public function __construct(
        private F24CompilerService $compiler,
    ) {}

    /** @return array{f24: ItalianF24TaxDelegation, warnings: list<string>} */
    public function handle(CompilePeriodicF24FromErpModulesCommand $command): array
    {
        return $this->compiler->compile([
            'year' => $command->year, 'period_type' => $command->periodType, 'period' => $command->period, 'sources' => $command->sources, 'payment_due_date' => $command->paymentDueDate,
            'apply_credits' => $command->applyCredits, 'model_type' => $command->modelType ?? 'ordinario', 'bank_account_id' => $command->bankAccountId,
        ], $command->userId, $command->locale);
    }
}
