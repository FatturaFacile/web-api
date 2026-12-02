<?php

declare(strict_types=1);

use Modules\SupplierCatalog\Application\Parsing\BmeCatParser;
use Modules\SupplierCatalog\Application\Parsing\CatalogParser;
use Modules\SupplierCatalog\Application\Parsing\CsvExcelParser;
use Modules\SupplierCatalog\Application\Parsing\DatanormParser;
use Modules\SupplierCatalog\Application\Parsing\FormatDetector;
use Modules\SupplierCatalog\Application\Parsing\LineReader;
use Modules\SupplierCatalog\Application\Parsing\MetelDiscountParser;
use Modules\SupplierCatalog\Application\Parsing\MetelParser;
use Modules\SupplierCatalog\Application\Parsing\ParseContext;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;

require_once __DIR__.'/SupplierCatalogSupport.php';

afterEach(fn () => supcatCleanUp());

/**
 * Every record in file order (a SKU can be emitted more than once: article, long text, price, media).
 *
 * @return list<CatalogRecord>
 */
function supcatRecordList(CatalogParser $parser, string $path, ImportFormat $format, string $charset = 'UTF-8', array $options = []): array
{
    return iterator_to_array($parser->parse($path, new ParseContext($format, $charset, 'EUR', [], $options)), false);
}

function supcatMetelLine(string $brand, string $code, string $ean, string $description, string $unit, string $moq, string $multiplier, string $price, string $family, string $status, string $lead): string
{
    return str_pad($brand, 3).str_pad($code, 20).str_pad($ean, 13).str_pad($description, 40).str_pad($unit, 2).str_pad($moq, 7)
        .str_pad($multiplier, 4).str_pad($price, 12).str_pad($family, 10).str_pad($status, 1).str_pad($lead, 3);
}

it('reads a BMEcat 2005 product with price unit, ETIM classification, media and tax', function (): void {
    $parsed = supcatParse(new BmeCatParser, supcatFile(supcatBmecat2005(), 'xml'), ImportFormat::BMECAT_2005);
    $fields = $parsed['records']['A-100']->fields;

    expect($parsed['records'])->toHaveCount(2)
        ->and($parsed['context']->errorCount)->toBe(0)
        ->and($parsed['context']->currency)->toBe('CHF')
        ->and($fields['ean_gtin'])->toBe('4006381333931')
        ->and($fields['manufacturer_code'])->toBe('LP-600/40')
        ->and($fields['manufacturer_name'])->toBe('Lumina')
        ->and($fields['lead_time_days'])->toBe(3)
        ->and($fields['list_price'])->toBe(5000.0)
        ->and($fields['price_unit_multiplier'])->toBe(100)
        ->and($fields['is_net_price'])->toBeFalse()
        ->and($fields['vat_rate'])->toBe(8.1)
        ->and($fields['moq'])->toBe(4.0)
        ->and($fields['order_multiple'])->toBe(2.0)
        ->and($fields['etim_class_code'])->toBe('EC001744')
        ->and($fields['etim_version'])->toBe('8.0')
        ->and($fields['etim_features']['EF000041'])->toBe(['value' => '40', 'unit' => 'W'])
        ->and($fields['etim_features']['EF000042']['value'])->toBe(['white', 'grey'])
        ->and($fields['image_urls'])->toBe(['https://cdn.example.test/lp600.jpg'])
        ->and($fields['datasheet_urls'])->toBe(['https://cdn.example.test/lp600.pdf']);
});

it('marks the customer net price of BMEcat as a net price that takes no discount', function (): void {
    $record = supcatParse(new BmeCatParser, supcatFile(supcatBmecat2005(), 'xml'), ImportFormat::BMECAT_2005)['records']['A-200'];

    expect($record->fields['list_price'])->toBe(1.25)
        ->and($record->fields['is_net_price'])->toBeTrue()
        ->and($record->fields['currency'])->toBe('CHF')
        ->and($record->partial)->toBeFalse();
});

