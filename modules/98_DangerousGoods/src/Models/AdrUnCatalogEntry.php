<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Entry of the ADR UN catalogue (one per UN number and packing group). Rows without tenant are the global reference; a company can add its own entries.
 *
 * @property string $catalog_key
 * @property string $un_number
 * @property string $proper_shipping_name_it
 * @property string $proper_shipping_name_de
 * @property string $proper_shipping_name_fr
 * @property string $proper_shipping_name_en
 * @property string $hazard_class
 * @property string|null $classification_code
 * @property string|null $packing_group
 * @property list<string> $labels
 * @property string|null $tunnel_restriction_code
 * @property int $transport_category
 * @property string $quantity_basis
 * @property string|null $lq_max_quantity
 * @property string|null $lq_unit
 * @property string|null $eq_code
 * @property list<string>|null $special_provisions
 * @property bool $environmental_hazard
 * @property bool $requires_technical_name
 */
final class AdrUnCatalogEntry extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'adr_un_catalog';

    protected function casts(): array
    {
        return [
            'labels' => 'array',
            'special_provisions' => 'array',
            'transport_category' => 'integer',
            'lq_max_quantity' => 'decimal:3',
            'environmental_hazard' => 'boolean',
            'requires_technical_name' => 'boolean',
        ];
    }

    public function properShippingName(string $language): string
    {
        return (string) ($this->getAttribute('proper_shipping_name_'.$language) ?: $this->proper_shipping_name_en);
    }

    /**
     * @return array<string, string>
     */
    public function properShippingNames(): array
    {
        return [
            'it' => $this->proper_shipping_name_it,
            'de' => $this->proper_shipping_name_de,
            'fr' => $this->proper_shipping_name_fr,
            'en' => $this->proper_shipping_name_en,
        ];
    }
}
