<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Barryvdh\DomPDF\Facade\Pdf;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\OutputFormat;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Infrastructure\PdfAttachmentEmbedder;

/**
 * PDF output of a template: the laid out HTML is printed at the exact sheet size; the courtesy copy of an invoice carries the FatturaPA XML as a PDF/A-3
 * associated file.
 */
final class PdfRenderer
{
    private const float PT_PER_MM = 72 / 25.4;

    public function __construct(private readonly HtmlLayoutComposer $composer, private readonly PdfAttachmentEmbedder $embedder) {}

    public function render(TemplateDraft $template, RenderContext $context, string $filename, bool $embedXml = true): RenderedOutput
    {
        $geometry = $template->geometry();
        $composed = $this->composer->compose($template, $context);
        $pdf = Pdf::loadHTML($composed->html)
            ->setPaper([0, 0, $geometry->width * self::PT_PER_MM, $geometry->height * self::PT_PER_MM])
            ->setOptions(['defaultFont' => 'Helvetica', 'isRemoteEnabled' => false, 'isHtml5ParserEnabled' => true, 'dpi' => 96])
            ->output();

        $embedded = false;
        $xml = $context->document->embeddedXml;

        if ($embedXml && $xml !== null && $template->zone(ZoneType::ITALIAN_COURTESY_FOOTER) !== null) {
            $withXml = $this->embedder->embed($pdf, $xml, $filename.'.xml', $filename);

            if ($withXml !== null) {
                $pdf = $withXml;
                $embedded = true;
            }
        }

        return new RenderedOutput(OutputFormat::PDF, $pdf, $composed->pageCount, $context->labels->language, $filename.'.pdf', $embedded);
    }
}
