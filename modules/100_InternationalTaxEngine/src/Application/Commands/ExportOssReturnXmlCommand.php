<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

/**
 * Export a compiled OSS / IOSS return as XML for the Agenzia delle Entrate portal.
 */
final readonly class ExportOssReturnXmlCommand
{
    public function __construct(public string $returnId, public ?string $actorUserId = null) {}
}
