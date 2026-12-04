<?php

declare(strict_types=1);

namespace Modules\McpServer\Resources;

use App\Models\Tenant;
use Modules\GeneralLedger\Models\VatTaxSetting;
use Modules\McpServer\Contracts\McpResource;
use Modules\McpServer\Protocol\McpContext;

final class FiscalSettingsResource implements McpResource
{
    public function uri(): string
    {
        return 'fatturafacile://settings/fiscal';
    }

    public function name(): string
    {
        return 'Fiscal settings';
    }

    public function description(): string
    {
        return 'Company identity (legal name, VAT number, fiscal code, country, currency) and VAT regime and settlement periodicity.';
    }

    public function read(McpContext $context): array
    {
        $tenant = Tenant::query()->find($context->tenantId);
        $vat = VatTaxSetting::query()->first();

        return [
            'company' => [
                'legal_name' => $tenant?->legal_name,
                'vat_number' => $tenant?->vat_number,
                'fiscal_code' => $tenant?->fiscal_code,
                'country' => $tenant?->country,
                'default_currency' => $tenant?->default_currency,
            ],
            'vat' => $vat === null ? null : [
                'regime' => $vat->regime,
                'periodicity' => $vat->periodicity,
                'mwst_basis' => $vat->mwst_basis,
                'carry_over_below_minimum' => (bool) $vat->carry_over_below_minimum,
            ],
        ];
    }
}
