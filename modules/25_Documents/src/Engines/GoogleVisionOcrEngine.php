<?php

declare(strict_types=1);

namespace Modules\Documents\Engines;

use Illuminate\Support\Facades\Http;
use Modules\Documents\Contracts\OcrEngine;
use Modules\Documents\DTOs\OcrResult;
use Modules\Documents\Exceptions\OcrFailedException;

/**
 * Google Cloud Vision (DOCUMENT_TEXT_DETECTION over REST). Images go through `images:annotate`, PDFs through
 * `files:annotate` (the first five pages of the inline request). It only takes part when an API key is configured.
 */
final class GoogleVisionOcrEngine implements OcrEngine
{
    private const int InlinePdfPages = 5;

    public function name(): string
    {
        return 'google_vision';
    }

    public function supports(string $mimeType): bool
    {
        if (! in_array((string) config('dms.ocr.driver'), ['google_vision', 'tesseract'], true) || (string) config('dms.ocr.google_vision.api_key') === '') {
            return false;
        }

        return $mimeType === 'application/pdf' || in_array($mimeType, (array) config('dms.ocr.image_mime_types'), true);
    }

    public function recognize(string $contents, string $mimeType): OcrResult
    {
        return $mimeType === 'application/pdf' ? $this->recognizePdf($contents) : $this->recognizeImage($contents);
    }

    private function recognizeImage(string $contents): OcrResult
    {
        $response = $this->call($this->endpoint(), [
            'requests' => [[
                'image' => ['content' => base64_encode($contents)],
                'features' => [['type' => 'DOCUMENT_TEXT_DETECTION']],
            ]],
        ]);

        $annotation = $response['responses'][0] ?? [];
        $this->assertNoError($annotation);
        $full = $annotation['fullTextAnnotation'] ?? [];

        return new OcrResult(trim((string) ($full['text'] ?? '')), 1, $this->confidence($full));
    }

    private function recognizePdf(string $contents): OcrResult
    {
        $response = $this->call(str_replace('images:annotate', 'files:annotate', $this->endpoint()), [
            'requests' => [[
                'inputConfig' => ['mimeType' => 'application/pdf', 'content' => base64_encode($contents)],
                'features' => [['type' => 'DOCUMENT_TEXT_DETECTION']],
                'pages' => range(1, self::InlinePdfPages),
            ]],
        ]);

        $file = $response['responses'][0] ?? [];
        $this->assertNoError($file);
        $text = [];
        $confidences = [];

        foreach ($file['responses'] ?? [] as $page) {
            $full = $page['fullTextAnnotation'] ?? [];
            $text[] = (string) ($full['text'] ?? '');
            $confidence = $this->confidence($full);

            if ($confidence !== null) {
                $confidences[] = $confidence;
            }
        }

        return new OcrResult(
            trim(implode("\n\n", $text)),
            max(1, (int) ($file['totalPages'] ?? count($text))),
            $confidences === [] ? null : round(array_sum($confidences) / count($confidences), 2)
        );
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     */
    private function call(string $endpoint, array $payload): array
    {
        try {
            $response = Http::timeout((int) config('dms.ocr.google_vision.timeout', 60))
                ->acceptJson()
                ->post($endpoint.'?key='.urlencode((string) config('dms.ocr.google_vision.api_key')), $payload);
        } catch (\Throwable) {
            throw new OcrFailedException('Google Cloud Vision could not be reached.');
        }

        if (! $response->successful()) {
            throw new OcrFailedException('Google Cloud Vision answered with status '.$response->status().'.');
        }

        return (array) $response->json();
    }

    /**
     * @param  array<string, mixed>  $annotation
     */
    private function assertNoError(array $annotation): void
    {
        if (isset($annotation['error']['message'])) {
            throw new OcrFailedException('Google Cloud Vision: '.mb_substr((string) $annotation['error']['message'], 0, 200));
        }
    }

    /**
     * Mean confidence (0-100) of the pages of a full text annotation.
     *
     * @param  array<string, mixed>  $full
     */
    private function confidence(array $full): ?float
    {
        $values = [];

        foreach ($full['pages'] ?? [] as $page) {
            if (isset($page['confidence'])) {
                $values[] = (float) $page['confidence'] * 100;
            }
        }

        return $values === [] ? null : round(array_sum($values) / count($values), 2);
    }

    private function endpoint(): string
    {
        return (string) config('dms.ocr.google_vision.endpoint');
    }
}
