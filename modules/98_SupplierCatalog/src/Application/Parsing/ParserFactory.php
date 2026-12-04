<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;

/**
 * Strategy factory: the parser of a resolved format. `auto` is resolved by the FormatDetector before this point.
 */
final class ParserFactory
{
    public function make(ImportFormat $format): CatalogParser
    {
        return match ($format) {
            ImportFormat::METEL => new MetelParser,
            ImportFormat::BMECAT_12, ImportFormat::BMECAT_2005 => new BmeCatParser,
            ImportFormat::ELDAS => new EldasParser,
            ImportFormat::DATANORM_4 => new DatanormParser(4),
            ImportFormat::DATANORM_5 => new DatanormParser(5),
            ImportFormat::CSV_CUSTOM => new CsvExcelParser,
            ImportFormat::AUTO, ImportFormat::METEL_DISCOUNT => throw SupplierCatalogException::because('format_not_resolved'),
        };
    }

    public function discountParser(): MetelDiscountParser
    {
        return new MetelDiscountParser;
    }
}
