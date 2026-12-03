<?php

declare(strict_types=1);

namespace Modules\Documents\Engines;

use Modules\Documents\Contracts\OcrEngine;
use Modules\Documents\DTOs\OcrResult;
use Modules\Documents\Exceptions\OcrFailedException;
use Symfony\Component\Process\Exception\ProcessFailedException;
use Symfony\Component\Process\Process;

/**
 * Tesseract OCR through its command line. Images are recognised directly; a PDF is read for its embedded text with
 * `pdftotext` (poppler) first and, when it is a scan without text, rasterised with `pdftoppm` and recognised page by
 * page. A missing binary fails the run with a clear reason so the pipeline can fall back to the next engine.
 */
final class TesseractOcrEngine implements OcrEngine
{
    /**
     * Pages recognised for one scanned PDF.
     */
    private const int MaxPdfPages = 50;

    public function name(): string
    {
        return 'tesseract';
    }

    public function supports(string $mimeType): bool
    {
        if (! in_array((string) config('dms.ocr.driver'), ['tesseract', 'google_vision'], true)) {
            return false;
        }

        return $mimeType === 'application/pdf' || in_array($mimeType, (array) config('dms.ocr.image_mime_types'), true);
    }

    public function recognize(string $contents, string $mimeType): OcrResult
    {
        $directory = sys_get_temp_dir().DIRECTORY_SEPARATOR.'dms-ocr-'.bin2hex(random_bytes(6));

        if (! mkdir($directory, 0700, true) && ! is_dir($directory)) {
            throw new OcrFailedException('The temporary directory for OCR could not be created.');
        }

        try {
            return $mimeType === 'application/pdf' ? $this->recognizePdf($contents, $directory) : $this->recognizeImage($contents, $directory);
        } finally {
            $this->removeDirectory($directory);
        }
    }

    private function recognizeImage(string $contents, string $directory): OcrResult
    {
        $file = $directory.DIRECTORY_SEPARATOR.'page';
        file_put_contents($file, $contents);

        [$text, $confidence] = $this->tesseract($file);

        return new OcrResult($text, 1, $confidence);
    }

    private function recognizePdf(string $contents, string $directory): OcrResult
    {
        $pdf = $directory.DIRECTORY_SEPARATOR.'source.pdf';
        file_put_contents($pdf, $contents);

        $embedded = $this->embeddedPdfText($pdf);

        if ($embedded !== null) {
            return $embedded;
        }

        $this->run([(string) config('dms.ocr.pdftoppm_binary', 'pdftoppm'), '-r', '200', '-l', (string) self::MaxPdfPages, '-png', $pdf, $directory.DIRECTORY_SEPARATOR.'p'], 'pdftoppm');
        $pages = glob($directory.DIRECTORY_SEPARATOR.'p-*.png') ?: [];
        sort($pages);

        if ($pages === []) {
            throw new OcrFailedException('The PDF has no pages to recognise.');
        }

        $text = [];
        $confidences = [];

        foreach ($pages as $page) {
            [$pageText, $confidence] = $this->tesseract($page);
            $text[] = $pageText;

            if ($confidence !== null) {
                $confidences[] = $confidence;
            }
        }

        return new OcrResult(trim(implode("\n\n", $text)), count($pages), $confidences === [] ? null : round(array_sum($confidences) / count($confidences), 2));
    }

    /**
     * Text layer of a digital PDF, or null when it has none (a scan).
     */
    private function embeddedPdfText(string $pdf): ?OcrResult
    {
        try {
            $text = trim($this->run([(string) config('dms.ocr.pdftotext_binary', 'pdftotext'), '-layout', $pdf, '-'], 'pdftotext'));
        } catch (OcrFailedException) {
            return null;
        }

        if (mb_strlen($text) < 20) {
            return null;
        }

        return new OcrResult($text, max(1, substr_count($text, "\f") + 1), 100.0);
    }

    /**
     * @return array{0: string, 1: ?float} text and mean word confidence
     */
    private function tesseract(string $image): array
    {
        $binary = (string) config('dms.ocr.tesseract.binary', 'tesseract');
        $languages = (string) config('dms.ocr.tesseract.languages', 'eng');
        $tsv = $this->run([$binary, $image, 'stdout', '-l', $languages, 'tsv'], 'tesseract');

        $lines = [];
        $confidences = [];

        foreach (preg_split('/\R/', $tsv) ?: [] as $row) {
            $columns = explode("\t", $row);

            if (count($columns) < 12 || $columns[0] === 'level') {
                continue;
            }

            $word = trim($columns[11]);

            if ($word === '') {
                continue;
            }

            $key = $columns[2].'-'.$columns[3].'-'.$columns[4];
            $lines[$key][] = $word;

            if ((float) $columns[10] >= 0) {
                $confidences[] = (float) $columns[10];
            }
        }

        $text = implode("\n", array_map(static fn (array $words): string => implode(' ', $words), $lines));

        return [$text, $confidences === [] ? null : round(array_sum($confidences) / count($confidences), 2)];
    }

    /**
     * @param  list<string>  $command
     */
    private function run(array $command, string $label): string
    {
        $process = new Process($command);
        $process->setTimeout((float) config('dms.ocr.tesseract.timeout', 120));

        try {
            $process->mustRun();
        } catch (ProcessFailedException) {
            throw new OcrFailedException("The {$label} command failed or is not installed.");
        } catch (\Throwable) {
            throw new OcrFailedException("The {$label} command could not be run.");
        }

        return $process->getOutput();
    }

    private function removeDirectory(string $directory): void
    {
        foreach (glob($directory.DIRECTORY_SEPARATOR.'*') ?: [] as $file) {
            @unlink($file);
        }

        @rmdir($directory);
    }
}
