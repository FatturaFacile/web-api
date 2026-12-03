<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Values;

/**
 * One article emitted by a parser. `fields` holds only the columns of external_catalog_items the source actually carried (null never wipes
 * a stored value); a `partial` record (DATANORM text, price or media record, BMEcat price update) only completes an article that already exists.
 */
final readonly class CatalogRecord
{
    /**
     * @param  array<string, mixed>  $fields
     */
    public function __construct(
        public string $supplierSku,
        public array $fields,
        public bool $partial = false,
        public int $sourceLine = 0,
    ) {}
}
