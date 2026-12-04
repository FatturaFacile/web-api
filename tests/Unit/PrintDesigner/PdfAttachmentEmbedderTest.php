<?php

declare(strict_types=1);

use Modules\PrintDesigner\Infrastructure\PdfAttachmentEmbedder;

/**
 * A minimal single page PDF with a classic cross-reference table.
 */
function minimalPdf(string $catalogExtra = ''): string
{
    $objects = [
        1 => '<< /Type /Catalog /Pages 2 0 R'.$catalogExtra.' >>',
        2 => '<< /Type /Pages /Kids [3 0 R] /Count 1 >>',
        3 => '<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] >>',
    ];

    $pdf = "%PDF-1.4\n";
    $offsets = [];

    foreach ($objects as $number => $body) {
        $offsets[$number] = strlen($pdf);
        $pdf .= $number." 0 obj\n".$body."\nendobj\n";
    }

    $xref = strlen($pdf);
    $pdf .= "xref\n0 4\n0000000000 65535 f \n";

    foreach ($offsets as $offset) {
        $pdf .= sprintf("%010d 00000 n \n", $offset);
    }

    return $pdf."trailer\n<< /Size 4 /Root 1 0 R >>\nstartxref\n".$xref."\n%%EOF\n";
}

test('the XML is attached as an associated file in an incremental update', function (): void {
    $pdf = minimalPdf();
    $xml = '<?xml version="1.0"?><FatturaElettronica/>';

    $result = (new PdfAttachmentEmbedder)->embed($pdf, $xml, 'IT01234567890_00001.xml', 'Fattura 1', new DateTimeImmutable('2026-12-01 10:00:00'));

    expect($result)->not->toBeNull()
        ->and(str_starts_with((string) $result, $pdf))->toBeTrue()
        ->and($result)->toContain('/Type /EmbeddedFile')
        ->and($result)->toContain('/AFRelationship /Alternative')
        ->and($result)->toContain('IT01234567890_00001.xml')
        ->and($result)->toContain($xml)
        ->and($result)->toContain('<pdfaid:part>3</pdfaid:part>')
        ->and($result)->toContain('/Prev')
        ->and(substr_count((string) $result, 'startxref'))->toBe(2)
        ->and(rtrim((string) $result))->toEndWith('%%EOF');
});

test('the original bytes are never rewritten', function (): void {
    $pdf = minimalPdf();
    $result = (new PdfAttachmentEmbedder)->embed($pdf, '<a/>', 'a.xml', 'A');

    expect(substr((string) $result, 0, strlen($pdf)))->toBe($pdf);
});

test('input that is not a supported PDF is left alone', function (string $input): void {
    expect((new PdfAttachmentEmbedder)->embed($input, '<a/>', 'a.xml', 'A'))->toBeNull();
})->with([
    'not a pdf' => 'hello',
    'no xref' => "%PDF-1.4\n1 0 obj\n<< >>\nendobj\n",
]);

test('a catalog that already has attachments or metadata is not touched', function (): void {
    expect((new PdfAttachmentEmbedder)->embed(minimalPdf(' /Metadata 9 0 R'), '<a/>', 'a.xml', 'A'))->toBeNull();
});

test('parentheses in the title and filename are escaped', function (): void {
    $result = (new PdfAttachmentEmbedder)->embed(minimalPdf(), '<a/>', 'a.xml', 'Title (draft)');

    expect($result)->toContain('Title \\(draft\\)');
});
