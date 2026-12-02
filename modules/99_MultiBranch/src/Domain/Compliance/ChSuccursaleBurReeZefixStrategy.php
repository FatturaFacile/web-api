<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Compliance;

use Modules\MultiBranch\Domain\Enums\BranchType;
use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;
use Modules\MultiBranch\Domain\Services\QrIbanValidator;

/**
 * Swiss branches (Zweigniederlassung / succursale): entry in the commercial register (ZEFIX, branch UID), BUR / REE establishment number of the UST/BFS,
 * canton, language of the canton, QR-IBAN of the QR-bill and the branch letterhead.
 */
final class ChSuccursaleBurReeZefixStrategy implements IMultiBranchComplianceStrategy
{
    /** Official languages of every canton, in the order of the first official language. */
    public const array CANTON_LANGUAGES = [
        'AG' => ['de'], 'AI' => ['de'], 'AR' => ['de'], 'BE' => ['de', 'fr'], 'BL' => ['de'], 'BS' => ['de'], 'FR' => ['fr', 'de'], 'GE' => ['fr'],
        'GL' => ['de'], 'GR' => ['de', 'it'], 'JU' => ['fr'], 'LU' => ['de'], 'NE' => ['fr'], 'NW' => ['de'], 'OW' => ['de'], 'SG' => ['de'],
        'SH' => ['de'], 'SO' => ['de'], 'SZ' => ['de'], 'TG' => ['de'], 'TI' => ['it'], 'UR' => ['de'], 'VD' => ['fr'], 'VS' => ['fr', 'de'],
        'ZG' => ['de'], 'ZH' => ['de'],
    ];

    public function jurisdiction(): FiscalJurisdiction
    {
        return FiscalJurisdiction::Ch;
    }

    public function validateBranch(array $branch): array
    {
        $issues = [];
        $canton = strtoupper(trim((string) ($branch['canton_code'] ?? '')));
        $type = BranchType::tryFrom((string) ($branch['branch_type'] ?? ''));

        if ($canton === '' || ! array_key_exists($canton, self::CANTON_LANGUAGES)) {
            $issues[] = ['field' => 'canton_code', 'code' => 'canton_invalid'];
        } elseif (! in_array((string) ($branch['default_language'] ?? ''), self::CANTON_LANGUAGES[$canton], true)) {
            $issues[] = ['field' => 'default_language', 'code' => 'language_not_cantonal'];
        }

        if (! in_array(strtoupper((string) ($branch['address_country'] ?? 'CH')), ['CH', 'LI'], true)) {
            $issues[] = ['field' => 'address_country', 'code' => 'country_not_swiss'];
        }

        $establishment = trim((string) ($branch['bur_ree_establishment_id'] ?? ''));

        if ($establishment === '') {
            if ($type?->isRegistered() ?? false) {
                $issues[] = ['field' => 'bur_ree_establishment_id', 'code' => 'bur_ree_required'];
            }
        } elseif (! self::isBurReeNumber($establishment)) {
            $issues[] = ['field' => 'bur_ree_establishment_id', 'code' => 'bur_ree_invalid'];
        }

        $uid = trim((string) ($branch['zefix_branch_uid'] ?? ''));

        if ($uid === '') {
            if ($type === BranchType::RegisteredBranch) {
                $issues[] = ['field' => 'zefix_branch_uid', 'code' => 'zefix_uid_required'];
            }
        } elseif (! self::isUid($uid)) {
            $issues[] = ['field' => 'zefix_branch_uid', 'code' => 'zefix_uid_invalid'];
        }

        $qrIban = trim((string) ($branch['qr_iban'] ?? ''));

        if ($qrIban !== '' && ! QrIbanValidator::isQrIban($qrIban)) {
            $issues[] = ['field' => 'qr_iban', 'code' => 'qr_iban_invalid'];
        }

        return $issues;
    }

    public function validateSequence(array $sequence, array $branch, ?array $activity, array $takenSdiSeriesCodes): array
    {
        $issues = [];

        if ($activity !== null) {
            $issues[] = ['field' => 'separate_vat_activity_art36_id', 'code' => 'art36_not_applicable_ch'];
        }

        if (in_array((string) ($sequence['document_type'] ?? ''), [SequenceDocumentType::InternalTransferInvoice->value], true)) {
            $issues[] = ['field' => 'document_type', 'code' => 'internal_transfer_not_applicable_ch'];
        }

        return $issues;
    }

    public function resolveLetterhead(array $branch): array
    {
        $canton = strtoupper(trim((string) ($branch['canton_code'] ?? '')));
        $languages = self::CANTON_LANGUAGES[$canton] ?? ['de'];
        $language = (string) ($branch['default_language'] ?? '');
        $language = in_array($language, $languages, true) ? $language : $languages[0];
        $address = trim(implode(' ', array_filter([(string) ($branch['address_street'] ?? ''), trim((string) ($branch['address_postal_code'] ?? '').' '.(string) ($branch['address_city'] ?? ''))])));
        $registry = [
            'bur_ree' => $this->nullable($branch['bur_ree_establishment_id'] ?? null),
            'zefix_uid' => $this->nullable($branch['zefix_branch_uid'] ?? null),
            'canton' => $canton === '' ? null : $canton,
        ];

        $header = trim((string) ($branch['letterhead_header_html'] ?? ''));
        $footer = trim((string) ($branch['letterhead_footer_html'] ?? ''));

        return [
            'header_html' => $header !== '' ? $header : '<strong>'.$this->escape((string) ($branch['name'] ?? '')).'</strong><br>'.$this->escape($address),
            'footer_html' => $footer !== '' ? $footer : $this->escape(implode(' · ', array_filter([$registry['zefix_uid'], $registry['bur_ree']]))),
            'language' => $language,
            'qr_iban' => $this->nullable($branch['qr_iban'] ?? null) === null ? null : QrIbanValidator::normalize((string) $branch['qr_iban']),
            'bank_account_id' => $this->nullable($branch['bank_account_id'] ?? $branch['default_bank_account_id'] ?? null),
            'registry' => $registry,
        ];
    }

    public function documentTypeCode(SequenceDocumentType $type): ?string
    {
        return null;
    }

    /** BUR number (8 digits) or REE establishment number, with or without the CH prefix and separators. */
    public static function isBurReeNumber(string $value): bool
    {
        return preg_match('/^(?:CH)?\d{8,9}$/', strtoupper((string) preg_replace('/[\s.\-]/', '', $value))) === 1;
    }

    /** Swiss enterprise identification number: CHE-123.456.789, optionally followed by the VAT suffix (MWST / TVA / IVA). */
    public static function isUid(string $value): bool
    {
        return preg_match('/^CHE-\d{3}\.\d{3}\.\d{3}(?: (?:MWST|TVA|IVA|HR|RC|RF))?$/', strtoupper(trim($value))) === 1;
    }

    private function escape(string $value): string
    {
        return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
    }

    private function nullable(mixed $value): ?string
    {
        $text = trim((string) $value);

        return $text === '' ? null : $text;
    }
}
