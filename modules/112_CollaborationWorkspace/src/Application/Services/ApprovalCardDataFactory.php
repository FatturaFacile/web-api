<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Carbon\CarbonInterface;
use Modules\CollaborationWorkspace\Application\Dto\ApprovalCardData;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\Workflow\Models\WorkflowInstance;

/**
 * Builds the localised facts of an approval card from the workflow instance: document type and number, counterparty (supplier, employee or customer),
 * amount in its currency, cost center, requester, the deep link and the PDF, plus the status line of a decided card.
 */
final class ApprovalCardDataFactory
{
    /** @var array<string, string> subject type => caption key of the counterparty */
    private const array PartyCaptions = [
        'purchase_order' => 'SUPPLIER', 'purchase_request' => 'SUPPLIER', 'supplier_invoice' => 'SUPPLIER', 'supplier_master' => 'SUPPLIER',
        'leave_request' => 'EMPLOYEE', 'expense_report' => 'EMPLOYEE',
        'sales_quote' => 'CUSTOMER',
    ];

    /** @var list<string> */
    private const array DocTypes = ['purchase_order', 'purchase_request', 'supplier_invoice', 'expense_report', 'leave_request', 'sales_quote', 'payment_batch', 'dms_document'];

    public function __construct(
        private readonly CollaborationDictionary $dictionary,
        private readonly AmountFormatter $amounts,
        private readonly ApprovalDocumentSummarizer $summarizer,
    ) {}

    public function make(WorkflowInstance $instance, string $deliveryId, string $locale): ApprovalCardData
    {
        $facts = $this->summarizer->summarize($instance);
        $type = in_array($facts['subject_type'], self::DocTypes, true) ? strtoupper($facts['subject_type']) : 'GENERIC';
        $party = self::PartyCaptions[$facts['subject_type']] ?? 'GENERIC';
        $text = fn (string $key): string => $this->dictionary->text($locale, 'COLLAB_WS.CARD.'.$key);

        return new ApprovalCardData(
            deliveryId: $deliveryId,
            locale: $locale,
            docTypeLabel: $text('DOC_TYPE.'.$type),
            documentNumber: $facts['number'],
            partyName: $facts['party'],
            amount: $this->amounts->format($facts['amount'], $facts['currency'], $locale),
            costCenter: $facts['cost_center'],
            requesterName: $facts['requester'],
            documentUrl: $facts['document_url'],
            pdfUrl: $facts['pdf_url'],
            labels: [
                'title' => $text('TITLE'),
                'party' => $text('FIELD.PARTY_'.$party),
                'amount' => $text('FIELD.AMOUNT'),
                'cost_center' => $text('FIELD.COST_CENTER'),
                'requested_by' => $text('FIELD.REQUESTED_BY'),
                'comment' => $text('COMMENT'),
                'comment_placeholder' => $text('COMMENT_PLACEHOLDER'),
                'approve' => $text('BTN.APPROVE'),
                'reject' => $text('BTN.REJECT'),
                'open_document' => $facts['pdf_url'] !== null ? $text('BTN.OPEN_PDF') : $text('BTN.OPEN_DOCUMENT'),
            ],
        );
    }

    /**
     * The card after the decision: the same facts, the status line "Approved by Name on 03.12.2026 10:15" and no buttons.
     */
    public function decided(ApprovalCardData $card, CardState $state, string $actorName, CarbonInterface $at): ApprovalCardData
    {
        $key = match ($state) {
            CardState::ApprovedInChat => 'APPROVED',
            CardState::RejectedInChat => 'REJECTED',
            default => 'EXPIRED',
        };

        $line = $this->dictionary->text($card->locale, 'COLLAB_WS.CARD.STATUS.'.$key, ['name' => $actorName, 'date' => $this->formatDate($at, $card->locale)]);

        return $card->decided($line, match ($state) {
            CardState::ApprovedInChat => 'approved',
            CardState::RejectedInChat => 'rejected',
            default => 'closed',
        });
    }

    /**
     * The card of an approval that was decided in the ERP (or by another channel) before the recipient clicked.
     */
    public function handledElsewhere(ApprovalCardData $card, string $outcome, CarbonInterface $at): ApprovalCardData
    {
        $outcome = in_array($outcome, ['approved', 'rejected', 'cancelled', 'expired', 'closed', 'changes_requested'], true) ? $outcome : 'closed';

        $line = $this->dictionary->text($card->locale, 'COLLAB_WS.CARD.STATUS.HANDLED_IN_ERP', [
            'outcome' => $this->dictionary->text($card->locale, 'COLLAB_WS.CARD.OUTCOME.'.strtoupper($outcome)),
            'date' => $this->formatDate($at, $card->locale),
        ]);

        return $card->decided($line, 'closed');
    }

    private function formatDate(CarbonInterface $at, string $locale): string
    {
        return $at->copy()->timezone((string) config('app.timezone', 'UTC'))->format(str_starts_with(strtolower($locale), 'en') ? 'Y-m-d H:i' : 'd.m.Y H:i');
    }
}
