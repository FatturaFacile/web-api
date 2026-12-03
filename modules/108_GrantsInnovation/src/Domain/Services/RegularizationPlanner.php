<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;

/**
 * Electronic regularisation of a supplier invoice that misses the CUP and / or the statutory clause. The plan is a checklist of step codes (translated by
 * the dictionary, GRANTS.REG.STEP.*) and the integration draft with the exact values the supplier or the buyer must put on the corrective document.
 */
final class RegularizationPlanner
{
    public const array DOCUMENT_TYPES = ['TD20', 'supplier_integration', 'credit_debit_note'];

    /**
     * @return array{document_type: string, steps: list<string>, draft: array{cup: ?string, causale: ?string}}
     */
    public function plan(ComplianceStatus $status, string $documentType, ?string $cup, ?string $clause): array
    {
        if (! in_array($documentType, self::DOCUMENT_TYPES, true)) {
            throw GrantsDomainException::because('regularization_document_invalid');
        }

        if (! $status->isOpen()) {
            throw GrantsDomainException::because('regularization_not_needed');
        }

        $needsCup = in_array($status, [ComplianceStatus::MissingCup, ComplianceStatus::MissingBoth], true);
        $needsClause = in_array($status, [ComplianceStatus::MissingClause, ComplianceStatus::MissingBoth], true);

        $steps = match ($documentType) {
            // Self-invoice for regularisation (integration by the buyer, TD20), sent to the SDI and registered.
            'TD20' => ['prepare_td20', 'copy_references', 'send_to_sdi', 'register_document', 'attach_to_dossier'],
            // The supplier issues an integration of the original invoice with the missing references.
            'supplier_integration' => ['request_integration', 'copy_references', 'receive_integration', 'attach_to_dossier'],
            // The supplier cancels the invoice with a credit note and re-issues it with the references.
            default => ['request_credit_note', 'request_reissue', 'copy_references', 'receive_documents', 'attach_to_dossier'],
        };

        return [
            'document_type' => $documentType,
            'steps' => $steps,
            'draft' => ['cup' => $needsCup ? $cup : null, 'causale' => $needsClause ? $clause : null],
        ];
    }
}
