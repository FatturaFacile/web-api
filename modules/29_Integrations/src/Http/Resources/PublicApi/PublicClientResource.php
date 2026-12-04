<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Resources\PublicApi;

use App\Models\Contact;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * @mixin Contact
 */
final class PublicClientResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'type' => $this->type,
            'name' => $this->company_name ?: trim($this->first_name.' '.$this->last_name),
            'vat_number' => $this->vat_number,
            'fiscal_code' => $this->fiscal_code,
            'email' => $this->email,
            'phone' => $this->phone,
            'country' => $this->country,
            'sdi_code' => $this->sdi_code,
            'pec' => $this->pec,
            'payment_terms_days' => $this->payment_terms_days,
        ];
    }
}
