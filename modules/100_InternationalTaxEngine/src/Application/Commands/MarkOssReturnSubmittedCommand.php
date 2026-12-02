<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

/**
 * Record that an exported return was filed on the portal; a submitted return is final.
 */
final readonly class MarkOssReturnSubmittedCommand
{
    public function __construct(public string $returnId) {}
}
