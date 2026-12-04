<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Generator;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;

/**
 * Streaming reader of one supplier price list format. The generator yields one article at a time and never holds the file in memory.
 */
interface CatalogParser
{
    /**
     * @return Generator<int, CatalogRecord>
     */
    public function parse(string $path, ParseContext $context): Generator;
}
