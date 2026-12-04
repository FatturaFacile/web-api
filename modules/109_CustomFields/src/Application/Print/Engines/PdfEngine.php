<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print\Engines;

/**
 * Prints the HTML page of a template to PDF bytes.
 */
interface PdfEngine
{
    /**
     * @param  array{format: string, orientation: string}  $page
     */
    public function render(string $html, array $page): string;

    /**
     * Name used by the composer to adapt the page (chromium, dompdf).
     */
    public function name(): string;
}
