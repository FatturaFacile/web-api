<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A company registered at OpenAPI.com for one country (IT / FR / DE / BE): flags, address, stores (IT), bound callbacks and
 * the Annuaire registration (FR). The Fisconline / Entratel password and PIN are write-only and never stored here.
 *
 * @property string $country
 * @property string $fiscal_id
 * @property string|null $remote_id
 * @property string|null $vat_id
 * @property string $name
 * @property string $email
 * @property bool $active
 * @property array<string, bool>|null $flags
 * @property array<string, mixed>|null $address
 * @property list<array<string, mixed>>|null $stores
 * @property list<array<string, mixed>>|null $api_configurations
 * @property string|null $receipts_tax_code
 * @property array<string, mixed>|null $annuaire
 * @property Carbon|null $webhooks_registered_at
 * @property Carbon|null $last_synced_at
 */
final class OaiCompanyConfiguration extends BaseEnterpriseModel
{
    protected $table = 'oai_company_configurations';

    protected function casts(): array
    {
        return [
            'active' => 'boolean',
            'flags' => 'array',
            'address' => 'array',
            'stores' => 'array',
            'api_configurations' => 'array',
            'annuaire' => 'array',
            'webhooks_registered_at' => 'datetime',
            'last_synced_at' => 'datetime',
        ];
    }
}
