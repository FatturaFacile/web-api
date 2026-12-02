<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Compliance;

use Modules\MultiBranch\Domain\Enums\BranchType;
use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;

/**
 * Italian local units (unità locali): REA office province and local unit number, one numbering (sezionale) and one SDI series per branch and per separate VAT
 * activity (Art. 21 DPR 633/72, Circolare AdE 1/E 2013: the number of an e-invoice is unique in the year for the supplier) and the separation rules of Art. 36
 * DPR 633/72 (internal transfers between the activities are TD27 documents).
 */
final class ItUnitaLocaleReaSezionaliArt36Strategy implements IMultiBranchComplianceStrategy
{
    /** Sigle of the Italian provinces and metropolitan cities. */
    public const array PROVINCES = [
        'AG', 'AL', 'AN', 'AO', 'AP', 'AQ', 'AR', 'AT', 'AV', 'BA', 'BG', 'BI', 'BL', 'BN', 'BO', 'BR', 'BS', 'BT', 'BZ', 'CA', 'CB', 'CE', 'CH', 'CL', 'CN', 'CO',
        'CR', 'CS', 'CT', 'CZ', 'EN', 'FC', 'FE', 'FG', 'FI', 'FM', 'FR', 'GE', 'GO', 'GR', 'IM', 'IS', 'KR', 'LC', 'LE', 'LI', 'LO', 'LT', 'LU', 'MB', 'MC', 'ME',
        'MI', 'MN', 'MO', 'MS', 'MT', 'NA', 'NO', 'NU', 'OR', 'PA', 'PC', 'PD', 'PE', 'PG', 'PI', 'PN', 'PO', 'PR', 'PT', 'PU', 'PV', 'PZ', 'RA', 'RC', 'RE', 'RG',
        'RI', 'RM', 'RN', 'RO', 'SA', 'SI', 'SO', 'SP', 'SR', 'SS', 'SU', 'SV', 'TA', 'TE', 'TN', 'TO', 'TP', 'TR', 'TS', 'TV', 'UD', 'VA', 'VB', 'VC', 'VE', 'VI',
        'VR', 'VT', 'VV',
    ];

    /** Document types that carry an SDI series and, therefore, a distinct series per branch and activity. */
    private const array SDI_TYPES = ['SalesInvoice', 'CreditNote', 'InternalTransferInvoice_Art36'];

    public function jurisdiction(): FiscalJurisdiction
    {
        return FiscalJurisdiction::It;
    }

    public function validateBranch(array $branch): array
    {
        $issues = [];
        $type = BranchType::tryFrom((string) ($branch['branch_type'] ?? ''));
        $registered = $type?->isRegistered() ?? false;
        $province = strtoupper(trim((string) ($branch['rea_office_province'] ?? '')));
        $unit = trim((string) ($branch['rea_local_unit_number'] ?? ''));

        if ($province === '') {
            if ($registered) {
                $issues[] = ['field' => 'rea_office_province', 'code' => 'rea_province_required'];
            }
        } elseif (! in_array($province, self::PROVINCES, true)) {
            $issues[] = ['field' => 'rea_office_province', 'code' => 'rea_province_invalid'];
        }

        if ($unit === '') {
            if ($type === BranchType::RegisteredBranch) {
                $issues[] = ['field' => 'rea_local_unit_number', 'code' => 'rea_unit_required'];
            }
        } elseif (preg_match('/^\d{1,8}$/', $unit) !== 1) {
            $issues[] = ['field' => 'rea_local_unit_number', 'code' => 'rea_unit_invalid'];
        }

        if (strtoupper((string) ($branch['address_country'] ?? 'IT')) !== 'IT') {
            $issues[] = ['field' => 'address_country', 'code' => 'country_not_italian'];
        }

        if (! in_array((string) ($branch['default_language'] ?? 'it'), ['it', 'de', 'fr', 'en'], true)) {
            $issues[] = ['field' => 'default_language', 'code' => 'language_invalid'];
        }

        return $issues;
    }

