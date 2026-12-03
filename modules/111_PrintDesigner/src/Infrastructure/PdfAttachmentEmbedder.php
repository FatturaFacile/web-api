<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Infrastructure;

/**
 * Attaches an XML file (the FatturaPA invoice of a courtesy copy, a ZUGFeRD / Swiss e-bill payload) to a PDF as a PDF/A-3 associated file, with an
 * incremental update: the original bytes stay untouched, the update adds the embedded file stream, its file specification (`/AFRelationship /Alternative`),
 * the `/AF` and `/Names /EmbeddedFiles` entries of the catalog and the XMP packet that declares PDF/A-3B.
 *
 * It reads the classic cross-reference tables the PDF engine writes. A file the embedder does not understand (cross-reference streams, a catalog that already has
 * names or metadata) is returned unchanged by {@see self::embed()} as `null`, so the caller prints the plain PDF. The output intent and font embedding of a strictly
 * validating PDF/A-3 file come from the conversion of the digital preservation module (Ghostscript driver); this class adds the associated file and the declaration.
 */
final class PdfAttachmentEmbedder
{
    /**
     * @return string|null the PDF with the attachment, or null when the structure is not supported
     */
    public function embed(string $pdf, string $attachment, string $filename, string $title, ?\DateTimeImmutable $at = null): ?string
    {
        if (! str_starts_with($pdf, '%PDF-') || preg_match_all('/startxref\s+(\d+)\s+%%EOF/', $pdf, $starts) < 1) {
            return null;
        }

        $previous = (int) end($starts[1]);

        if (preg_match('/xref\s+0\s+\d+/', substr($pdf, $previous, 40)) !== 1 || ! preg_match('/trailer\s*<<(.*?)>>\s*startxref/s', $pdf, $trailer)) {
            return null;
        }

        if (preg_match('~/Size\s+(\d+)~', $trailer[1], $size) !== 1 || preg_match('~/Root\s+(\d+)\s+0\s+R~', $trailer[1], $root) !== 1) {
            return null;
        }

        $rootNumber = (int) $root[1];

        if (preg_match('/(?:^|\n|\r)'.$rootNumber.'\s+0\s+obj\s*<<(.*?)>>\s*endobj/s', $pdf, $catalog) !== 1) {
            return null;
        }

        $entries = $catalog[1];

        if (str_contains($entries, '/Names') || str_contains($entries, '/Metadata') || str_contains($entries, '/AF')) {
            return null;
        }

        $next = (int) $size[1];
        [$fileObject, $specObject, $metaObject] = [$next, $next + 1, $next + 2];
        $at ??= new \DateTimeImmutable;
        $name = $this->ascii($filename);
        $date = '(D:'.$at->format('YmdHis').'Z)';

        $objects = [
            $fileObject => '<< /Type /EmbeddedFile /Subtype /text#2Fxml /Params << /Size '.strlen($attachment).' /ModDate '.$date.' >> /Length '.strlen($attachment).' >>'."\nstream\n".$attachment."\nendstream",
            $specObject => '<< /Type /Filespec /F ('.$this->escape($name).') /UF ('.$this->escape($name).') /Desc ('.$this->escape($title).') /AFRelationship /Alternative /EF << /F '.$fileObject.' 0 R /UF '.$fileObject.' 0 R >> >>',
            $metaObject => $this->metadataObject($title),
            $rootNumber => '<<'.rtrim($entries).' /AF ['.$specObject.' 0 R] /Names << /EmbeddedFiles << /Names ['.'('.$this->escape($name).') '.$specObject.' 0 R] >> >> /Metadata '.$metaObject.' 0 R >>',
        ];

        $update = '';
        $offsets = [];
        $base = strlen($pdf) + 1;

        foreach ($objects as $number => $body) {
            $offsets[$number] = $base + strlen($update);
            $update .= $number." 0 obj\n".$body."\nendobj\n";
        }

        $xrefOffset = $base + strlen($update);
        $xref = "xref\n".$rootNumber." 1\n".sprintf("%010d 00000 n \n", $offsets[$rootNumber]).$next." 3\n";

        foreach ([$fileObject, $specObject, $metaObject] as $number) {
            $xref .= sprintf("%010d 00000 n \n", $offsets[$number]);
        }

        $keep = '';

        foreach (['Info', 'ID'] as $key) {
            if ($key === 'Info' && preg_match('~/Info\s+\d+\s+0\s+R~', $trailer[1], $match) === 1) {
                $keep .= ' '.$match[0];
            }

            if ($key === 'ID' && preg_match('~/ID\s*\[.*?\]~s', $trailer[1], $match) === 1) {
                $keep .= ' '.$match[0];
            }
        }

        $xref .= 'trailer'."\n".'<< /Size '.($next + 3).' /Root '.$rootNumber.' 0 R /Prev '.$previous.$keep." >>\n";

        return $pdf."\n".$update.$xref.'startxref'."\n".$xrefOffset."\n".'%%EOF'."\n";
    }

    private function metadataObject(string $title): string
    {
        $xmp = '<?xpacket begin="" id="W5M0MpCehiHzreSzNTczkc9d"?><x:xmpmeta xmlns:x="adobe:ns:meta/"><rdf:RDF xmlns:rdf="http://www.w3.org/1999/02/22-rdf-syntax-ns#">'
            .'<rdf:Description rdf:about="" xmlns:pdfaid="http://www.aiim.org/pdfa/ns/id/"><pdfaid:part>3</pdfaid:part><pdfaid:conformance>B</pdfaid:conformance></rdf:Description>'
            .'<rdf:Description rdf:about="" xmlns:dc="http://purl.org/dc/elements/1.1/"><dc:title><rdf:Alt><rdf:li xml:lang="x-default">'.htmlspecialchars($title, ENT_XML1 | ENT_QUOTES, 'UTF-8').'</rdf:li></rdf:Alt></dc:title></rdf:Description>'
            .'</rdf:RDF></x:xmpmeta><?xpacket end="w"?>';

        return '<< /Type /Metadata /Subtype /XML /Length '.strlen($xmp).' >>'."\nstream\n".$xmp."\nendstream";
    }

    private function escape(string $text): string
    {
        return str_replace(['\\', '(', ')'], ['\\\\', '\\(', '\\)'], $text);
    }

    private function ascii(string $text): string
    {
        return (string) preg_replace('/[^A-Za-z0-9._-]+/', '_', $text);
    }
}
