<?php

declare(strict_types=1);

use Modules\SupplierCatalog\Application\Parsing\CsvExcelParser;
use Modules\SupplierCatalog\Application\Parsing\EldasParser;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;

require_once __DIR__.'/SupplierCatalogSupport.php';

afterEach(fn () => supcatCleanUp());

/**
 * An ELDAS (BMEcat-CH) catalogue: Swiss GTIN, ETIM class, CHF prices, price unit 100 and the user defined extensions of the
 * Swiss electrotechnical trade (discount group, price unit, delivery time, merchandise group).
 */
function supcatEldasXml(): string
{
    return <<<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<BMECAT version="2005" xmlns="http://www.bmecat.org/bmecat/2005">
  <HEADER><CATALOG><CURRENCY>CHF</CURRENCY></CATALOG></HEADER>
  <T_NEW_CATALOG>
    <PRODUCT mode="new">
      <SUPPLIER_PID type="supplier_specific">EL-1001</SUPPLIER_PID>
      <PRODUCT_DETAILS>
        <DESCRIPTION_SHORT>Installationsschalter 1-polig</DESCRIPTION_SHORT>
        <INTERNATIONAL_PID type="gtin">7612345000015</INTERNATIONAL_PID>
        <MANUFACTURER_PID>S-1P</MANUFACTURER_PID>
        <MANUFACTURER_NAME>Feller</MANUFACTURER_NAME>
      </PRODUCT_DETAILS>
      <PRODUCT_FEATURES>
        <REFERENCE_FEATURE_SYSTEM_NAME>ETIM-7.0</REFERENCE_FEATURE_SYSTEM_NAME>
        <REFERENCE_FEATURE_GROUP_ID>EC000042</REFERENCE_FEATURE_GROUP_ID>
      </PRODUCT_FEATURES>
      <PRODUCT_PRICE_DETAILS>
        <PRODUCT_PRICE price_type="net_list">
          <PRICE_AMOUNT>1250.00</PRICE_AMOUNT>
          <PRICE_CURRENCY>CHF</PRICE_CURRENCY>
          <TAX>0.081</TAX>
        </PRODUCT_PRICE>
      </PRODUCT_PRICE_DETAILS>
      <USER_DEFINED_EXTENSIONS>
        <UDX.ELDAS.RABATTGRUPPE>RG-17</UDX.ELDAS.RABATTGRUPPE>
        <UDX.ELDAS.PREISEINHEIT>100</UDX.ELDAS.PREISEINHEIT>
        <UDX.ELDAS.LIEFERFRIST>5</UDX.ELDAS.LIEFERFRIST>
        <UDX.ELDAS.WARENGRUPPE>0420</UDX.ELDAS.WARENGRUPPE>
      </USER_DEFINED_EXTENSIONS>
    </PRODUCT>
  </T_NEW_CATALOG>
</BMECAT>
XML;
}

it('reads an ELDAS XML price list with its user defined extensions through the BMEcat pull parser', function (): void {
    $parsed = supcatParse(new EldasParser, supcatFile(supcatEldasXml(), 'xml'), ImportFormat::ELDAS, 'UTF-8', [], [], 'CHF');
    $fields = $parsed['records']['EL-1001']->fields;

    expect($parsed['records'])->toHaveCount(1)
        ->and($parsed['context']->errorCount)->toBe(0)
        ->and($fields['ean_gtin'])->toBe('7612345000015')
        ->and($fields['manufacturer_name'])->toBe('Feller')
        ->and($fields['etim_class_code'])->toBe('EC000042')
        ->and($fields['etim_version'])->toBe('7.0')
        ->and($fields['list_price'])->toBe(1250.0)
        ->and($fields['vat_rate'])->toBe(8.1)
        ->and($fields['discount_family_code'])->toBe('RG-17')
        ->and($fields['price_unit_multiplier'])->toBe(100)
        ->and($fields['lead_time_days'])->toBe(5)
        ->and($fields['merchandise_group_code'])->toBe('0420');
});

