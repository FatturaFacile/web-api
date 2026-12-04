<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;

/**
 * Invoice advance and factoring: the credit line check, the advance, the estimated passive interest, the Assifact / FatturaPA cession files (Italy)
 * or the Art. 164 ff. CO assignment bordereau (Switzerland), and the Prima Nota that tells the pro soluto derecognition of the credit from the pro
 * solvendo recourse liability all come from the generation pipeline; this handler fixes what the two operations require on top of it.
 */
final readonly class CreateInvoiceAdvanceOrFactoringBatchHandler
{
    public function __construct(private GenerateCollectionRemittanceFileHandler $generator) {}

    /**
     * @throws CollectionException not_a_financing_batch, factor_required
     */
    public function handle(CreateInvoiceAdvanceOrFactoringBatchCommand $command): CollectionRemittanceBatch
    {
        if (! $command->batchType->isFinancing()) {
            throw CollectionException::because('not_a_financing_batch', ['type' => $command->batchType->value]);
        }

        if ($command->batchType->isFactoring() && trim((string) $command->factorName) === '') {
            throw CollectionException::because('factor_required');
        }

        return $this->generator->handle(new GenerateCollectionRemittanceFileCommand(
            bankAccountId: $command->bankAccountId,
            batchType: $command->batchType,
            installmentIds: $command->installmentIds,
            remittanceDate: $command->remittanceDate,
            executionDate: $command->executionDate,
            accountingMode: $command->batchType->defaultAccountingMode(),
            advancePercentage: $command->advancePercentage,
            creditLineId: $command->creditLineId,
            graceDays: $command->graceDays,
            factorName: $command->factorName,
            factorIban: $command->factorIban,
            userId: $command->userId,
        ));
    }
}
