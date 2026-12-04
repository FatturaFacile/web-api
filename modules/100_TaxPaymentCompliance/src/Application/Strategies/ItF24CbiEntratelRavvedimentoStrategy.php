<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Strategies;

use Modules\TaxPaymentCompliance\Application\Services\F24DelegationService;
use Modules\TaxPaymentCompliance\Application\Services\F24ExportService;
use Modules\TaxPaymentCompliance\Application\Services\RavvedimentoService;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Strategies\ITaxPaymentComplianceStrategy;

/**
 * Italy: ministerial F24 PDF, CBI home banking and Agenzia delle Entrate / Entratel fixed-width flows, the horizontal offset checks (Entratel channel, credit
 * drawer, Art. 37 DL 223/2006 block of the overdue tax rolls) and the ravvedimento operoso with day by day legal interest.
 */
final readonly class ItF24CbiEntratelRavvedimentoStrategy implements ITaxPaymentComplianceStrategy
{
    public function __construct(
        private F24DelegationService $f24,
        private F24ExportService $exports,
        private RavvedimentoService $ravvedimento,
    ) {}

    public function country(): string
    {
        return 'IT';
    }

    public function exportFormats(): array
    {
        return ['pdf', 'telematic', 'quietanza'];
    }

    public function checkCompliance(array $subject): array
    {
        return $this->f24->issues($this->f24->find((string) $subject['f24_id']));
    }

    public function latePaymentCost(array $input): array
    {
        return $this->ravvedimento->simulate($input);
    }

    public function export(string $subjectId, string $format, array $options = []): array
    {
        if (! in_array($format, $this->exportFormats(), true)) {
            throw TaxPaymentRuleViolation::because('EXPORT_FORMAT_UNKNOWN', ['format' => $format]);
        }

        return $this->exports->download($subjectId, $format);
    }
}
