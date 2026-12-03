<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

/**
 * A laid out document: the print HTML and the number of pages.
 */
final readonly class ComposedDocument
{
    public function __construct(public string $html, public int $pageCount) {}
}
