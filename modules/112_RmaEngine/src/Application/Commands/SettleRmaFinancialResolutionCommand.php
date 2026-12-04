<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Commands;

/**
 * Settle an inspected return financially: credit note refund (TD04 / Gutschrift / POS return receipt), zero-charge replacement, store credit on a
 * gift card or rejection without refund, line by line, net of the restocking fee.
 */
final readonly class SettleRmaFinancialResolutionCommand
{
    public const string RefundCreditNoteOnly = 'credit_note_only';

    public const string RefundBankTransfer = 'bank_transfer';

    /**
     * @param  list<array<string, mixed>>  $resolutions  rows {line_id, financial_resolution, restocking_fee_percent?, replacement_product_id?}
     */
    public function __construct(
        public string $tenantId,
        public string $rmaId,
        public ?string $userId,
        public array $resolutions = [],
        public bool $issueCreditNoteNow = true,
        public string $refundMethod = self::RefundCreditNoteOnly,
        public ?string $refundIban = null,
    ) {}
}
