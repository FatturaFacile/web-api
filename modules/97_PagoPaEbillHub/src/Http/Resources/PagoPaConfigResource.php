<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * @mixin PagoPaIntermediaryConfig
 */
final class PagoPaConfigResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'company_id' => $this->company_id,
            'creditor_fiscal_code' => $this->creditor_fiscal_code,
            'creditor_name' => $this->creditor_name,
            'station_id' => $this->station_id,
            'intermediary_id' => $this->intermediary_id,
            'application_code' => $this->application_code,
            'aux_digit' => $this->aux_digit->value,
            'segregation_code' => $this->segregation_code,
            'cbill_code' => $this->cbill_code,
            'transport' => $this->transport->value,
            'provider' => $this->provider->value,
            'gpd_base_url' => $this->gpd_base_url,
            'aca_base_url' => $this->aca_base_url,
            'fdr_base_url' => $this->fdr_base_url,
            'has_credentials' => $this->api_key !== null && $this->api_key !== '',
            'app_io_service_id' => $this->app_io_service_id,
            'has_app_io_key' => $this->app_io_api_key !== null && $this->app_io_api_key !== '',
            'default_iban' => $this->default_iban,
            'secondary_iban' => $this->secondary_iban,
            'split_rules' => $this->split_rules ?? [],
            'webhook_path' => $this->webhookPath(),
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
