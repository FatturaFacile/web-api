<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Commands;

/**
 * Processes the returns of a bank file (CBI unpaids, camt.054, pain.002, LSV+ rejections) or registers unpaids by hand. With `preview` nothing is
 * written: the matched and unmatched returns are listed for the user to confirm.
 */
final readonly class ProcessUnpaidRiBaOrSddReturnCommand
{
    /**
     * @param  list<array<string, mixed>>  $manualEntries  item_id or end_to_end_id, reason_code, reason_source, return_date, bank_charges, penalty_rebill, r_transaction
     */
    public function __construct(
        public ?string $format = null,
        public ?string $content = null,
        public array $manualEntries = [],
        public bool $preview = false,
        public ?string $returnDate = null,
        public string $defaultBankCharges = '0.00',
        public string $defaultPenaltyRebill = '0.00',
        public ?string $userId = null,
    ) {}
}
