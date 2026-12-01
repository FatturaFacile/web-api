<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Models\Product;
use Modules\DangerousGoods\Application\Exceptions\DangerousGoodsException;
use Modules\DangerousGoods\Domain\Services\UfiCode;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;
use Modules\DangerousGoods\Models\ProductDangerousProfile;

/**
 * Dangerous goods, CLP / GHS / REACH and OPChim profile of a product: one profile per product, created on the first save.
 */
final class ProductProfileService
{
    private const array FIELDS = [
        'is_dangerous_good', 'adr_un_catalog_id', 'custom_technical_name_it', 'custom_technical_name_de', 'custom_technical_name_fr', 'custom_technical_name_en',
        'net_explosive_mass_kg', 'density_kg_l', 'content_per_unit', 'content_unit', 'is_limited_quantity', 'is_excepted_quantity', 'ghs_pictograms', 'signal_word',
        'hazard_statements', 'precautionary_statements', 'ufi_code', 'swiss_rpc_szid', 'cas_numbers', 'ec_numbers', 'storage_class_trgs510', 'suva_vkf_notes',
    ];

    public function __construct(private readonly UfiCode $ufi) {}

    public function find(string $productId): ?ProductDangerousProfile
    {
        $this->product($productId);

        return ProductDangerousProfile::query()->where('product_id', $productId)->with('catalogEntry')->first();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function save(string $productId, array $data, ?string $userId): ProductDangerousProfile
    {
        $this->product($productId);
        $values = array_intersect_key($data, array_flip(self::FIELDS));

        if (array_key_exists('ufi_code', $values)) {
            $values['ufi_code'] = $this->ufi->normalize($values['ufi_code'] === null ? null : (string) $values['ufi_code']);
        }

        $profile = ProductDangerousProfile::query()->where('product_id', $productId)->first();
        $dangerous = (bool) ($values['is_dangerous_good'] ?? $profile?->is_dangerous_good ?? false);
        $entryId = $values['adr_un_catalog_id'] ?? $profile?->adr_un_catalog_id;
        $limited = (bool) ($values['is_limited_quantity'] ?? $profile?->is_limited_quantity ?? false);

        if ($dangerous && $entryId === null) {
            throw DangerousGoodsException::because('UN_ENTRY_REQUIRED');
        }

        if ($entryId !== null) {
            $entry = AdrUnCatalogEntry::query()->find($entryId) ?? throw DangerousGoodsException::because('CATALOG_ENTRY_NOT_FOUND', [], 404);

            if ($limited && $entry->lq_max_quantity === null) {
                throw DangerousGoodsException::because('LIMITED_QUANTITY_NOT_ALLOWED', ['un_number' => $entry->un_number]);
            }
        }

        if ($profile === null) {
            $profile = ProductDangerousProfile::query()->create($values + ['product_id' => $productId, 'created_by' => $userId]);
        } else {
            $profile->update($values);
        }

        return $profile->fresh(['catalogEntry']);
    }

    private function product(string $productId): Product
    {
        return Product::query()->find($productId) ?? throw DangerousGoodsException::because('PRODUCT_NOT_FOUND', [], 404);
    }
}
