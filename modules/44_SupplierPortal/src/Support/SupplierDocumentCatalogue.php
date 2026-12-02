<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Support;

use Modules\SupplierPortal\Enums\Criticality;

/**
 * The standard compliance templates of the supplier dossier: the documents a company asks its suppliers in Italy and
 * Switzerland, and the country independent ones. The English name is only a technical fallback; the labels and
 * descriptions the user sees are the SUPPLIER_QUALIFICATION.DOC.<CODE>.NAME / .DESCRIPTION translation keys.
 *
 * Only the documents every supplier of the country must have are BLOCKING by default; the ones that depend on the
 * activity of the supplier (DVR/POS, SOA, withholding F24 for contract work, posting declarations...) are WARNING and
 * the company raises them to BLOCKING for the right supplier category.
 *
 * @phpstan-type Template array{code: string, name: string, name_key: string, description_key: string, country: ?string, is_mandatory: bool, requires_expiry: bool, validity_days: ?int, alert_days: int, alert_thresholds: list<int>, criticality: string, legal_reference: ?string, issuing_authority: ?string}
 */
final class SupplierDocumentCatalogue
{
    /**
     * @return list<Template>
     */
    public static function all(): array
    {
        $blocking = Criticality::Blocking->value;
        $warning = Criticality::Warning->value;

        return [
            self::template('DURC', 'DURC (certificate of regular social security contributions)', 'IT', true, true, 120, [30, 15, 7], $blocking, 'D.M. 30 January 2015; D.Lgs. 36/2023 art. 94-96', 'INPS / INAIL / Casse Edili'),
            self::template('VISURA_CAMERALE', 'Visura camerale (chamber of commerce extract)', 'IT', true, true, 180, [30, 15, 7], $blocking, 'Art. 2188 Codice civile; L. 580/1993', 'Camera di Commercio (CCIAA)'),
            self::template('ANTIMAFIA', 'Certificato antimafia (anti-mafia certificate)', 'IT', false, true, 365, [45, 30, 15, 7], $warning, 'D.Lgs. 159/2011', 'Prefettura (BDNA)'),
            self::template('DVR_POS', 'DVR and POS (risk assessment and operational safety plan)', 'IT', false, false, null, [30, 15, 7], $warning, 'D.Lgs. 81/2008 art. 17, 26 and 96, All. XV', 'Datore di lavoro / RSPP'),
            self::template('SOA', 'SOA attestation (qualification for public works)', 'IT', false, true, 1825, [90, 60, 30, 15, 7], $warning, 'D.P.R. 207/2010; D.Lgs. 36/2023 All. II.12', 'Organismo di attestazione SOA'),
            self::template('F24_RITENUTE_APPALTI', 'F24 withholding tax payments for contract work', 'IT', false, true, 40, [15, 7], $warning, 'Art. 29 D.Lgs. 276/2003; art. 17-bis D.Lgs. 241/1997', 'Agenzia delle Entrate'),
            self::template('POLIZZA_RCT_RCO', 'RCT/RCO insurance policy (third party and employer liability)', 'IT', false, true, null, [30, 15, 7], $warning, 'Art. 1882 Codice civile; D.Lgs. 38/2000', 'Compagnia di assicurazione'),

            self::template('UID_EXTRACT', 'Swiss UID register extract', 'CH', true, true, 180, [30, 15, 7], $warning, 'UIDG (SR 431.03)', 'Bundesamt fuer Statistik (UID)'),
            self::template('HANDELSREGISTER_EXTRACT', 'Handelsregister extract (Swiss commercial register)', 'CH', true, true, 180, [30, 15, 7], $blocking, 'Art. 930 OR; HRegV (SR 221.411)', 'Handelsregisteramt des Kantons'),
            self::template('SOCIAL_INSURANCE_CH', 'Swiss social insurance compliance (AHV/SUVA)', 'CH', false, true, 365, [45, 30, 15, 7], $warning, 'AHVG (SR 831.10); UVG (SR 832.20)', 'Ausgleichskasse / SUVA'),
            self::template('BETREIBUNGSAUSZUG', 'Debt enforcement and bankruptcy register extract (Betreibungsauszug)', 'CH', true, true, 90, [30, 15, 7], $blocking, 'Art. 8a SchKG (SR 281.1)', 'Betreibungs- und Konkursamt'),
            self::template('AVS_AI_IPG', 'AVS/AI/IPG contribution certificate (AHV/IV/EO)', 'CH', true, true, 365, [30, 15, 7], $blocking, 'AHVG (SR 831.10); IVG (SR 831.20); EOG (SR 834.1)', 'Ausgleichskasse'),
            self::template('SUVA_LAINF', 'SUVA / LAINF accident insurance certificate (UVG)', 'CH', false, true, 365, [30, 15, 7], $warning, 'UVG (SR 832.20)', 'SUVA / Unfallversicherer'),
            self::template('LPP_PENSION', 'LPP occupational pension fund certificate (BVG)', 'CH', false, true, 365, [30, 15, 7], $warning, 'BVG (SR 831.40) art. 11', 'Vorsorgeeinrichtung'),
            self::template('POSTING_DECLARATION', 'Posted workers declaration (LDist / EntsG)', 'CH', false, true, 90, [15, 7], $warning, 'EntsG (SR 823.20); EntsV (SR 823.201)', 'Kantonale Arbeitsmarktbehoerde'),
            self::template('PROFESSIONAL_LIABILITY_CH', 'Professional liability insurance (RC professionale)', 'CH', false, true, null, [30, 15, 7], $warning, 'Art. 97 OR (SR 220)', 'Versicherungsgesellschaft'),

            self::template('INSURANCE_RC', 'Liability insurance certificate', null, true, true, null, [30, 15, 7], $blocking, 'Art. 1882 Codice civile; Art. 97 OR', 'Insurance company'),
            self::template('ISO_9001', 'ISO 9001 quality management certificate', null, false, true, null, [60, 30, 15, 7], $warning, 'ISO 9001:2015', 'Accredited certification body'),
            self::template('ISO_14001', 'ISO 14001 environmental management certificate', null, false, true, null, [60, 30, 15, 7], $warning, 'ISO 14001:2015', 'Accredited certification body'),
            self::template('ISO_45001', 'ISO 45001 occupational health and safety certificate', null, false, true, null, [60, 30, 15, 7], $warning, 'ISO 45001:2018', 'Accredited certification body'),
        ];
    }