it('reads BMEcat 1.2 articles, price updates as partial records and deleted articles as discontinued', function (): void {
    $xml = <<<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<BMECAT version="1.2">
  <HEADER><CATALOG><CURRENCY>EUR</CURRENCY></CATALOG></HEADER>
  <T_UPDATE_PRODUCTS>
    <ARTICLE mode="new">
      <SUPPLIER_AID>B-1</SUPPLIER_AID>
      <ARTICLE_DETAILS><DESCRIPTION_SHORT>Socket</DESCRIPTION_SHORT></ARTICLE_DETAILS>
      <ARTICLE_PRICE_DETAILS><ARTICLE_PRICE price_type="net_list"><PRICE_AMOUNT>10,5</PRICE_AMOUNT></ARTICLE_PRICE></ARTICLE_PRICE_DETAILS>
    </ARTICLE>
    <ARTICLE mode="delete"><SUPPLIER_AID>B-2</SUPPLIER_AID></ARTICLE>
    <ARTICLE mode="new"><ARTICLE_DETAILS><DESCRIPTION_SHORT>No identifier</DESCRIPTION_SHORT></ARTICLE_DETAILS></ARTICLE>
  </T_UPDATE_PRODUCTS>
  <T_UPDATE_PRICES>
    <ARTICLE>
      <SUPPLIER_AID>B-3</SUPPLIER_AID>
      <ARTICLE_PRICE_DETAILS><ARTICLE_PRICE price_type="net_list"><PRICE_AMOUNT>7</PRICE_AMOUNT></ARTICLE_PRICE></ARTICLE_PRICE_DETAILS>
    </ARTICLE>
  </T_UPDATE_PRICES>
</BMECAT>
XML;
    $parsed = supcatParse(new BmeCatParser, supcatFile($xml, 'xml'), ImportFormat::BMECAT_12);

    expect($parsed['records']['B-1']->fields['list_price'])->toBe(10.5)
        ->and($parsed['records']['B-1']->partial)->toBeFalse()
        ->and($parsed['records']['B-2']->fields)->toBe(['availability_status' => 'discontinued'])
        ->and($parsed['records']['B-2']->partial)->toBeTrue()
        ->and($parsed['records']['B-3']->partial)->toBeTrue()
        ->and($parsed['records']['B-3']->fields['list_price'])->toBe(7.0)
        ->and($parsed['records'])->toHaveCount(3)
        ->and($parsed['context']->errorCount)->toBe(1)
        ->and($parsed['context']->errors[0]['message'])->toBe('missing_supplier_aid');
});

it('rejects a BMEcat catalogue that is not well formed XML', function (): void {
    supcatParse(new BmeCatParser, supcatFile('<BMECAT><T_NEW_CATALOG><PRODUCT><SUPPLIER_PID>X</SUPPLIER_PID></T_NEW_CATALOG>', 'xml'), ImportFormat::BMECAT_2005);
})->throws(SupplierCatalogException::class);

it('reads a fixed width METEL price list and skips its header record', function (): void {
    $lines = [
        'LISTINO METEL  ABB  2027',
        supcatMetelLine('ABB', 'XY-100', '4006381333931', 'Circuit breaker 1P 16A', 'PZ', '10', '100', '000000012500', 'FAM01', 'N', '005'),
        supcatMetelLine('ABB', 'XY-200', '', 'Old contactor', 'PZ', '1', '1', '000000004990', 'FAM02', 'F', '000'),
    ];
    $parsed = supcatParse(new MetelParser, supcatFile(implode("\r\n", $lines)."\r\n"), ImportFormat::METEL);
    $first = $parsed['records']['ABB-XY-100']->fields;

    expect($parsed['records'])->toHaveCount(2)
        ->and($first['manufacturer_code'])->toBe('XY-100')
        ->and($first['manufacturer_name'])->toBe('ABB')
        ->and($first['ean_gtin'])->toBe('4006381333931')
        ->and($first['short_description'])->toBe('Circuit breaker 1P 16A')
        ->and($first['moq'])->toBe(10.0)
        ->and($first['price_unit_multiplier'])->toBe(100)
        ->and($first['list_price'])->toBe(125.0)
        ->and($first['discount_family_code'])->toBe('FAM01')
        ->and($first['availability_status'])->toBe('new')
        ->and($first['lead_time_days'])->toBe(5)
        ->and($parsed['records']['ABB-XY-200']->fields['availability_status'])->toBe('discontinued')
        ->and($parsed['records']['ABB-XY-200']->fields['list_price'])->toBe(49.9)
        ->and($parsed['context']->errorCount)->toBe(0);
});

it('reads a delimited METEL price list with decimal commas and reports a bad price', function (): void {
    $content = "ABB;XY-300;4006381333931;Cable 3x1.5;MT;1;1;12,50;FAM07;;3\nABB;XY-302;;Cable 5x2.5;MT;1;1;20,00;FAM07;;3\nABB;XY-301;;Broken;MT;1;1;n/a;FAM07;;3\nABB;;;No code;MT;1;1;5,00;FAM07;;3\n";
    $parsed = supcatParse(new MetelParser, supcatFile($content, 'csv'), ImportFormat::METEL);

    expect($parsed['records'])->toHaveCount(2)
        ->and($parsed['records']['ABB-XY-300']->fields['list_price'])->toBe(12.5)
        ->and($parsed['records']['ABB-XY-300']->fields['availability_status'])->toBe('available')
        ->and($parsed['context']->errors)->toBe([['line' => 3, 'message' => 'invalid_price'], ['line' => 4, 'message' => 'missing_product_code']]);
});

