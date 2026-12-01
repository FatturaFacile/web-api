<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Resources;

use App\Models\Contact;
use App\Models\Product;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConsignmentStock\Application\Services\ConsignmentDictionary;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;

/**
 * @mixin ConsignmentRegisterEntry
 */
final class RegisterEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $partner = Contact::query()->find($this->partner_id);
        $product = Product::query()->find($this->product_id);

        return [
            'id' => $this->id,
            'entry_number' => $this->entry_number,
            'entry_date' => $this->entry_date->toDateString(),
            'movement_type' => $this->movement_type->value,
            'direction' => $this->direction->value,
            'partner_id' => $this->partner_id,
            'partner_name' => $partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name.' '.(string) $partner->last_name) : null),
            'partner_vat_number' => $this->partner_vat_number,
            'partner_country' => $this->partner_country,
            'ddt_number' => $this->ddt_number,
            'ddt_date' => $this->ddt_date?->toDateString(),
            'product_id' => $this->product_id,
            'product_name' => $product?->name,
            'sku' => $product?->sku,
            'batch_or_serial_number' => $this->batch_or_serial_number,
            'quantity_loaded' => $this->quantity_loaded,
            'quantity_unloaded' => $this->quantity_unloaded,
            'quantity_returned' => $this->quantity_returned,
            'invoice_reference' => $this->invoice_reference,
            'intrastat_section' => $this->intrastat_section?->value,
            'fiscal_note' => $this->fiscal_note === null ? null : app(ConsignmentDictionary::class)->text($request->user()?->locale ?? app()->getLocale(), 'CONSIGNMENT.LEGAL.'.$this->fiscal_note),
        ];
    }
}
