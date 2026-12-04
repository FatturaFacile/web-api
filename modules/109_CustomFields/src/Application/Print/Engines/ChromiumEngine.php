<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print\Engines;

use Illuminate\Support\Facades\File;
use Illuminate\Support\Str;
use RuntimeException;
use Symfony\Component\Process\Process;

/**
 * Headless Chromium engine (`chromium --headless --print-to-pdf`): full CSS support, web fonts, margin box page numbers. The page is read from a
 * temporary file and the browser runs with its own throw-away profile; every host except the Google Fonts ones is unresolvable, so a template cannot make
 * the server call out. The binary is configured in config/print_templates.php (PRINT_CHROMIUM_BINARY).
 */
final class ChromiumEngine implements PdfEngine
{
    public function __construct(private readonly string $binary, private readonly int $timeout = 40, private readonly bool $noSandbox = false) {}

    public function render(string $html, array $page): string
    {
        $directory = storage_path('framework/print/'.Str::uuid()->toString());
        File::ensureDirectoryExists($directory);

        try {
            $source = $directory.'/page.html';
            $target = $directory.'/page.pdf';
            File::put($source, $html);

            $arguments = [
                $this->binary,
                '--headless=new',
                '--disable-gpu',
                '--disable-extensions',
                '--no-first-run',
                '--hide-scrollbars',
                '--no-pdf-header-footer',
                '--user-data-dir='.$directory.'/profile',
                '--host-resolver-rules=MAP * ~NOTFOUND, EXCLUDE fonts.googleapis.com, EXCLUDE fonts.gstatic.com, EXCLUDE localhost',
                '--virtual-time-budget=8000',
                '--print-to-pdf='.$target,
            ];

            if ($this->noSandbox) {
                $arguments[] = '--no-sandbox';
            }

            $arguments[] = 'file://'.(str_starts_with($source, '/') ? '' : '/').str_replace(chr(92), '/', $source);

            $process = new Process($arguments, null, null, null, $this->timeout);
            $process->run();

            if (! is_file($target) || filesize($target) === 0) {
                throw new RuntimeException('Chromium did not produce a PDF: '.mb_substr($process->getErrorOutput(), 0, 500));
            }

            return (string) File::get($target);
        } finally {
            File::deleteDirectory($directory);
        }
    }

    public function name(): string
    {
        return 'chromium';
    }
}
