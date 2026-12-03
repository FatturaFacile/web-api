<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * Assignment of claims under Art. 164 ff. of the Swiss Code of Obligations (CO): the written assignment declaration (Art. 165 para. 1 CO requires the
 * written form), the schedule of the assigned claims (bordereau) and the debtor notice (Art. 167 CO: the debtor who pays the assignor in good faith
 * before the notice is released). The recourse text follows the type: with recourse (pro solvendo, Art. 171 para. 2 CO: the assignor answers for the
 * existence of the claim and, by agreement, for its collection) or without recourse (pro soluto: only the existence of the claim, Art. 171 para. 1 CO).
 */
final class SwissCessionBordereau
{
    /**
     * @param  list<RemittanceLine>  $lines
     */
    public function generate(RemittanceContext $context, array $lines): string
    {
        if ($lines === []) {
            throw CollectionException::because('empty_batch');
        }

        $assignee = $context->factorName !== '' ? $context->factorName : $context->bankName;
        $withRecourse = $context->accountingMode !== AccountingMode::PRO_SOLUTO;
        $out = [];
        $out[] = 'ASSIGNMENT OF CLAIMS (CESSION) - ART. 164 FF. CO';
        $out[] = 'Schedule no. '.$context->batchNumber.' of '.$context->remittanceDate;
        $out[] = str_repeat('=', 78);
        $out[] = 'Assignor : '.$context->creditorName.' ('.strtoupper($context->creditorFiscalId).')';
        $out[] = 'Assignee : '.$assignee;
        $out[] = 'Currency : '.$context->currency;
        $out[] = '';
        $out[] = 'Declaration of assignment (Art. 165 para. 1 CO, written form):';
        $out[] = 'The assignor assigns to the assignee the claims listed below, with all ancillary rights (Art. 170 CO).';
        $out[] = $withRecourse
            ? 'Recourse: the assignor answers for the existence of the claims and for their collection (Art. 171 para. 2 CO); an uncollected claim is reassigned.'
            : 'No recourse: the assignor answers only for the existence of the claims at the time of the assignment (Art. 171 para. 1 CO).';
        $out[] = '';
        $out[] = sprintf('%-4s %-16s %-10s %-10s %-24s %14s', '#', 'Invoice', 'Invoice dt', 'Due date', 'Debtor', 'Amount');
        $out[] = str_repeat('-', 84);

        $total = '0.00';
        foreach ($lines as $index => $line) {
            $total = bcadd($total, $line->amount, 2);
            $out[] = sprintf('%-4d %-16s %-10s %-10s %-24s %14s', $index + 1, mb_substr($line->invoiceReference, 0, 16), $line->invoiceDate, $line->dueDate, mb_substr($line->debtorName, 0, 24), $line->amount);
        }

        $out[] = str_repeat('-', 84);
        $out[] = sprintf('%-67s %16s', 'Total assigned claims', $total);
        $out[] = sprintf('%-67s %16s', 'Advance ('.$context->advancePercentage.'%)', $context->advanceAmount);
        $out[] = '';
        $out[] = 'Debtor notice (Art. 167 CO): payment is to be made to '.$assignee.($context->factorIban !== '' ? ', IBAN '.BankingIdentifiers::normalizeIban($context->factorIban) : '').'.';
        $out[] = 'Payment to the assignor after this notice does not release the debtor.';

        return implode("\n", $out)."\n";
    }
}
