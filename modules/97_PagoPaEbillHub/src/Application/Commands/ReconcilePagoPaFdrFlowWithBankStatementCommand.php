<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

/**
 * Reconciles a PSP reporting flow with the treasury: either a new flow (`payload` and `format`, with the creditor institution it belongs to) or a flow
 * already imported (`flowId`). `bankStatementLineId` is the manual override: the bank credit the user decided belongs to the flow.
 */
final readonly class ReconcilePagoPaFdrFlowWithBankStatementCommand
{
    public function __construct(
        public ?string $payload = null,
        public string $format = 'xml',
        public ?string $configId = null,
        public ?string $flowId = null,
        public ?string $bankStatementLineId = null,
        public ?string $userId = null,
    ) {}
}