it('honours a custom METEL layout and implied price decimals from the upload options', function (): void {
    $line = str_pad('ZZ-9', 8).str_pad('Widget', 10).'0001999';
    $options = ['layout' => [['product_code', 8], ['description', 10], ['list_price', 7]], 'price_decimals' => 3];
    $records = supcatRecordList(new MetelParser, supcatFile("HEADER\n".$line."\n"), ImportFormat::METEL, 'UTF-8', $options);

    expect($records)->toHaveCount(1)
        ->and($records[0]->supplierSku)->toBe('ZZ-9')
        ->and($records[0]->fields['list_price'])->toBe(1.999)
        ->and($records[0]->fields['short_description'])->toBe('Widget');
});

it('reads DATANORM articles, long text, prices, media, groups and deleted articles', function (): void {
    $content = implode("\n", [
        'V;040;EUR;Test list',
        'W;N;G10;Tools',
        'A;N;K-100;1;Hammer;steel 500g;1;2;1250;RG1;G10;1;ST;4006381333931;HAMMER',
        'T;N;K-100;1;First line;',
        'T;N;K-100;2;Second line;',
        'P;N;K-100;0;2;1100;RG2;010327',
        'Z;N;K-100;1;https://cdn.example.test/hammer.jpg',
        'Z;N;K-100;2;https://cdn.example.test/hammer.pdf',
        'A;L;K-200;1;Gone;;1;0;100;;;1;ST;;',
    ])."\n";
    $context = new ParseContext(ImportFormat::DATANORM_4);
    $records = iterator_to_array((new DatanormParser(4))->parse(supcatFile($content), $context), false);
    $by = static fn (bool $partial, string $sku, ?string $field = null): ?CatalogRecord => collect($records)->first(
        static fn (CatalogRecord $r): bool => $r->supplierSku === $sku && $r->partial === $partial && ($field === null || array_key_exists($field, $r->fields)),
    );

    $article = $by(false, 'K-100');

    expect($context->currency)->toBe('EUR')
        ->and($article->fields['short_description'])->toBe('Hammer steel 500g')
        ->and($article->fields['list_price'])->toBe(12.5)
        ->and($article->fields['is_net_price'])->toBeTrue()
        ->and($article->fields['price_unit_multiplier'])->toBe(100)
        ->and($article->fields['discount_family_code'])->toBe('RG1')
        ->and($article->fields['merchandise_group_code'])->toBe('G10')
        ->and($article->fields['ean_gtin'])->toBe('4006381333931')
        ->and($by(true, 'K-100', 'long_description')->fields['long_description'])->toBe("First line\nSecond line")
        ->and($by(true, 'K-100', 'list_price')->fields['list_price'])->toBe(11.0)
        ->and($by(true, 'K-100', 'list_price')->fields['is_net_price'])->toBeFalse()
        ->and($by(true, 'K-100', 'image_urls')->fields['image_urls'])->toBe(['https://cdn.example.test/hammer.jpg'])
        ->and($by(true, 'K-100', 'image_urls')->fields['datasheet_urls'])->toBe(['https://cdn.example.test/hammer.pdf'])
        ->and($by(true, 'K-200')->fields)->toBe(['availability_status' => 'discontinued'])
        ->and($context->learned['merchandise_groups']['G10']['name'])->toBe('Tools');
});

it('reads the METEL discount families, cascading discounts with implied decimals and the brand qualified code', function (): void {
    $fixed = implode("\n", [
        'BRAND FAMILY    DESCRIPTION',
        str_pad('ABB', 3).str_pad('F1', 10).str_pad('Breakers', 40).str_pad('4000', 6).str_pad('1000', 6).str_pad('0', 6).'20270101',
        str_pad('', 3).str_pad('F9', 10).str_pad('Too much', 40).str_pad('12000', 6),
    ]);
    $context = new ParseContext(ImportFormat::METEL_DISCOUNT);
    $rules = iterator_to_array((new MetelDiscountParser)->parse(supcatFile($fixed), $context), false);

    expect($rules)->toHaveCount(1)
        ->and($rules[0])->toBe([
            'rule_type' => 'family', 'code' => 'ABB:F1', 'description' => 'Breakers',
            'discount_1' => 40.0, 'discount_2' => 10.0, 'discount_3' => 0.0, 'valid_from' => '2027-01-01',
        ])
        ->and($context->errors)->toBe([['line' => 3, 'message' => 'discount_out_of_range']]);

    $delimited = new ParseContext(ImportFormat::METEL_DISCOUNT);
    $rules = iterator_to_array((new MetelDiscountParser)->parse(supcatFile("ABB;F2;Cables;30,5;5,00;;20270601\n;F3;Lamps;15,00;;;\n", 'csv'), $delimited), false);

    expect($rules)->toHaveCount(2)
        ->and($rules[0]['discount_1'])->toBe(30.5)
        ->and($rules[0]['discount_2'])->toBe(5.0)
        ->and($rules[1]['code'])->toBe('F3')
        ->and($rules[1]['valid_from'])->toBeNull();
});

