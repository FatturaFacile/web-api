<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Modules\PrintDesigner\Domain\Enums\OutputFormat;

/**
 * The result of a render: the bytes (PDF, ZPL program, ESC/POS stream) and what the engine did.
 */
final readonly class RenderedOutput
{
    /**
     * @param  array{currency: string, date: string, number: string}|array{}  $formats  the formats of the recipient (shown by the preview)
     */
    public function __construct(
        public OutputFormat $format,
        public string $content,
        public int $pageCount,
        public string $language,
        public string $filename,
        public bool $xmlEmbedded = false,
        public array $formats = [],
    ) {}

    /**
     * @param  array{currency: string, date: string, number: string}  $formats
     */
    public function withFormats(array $formats): self
    {
        return new self($this->format, $this->content, $this->pageCount, $this->language, $this->filename, $this->xmlEmbedded, $formats);
    }
}
