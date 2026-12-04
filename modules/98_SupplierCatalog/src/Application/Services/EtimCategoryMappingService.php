<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use App\Models\Product;
use Modules\SupplierCatalog\Models\EtimCategoryMapping;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;

/**
 * ETIM class to internal product category: the category an article is filed under when it is promoted to a product, and the
 * re-application of the mappings to the products that were promoted before the mapping existed.
 */
final class EtimCategoryMappingService
{
    /**
     * The product category of an ETIM class (the class code is compared without case), or null when no active mapping exists.
     */
    public function categoryFor(?string $etimClassCode): ?string
    {
        if ($etimClassCode === null || trim($etimClassCode) === '') {
            return null;
        }

        $category = EtimCategoryMapping::query()
            ->where('is_active', true)
            ->whereRaw('UPPER(etim_class_code) = ?', [mb_strtoupper(trim($etimClassCode))])
            ->value('product_category_id');

        return $category === null ? null : (string) $category;
    }

    /**
     * Files the promoted products that have no category yet under the category of the ETIM class of their catalogue article.
     *
     * @return int the number of products that received a category
     */
    public function applyToPromotedProducts(): int
    {
        $updated = 0;

        ExternalCatalogItem::query()
            ->whereNotNull('promoted_product_id')
            ->whereNotNull('etim_class_code')
            ->select(['id', 'promoted_product_id', 'etim_class_code'])
            ->orderBy('id')
            ->chunk(200, function ($items) use (&$updated): void {
                foreach ($items as $item) {
                    $category = $this->categoryFor($item->etim_class_code);

                    if ($category === null) {
                        continue;
                    }

                    $updated += Product::query()->whereKey($item->promoted_product_id)->whereNull('category_id')->update(['category_id' => $category]);
                }
            });

        return $updated;
    }
}
