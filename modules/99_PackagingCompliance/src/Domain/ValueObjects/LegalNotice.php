<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

/**
 * A legal notice of a document, identified by a code the application layer turns into the seeded text of the reader's language.
 */
final readonly class LegalNotice
{
    /**
     * @param  array<string, string>  $params
     */
    public function __construct(public string $code, public array $params = []) {}
}
