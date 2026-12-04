<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/**
 * @mixin ItalianF24TaxDelegation
 */
final class F24DelegationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'reference' => $this->reference,
            'model_type' => $this->model_type->value,
            'payment_due_date' => $this->payment_due_date?->toDateString(),
            'taxpayer_fiscal_code' => $this->taxpayer_fiscal_code,
            'vat_number' => $this->vat_number,
            'taxpayer_name' => $this->taxpayer_name,
            'sections' => $this->sections ?? [],
            'section_subtotals' => $this->section_subtotals ?? [],
            'total_debit' => $this->total_debit,
            'total_credit_offset' => $this->total_credit_offset,
            'final_net_balance' => $this->final_net_balance,
            'transmission_channel' => $this->transmission_channel->value,
            'status' => $this->status->value,
            'compile_sources' => $this->compile_sources,
            'has_pdf' => $this->pdf_path !== null,
            'telematic_file_name' => $this->telematic_file_name,
            'telematic_file_hash' => $this->telematic_file_hash,
            'exported_at' => $this->exported_at?->toIso8601String(),
            'has_quietanza' => $this->quietanza_pdf_path !== null,
            'quietanza_protocol_number' => $this->quietanza_protocol_number,
            'quietanza_paid_on' => $this->quietanza_paid_on?->toDateString(),
            'bank_account_id' => $this->bank_account_id,
            'accounting_journal_entry_id' => $this->accounting_journal_entry_id,
            'payment_journal_entry_id' => $this->payment_journal_entry_id,
            'lines' => $this->relationLoaded('lines') ? $this->lines->map(static fn ($line): array => [
                'id' => $line->id,
                'section' => $line->section,
                'tax_code' => $line->tax_code,
                'entity_code' => $line->entity_code,
                'installment' => $line->installment,
                'reference_number' => $line->reference_number,
                'reference_year' => $line->reference_year,
                'debit_amount' => $line->debit_amount,
                'credit_amount' => $line->credit_amount,
                'source' => $line->source,
                'source_id' => $line->source_id,
                'tax_credit_id' => $line->tax_credit_id,
                'ravvedimento_reference_id' => $line->ravvedimento_reference_id,
                'position' => $line->position,
            ])->values()->all() : [],
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
