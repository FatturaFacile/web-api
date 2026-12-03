<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\ValueObjects;

/**
 * An image or a PDF page sent to a vision model, as base64. Pixels cannot be scrubbed: a vision task that must not leak personal
 * data is routed to a local model (strict data residency).
 */
final readonly class AiImage
{
    public function __construct(public string $mimeType, public string $base64) {}
}
