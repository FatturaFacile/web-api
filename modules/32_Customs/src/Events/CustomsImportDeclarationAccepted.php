<?php

declare(strict_types=1);

namespace Modules\Customs\Events;

/**
 * An import declaration was accepted by the customs authority (the declaration response carried an MRN) or its assessment
 * decision (eVV) was archived. Other modules, such as the bonded warehouses, subscribe to it: Customs depends on none of them.
 */
final readonly class CustomsImportDeclarationAccepted
{
    public const string TriggerDeclarationAccepted = 'declaration_accepted';

    public const string TriggerAssessmentDecision = 'assessment_decision';

    public function __construct(
        public string $tenantId,
        public string $declarationId,
        public string $mrn,
        public string $trigger,
    ) {}
}