it('maps the columns of a CSV price list by header alias, with inline discounts and quoted multi-line cells', function (): void {
    $content = "Codice articolo;Descrizione;EAN;Prezzo listino;Sconto 1;Sconto 2;UM\n"
        ."A1;Martello;4006381333931;12,50;10;5;PZ\n"
        ."B1;\"Pinza\nlunga\";;8,00;;;PZ\n"
        ."C1;Senza prezzo;;;;;PZ\n";
    $parsed = supcatParse(new CsvExcelParser, supcatFile($content, 'csv'), ImportFormat::CSV_CUSTOM);
    $first = $parsed['records']['A1']->fields;

    expect($parsed['records'])->toHaveCount(2)
        ->and($first['short_description'])->toBe('Martello')
        ->and($first['ean_gtin'])->toBe('4006381333931')
        ->and($first['list_price'])->toBe(12.5)
        ->and($first['discount_1'])->toBe(10.0)
        ->and($first['discount_2'])->toBe(5.0)
        ->and(array_key_exists('is_net_price', $first))->toBeFalse()
        ->and($parsed['records']['B1']->fields['list_price'])->toBe(8.0)
        ->and($parsed['context']->errors)->toBe([['line' => 5, 'message' => 'invalid_price']]);
});

it('uses an explicit column mapping and treats a net price column as a net price list', function (): void {
    $parsed = supcatParse(new CsvExcelParser, supcatFile("X;Y;Z\nignored;S-1;4,25\n", 'csv'), ImportFormat::CSV_CUSTOM, 'UTF-8', [], ['columns' => ['supplier_sku' => 'Y', 'net_price' => 2]], 'CHF');

    expect($parsed['records']['S-1']->fields['list_price'])->toBe(4.25)
        ->and($parsed['records']['S-1']->fields['is_net_price'])->toBeTrue()
        ->and($parsed['records']['S-1']->fields['currency'])->toBe('CHF');
});

it('refuses a CSV price list without a code or a price column', function (): void {
    supcatParse(new CsvExcelParser, supcatFile("Descrizione;Note\nMartello;x\n", 'csv'), ImportFormat::CSV_CUSTOM);
})->throws(SupplierCatalogException::class);

it('detects the format of a price list from its first bytes', function (): void {
    $detector = new FormatDetector;

    expect($detector->detect(supcatFile(supcatBmecat2005(), 'xml')))->toBe(ImportFormat::BMECAT_2005)
        ->and($detector->detect(supcatFile('<?xml version="1.0"?><BMECAT version="1.2"><HEADER/></BMECAT>', 'xml')))->toBe(ImportFormat::BMECAT_12)
        ->and($detector->detect(supcatFile("V;040;EUR;List\nA;N;K-1;1;Hammer;;1;0;100\n")))->toBe(ImportFormat::DATANORM_4)
        ->and($detector->detect(supcatFile("sku;description;price\nA1;Hammer;9.90\n", 'csv')))->toBe(ImportFormat::CSV_CUSTOM)
        ->and($detector->detect(supcatFile("PK\x03\x04binary", 'xlsx')))->toBe(ImportFormat::CSV_CUSTOM)
        ->and($detector->detect(supcatFile(supcatMetelLine('ABB', 'XY-100', '4006381333931', 'Circuit breaker 1P 16A', 'PZ', '10', '100', '000000012500', 'FAM01', 'N', '005')."\n")))->toBe(ImportFormat::METEL);
});

it('reads text files line by line and converts legacy charsets, byte order marks and line endings', function (): void {
    $latin = supcatFile("\xEF\xBB\xBFCaff\xE8;1\r\n\r\nPerch\xE9;2\r\n");
    $utf8 = supcatFile("Caff\u{00E8};1\n");
    $cp850 = supcatFile("Gr\x94\xE1e\n");

    expect(iterator_to_array(LineReader::lines($latin, 'Windows-1252')))->toBe([1 => "Caff\u{00E8};1", 3 => "Perch\u{00E9};2"])
        ->and(iterator_to_array(LineReader::lines($utf8)))->toBe([1 => "Caff\u{00E8};1"])
        ->and(iterator_to_array(LineReader::lines($cp850, 'CP850')))->toBe([1 => "Gr\u{00F6}\u{00DF}e"])
        ->and(LineReader::detectCharset($utf8, 'Windows-1252'))->toBe('UTF-8')
        ->and(LineReader::detectCharset($latin, 'Windows-1252'))->toBe('UTF-8')
        ->and(LineReader::detectCharset(supcatFile("Perch\xE9\n"), 'Windows-1252'))->toBe('Windows-1252');
});
