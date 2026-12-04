<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print\Engines;

use Barryvdh\DomPDF\Facade\Pdf;

/**
 * dompdf engine: the fallback when no headless Chromium is configured. Remote assets and inline PHP stay off (config/dompdf.php).
 */
final class DompdfEngine implements PdfEngine
{
    public function render(string $html, array $page): string
    {
        return Pdf::loadHTML($html)->setPaper(strtolower($page['format']), $page['orientation'])->output();
    }

    public function name(): string
    {
        return 'dompdf';
    }
}