it('reads the flat ELDAS profile with the German headers through the column mapped parser', function (): void {
    $content = "Artikelnummer;Bezeichnung;EAN;Preis;Preiseinheit;Rabattgruppe;Lieferfrist;Waehrung\n"
        ."EL-2001;Steckdose T13;7612345000022;3450,00;100;RG-17;3;CHF\n"
        ."EL-2002;Kabel 3x1.5;7612345000039;980,00;1000;RG-30;7;CHF\n";
    $parsed = supcatParse(new EldasParser, supcatFile($content, 'csv'), ImportFormat::ELDAS, 'UTF-8', [], [], 'CHF');

    expect($parsed['records'])->toHaveCount(2)
        ->and($parsed['records']['EL-2001']->fields['list_price'])->toBe(3450.0)
        ->and($parsed['records']['EL-2001']->fields['price_unit_multiplier'])->toBe(100)
        ->and($parsed['records']['EL-2001']->fields['discount_family_code'])->toBe('RG-17')
        ->and($parsed['records']['EL-2002']->fields['price_unit_multiplier'])->toBe(1000)
        ->and($parsed['records']['EL-2002']->fields['lead_time_days'])->toBe(7)
        ->and($parsed['records']['EL-2002']->fields['currency'])->toBe('CHF');
});

/**
 * Writes a spreadsheet fixture: the first row is the header, the next ones the data rows.
 *
 * @param  list<list<string|float|int>>  $rows
 * @param  list<list<string|float|int>>  $secondSheet
 */
function supcatXlsx(array $rows, array $secondSheet = []): string
{
    $path = sys_get_temp_dir().DIRECTORY_SEPARATOR.'supcat-'.bin2hex(random_bytes(6)).'.xlsx';
    $GLOBALS['supcat_temp_files'][] = $path;

    $writer = new Writer;
    $writer->openToFile($path);

    foreach ($rows as $row) {
        $writer->addRow(Row::fromValues($row));
    }

    if ($secondSheet !== []) {
        $writer->addNewSheetAndMakeItCurrent();

        foreach ($secondSheet as $row) {
            $writer->addRow(Row::fromValues($row));
        }
    }

    $writer->close();

    return $path;
}

it('reads an XLSX price list row by row with the header aliases and numeric cells', function (): void {
    $path = supcatXlsx([
        ['Codice articolo', 'Descrizione', 'EAN', 'Prezzo listino', 'Sconto 1', 'UM'],
        ['X-1', 'Martello', '4006381333931', 12.5, 10, 'PZ'],
        ['X-2', 'Pinza', '', 8, '', 'PZ'],
        ['X-3', 'Senza prezzo', '', '', '', 'PZ'],
    ]);
    $parsed = supcatParse(new CsvExcelParser, $path, ImportFormat::CSV_CUSTOM);

    expect($parsed['records'])->toHaveCount(2)
        ->and($parsed['records']['X-1']->fields['short_description'])->toBe('Martello')
        ->and($parsed['records']['X-1']->fields['ean_gtin'])->toBe('4006381333931')
        ->and($parsed['records']['X-1']->fields['list_price'])->toBe(12.5)
        ->and($parsed['records']['X-1']->fields['discount_1'])->toBe(10.0)
        ->and($parsed['records']['X-2']->fields['list_price'])->toBe(8.0)
        ->and($parsed['context']->errors)->toBe([['line' => 4, 'message' => 'invalid_price']]);
});

it('reads the sheet chosen in the upload options and skips empty rows', function (): void {
    $path = supcatXlsx(
        [['Codice', 'Prezzo'], ['FIRST-1', 1.5]],
        [['Codice', 'Prezzo'], ['SECOND-1', 2.5], ['', ''], ['SECOND-2', 3.5]],
    );
    $parsed = supcatParse(new CsvExcelParser, $path, ImportFormat::CSV_CUSTOM, 'UTF-8', ['sheet' => 2]);

    expect(array_keys($parsed['records']))->toBe(['SECOND-1', 'SECOND-2'])
        ->and($parsed['records']['SECOND-2']->fields['list_price'])->toBe(3.5);
});

it('reads an ELDAS spreadsheet through the ELDAS entry point', function (): void {
    $path = supcatXlsx([
        ['Artikelnummer', 'Bezeichnung', 'Preis', 'Preiseinheit', 'Rabattgruppe'],
        ['EL-3001', 'Sicherung 16A', 4200, 100, 'RG-40'],
    ]);
    $parsed = supcatParse(new EldasParser, $path, ImportFormat::ELDAS, 'UTF-8', [], [], 'CHF');

    expect($parsed['records']['EL-3001']->fields['list_price'])->toBe(4200.0)
        ->and($parsed['records']['EL-3001']->fields['price_unit_multiplier'])->toBe(100)
        ->and($parsed['records']['EL-3001']->fields['discount_family_code'])->toBe('RG-40')
        ->and($parsed['records']['EL-3001']->fields['currency'])->toBe('CHF');
});