    /**
     * The template of a code, or null.
     *
     * @return Template|null
     */
    public static function find(string $code): ?array
    {
        foreach (self::all() as $template) {
            if ($template['code'] === $code) {
                return $template;
            }
        }

        return null;
    }

    /**
     * @return list<string>
     */
    public static function codes(): array
    {
        return array_map(static fn (array $template): string => $template['code'], self::all());
    }

    /**
     * @param  list<int>  $steps
     * @return Template
     */
    private static function template(string $code, string $name, ?string $country, bool $mandatory, bool $requiresExpiry, ?int $validityDays, array $steps, string $criticality, ?string $legalReference, ?string $authority): array
    {
        return [
            'code' => $code,
            'name' => $name,
            'name_key' => "SUPPLIER_QUALIFICATION.DOC.{$code}.NAME",
            'description_key' => "SUPPLIER_QUALIFICATION.DOC.{$code}.DESCRIPTION",
            'country' => $country,
            'is_mandatory' => $mandatory,
            'requires_expiry' => $requiresExpiry,
            'validity_days' => $validityDays,
            'alert_days' => $steps[0],
            'alert_thresholds' => $steps,
            'criticality' => $criticality,
            'legal_reference' => $legalReference,
            'issuing_authority' => $authority,
        ];
    }
}
