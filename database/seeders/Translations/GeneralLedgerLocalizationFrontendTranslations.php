<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * General ledger localization UI strings (lettering, country VAT returns, DATEV, US sales tax and 1099, Swiss MWST
 * and Italian LIPE settlement, shell navigation) across it, en, de, fr.
 * Each entry is [it, en, de, fr]; the Italian dictionary serves it-CH and it-IT, German de-CH, French fr-CH.
 */
final class GeneralLedgerLocalizationFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return self::navigation()
            + self::lettering()
            + self::countryReturns()
            + self::usTaxAndForm1099()
            + self::vatSettlement()
            + self::vatBoxes();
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

        $out = [];
        foreach (self::definitions() as $key => $row) {
            $out[$key] = $row[$index];
        }

        return $out;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'GL.NAV_CONTROLS' => ['Controlli', 'Controls', 'Kontrollen', 'Contrôles'],
            'GL.NAV_COUNTRY_RETURNS' => ['Dichiarazioni IVA estere', 'Country VAT returns', 'Länder-USt-Erklärungen', 'Déclarations TVA par pays'],
            'GL.NAV_FISCAL' => ['Fiscale', 'Fiscal', 'Steuern', 'Fiscalité'],
            'GL.NAV_LETTERING' => ['Lettratura', 'Lettering', 'Ausgleichszeichen', 'Lettrage'],
            'GL.NAV_STATEMENTS_EXTRA' => ['Altri prospetti', 'Other statements', 'Weitere Auswertungen', 'Autres états'],
            'GL.NAV_VAT_SETTINGS' => ['Impostazioni IVA', 'VAT settings', 'MwSt-Einstellungen', 'Paramètres TVA'],
            'GL.NAV_VAT_SETTLEMENT' => ['Liquidazione IVA', 'VAT settlement', 'MwSt-Abrechnung', 'Décompte TVA'],
            'TR.NAV_ADVANCED' => ['Avanzate', 'Advanced', 'Erweitert', 'Avancé'],
            'RES.PAGE.GL_CONTROLS' => ['Controlli di contabilità generale e lettratura delle partite', 'General ledger controls and item lettering', 'Hauptbuchkontrollen und Ausgleich offener Posten', 'Contrôles de comptabilité générale et lettrage des écritures'],
            'RES.PAGE.GL_STATEMENTS' => ['Prospetti contabili aggiuntivi', 'Additional ledger statements', 'Zusätzliche Hauptbuchauswertungen', 'États comptables complémentaires'],
            'RES.PAGE.GL_TAX' => ['Imposte indirette: liquidazione IVA, dichiarazioni estere e imposta sulle vendite USA', 'Indirect taxes: VAT settlement, country returns and US sales tax', 'Indirekte Steuern: MwSt-Abrechnung, Länder-Erklärungen und US-Sales-Tax', 'Impôts indirects : décompte TVA, déclarations par pays et sales tax américaine'],
            'RES.PAGE.TREASURY_ADVANCED' => ['Operazioni avanzate di tesoreria', 'Advanced treasury operations', 'Erweiterte Treasury-Vorgänge', 'Opérations de trésorerie avancées'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function lettering(): array
    {
        return [
            'GL.LETTER_TITLE' => ['Lettratura delle partite', 'Item lettering', 'Ausgleich offener Posten', 'Lettrage des écritures'],
            'GL.LETTER_HINT' => ['Seleziona le righe di un conto che si compensano a saldo zero e assegna loro un codice di lettratura.', 'Select the lines of an account that offset to a zero balance and assign them a lettering code.', 'Wählen Sie Zeilen eines Kontos, die sich auf null ausgleichen, und weisen Sie ihnen einen Ausgleichscode zu.', 'Sélectionnez les lignes d’un compte qui s’équilibrent à zéro et attribuez-leur un code de lettrage.'],
            'GL.LETTER_LOAD' => ['Carica righe aperte', 'Load open lines', 'Offene Zeilen laden', 'Charger les lignes ouvertes'],
            'GL.LETTER_ACCOUNT' => ['Conto', 'Account', 'Konto', 'Compte'],
            'GL.LETTER_CODE' => ['Codice lettratura', 'Lettering code', 'Ausgleichscode', 'Code de lettrage'],
            'GL.LETTER_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'GL.LETTER_ENTRY' => ['Registrazione', 'Entry', 'Buchung', 'Écriture'],
            'GL.LETTER_DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Libellé'],
            'GL.LETTER_DEBIT' => ['Dare', 'Debit', 'Soll', 'Débit'],
            'GL.LETTER_CREDIT' => ['Avere', 'Credit', 'Haben', 'Crédit'],
            'GL.LETTER_SELECT' => ['Seleziona riga', 'Select line', 'Zeile auswählen', 'Sélectionner la ligne'],
            'GL.LETTER_SELECTED' => ['{count} righe selezionate', '{count} lines selected', '{count} Zeilen ausgewählt', '{count} lignes sélectionnées'],
            'GL.LETTER_BALANCE' => ['Saldo selezione', 'Selection balance', 'Saldo der Auswahl', 'Solde de la sélection'],
            'GL.LETTER_ON' => ['Lettrato il', 'Lettered on', 'Ausgeglichen am', 'Lettré le'],
            'GL.LETTER_ACTION' => ['Assegna lettratura', 'Apply lettering', 'Ausgleich buchen', 'Appliquer le lettrage'],
            'GL.LETTER_DONE' => ['Lettratura {code} assegnata.', 'Lettering {code} applied.', 'Ausgleich {code} gebucht.', 'Lettrage {code} appliqué.'],
            'GL.LETTER_LIST' => ['Lettrature registrate', 'Recorded letterings', 'Erfasste Ausgleiche', 'Lettrages enregistrés'],
            'GL.LETTER_LINES' => ['Righe', 'Lines', 'Zeilen', 'Lignes'],
            'GL.LETTER_REMOVE_CONFIRM' => ['Rimuovere questa lettratura? Le righe torneranno aperte.', 'Remove this lettering? The lines will become open again.', 'Diesen Ausgleich aufheben? Die Zeilen werden wieder offen.', 'Supprimer ce lettrage ? Les lignes redeviendront ouvertes.'],
            'GL.LETTER_REMOVED' => ['Lettratura rimossa.', 'Lettering removed.', 'Ausgleich aufgehoben.', 'Lettrage supprimé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function countryReturns(): array
    {
        return [
            'GL.RET_TAB_CA3' => ['CA3 (Francia)', 'CA3 (France)', 'CA3 (Frankreich)', 'CA3 (France)'],
            'GL.RET_TAB_MODELO303' => ['Modelo 303 (Spagna)', 'Modelo 303 (Spain)', 'Modelo 303 (Spanien)', 'Modelo 303 (Espagne)'],
            'GL.RET_TAB_USTVA' => ['UStVA (Germania)', 'UStVA (Germany)', 'UStVA (Deutschland)', 'UStVA (Allemagne)'],
            'GL.RET_HINT_CA3' => ['Dichiarazione mensile francese di TVA (formulario CA3).', 'French monthly VAT return (form CA3).', 'Französische monatliche Umsatzsteuererklärung (Formular CA3).', 'Déclaration mensuelle de TVA française (formulaire CA3).'],
            'GL.RET_HINT_MODELO303' => ['Autoliquidazione trimestrale spagnola dell’IVA (Modelo 303).', 'Spanish quarterly VAT self-assessment (Modelo 303).', 'Spanische vierteljährliche Mehrwertsteuer-Selbstveranlagung (Modelo 303).', 'Autoliquidation trimestrielle espagnole de la TVA (Modelo 303).'],
            'GL.RET_HINT_USTVA' => ['Voranmeldung tedesca dell’imposta sul valore aggiunto (UStVA).', 'German advance VAT return (UStVA).', 'Deutsche Umsatzsteuer-Voranmeldung (UStVA).', 'Déclaration préalable de TVA allemande (UStVA).'],
            'GL.RET_YEAR' => ['Anno', 'Year', 'Jahr', 'Année'],
            'GL.RET_PERIOD' => ['Periodo', 'Period', 'Periode', 'Période'],
            'GL.RET_QUARTER' => ['Trimestre {number}', 'Quarter {number}', 'Quartal {number}', 'Trimestre {number}'],
            'GL.RET_RUN' => ['Calcola', 'Calculate', 'Berechnen', 'Calculer'],
            'GL.RET_EXPORT' => ['Esporta', 'Export', 'Exportieren', 'Exporter'],
            'GL.RET_BOX' => ['Casella', 'Box', 'Feld', 'Case'],
            'GL.RET_BOX_LABEL' => ['Descrizione', 'Description', 'Bezeichnung', 'Libellé'],
            'GL.RET_AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'GL.RET_VAT_DUE' => ['IVA dovuta', 'VAT due', 'Geschuldete Umsatzsteuer', 'TVA due'],
            'GL.RET_VAT_CREDIT' => ['Credito IVA', 'VAT credit', 'Umsatzsteuerguthaben', 'Crédit de TVA'],
            'GL.RET_PREVIOUS_CREDIT' => ['Credito del periodo precedente', 'Credit from previous period', 'Guthaben aus Vorperiode', 'Crédit de la période précédente'],
            'GL.RET_390_TITLE' => ['Riepilogo annuale IVA Spagna (Modelo 390)', 'Spanish annual VAT summary (Modelo 390)', 'Spanische jährliche USt-Zusammenfassung (Modelo 390)', 'Récapitulatif annuel de TVA espagnol (Modelo 390)'],
            'GL.RET_390_HINT' => ['Somma i quattro Modelo 303 dell’anno in un unico riepilogo annuale.', 'Sums the four Modelo 303 returns of the year into one annual summary.', 'Fasst die vier Modelo-303-Erklärungen des Jahres zu einer Jahreszusammenfassung zusammen.', 'Cumule les quatre déclarations Modelo 303 de l’année en un récapitulatif annuel.'],
            'GL.RET_ANNUAL' => ['Genera riepilogo annuale', 'Generate annual summary', 'Jahreszusammenfassung erzeugen', 'Générer le récapitulatif annuel'],
            'GL.RET_DATEV_TITLE' => ['Esportazione DATEV (Germania)', 'DATEV export (Germany)', 'DATEV-Export (Deutschland)', 'Export DATEV (Allemagne)'],
            'GL.RET_DATEV_HINT' => ['Esporta le registrazioni del periodo nel formato DATEV Buchungsstapel per il consulente fiscale.', 'Exports the period entries in the DATEV Buchungsstapel format for the tax consultant.', 'Exportiert die Buchungen des Zeitraums im DATEV-Buchungsstapel-Format für den Steuerberater.', 'Exporte les écritures de la période au format DATEV Buchungsstapel pour le conseiller fiscal.'],
            'GL.RET_DATEV_CONSULTANT' => ['Numero consulente', 'Consultant number', 'Beraternummer', 'Numéro de conseiller'],
            'GL.RET_DATEV_CLIENT' => ['Numero cliente', 'Client number', 'Mandantennummer', 'Numéro de client'],
            'GL.RET_DATEV_ACCOUNT_LENGTH' => ['Lunghezza conti', 'Account length', 'Sachkontenlänge', 'Longueur des comptes'],
            'GL.RET_DATEV_EXPORT' => ['Esporta DATEV', 'Export DATEV', 'DATEV exportieren', 'Exporter DATEV'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function usTaxAndForm1099(): array
    {
        return [
            'GL.T1099_DELETE_RECIPIENT_CONFIRM' => ['Eliminare questo destinatario 1099?', 'Delete this 1099 recipient?', 'Diesen 1099-Empfänger löschen?', 'Supprimer ce bénéficiaire 1099 ?'],
            'GL.T1099_EDIT_PAYMENT' => ['Modifica pagamento', 'Edit payment', 'Zahlung bearbeiten', 'Modifier le paiement'],
            'GL.T1099_EDIT_RECIPIENT' => ['Modifica destinatario', 'Edit recipient', 'Empfänger bearbeiten', 'Modifier le bénéficiaire'],
            'GL.T1099_LINKED' => ['Collegato a fornitore', 'Linked to supplier', 'Mit Lieferant verknüpft', 'Lié au fournisseur'],
            'GL.T1099_SUPPLIER_PAYMENT' => ['Pagamento fornitore', 'Supplier payment', 'Lieferantenzahlung', 'Paiement fournisseur'],
            'GL.T1099_SUPPLIER_PAYMENT_HINT' => ['Collega un pagamento fornitore esistente invece di inserire l’importo a mano.', 'Link an existing supplier payment instead of entering the amount by hand.', 'Verknüpfen Sie eine vorhandene Lieferantenzahlung, statt den Betrag manuell einzugeben.', 'Liez un paiement fournisseur existant au lieu de saisir le montant à la main.'],
            'GL.T1099_TIN_KEEP' => ['Lascia vuoto per mantenere il TIN attuale', 'Leave blank to keep the current TIN', 'Leer lassen, um die aktuelle TIN beizubehalten', 'Laisser vide pour conserver le TIN actuel'],
            'GL.US_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'GL.US_CANCEL_EDIT' => ['Annulla modifica', 'Cancel edit', 'Bearbeitung abbrechen', 'Annuler la modification'],
            'GL.US_SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'GL.US_DELETED' => ['Elemento eliminato.', 'Item deleted.', 'Eintrag gelöscht.', 'Élément supprimé.'],
            'GL.US_DELETE_CONFIRM' => ['Eliminare questo elemento?', 'Delete this item?', 'Diesen Eintrag löschen?', 'Supprimer cet élément ?'],
            'GL.US_EDIT_JURISDICTION' => ['Modifica giurisdizione', 'Edit jurisdiction', 'Jurisdiktion bearbeiten', 'Modifier la juridiction'],
            'GL.US_EDIT_NEXUS' => ['Modifica nexus', 'Edit nexus', 'Nexus bearbeiten', 'Modifier le nexus'],
            'GL.US_EDIT_RATE' => ['Modifica aliquota', 'Edit rate', 'Satz bearbeiten', 'Modifier le taux'],
            'GL.US_EFFECTIVE_TO' => ['Valida fino al', 'Effective to', 'Gültig bis', 'Valable jusqu’au'],
            'GL.US_RATES' => ['Aliquote', 'Rates', 'Sätze', 'Taux'],
            'GL.US_PRELOAD' => ['Precarica giurisdizioni', 'Preload jurisdictions', 'Jurisdiktionen vorladen', 'Précharger les juridictions'],
            'GL.US_PRELOAD_HINT' => ['Carica gli stati USA e le aliquote statali standard in un colpo solo.', 'Loads the US states and their standard state rates in one step.', 'Lädt die US-Bundesstaaten und deren Standardsätze in einem Schritt.', 'Charge les États américains et leurs taux standard en une seule fois.'],
            'GL.US_PRELOAD_DONE' => ['{created} giurisdizioni create, {skipped} già presenti.', '{created} jurisdictions created, {skipped} already present.', '{created} Jurisdiktionen angelegt, {skipped} bereits vorhanden.', '{created} juridictions créées, {skipped} déjà présentes.'],
            'GL.US_LOOKUP' => ['Verifica aliquota', 'Rate lookup', 'Satzabfrage', 'Recherche de taux'],
            'GL.US_LOOKUP_HINT' => ['Calcola l’aliquota combinata per un indirizzo di destinazione.', 'Calculates the combined rate for a destination address.', 'Berechnet den kombinierten Satz für eine Lieferadresse.', 'Calcule le taux combiné pour une adresse de destination.'],
            'GL.US_LOOKUP_ACTION' => ['Cerca aliquota', 'Look up rate', 'Satz abfragen', 'Rechercher le taux'],
            'GL.US_NO_NEXUS_INFO' => ['Nessun nexus attivo in questa giurisdizione: l’imposta non viene applicata.', 'No active nexus in this jurisdiction: tax is not applied.', 'Kein aktiver Nexus in dieser Jurisdiktion: Es wird keine Steuer erhoben.', 'Aucun nexus actif dans cette juridiction : la taxe n’est pas appliquée.'],
            'GL.US_CERTIFICATES' => ['Certificati di esenzione', 'Exemption certificates', 'Befreiungsbescheinigungen', 'Certificats d’exemption'],
            'GL.US_CERTIFICATES_HINT' => ['Registra i certificati di esenzione dei clienti per escludere l’imposta dalle vendite.', 'Record customer exemption certificates to exclude tax from sales.', 'Erfassen Sie Befreiungsbescheinigungen von Kunden, um Verkäufe steuerfrei zu stellen.', 'Enregistrez les certificats d’exemption des clients pour exclure la taxe des ventes.'],
            'GL.US_CERT_ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'GL.US_CERT_ADD' => ['Aggiungi certificato', 'Add certificate', 'Bescheinigung hinzufügen', 'Ajouter un certificat'],
            'GL.US_CERT_EDIT' => ['Modifica certificato', 'Edit certificate', 'Bescheinigung bearbeiten', 'Modifier le certificat'],
            'GL.US_CERT_ALL_JURISDICTIONS' => ['Tutte le giurisdizioni', 'All jurisdictions', 'Alle Jurisdiktionen', 'Toutes les juridictions'],
            'GL.US_CERT_EXPIRES_ON' => ['Scade il', 'Expires on', 'Läuft ab am', 'Expire le'],
            'GL.US_CERT_ISSUED_ON' => ['Emesso il', 'Issued on', 'Ausgestellt am', 'Émis le'],
            'GL.US_CERT_NUMBER' => ['Numero certificato', 'Certificate number', 'Bescheinigungsnummer', 'Numéro de certificat'],
            'GL.US_CERT_REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'GL.US_CERT_REASON_RESALE' => ['Rivendita', 'Resale', 'Wiederverkauf', 'Revente'],
            'GL.US_CERT_REASON_GOVERNMENT' => ['Ente pubblico', 'Government', 'Öffentliche Hand', 'Administration publique'],
            'GL.US_CERT_REASON_NONPROFIT' => ['Ente non profit', 'Nonprofit', 'Gemeinnützig', 'Organisme à but non lucratif'],
            'GL.US_CERT_REASON_MANUFACTURING' => ['Produzione', 'Manufacturing', 'Fertigung', 'Fabrication'],
            'GL.US_CERT_REASON_AGRICULTURAL' => ['Agricoltura', 'Agricultural', 'Landwirtschaft', 'Agriculture'],
            'GL.US_CERT_REASON_OTHER' => ['Altro', 'Other', 'Sonstiges', 'Autre'],
            'GL.US_CUSTOMER' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'GL.US_EXEMPT' => ['Esente', 'Exempt', 'Befreit', 'Exonéré'],
            'GL.US_EXEMPT_ALL' => ['Esente da ogni imposta', 'Exempt from all tax', 'Von jeder Steuer befreit', 'Exonéré de toute taxe'],
            'GL.US_EXEMPT_TAX' => ['Imposta esentata', 'Exempted tax', 'Befreite Steuer', 'Taxe exonérée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function vatSettlement(): array
    {
        return [
            'GL.VAT_TITLE' => ['Liquidazione IVA del periodo', 'Period VAT settlement', 'MwSt-Abrechnung der Periode', 'Décompte TVA de la période'],
            'GL.VAT_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'GL.VAT_YEAR' => ['Anno', 'Year', 'Jahr', 'Année'],
            'GL.VAT_PERIOD' => ['Periodo', 'Period', 'Periode', 'Période'],
            'GL.VAT_PERIOD_TYPE' => ['Periodicità', 'Periodicity', 'Periodizität', 'Périodicité'],
            'GL.VAT_PERIODICITY' => ['Periodicità di rendicontazione (AFC/ESTV)', 'Reporting periodicity (AFC/ESTV)', 'Abrechnungsperiode (ESTV)', 'Périodicité du décompte (AFC)'],
            'GL.VAT_PERIOD_MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
            'GL.VAT_PERIOD_QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
            'GL.VAT_PERIOD_SEMIANNUAL' => ['Semestrale', 'Semiannual', 'Halbjährlich', 'Semestrielle'],
            'GL.VAT_PREVIEW' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'GL.VAT_PREVIEW_FAILED' => ['Impossibile calcolare l’anteprima della liquidazione.', 'The settlement preview could not be calculated.', 'Die Vorschau der Abrechnung konnte nicht berechnet werden.', 'L’aperçu du décompte n’a pas pu être calculé.'],
            'GL.VAT_LOCK' => ['Blocca periodo', 'Lock period', 'Periode sperren', 'Verrouiller la période'],
            'GL.VAT_LOCK_CONFIRM' => ['Bloccare il periodo? Il calcolo sarà congelato e non più modificabile.', 'Lock the period? The calculation will be frozen and can no longer be changed.', 'Periode sperren? Die Berechnung wird eingefroren und ist nicht mehr änderbar.', 'Verrouiller la période ? Le calcul sera figé et ne pourra plus être modifié.'],
            'GL.VAT_LOCK_SUCCESS' => ['Periodo bloccato.', 'Period locked.', 'Periode gesperrt.', 'Période verrouillée.'],
            'GL.VAT_LOCK_FAILED' => ['Impossibile bloccare il periodo.', 'The period could not be locked.', 'Die Periode konnte nicht gesperrt werden.', 'La période n’a pas pu être verrouillée.'],
            'GL.VAT_LOCKED' => ['Bloccato', 'Locked', 'Gesperrt', 'Verrouillé'],
            'GL.VAT_LOCKED_PERIODS' => ['Periodi bloccati', 'Locked periods', 'Gesperrte Perioden', 'Périodes verrouillées'],
            'GL.VAT_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'GL.VAT_STATUS_DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'GL.VAT_STATUS_CLOSED' => ['Chiuso', 'Closed', 'Abgeschlossen', 'Clôturé'],
            'GL.VAT_STATUS_FILED' => ['Presentato', 'Filed', 'Eingereicht', 'Déposé'],
            'GL.VAT_STATUS_LOCKED' => ['Bloccato', 'Locked', 'Gesperrt', 'Verrouillé'],
            'GL.VAT_EXPORT_XML' => ['Esporta XML', 'Export XML', 'XML exportieren', 'Exporter XML'],
            'GL.VAT_EXPORT_PDF' => ['Esporta PDF', 'Export PDF', 'PDF exportieren', 'Exporter PDF'],
            'GL.VAT_EXPORT_FAILED' => ['Esportazione non riuscita.', 'The export failed.', 'Der Export ist fehlgeschlagen.', 'L’exportation a échoué.'],
            'GL.VAT_REGIME' => ['Regime', 'Regime', 'Methode', 'Régime'],
            'GL.VAT_REGIME_EFFECTIVE' => ['Metodo effettivo', 'Effective method', 'Effektive Methode', 'Méthode effective'],
            'GL.VAT_REGIME_NET_TAX_RATE' => ['Aliquota saldo', 'Net tax rate', 'Saldosteuersatz', 'Taux de la dette fiscale nette'],
            'GL.VAT_REGIME_FLAT_TAX_RATE' => ['Aliquota forfettaria', 'Flat tax rate', 'Pauschalsteuersatz', 'Taux forfaitaire'],
            'GL.VAT_BASIS' => ['Base', 'Basis', 'Grundlage', 'Base'],
            'GL.VAT_BASIS_AGREED' => ['Controprestazioni convenute', 'Agreed consideration', 'Vereinbarte Entgelte', 'Contre-prestations convenues'],
            'GL.VAT_BASIS_RECEIVED' => ['Controprestazioni riscosse', 'Received consideration', 'Vereinnahmte Entgelte', 'Contre-prestations reçues'],
            'GL.VAT_JURISDICTION' => ['Giurisdizione', 'Jurisdiction', 'Jurisdiktion', 'Juridiction'],
            'GL.VAT_PAYABLE' => ['Importo da versare', 'Amount payable', 'Zahllast', 'Montant à payer'],
            'GL.VAT_BOX' => ['Casella', 'Box', 'Ziffer', 'Chiffre'],
            'GL.VAT_BOX_DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'GL.VAT_AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'GL.VAT_SWISS_BOXES' => ['Cifre del rendiconto AFC/ESTV', 'AFC/ESTV return figures', 'Ziffern der ESTV-Abrechnung', 'Chiffres du décompte AFC'],
            'GL.VAT_LIPE_BOXES' => ['Righe VP della LIPE', 'LIPE VP lines', 'VP-Zeilen der LIPE', 'Lignes VP de la LIPE'],
            'GL.VAT_DRILLDOWN_SALES' => ['Dettaglio vendite', 'Sales detail', 'Verkaufsdetails', 'Détail des ventes'],
            'GL.VAT_DRILLDOWN_PURCHASES' => ['Dettaglio acquisti', 'Purchase detail', 'Einkaufsdetails', 'Détail des achats'],
            'GL.VAT_LINE_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'GL.VAT_LINE_DOCUMENT' => ['Documento', 'Document', 'Beleg', 'Document'],
            'GL.VAT_LINE_ENTRY' => ['Registrazione', 'Entry', 'Buchung', 'Écriture'],
            'GL.VAT_LINE_RATE' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'GL.VAT_LINE_TAX' => ['Imposta', 'Tax', 'Steuer', 'Taxe'],
            'GL.VAT_LINE_TAXABLE' => ['Imponibile', 'Taxable amount', 'Bemessungsgrundlage', 'Base imposable'],
            'GL.VAT_LINE_TREATMENT' => ['Trattamento', 'Treatment', 'Behandlung', 'Traitement'],
            'GL.VAT_SAVE' => ['Salva impostazioni', 'Save settings', 'Einstellungen speichern', 'Enregistrer les paramètres'],
            'GL.VAT_SETTINGS_SAVED' => ['Impostazioni IVA salvate.', 'VAT settings saved.', 'MwSt-Einstellungen gespeichert.', 'Paramètres TVA enregistrés.'],
            'GL.VAT_SETTINGS_CH' => ['Impostazioni IVA Svizzera (MWST)', 'Swiss VAT (MWST) settings', 'Schweizer MwSt-Einstellungen', 'Paramètres TVA Suisse'],
            'GL.VAT_SETTINGS_IT' => ['Impostazioni IVA Italia (LIPE)', 'Italian VAT (LIPE) settings', 'Italienische MwSt-Einstellungen (LIPE)', 'Paramètres TVA Italie (LIPE)'],
            'GL.VAT_MWST_METHOD' => ['Metodo di rendicontazione', 'Reporting method', 'Abrechnungsmethode', 'Méthode de décompte'],
            'GL.VAT_MWST_BASIS' => ['Base di calcolo', 'Calculation basis', 'Berechnungsgrundlage', 'Base de calcul'],
            'GL.VAT_SSS_RATE_1' => ['Aliquota a saldo 1 (%)', 'Net tax rate 1 (%)', 'Saldosteuersatz 1 (%)', 'Taux net 1 (%)'],
            'GL.VAT_SSS_RATE_2' => ['Aliquota a saldo 2 (%)', 'Net tax rate 2 (%)', 'Saldosteuersatz 2 (%)', 'Taux net 2 (%)'],
            'GL.VAT_LIPE_PERIODICITY' => ['Periodicità LIPE', 'LIPE periodicity', 'LIPE-Periodizität', 'Périodicité LIPE'],
            'GL.VAT_LIPE_PRORATA' => ['Pro-rata di detraibilità (%)', 'Deductibility pro-rata (%)', 'Abzugsquote (%)', 'Prorata de déduction (%)'],
            'GL.VAT_LIPE_ADVANCE' => ['Acconto IVA', 'VAT advance', 'MwSt-Vorauszahlung', 'Acompte de TVA'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function vatBoxes(): array
    {
        return [
            'GL.VAT_ZIFFER_200' => ['Totale delle controprestazioni', 'Total consideration', 'Gesamtbetrag der Entgelte', 'Total des contre-prestations'],
            'GL.VAT_ZIFFER_220' => ['Prestazioni esenti (esportazioni)', 'Exempt supplies (exports)', 'Von der Steuer befreite Leistungen (Exporte)', 'Prestations exonérées (exportations)'],
            'GL.VAT_ZIFFER_221' => ['Prestazioni all’estero', 'Supplies abroad', 'Leistungen im Ausland', 'Prestations à l’étranger'],
            'GL.VAT_ZIFFER_225' => ['Trasferimenti con procedura di notifica', 'Transfers under the notification procedure', 'Übertragung im Meldeverfahren', 'Transferts selon la procédure de déclaration'],
            'GL.VAT_ZIFFER_230' => ['Prestazioni escluse dall’imposta senza opzione', 'Supplies excluded from tax without option', 'Von der Steuer ausgenommene Leistungen ohne Verzicht', 'Prestations exclues de l’impôt sans option'],
            'GL.VAT_ZIFFER_235' => ['Riduzioni delle controprestazioni', 'Reductions of consideration', 'Entgeltsminderungen', 'Diminutions de la contre-prestation'],
            'GL.VAT_ZIFFER_289' => ['Totale deduzioni', 'Total deductions', 'Total der Abzüge', 'Total des déductions'],
            'GL.VAT_ZIFFER_299' => ['Fatturato imponibile', 'Taxable turnover', 'Steuerbarer Gesamtumsatz', 'Chiffre d’affaires imposable'],
            'GL.VAT_ZIFFER_303' => ['Fatturato all’aliquota normale', 'Turnover at standard rate', 'Umsatz zum Normalsatz', 'Chiffre d’affaires au taux normal'],
            'GL.VAT_ZIFFER_313' => ['Fatturato all’aliquota ridotta', 'Turnover at reduced rate', 'Umsatz zum reduzierten Satz', 'Chiffre d’affaires au taux réduit'],
            'GL.VAT_ZIFFER_343' => ['Fatturato all’aliquota speciale alberghiera', 'Turnover at special accommodation rate', 'Umsatz zum Sondersatz Beherbergung', 'Chiffre d’affaires au taux spécial d’hébergement'],
            'GL.VAT_ZIFFER_383' => ['Imposta sulle acquisizioni (Bezugsteuer)', 'Acquisition tax (Bezugsteuer)', 'Bezugsteuer', 'Impôt sur les acquisitions'],
            'GL.VAT_ZIFFER_399' => ['Totale imposta dovuta', 'Total tax due', 'Total geschuldete Steuer', 'Total de l’impôt dû'],
            'GL.VAT_ZIFFER_400' => ['Imposta precedente su materiale e prestazioni', 'Input tax on material and services', 'Vorsteuer auf Material- und Dienstleistungsaufwand', 'Impôt préalable sur matériel et prestations'],
            'GL.VAT_ZIFFER_405' => ['Imposta precedente su investimenti', 'Input tax on investments', 'Vorsteuer auf Investitionen', 'Impôt préalable sur investissements'],
            'GL.VAT_ZIFFER_410' => ['Deduzione successiva (Einlageentsteuerung)', 'Subsequent input tax deduction', 'Einlageentsteuerung', 'Dégrèvement ultérieur de l’impôt préalable'],
            'GL.VAT_ZIFFER_415' => ['Rettifiche per uso misto', 'Corrections for mixed use', 'Korrekturen gemischte Verwendung', 'Corrections pour usage mixte'],
            'GL.VAT_ZIFFER_420' => ['Riduzioni della deduzione', 'Reductions of input tax deduction', 'Kürzungen des Vorsteuerabzugs', 'Réductions de la déduction de l’impôt préalable'],
            'GL.VAT_ZIFFER_479' => ['Totale imposta precedente', 'Total input tax', 'Total Vorsteuer', 'Total de l’impôt préalable'],
            'GL.VAT_ZIFFER_500' => ['Importo da versare all’AFC', 'Amount payable to the ESTV', 'Zu bezahlender Betrag an die ESTV', 'Montant à payer à l’AFC'],
            'GL.VAT_ZIFFER_510' => ['Credito a favore del contribuente', 'Credit in favour of the taxpayer', 'Guthaben der steuerpflichtigen Person', 'Crédit en faveur de l’assujetti'],

            'GL.VAT_LIPE_VP2' => ['Totale operazioni attive', 'Total active operations', 'Summe der Ausgangsumsätze', 'Total des opérations actives'],
            'GL.VAT_LIPE_VP3' => ['Totale operazioni passive', 'Total passive operations', 'Summe der Eingangsumsätze', 'Total des opérations passives'],
            'GL.VAT_LIPE_VP4' => ['IVA esigibile', 'Output VAT', 'Geschuldete Umsatzsteuer', 'TVA exigible'],
            'GL.VAT_LIPE_VP5' => ['IVA detraibile', 'Deductible VAT', 'Abziehbare Vorsteuer', 'TVA déductible'],
            'GL.VAT_LIPE_VP6_due' => ['IVA dovuta', 'VAT due', 'Geschuldete Steuer', 'TVA due'],
            'GL.VAT_LIPE_VP6_credit' => ['IVA a credito', 'VAT credit', 'Steuerguthaben', 'TVA en crédit'],
            'GL.VAT_LIPE_VP7' => ['Debito del periodo precedente non versato (≤ 25,82 €)', 'Unpaid debit of the previous period (≤ €25.82)', 'Nicht entrichtete Schuld der Vorperiode (≤ 25,82 €)', 'Dette non versée de la période précédente (≤ 25,82 €)'],
            'GL.VAT_LIPE_VP8' => ['Credito del periodo precedente', 'Credit of the previous period', 'Guthaben der Vorperiode', 'Crédit de la période précédente'],
            'GL.VAT_LIPE_VP9' => ['Credito dell’anno precedente', 'Credit of the previous year', 'Guthaben des Vorjahres', 'Crédit de l’année précédente'],
            'GL.VAT_LIPE_VP10' => ['Versamenti auto UE', 'EU vehicle payments', 'Zahlungen für EU-Fahrzeuge', 'Versements véhicules UE'],
            'GL.VAT_LIPE_VP11' => ['Crediti d’imposta', 'Tax credits', 'Steuergutschriften', 'Crédits d’impôt'],
            'GL.VAT_LIPE_VP12' => ['Interessi dovuti per le liquidazioni trimestrali', 'Interest due for quarterly settlements', 'Zinsen für Quartalsabrechnungen', 'Intérêts dus pour les liquidations trimestrielles'],
            'GL.VAT_LIPE_VP13' => ['Acconto dovuto', 'Advance due', 'Fällige Vorauszahlung', 'Acompte dû'],
            'GL.VAT_LIPE_VP14_payable' => ['IVA da versare', 'VAT payable', 'Zu zahlende Umsatzsteuer', 'TVA à payer'],
            'GL.VAT_LIPE_VP14_credit' => ['IVA a credito del periodo', 'VAT credit for the period', 'Steuerguthaben der Periode', 'TVA en crédit de la période'],
        ];
    }
}
