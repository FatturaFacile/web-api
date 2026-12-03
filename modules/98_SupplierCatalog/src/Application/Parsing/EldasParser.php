<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Generator;

/**
 * Swiss ELDAS electrotechnical price lists. The XML profile (BMEcat-CH with Swiss GTIN, ETIM, "Rabattgruppe", "Preiseinheit" 1/100/1000,
 * "Lieferfrist" and CHF prices) is read by the BMEcat pull parser, which honours the ELDAS user defined extensions; the flat profile (CSV or
 * spreadsheet with the German ELDAS headers) is read by the column mapped parser. The import defaults the currency of an ELDAS list to CHF.
 */
final class EldasParser implements CatalogParser
{
    public function parse(string $path, ParseContext $context): Generator
    {
        $parser = $this->isXml($path) ? new BmeCatParser : new CsvExcelParser;

        yield from $parser->parse($path, $context);
    }

    private function isXml(string $path): bool
    {
        $handle = @fopen($path, 'rb');

        if ($handle === false) {
            return false;
        }

        $head = ltrim((string) fread($handle, 512), "\xEF\xBB\xBF \t\r\n");
        fclose($handle);

        return str_starts_with($head, '<');
    }
}
