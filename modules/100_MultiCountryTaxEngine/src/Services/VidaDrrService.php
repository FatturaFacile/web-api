<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Services;

use Illuminate\Support\Carbon;
use Modules\MultiCountryTaxEngine\Models\VidaDrrSubmission;

final class VidaDrrService
{
    /**
     * Generates and records a ViDA Digital Reporting Requirements (DRR) payload.
     *
     * @param  array<string, mixed>  $input
     * @param  array<string, mixed>  $taxResolution
     */
    public function createSubmission(array $input, array $taxResolution, ?string $en16931XmlHash = null): VidaDrrSubmission
    {
        $payload = [
            'schema_version' => 'ViDA-DRR-2028-1.0',
            'reporting_timestamp' => Carbon::now()->toIso8601String(),
            'invoice_number' => $input['invoice_number'],
            'supply_date' => $taxResolution['supply_date'],
            'seller_country' => $input['seller_country'],
            'buyer_country' => $input['buyer_country'],
            'buyer_vat_number' => $input['buyer_vat_number'] ?? null,
            'regime' => $taxResolution['regime'],
            'uncl5305_category_code' => $taxResolution['uncl5305_category_code'],
            'vatex_code' => $taxResolution['vatex_code'] ?? null,
            'taxable_amount' => $taxResolution['net_amount'],
            'tax_amount' => $taxResolution['tax_amount'],
            'currency_code' => $input['currency_code'] ?? 'EUR',
        ];

        return VidaDrrSubmission::create([
            'tenant_id' => $input['tenant_id'],
            'invoice_id' => $input['invoice_id'] ?? null,
            'invoice_number' => $input['invoice_number'],
            'supply_date' => $taxResolution['supply_date'],
            'seller_country' => $input['seller_country'],
            'buyer_country' => $input['buyer_country'],
            'buyer_vat_number' => $input['buyer_vat_number'] ?? null,
            'regime' => $taxResolution['regime'],
            'taxable_amount' => $taxResolution['net_amount'],
            'tax_amount' => $taxResolution['tax_amount'],
            'currency_code' => $input['currency_code'] ?? 'EUR',
            'uncl5305_category_code' => $taxResolution['uncl5305_category_code'],
            'status' => 'SUBMITTED',
            'drr_payload' => $payload,
            'en16931_xml_hash' => $en16931XmlHash,
            'submitted_at' => Carbon::now(),
        ]);
    }
}