    public function validateSequence(array $sequence, array $branch, ?array $activity, array $takenSdiSeriesCodes): array
    {
        $issues = [];
        $documentType = (string) ($sequence['document_type'] ?? '');
        $branchActivityId = $branch['separate_vat_activity_art36_id'] ?? null;
        $sequenceActivityId = $sequence['separate_vat_activity_art36_id'] ?? null;

        if ($documentType === SequenceDocumentType::InternalTransferInvoice->value && $sequenceActivityId === null) {
            $issues[] = ['field' => 'separate_vat_activity_art36_id', 'code' => 'art36_activity_required'];
        }

        // Art. 36: the registers of a separate activity are kept apart, so the sequences of a branch tied to an activity belong to that activity.
        if ($branchActivityId !== null && $documentType !== SequenceDocumentType::InternalTransferInvoice->value) {
            if ($sequenceActivityId === null) {
                $issues[] = ['field' => 'separate_vat_activity_art36_id', 'code' => 'art36_activity_required'];
            } elseif ((string) $sequenceActivityId !== (string) $branchActivityId) {
                $issues[] = ['field' => 'separate_vat_activity_art36_id', 'code' => 'art36_activity_branch_mismatch'];
            }
        }

        if ($activity !== null && ! (bool) ($activity['is_active'] ?? true)) {
            $issues[] = ['field' => 'separate_vat_activity_art36_id', 'code' => 'art36_activity_inactive'];
        }

        if (in_array($documentType, self::SDI_TYPES, true)) {
            $series = trim((string) ($sequence['sdi_series_code'] ?? ''));

            if ($series === '') {
                $issues[] = ['field' => 'sdi_series_code', 'code' => 'sdi_series_required'];
            } elseif (preg_match('/^[A-Za-z0-9\/\-]{1,20}$/', $series) !== 1) {
                $issues[] = ['field' => 'sdi_series_code', 'code' => 'sdi_series_invalid'];
            } elseif (in_array(strtoupper($series), array_map('strtoupper', $takenSdiSeriesCodes), true)) {
                $issues[] = ['field' => 'sdi_series_code', 'code' => 'sdi_series_duplicate'];
            }
        }

        return $issues;
    }

    public function resolveLetterhead(array $branch): array
    {
        $address = trim(implode(' ', array_filter([(string) ($branch['address_street'] ?? ''), trim((string) ($branch['address_postal_code'] ?? '').' '.(string) ($branch['address_city'] ?? ''))])));
        $province = strtoupper(trim((string) ($branch['rea_office_province'] ?? '')));
        $unit = trim((string) ($branch['rea_local_unit_number'] ?? ''));
        $rea = $province !== '' && $unit !== '' ? $province.'-'.$unit : null;
        $header = trim((string) ($branch['letterhead_header_html'] ?? ''));
        $footer = trim((string) ($branch['letterhead_footer_html'] ?? ''));
        $bank = trim((string) ($branch['bank_account_id'] ?? $branch['default_bank_account_id'] ?? ''));

        return [
            'header_html' => $header !== '' ? $header : '<strong>'.$this->escape((string) ($branch['name'] ?? '')).'</strong><br>'.$this->escape($address),
            'footer_html' => $footer !== '' ? $footer : ($rea === null ? '' : 'REA '.$this->escape($rea)),
            'language' => (string) ($branch['default_language'] ?? 'it'),
            'qr_iban' => null,
            'bank_account_id' => $bank === '' ? null : $bank,
            'registry' => ['rea' => $rea, 'province' => $province === '' ? null : $province],
        ];
    }

    public function documentTypeCode(SequenceDocumentType $type): ?string
    {
        return match ($type) {
            SequenceDocumentType::SalesInvoice => 'TD01',
            SequenceDocumentType::CreditNote => 'TD04',
            SequenceDocumentType::InternalTransferInvoice => 'TD27',
            default => null,
        };
    }

    private function escape(string $value): string
    {
        return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
    }
}
