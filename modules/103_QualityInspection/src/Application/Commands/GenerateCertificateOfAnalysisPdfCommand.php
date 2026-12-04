<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Commands;

/**
 * Generates the EN 10204 certificate (2.1 or 3.1) of a completed inspection in a locale, optionally attached to a delivery note.
 */
final readonly class GenerateCertificateOfAnalysisPdfCommand
{
    public function __construct(
        public string $inspectionId,
        public string $locale,
        public string $certificateType = '3.1',
        public ?string $deliveryNoteId = null,
        public ?string $actorId = null,
    ) {}
}
