<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Compliance;

use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;

/**
 * Compliance rules of a branch for one fiscal jurisdiction (Switzerland: ZEFIX / BUR-REE branches; Italy: REA local units and the separate VAT activities of
 * Art. 36 DPR 633/72). The strategies are pure: they work on plain arrays and return the list of the issues found, never touching the database.
 *
 * An issue is ['field' => <field of the form>, 'code' => <key of the translation group BRANCH.ERR>].
 */
interface IMultiBranchComplianceStrategy
{
    public function jurisdiction(): FiscalJurisdiction;

    /**
     * Validates the registry data of a branch (REA / BUR-REE / ZEFIX, province or canton, QR-IBAN, language).
     *
     * @param  array<string, mixed>  $branch
     * @return list<array{field: string, code: string}>
     */
    public function validateBranch(array $branch): array;

    /**
     * Validates a sectional sequence of a branch.
     *
     * @param  array<string, mixed>  $sequence
     * @param  array<string, mixed>  $branch
     * @param  array<string, mixed>|null  $activity  The separate VAT activity of the sequence, when it has one.
     * @param  list<string>  $takenSdiSeriesCodes  SDI series already used by another sequence of the same document type and year.
     * @return list<array{field: string, code: string}>
     */
    public function validateSequence(array $sequence, array $branch, ?array $activity, array $takenSdiSeriesCodes): array;

    /**
     * Header, footer, language and payment details printed on the documents of the branch.
     *
     * @param  array<string, mixed>  $branch
     * @return array{header_html: string, footer_html: string, language: string, qr_iban: string|null, bank_account_id: string|null, registry: array<string, string|null>}
     */
    public function resolveLetterhead(array $branch): array;

    /** Document type code of the e-invoice (SDI TDxx) for a sequence document type; null when the jurisdiction has none. */
    public function documentTypeCode(SequenceDocumentType $type): ?string;
}
