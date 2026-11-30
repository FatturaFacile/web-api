<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Mime;

use Smalot\PdfParser\Parser;
use Throwable;

/**
 * Text of an attachment for the search and the NLP analysis: PDF (smalot/pdfparser, text layer only: a scanned page without text yields nothing and is left to
 * the OCR module), plain text, XML, HTML and CSV. Any other file type, an oversized file and a damaged file give null; extraction never fails the ingestion.
 */
final class AttachmentTextExtractor
{
    public function extract(string $fileName, string $mime, string $content): ?string
    {
        if ($content === '' || strlen($content) > (int) config('certified_mail.attachment_extract_max_bytes', 15 * 1024 * 1024)) {
            return null;
        }

        $extension = strtolower(pathinfo($fileName, PATHINFO_EXTENSION));
        $mime = strtolower($mime);

        try {
            $text = match (true) {
                $mime === 'application/pdf' || $extension === 'pdf' || str_starts_with($content, '%PDF-') => $this->pdf($content),
                str_contains($mime, 'html') || in_array($extension, ['html', 'htm'], true) => $this->html($content),
                str_contains($mime, 'xml') || $extension === 'xml' => $this->xml($content),
                str_starts_with($mime, 'text/') || in_array($extension, ['txt', 'csv', 'md'], true) => $this->plain($content),
                default => null,
            };
        } catch (Throwable) {
            return null;
        }

        if ($text === null) {
            return null;
        }

        $text = trim((string) preg_replace('/[ \t]+/u', ' ', $text));

        return $text === '' ? null : mb_substr($text, 0, (int) config('certified_mail.attachment_text_limit', 200000));
    }

    private function pdf(string $content): string
    {
        return (new Parser)->parseContent($content)->getText();
    }

    private function html(string $content): string
    {
        $content = (string) preg_replace('/<(script|style)\b.*?<\/\1>/is', '', $content);
        $content = (string) preg_replace('/<(?:br|\/p|\/div|\/tr|\/li)\s*\/?>/i', "\n", $content);

        return html_entity_decode(strip_tags($content), ENT_QUOTES | ENT_HTML5, 'UTF-8');
    }

    private function xml(string $content): string
    {
        return html_entity_decode(strip_tags((string) preg_replace('/>\s*</', ">\n<", $content)), ENT_QUOTES | ENT_XML1, 'UTF-8');
    }

    private function plain(string $content): string
    {
        return mb_check_encoding($content, 'UTF-8') ? $content : mb_convert_encoding($content, 'UTF-8', 'ISO-8859-1');
    }
}
