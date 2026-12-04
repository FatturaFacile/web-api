<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the preferential origin certificate screen of the customs module (Epic 153): the menu entry, the page, the actions,
 * the field and column labels and the enumeration values the API reports (EUR.1, EUR-MED, A.TR, language pairs of the print).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * The names of the certificates (EUR.1, EUR-MED, A.TR) and the acronym HS stay untranslated.
 */
final class CustomsOriginCertificatesFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::navigation(), self::actions(), self::labels(), self::enumerations());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.CUSTOMS_ORIGIN_CERTIFICATES' => ['Certificati di origine preferenziale', 'Preferential origin certificates', 'Präferenzursprungszeugnisse', 'Certificats d\'origine préférentielle'],
            'CUSTOMS_CERT.PAGE' => ['Certificati di circolazione EUR.1, EUR-MED e A.TR', 'Movement certificates EUR.1, EUR-MED and A.TR', 'Warenverkehrsbescheinigungen EUR.1, EUR-MED und A.TR', 'Certificats de circulation EUR.1, EUR-MED et A.TR'],
            'CUSTOMS_CERT.TAB' => ['Certificati', 'Certificates', 'Bescheinigungen', 'Certificats'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'CUSTOMS_CERT.ACTION_NEW' => ['Emetti da fattura', 'Issue from invoice', 'Aus Rechnung ausstellen', 'Établir à partir d\'une facture'],
            'CUSTOMS_CERT.ACTION_PDF' => ['Stampa PDF', 'Print PDF', 'PDF drucken', 'Imprimer le PDF'],
            'CUSTOMS_CERT.ACTION_REPLACE' => ['Sostituisci', 'Replace', 'Ersetzen', 'Remplacer'],
            'CUSTOMS_CERT.ACTION_CANCEL' => ['Annulla certificato', 'Cancel certificate', 'Bescheinigung annullieren', 'Annuler le certificat'],
            'CUSTOMS_CERT.ACTION_ELIGIBILITY' => ['Verifica idoneità di una fattura', 'Check the eligibility of an invoice', 'Eignung einer Rechnung prüfen', 'Vérifier l\'éligibilité d\'une facture'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'CUSTOMS_CERT.F.INVOICE' => ['Fattura (ID)', 'Invoice (ID)', 'Rechnung (ID)', 'Facture (ID)'],
            'CUSTOMS_CERT.F.TYPE' => ['Tipo di certificato', 'Certificate type', 'Art der Bescheinigung', 'Type de certificat'],
            'CUSTOMS_CERT.F.NUMBER' => ['Numero certificato', 'Certificate number', 'Bescheinigungsnummer', 'Numéro du certificat'],
            'CUSTOMS_CERT.F.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'CUSTOMS_CERT.F.CONSIGNEE' => ['Destinatario', 'Consignee', 'Empfänger', 'Destinataire'],
            'CUSTOMS_CERT.F.DESTINATION' => ['Paese di destinazione', 'Destination country', 'Bestimmungsland', 'Pays de destination'],
            'CUSTOMS_CERT.F.INVOICE_NUMBER' => ['Numero fattura', 'Invoice number', 'Rechnungsnummer', 'Numéro de facture'],
            'CUSTOMS_CERT.F.AGREEMENT' => ['Accordo', 'Agreement', 'Abkommen', 'Accord'],
            'CUSTOMS_CERT.F.ISSUED_ON' => ['Data di emissione', 'Issue date', 'Ausstellungsdatum', 'Date de délivrance'],
            'CUSTOMS_CERT.F.VALID_UNTIL' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu\'au'],
            'CUSTOMS_CERT.F.EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'CUSTOMS_CERT.F.LINES' => ['Righe', 'Lines', 'Positionen', 'Lignes'],
            'CUSTOMS_CERT.F.SEARCH' => ['Cerca per numero o destinatario', 'Search by number or consignee', 'Nach Nummer oder Empfänger suchen', 'Rechercher par numéro ou destinataire'],
            'CUSTOMS_CERT.F.DECLARATION' => ['Dichiarazione doganale (ID)', 'Customs declaration (ID)', 'Zollanmeldung (ID)', 'Déclaration en douane (ID)'],
            'CUSTOMS_CERT.F.AUTHORITY' => ['Autorità di rilascio', 'Issuing authority', 'Ausstellende Behörde', 'Autorité de délivrance'],
            'CUSTOMS_CERT.F.PLACE' => ['Luogo di rilascio', 'Place of issue', 'Ausstellungsort', 'Lieu de délivrance'],
            'CUSTOMS_CERT.F.TRANSPORT' => ['Dati del trasporto', 'Transport details', 'Beförderungsangaben', 'Données du transport'],
            'CUSTOMS_CERT.F.REMARKS' => ['Osservazioni', 'Remarks', 'Bemerkungen', 'Observations'],
            'CUSTOMS_CERT.F.LINE_ITEM' => ['Riga di fattura (ID)', 'Invoice line (ID)', 'Rechnungsposition (ID)', 'Ligne de facture (ID)'],
            'CUSTOMS_CERT.F.HS_CODE' => ['Voce SA', 'HS code', 'HS-Code', 'Code SH'],
            'CUSTOMS_CERT.F.CRITERION' => ['Criterio di origine', 'Origin criterion', 'Ursprungskriterium', 'Critère d\'origine'],
            'CUSTOMS_CERT.F.CRITERION_DETAIL' => ['Dettaglio del criterio', 'Criterion detail', 'Detail zum Kriterium', 'Détail du critère'],
            'CUSTOMS_CERT.F.GROSS_WEIGHT' => ['Peso lordo (kg)', 'Gross mass (kg)', 'Rohmasse (kg)', 'Masse brute (kg)'],
            'CUSTOMS_CERT.F.REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'CUSTOMS_CERT.F.LANGUAGE' => ['Lingue della stampa', 'Print languages', 'Sprachen des Ausdrucks', 'Langues de l\'impression'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'RES.V.eur1' => ['EUR.1', 'EUR.1', 'EUR.1', 'EUR.1'],
            'RES.V.eur_med' => ['EUR-MED', 'EUR-MED', 'EUR-MED', 'EUR-MED'],
            'RES.V.atr' => ['A.TR', 'A.TR', 'A.TR', 'A.TR'],
            'RES.V.it_en' => ['Italiano e inglese', 'Italian and English', 'Italienisch und Englisch', 'Italien et anglais'],
            'RES.V.it_de' => ['Italiano e tedesco', 'Italian and German', 'Italienisch und Deutsch', 'Italien et allemand'],
            'RES.V.it_fr' => ['Italiano e francese', 'Italian and French', 'Italienisch und Französisch', 'Italien et français'],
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
