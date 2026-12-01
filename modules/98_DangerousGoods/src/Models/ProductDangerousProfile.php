<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\DangerousGoods\Domain\Enums\SignalWord;

/**
 * Dangerous goods, CLP / GHS / REACH and Swiss OPChim data of a product (one profile per product).
 *
 * @property string $product_id
 * @property bool $is_dangerous_good
 * @property string|null $adr_un_catalog_id
 * @property string|null $net_explosive_mass_kg
 * @property string|null $density_kg_l
 * @property string|null $content_per_unit
 * @property string|null $content_unit
 * @property bool $is_limited_quantity
 * @property bool $is_excepted_quantity
 * @property list<string>|null $ghs_pictograms
 * @property SignalWord $signal_word
 * @property list<string>|null $hazard_statements
 * @property list<string>|null $precautionary_statements
 * @property string|null $ufi_code
 * @property string|null $swiss_rpc_szid
 * @property list<string>|null $cas_numbers
 * @property list<string>|null $ec_numbers
 * @property string|null $storage_class_trgs510
 * @property string|null $suva_vkf_notes
 */
final class ProductDangerousProfile extends BaseEnterpriseModel
{
    protected $table = 'product_dangerous_profiles';

    protected function casts(): array
    {
        return [
            'is_dangerous_good' => 'boolean',
            'is_limited_quantity' => 'boolean',
            'is_excepted_quantity' => 'boolean',
            'net_explosive_mass_kg' => 'decimal:4',
            'density_kg_l' => 'decimal:4',
            'content_per_unit' => 'decimal:4',
            'ghs_pictograms' => 'array',
            'signal_word' => SignalWord::class,
            'hazard_statements' => 'array',
            'precautionary_statements' => 'array',
            'cas_numbers' => 'array',
            'ec_numbers' => 'array',
        ];
    }

    /** @return BelongsTo<AdrUnCatalogEntry, $this> */
    public function catalogEntry(): BelongsTo
    {
        return $this->belongsTo(AdrUnCatalogEntry::class, 'adr_un_catalog_id');
    }
}
