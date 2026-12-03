<?php

declare(strict_types=1);

use Modules\SupplierCatalog\Application\Parsing\CatalogParser;
use Modules\SupplierCatalog\Application\Parsing\ParseContext;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;

/**
 * Helpers of the supplier catalogue tests (Mod 205): temporary price list files and the parser runner.
 */
function supcatFile(string $content, string $extension = 'txt'): string
{
    $path = sys_get_temp_dir().DIRECTORY_SEPARATOR.'supcat-'.bin2hex(random_bytes(6)).'.'.$extension;
    file_put_contents($path, $content);

    $GLOBALS['supcat_temp_files'][] = $path;

    return $path;
}

function supcatCleanUp(): void
{
    foreach ($GLOBALS['supcat_temp_files'] ?? [] as $path) {
        if (is_file($path)) {
            unlink($path);
        }
    }

    $GLOBALS['supcat_temp_files'] = [];
}

/**
 * Every record a parser reads from a file, keyed by supplier SKU (the last record of a SKU wins), and the context with the row errors.
 *
 * @param  array<string, mixed>  $options
 * @param  array<string, mixed>  $mapping
 * @return array{records: array<string, CatalogRecord>, context: ParseContext}
 */
function supcatParse(CatalogParser $parser, string $path, ImportFormat $format, string $charset = 'UTF-8', array $options = [], array $mapping = [], string $currency = 'EUR'): array
{
    $context = new ParseContext($format, $charset, $currency, $mapping, $options);
    $records = [];

    foreach ($parser->parse($path, $context) as $record) {
        $records[$record->supplierSku] = $record;
    }

    return ['records' => $records, 'context' => $context];
}

/**
 * A BMEcat 2005 catalogue with two products, one ETIM classified, written for the parser tests.
 */
function supcatBmecat2005(): string
{
    return <<<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<BMECAT version="2005" xmlns="http://www.bmecat.org/bmecat/2005">
  <HEADER><CATALOG><CURRENCY>CHF</CURRENCY></CATALOG></HEADER>
  <T_NEW_CATALOG>
    <PRODUCT mode="new">
      <SUPPLIER_PID type="supplier_specific">A-100</SUPPLIER_PID>
      <PRODUCT_DETAILS>
        <DESCRIPTION_SHORT>LED panel 600x600</DESCRIPTION_SHORT>
        <DESCRIPTION_LONG>Recessed LED panel, 40 W</DESCRIPTION_LONG>
        <INTERNATIONAL_PID type="ean">4006381333931</INTERNATIONAL_PID>
        <MANUFACTURER_PID>LP-600/40</MANUFACTURER_PID>
        <MANUFACTURER_NAME>Lumina</MANUFACTURER_NAME>
        <DELIVERY_TIME>3</DELIVERY_TIME>
      </PRODUCT_DETAILS>
      <PRODUCT_FEATURES>
        <REFERENCE_FEATURE_SYSTEM_NAME>ETIM-8.0</REFERENCE_FEATURE_SYSTEM_NAME>
        <REFERENCE_FEATURE_GROUP_ID>EC001744</REFERENCE_FEATURE_GROUP_ID>
        <FEATURE><FNAME>EF000041</FNAME><FVALUE>40</FVALUE><FUNIT>W</FUNIT></FEATURE>
        <FEATURE><FNAME>EF000042</FNAME><FVALUE>white</FVALUE><FVALUE>grey</FVALUE></FEATURE>
      </PRODUCT_FEATURES>
      <PRODUCT_ORDER_DETAILS>
        <ORDER_UNIT>C62</ORDER_UNIT>
        <QUANTITY_MIN>4</QUANTITY_MIN>
        <QUANTITY_INTERVAL>2</QUANTITY_INTERVAL>
        <PRICE_QUANTITY>100</PRICE_QUANTITY>
      </PRODUCT_ORDER_DETAILS>
      <PRODUCT_PRICE_DETAILS>
        <PRODUCT_PRICE price_type="net_list">
          <PRICE_AMOUNT>5000</PRICE_AMOUNT>
          <PRICE_CURRENCY>CHF</PRICE_CURRENCY>
          <TAX>0.081</TAX>
        </PRODUCT_PRICE>
      </PRODUCT_PRICE_DETAILS>
      <MIME_INFO>
        <MIME><MIME_TYPE>image/jpeg</MIME_TYPE><MIME_SOURCE>https://cdn.example.test/lp600.jpg</MIME_SOURCE><MIME_PURPOSE>normal</MIME_PURPOSE></MIME>
        <MIME><MIME_TYPE>application/pdf</MIME_TYPE><MIME_SOURCE>https://cdn.example.test/lp600.pdf</MIME_SOURCE><MIME_PURPOSE>data_sheet</MIME_PURPOSE></MIME>
      </MIME_INFO>
    </PRODUCT>
    <PRODUCT mode="new">
      <SUPPLIER_PID>A-200</SUPPLIER_PID>
      <PRODUCT_DETAILS><DESCRIPTION_SHORT>Cable 3x1.5</DESCRIPTION_SHORT></PRODUCT_DETAILS>
      <PRODUCT_PRICE_DETAILS>
        <PRODUCT_PRICE price_type="net_customer"><PRICE_AMOUNT>1.25</PRICE_AMOUNT></PRODUCT_PRICE>
      </PRODUCT_PRICE_DETAILS>
    </PRODUCT>
  </T_NEW_CATALOG>
</BMECAT>
XML;
}
