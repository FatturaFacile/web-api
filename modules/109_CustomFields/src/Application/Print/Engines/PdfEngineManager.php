<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print\Engines;

/**
 * Picks the PDF engine from config/print_templates.php: Chromium when configured (and present), dompdf otherwise.
 */
final class PdfEngineManager
{
    public function engine(): PdfEngine
    {
        $mode = (string) config('print_templates.engine', 'auto');
        $binary = (string) config('print_templates.chromium_binary', '');

        if ($mode !== 'dompdf' && $binary !== '' && (is_file($binary) || $mode === 'chromium')) {
            return new ChromiumEngine($binary, (int) config('print_templates.chromium_timeout', 40), (bool) config('print_templates.chromium_no_sandbox', false));
        }

        return new DompdfEngine;
    }
}
