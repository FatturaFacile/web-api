<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;

/**
 * @mixin EbillBillerProfile
 */
final class EbillBillerResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'company_id' => $this->company_id,
            'company_name' => $this->whenLoaded('company', fn () => $this->company?->legal_name),
            'biller_id' => $this->biller_id,
            'biller_name' => $this->biller_name,
            'uid_che' => $this->uid_che,
            'vat_number_che' => $this->vat_number_che,
            'network_partner' => $this->network_partner->value,
            'provider' => $this->provider,
            'api_base_url' => $this->api_base_url,
            'has_certificate' => $this->signing_certificate_pem !== null && $this->signing_certificate_pem !== '',
            'has_private_key' => $this->private_key_pem !== null && $this->private_key_pem !== '',
            'certificate_expires_at' => $this->certificate_expires_at?->toIso8601String(),
            'default_iban' => $this->default_iban,
            'default_qr_iban' => $this->default_qr_iban,
            'standing_approval_enabled' => $this->standing_approval_enabled,
            'fallback_channel' => $this->fallback_channel->value,
            'fallback_delay_hours' => $this->fallback_delay_hours,
            'webhook_path' => $this->webhookPath(),
            'active' => $this->active,
        ];
    }
}
