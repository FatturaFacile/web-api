<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use Modules\Documents\Contracts\OcrEngine;
use Modules\Documents\Exceptions\OcrFailedException;

/**
 * The OCR engines of the installation, in registration order (container tag `dms.ocr_engines`). The first engine that
 * supports the format reads the file.
 */
final readonly class OcrEngineRegistry
{
    /**
     * @param  iterable<OcrEngine>  $engines
     */
    public function __construct(private iterable $engines) {}

    /**
     * @throws OcrFailedException when no engine supports the format
     */
    public function engineFor(string $mimeType): OcrEngine
    {
        foreach ($this->engines as $engine) {
            if ($engine->supports($mimeType)) {
                return $engine;
            }
        }

        throw new OcrFailedException(__('documents_errors.ocr.unsupported'));
    }

    /**
     * Every engine that reads the format, in order of preference: the first is tried and the next ones are the fallback
     * when it fails.
     *
     * @return list<OcrEngine>
     */
    public function enginesFor(string $mimeType): array
    {
        $matching = [];

        foreach ($this->engines as $engine) {
            if ($engine->supports($mimeType)) {
                $matching[] = $engine;
            }
        }

        return $matching;
    }

    /**
     * Whether some engine reads the format.
     */
    public function supports(string $mimeType): bool
    {
        return $this->enginesFor($mimeType) !== [];
    }

    /**
     * Names of the registered engines.
     *
     * @return list<string>
     */
    public function names(): array
    {
        $names = [];

        foreach ($this->engines as $engine) {
            $names[] = $engine->name();
        }

        return $names;
    }
}
