<?php

declare(strict_types=1);

namespace App\Http\Resources;

use App\Http\Resources\Concerns\ExposesItalianFiscalFields;
use App\Models\Invoice;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CustomFields\Application\Services\CustomFieldPresenter;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;

/**
 * @mixin Invoice
 */
class InvoiceResource extends JsonResource
{
    use ExposesItalianFiscalFields;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            ...app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource),
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'contact_id' => $this->contact_id,
            'contact' => $this->whenLoaded('contact', fn () => [
                'id' => $this->contact->id,
                'name' => $this->contact->company_name ?: ($this->contact->first_name.' '.$this->contact->last_name),
                'country' => $this->contact->country,
                'vat_number' => $this->contact->vat_number,
                'fiscal_code' => $this->contact->fiscal_code,
                'uid_number' => $this->contact->uid_number,
                'sdi_code' => $this->contact->sdi_code,
                'pec' => $this->contact->pec,
            ]),
            'invoice_type' => $this->invoice_type,
            'invoice_number' => $this->invoice_number,
            'date' => $this->date->toDateString(),
            'due_date' => $this->due_date?->toDateString(),
            'currency' => $this->currency,
            'exchange_rate' => (float) $this->exchange_rate,
            'exchange_rate_source' => $this->exchange_rate_source,
            'exchange_rate_date' => ($this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null),
            'payment_term_id' => $this->payment_term_id,
            'total_net' => (float) $this->total_net,
            'total_tax' => (float) $this->total_tax,
            'total_gross' => (float) $this->total_gross,
            'rounding_amount' => (float) $this->rounding_amount,
            'status' => $this->status,
            'locale' => $this->locale,
            'payment_status' => $this->payment_status,
            'ebill_status' => $this->ebill_status,
            'ebill_transmission_id' => $this->ebill_transmission_id,
            'ebill_last_event_at' => $this->ebill_last_event_at?->toISOString(),
            'total_paid' => (float) $this->total_paid,
            'proforma_id' => $this->proforma_id,
            'sales_order_id' => $this->sales_order_id,
            'delivery_note_id' => $this->delivery_note_id,
            'is_deposit' => (bool) $this->is_deposit,
            'jurisdiction' => $this->jurisdiction,
            'split_payment' => (bool) $this->split_payment,
            'pa_cig' => $this->pa_cig,
            'pa_cup' => $this->pa_cup,
            'pa_cig_exemption_reason' => $this->pa_cig_exemption_reason,
            'pa_split_payment_exemption' => $this->pa_split_payment_exemption,
            'pa_reference_block' => $this->pa_reference_block,
            'pa_reference_id' => $this->pa_reference_id,
            'pa_reference_date' => $this->pa_reference_date?->toDateString(),
            'nso_order_id' => $this->nso_order_id,
            'reverse_charge' => (bool) $this->reverse_charge,
            'notes' => $this->notes,
            'free_trade_agreement_id' => $this->free_trade_agreement_id,
            'origin_declaration_text' => $this->origin_declaration_text,
            'duty_exemption_eligible' => (bool) $this->duty_exemption_eligible,
            'incoterm' => $this->incoterm,
            'incoterm_place' => $this->incoterm_place,
            'freight_amount' => $this->freight_amount,
            'insurance_amount' => $this->insurance_amount,
            'items' => InvoiceItemResource::collection($this->whenLoaded('items')),
            'sdi_metadata' => $this->whenLoaded('sdiMetadata', fn () => [
                'transmission_format' => $this->sdiMetadata->transmission_format,
                'sdi_identifier' => $this->sdiMetadata->sdi_identifier,
                'sdi_status' => $this->sdiMetadata->sdi_status,
                'file_name' => $this->sdiMetadata->file_name,
                'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(),
                'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String(),
            ]),
            'qr_bill_data' => $this->whenLoaded('qrBillData', fn () => [
                'qr_iban' => $this->qrBillData->qr_iban,
                'scor_reference' => $this->qrBillData->scor_reference,
                'creditor_info' => $this->qrBillData->creditor_info,
                'debtor_info' => $this->qrBillData->debtor_info,
            ]),
            ...$this->italianFiscalFields(),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
