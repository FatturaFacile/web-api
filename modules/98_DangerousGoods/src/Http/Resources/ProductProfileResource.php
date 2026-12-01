<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DangerousGoods\Models\ProductDangerousProfile;

/**
 * @mixin ProductDangerousProfile
 */
final class ProductProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $float = static fn (?string $value): ?float => $value === null ? null : (float) $value;

        return [
            'id' => $this->id,
            'product_id' => $this->product_id,
            'is_dangerous_good' => $this->is_dangerous_good,
            'adr_un_catalog_id' => $this->adr_un_catalog_id,
            'catalog_entry' => $this->relationLoaded('catalogEntry') && $this->catalogEntry !== null ? new UnCatalogEntryResource($this->catalogEntry) : null,
            'custom_technical_name_it' => $this->custom_technical_name_it,
            'custom_technical_name_de' => $this->custom_technical_name_de,
            'custom_technical_name_fr' => $this->custom_technical_name_fr,
            'custom_technical_name_en' => $this->custom_technical_name_en,
            'net_explosive_mass_kg' => $float($this->net_explosive_mass_kg),
            'density_kg_l' => $float($this->density_kg_l),
            'content_per_unit' => $float($this->content_per_unit),
            'content_unit' => $this->content_unit,
            'is_limited_quantity' => $this->is_limited_quantity,
            'is_excepted_quantity' => $this->is_excepted_quantity,
            'ghs_pictograms' => $this->ghs_pictograms ?? [],
            'signal_word' => $this->signal_word->value,
            'hazard_statements' => $this->hazard_statements ?? [],
            'precautionary_statements' => $this->precautionary_statements ?? [],
            'ufi_code' => $this->ufi_code,
            'swiss_rpc_szid' => $this->swiss_rpc_szid,
            'cas_numbers' => $this->cas_numbers ?? [],
            'ec_numbers' => $this->ec_numbers ?? [],
            'storage_class_trgs510' => $this->storage_class_trgs510,
            'suva_vkf_notes' => $this->suva_vkf_notes,
        ];
    }
}
