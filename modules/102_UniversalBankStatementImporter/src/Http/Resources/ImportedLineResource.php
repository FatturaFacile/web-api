<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;

/**
 * @mixin ImportedStatementLine
 */
final class ImportedLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'batch_id' => $this->batch_id,
            'bank_account_id' => $this->bank_account_id,
            'line_number' => $this->line_number,
            'booking_date' => $this->booking_date->toDateString(),
            'value_date' => $this->value_date?->toDateString(),
            'amount' => $this->amount,
            'currency' => $this->currency,
            'original_amount' => $this->original_amount,
            'original_currency' => $this->original_currency,
            'exchange_rate' => $this->exchange_rate,
            'fee_amount' => $this->fee_amount,
            'description' => $this->description,
            'structured_remittance' => $this->structured_remittance,
            'external_tx_ref' => $this->external_tx_ref,
            'counterparty_name' => $this->counterparty_name,
            'counterparty_iban' => $this->counterparty_iban,
            'deduplication_hash' => $this->deduplication_hash,
            'matched_rule_id' => $this->matched_rule_id,
            'extracted_invoice_ref' => $this->extracted_invoice_ref,
            'extracted_qr_scor_ref' => $this->extracted_qr_scor_ref,
            'extracted_customer_code' => $this->extracted_customer_code,
            'posting_mode' => $this->posting_mode->value,
            'target_gl_account_id' => $this->target_gl_account_id,
            'reconciliation_status' => $this->reconciliation_status->value,
            'reconciliation_ref_id' => $this->reconciliation_ref_id,
            'posting_error' => $this->posting_error,
        ];
    }
}
