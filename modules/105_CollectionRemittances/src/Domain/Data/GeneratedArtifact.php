<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Data;

/**
 * A file produced for a batch. `kind`: main (the file sent to the bank), assifact, fatturapa_cession or cession_bordereau.
 */
final readonly class GeneratedArtifact
{
    public function __construct(
        public string $kind,
        public string $fileName,
        public string $content,
        public string $mimeType,
    ) {}

    public function sha256(): string
    {
        return hash('sha256', $this->content);
    }
}
