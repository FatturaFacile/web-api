<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings served by the API for the shared fiscal engine (Mod 107): navigation, the rule table (types, VAT rate codes, scopes), the
 * preventive XML schema check (schema names), the Swiss VAT declaration flow (steps and forms 050 / 051 / 052) and the eBill issuers.
 * Each entry is [it, en, de, fr]. Legal acronyms (MWST, ESTV, VStG, SDI, XBRL, pagoPA) stay untranslated.
 */
final class FiscalEngineFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.FISCAL_ENGINE' => ['Motore fiscale', 'Fiscal engine', 'Steuer-Engine', 'Moteur fiscal'],
            'NAV.FISCAL_ENGINE_RULES' => ['Regole fiscali', 'Fiscal rules', 'Steuerregeln', 'Règles fiscales'],
            'NAV.FISCAL_ENGINE_XML_CHECK' => ['Verifica schema XML', 'XML schema check', 'XML-Schemaprüfung', 'Contrôle du schéma XML'],
            'FISCALENG.RULE_TYPE.vat_rate' => ['Aliquota IVA', 'VAT rate', 'Mehrwertsteuersatz', 'Taux de TVA'],
            'FISCALENG.RULE_TYPE.vat_box' => ['Casella del modulo IVA', 'VAT form box', 'Ziffer der MWST-Abrechnung', 'Case du décompte TVA'],
            'FISCALENG.RULE_TYPE.stamp_duty' => ['Imposta di bollo', 'Stamp duty', 'Stempelabgabe', 'Droit de timbre'],
            'FISCALENG.RULE_TYPE.withholding_tax' => ['Ritenuta alla fonte', 'Withholding tax', 'Quellensteuer', 'Retenue à la source'],
            'FISCALENG.RULE_TYPE.deadline' => ['Scadenza', 'Deadline', 'Frist', 'Délai'],
            'FISCALENG.SCOPE.global' => ['Valore legale (globale)', 'Statutory value (global)', 'Gesetzlicher Wert (global)', 'Valeur légale (globale)'],
            'FISCALENG.SCOPE.company' => ['Regola dell’azienda', 'Company rule', 'Regel des Unternehmens', 'Règle de l’entreprise'],
            'FISCALENG.VAT_CODE.standard' => ['Aliquota normale', 'Standard rate', 'Normalsatz', 'Taux normal'],
            'FISCALENG.VAT_CODE.reduced' => ['Aliquota ridotta', 'Reduced rate', 'Reduzierter Satz', 'Taux réduit'],
            'FISCALENG.VAT_CODE.accommodation' => ['Aliquota speciale alloggio', 'Accommodation rate', 'Sondersatz Beherbergung', 'Taux spécial hébergement'],
            'FISCALENG.VAT_CODE.super_reduced' => ['Aliquota super ridotta', 'Super-reduced rate', 'Stark reduzierter Satz', 'Taux super-réduit'],
            'FISCALENG.VAT_CODE.minimum' => ['Aliquota minima', 'Minimum rate', 'Mindestsatz', 'Taux minimum'],
            'FISCALENG.FIELD.valid_from' => ['Valida dal', 'Valid from', 'Gültig ab', 'Valable dès'],
            'FISCALENG.FIELD.valid_to' => ['Valida fino al', 'Valid to', 'Gültig bis', 'Valable jusqu’au'],
            'FISCALENG.FIELD.legal_reference' => ['Riferimento normativo', 'Legal reference', 'Rechtsgrundlage', 'Référence légale'],
            'FISCALENG.SCHEMA.fatturapa' => ['FatturaPA (SDI)', 'FatturaPA (SDI)', 'FatturaPA (SDI)', 'FatturaPA (SDI)'],
            'FISCALENG.SCHEMA.lipe' => ['Comunicazione LIPE', 'LIPE communication', 'LIPE-Mitteilung', 'Communication LIPE'],
            'FISCALENG.SCHEMA.suissetax' => ['Dichiarazione IVA SuisseTax', 'SuisseTax VAT declaration', 'SuisseTax-MWST-Abrechnung', 'Décompte TVA SuisseTax'],
            'FISCALENG.SCHEMA.ebill' => ['Fattura eBill svizzera', 'Swiss eBill invoice', 'Schweizer eBill-Rechnung', 'Facture eBill suisse'],
            'FISCALENG.SCHEMA.pain.001' => ['Bonifico ISO 20022 (pain.001)', 'ISO 20022 credit transfer (pain.001)', 'ISO-20022-Überweisung (pain.001)', 'Virement ISO 20022 (pain.001)'],
            'FISCALENG.SCHEMA.pain.008' => ['Addebito diretto ISO 20022 (pain.008)', 'ISO 20022 direct debit (pain.008)', 'ISO-20022-Lastschrift (pain.008)', 'Prélèvement ISO 20022 (pain.008)'],
            'FISCALENG.SCHEMA.pagopa-rt' => ['Ricevuta telematica pagoPA', 'pagoPA telematic receipt', 'pagoPA-Quittung', 'Reçu télématique pagoPA'],
            'FISCALENG.SCHEMA.pagopa-fdr' => ['Flusso di rendicontazione pagoPA', 'pagoPA reporting flow', 'pagoPA-Abrechnungsfluss', 'Flux de rapprochement pagoPA'],
            'FISCALENG.SCHEMA.xbrl' => ['Istanza XBRL del bilancio', 'XBRL financial statements instance', 'XBRL-Instanz der Jahresrechnung', 'Instance XBRL des comptes annuels'],
            'FISCALENG.PREFLIGHT.valid' => ['Il documento è conforme allo schema.', 'The document complies with the schema.', 'Das Dokument entspricht dem Schema.', 'Le document est conforme au schéma.'],
            'FISCALENG.PREFLIGHT.invalid' => ['Il documento non è conforme allo schema.', 'The document does not comply with the schema.', 'Das Dokument entspricht nicht dem Schema.', 'Le document n’est pas conforme au schéma.'],
            'FISCALENG.PREFLIGHT.not_checked' => ['Controllo disattivato per questo schema.', 'Check switched off for this schema.', 'Prüfung für dieses Schema deaktiviert.', 'Contrôle désactivé pour ce schéma.'],
            'SWISSVAT.FLOW.prepare' => ['Prepara', 'Prepare', 'Vorbereiten', 'Préparer'],
            'SWISSVAT.FLOW.validate' => ['Valida', 'Validate', 'Validieren', 'Valider'],
            'SWISSVAT.FLOW.finalize' => ['Finalizza', 'Finalize', 'Abschliessen', 'Finaliser'],
            'SWISSVAT.FLOW.export' => ['Esporta XML', 'Export XML', 'XML exportieren', 'Exporter le XML'],
            'SWISSVAT.FORM.050' => ['Modulo 050 (metodo effettivo)', 'Form 050 (effective method)', 'Formular 050 (effektive Methode)', 'Formulaire 050 (méthode effective)'],
            'SWISSVAT.FORM.051' => ['Modulo 051 (aliquota saldo, una aliquota)', 'Form 051 (Saldosteuersatz, one rate)', 'Formular 051 (Saldosteuersatz, ein Satz)', 'Formulaire 051 (taux de la dette fiscale nette, un taux)'],
            'SWISSVAT.FORM.052' => ['Modulo 052 (aliquota saldo, due aliquote)', 'Form 052 (Saldosteuersatz, two rates)', 'Formular 052 (Saldosteuersatz, zwei Sätze)', 'Formulaire 052 (taux de la dette fiscale nette, deux taux)'],
            'EBILL_ISSUER.TITLE' => ['Emittenti eBill', 'eBill issuers', 'eBill-Rechnungssteller', 'Émetteurs eBill'],
            'EBILL_ISSUER.DEFAULT' => ['Emittente predefinito', 'Default issuer', 'Standard-Rechnungssteller', 'Émetteur par défaut'],
            'EBILL_ISSUER.NAME' => ['Nome emittente', 'Issuer name', 'Name des Rechnungsstellers', 'Nom de l’émetteur'],
            'EBILL_ISSUER.SELECT' => ['Invia con l’emittente', 'Send with issuer', 'Mit Rechnungssteller senden', 'Envoyer avec l’émetteur'],
            'EBILL_ISSUER.MAKE_DEFAULT' => ['Imposta come predefinito', 'Make default', 'Als Standard festlegen', 'Définir par défaut'],
            'VST.TITLE' => ['Imposta preventiva (35%)', 'Withholding tax (35%)', 'Verrechnungssteuer (35%)', 'Impôt anticipé (35%)'],
            'VST.DECLARATION' => ['Dichiarazione dividendi (modulo 103 / 102)', 'Dividend declaration (form 103 / 102)', 'Dividendendeklaration (Formular 103 / 102)', 'Déclaration de dividendes (formulaire 103 / 102)'],
            'VST.REFUND_CLAIM' => ['Richiesta di rimborso (modulo 25)', 'Refund claim (form 25)', 'Rückerstattungsantrag (Formular 25)', 'Demande de remboursement (formulaire 25)'],
            'VST.PAYMENT_DEADLINE' => ['Scadenza di pagamento (30 giorni)', 'Payment deadline (30 days)', 'Zahlungsfrist (30 Tage)', 'Délai de paiement (30 jours)'],
            'VST.CLAIM_DEADLINE' => ['Scadenza del diritto al rimborso', 'Refund entitlement expiry', 'Ablauf des Rückerstattungsanspruchs', 'Échéance du droit au remboursement'],
            'VST.DAYS_REMAINING' => ['Giorni rimanenti', 'Days remaining', 'Verbleibende Tage', 'Jours restants'],
            'VST.OVERDUE' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }
}
