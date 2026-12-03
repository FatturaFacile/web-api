<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the multi-company, multi-currency group consolidation (Mod 383): navigation and page titles, the perimeter manager and its four step wizard,
 * the exchange rate editor, the ownership tree with the reporting package and account mapping drawers, the consolidation matrix with its audit trail, the
 * intercompany reconciliation, the unrealized profit (UPI) inspector, the goodwill schedule, the consolidation journals and the consolidated statements.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and accounting acronyms (OIC, FER, IFRS, CTA, NCI, UPI, DTA, XBRL, IBAN) stay untranslated. Placeholders are written {name}.
 * The enumeration labels (CONS.ENUM.*), the group chart of accounts (CONS.ACC.*), the validation checks (CONS.CHECK.*), the statement rows (CONS.ROW.*), the
 * matrix columns (CONS.COL.*) and the API codes (CONS.MSG.* and CONS.ERR.*) belong to the API catalog and are not repeated here.
 */
final class GroupConsolidationUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::perimeters(),
            self::wizard(),
            self::tree(),
            self::matrix(),
            self::reconciliation(),
            self::upi(),
            self::goodwill(),
            self::journals(),
            self::statements(),
        );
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

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.CONS' => ['Consolidato di gruppo', 'Group consolidation', 'Konzernkonsolidierung', 'Consolidation de groupe'],
            'NAV.CONS_PERIMETERS' => ['Perimetri di consolidamento', 'Consolidation perimeters', 'Konsolidierungskreise', 'Périmètres de consolidation'],
            'NAV.CONS_WORKSPACE' => ['Area di lavoro del perimetro', 'Perimeter workspace', 'Arbeitsbereich des Kreises', 'Espace de travail du périmètre'],
            'NAV.CONS_OVERVIEW' => ['Procedura guidata', 'Wizard', 'Assistent', 'Assistant'],
            'NAV.CONS_TREE' => ['Albero delle partecipazioni', 'Ownership tree', 'Beteiligungsbaum', 'Arbre des participations'],
            'NAV.CONS_MATRIX' => ['Foglio di lavoro', 'Worksheet', 'Arbeitsblatt', 'Feuille de travail'],
            'NAV.CONS_RECONCILIATION' => ['Riconciliazione intercompany', 'Intercompany reconciliation', 'Intercompany-Abstimmung', 'Rapprochement intragroupe'],
            'NAV.CONS_UPI' => ['Utili non realizzati (UPI)', 'Unrealized profit (UPI)', 'Unrealisierte Gewinne (UPI)', 'Profits non réalisés (UPI)'],
            'NAV.CONS_GOODWILL' => ['Avviamento', 'Goodwill', 'Goodwill', 'Goodwill'],
            'NAV.CONS_JOURNALS' => ['Scritture di consolidamento', 'Consolidation journals', 'Konsolidierungsbuchungen', 'Écritures de consolidation'],
            'NAV.CONS_STATEMENTS' => ['Bilancio consolidato', 'Consolidated statements', 'Konzernabschluss', 'États consolidés'],
            'PAGE_TITLE.CONS_PERIMETERS' => ['Perimetri di consolidamento', 'Consolidation perimeters', 'Konsolidierungskreise', 'Périmètres de consolidation'],
            'PAGE_TITLE.CONS_WORKSPACE' => ['Consolidamento del gruppo', 'Group consolidation', 'Konzernkonsolidierung', 'Consolidation du groupe'],
            'PAGE_TITLE.CONS_OVERVIEW' => ['Procedura di consolidamento', 'Consolidation procedure', 'Konsolidierungsablauf', 'Procédure de consolidation'],
            'PAGE_TITLE.CONS_TREE' => ['Albero delle partecipazioni del gruppo', 'Group ownership tree', 'Beteiligungsbaum des Konzerns', 'Arbre des participations du groupe'],
            'PAGE_TITLE.CONS_MATRIX' => ['Foglio di lavoro consolidato', 'Consolidation worksheet', 'Konsolidierungsarbeitsblatt', 'Feuille de travail de consolidation'],
            'PAGE_TITLE.CONS_RECONCILIATION' => ['Riconciliazione dei saldi intercompany', 'Intercompany balance reconciliation', 'Abstimmung der Intercompany-Salden', 'Rapprochement des soldes intragroupe'],
            'PAGE_TITLE.CONS_UPI' => ['Utili non realizzati su rimanenze e immobilizzazioni', 'Unrealized profit in inventory and fixed assets', 'Unrealisierte Gewinne in Vorräten und Anlagen', 'Profits non réalisés sur stocks et immobilisations'],
            'PAGE_TITLE.CONS_GOODWILL' => ['Differenza di consolidamento e avviamento', 'Consolidation difference and goodwill', 'Konsolidierungsdifferenz und Goodwill', 'Écart de consolidation et goodwill'],
            'PAGE_TITLE.CONS_JOURNALS' => ['Scritture di consolidamento e audit trail', 'Consolidation journals and audit trail', 'Konsolidierungsbuchungen und Audit-Trail', 'Écritures de consolidation et piste d\'audit'],
            'PAGE_TITLE.CONS_STATEMENTS' => ['Bilancio consolidato e esportazioni', 'Consolidated statements and exports', 'Konzernabschluss und Exporte', 'États consolidés et exports'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'CONS.UI.GENERIC_ERROR' => ['Operazione non riuscita. Riprovare più tardi.', 'The operation failed. Try again later.', 'Der Vorgang ist fehlgeschlagen. Bitte später erneut versuchen.', 'L\'opération a échoué. Réessayez plus tard.'],
            'CONS.UI.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'CONS.UI.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'CONS.UI.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'CONS.UI.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'CONS.UI.OPEN' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'CONS.UI.REMOVE' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'CONS.UI.REFRESH' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'CONS.UI.TOGGLE' => ['Espandi o comprimi', 'Expand or collapse', 'Auf- oder zuklappen', 'Développer ou réduire'],
            'CONS.UI.SAVED' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'CONS.UI.DELETED' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'CONS.UI.POST' => ['Registra', 'Post', 'Buchen', 'Comptabiliser'],
            'CONS.UI.POSTED' => ['Scrittura registrata.', 'Journal posted.', 'Buchung gebucht.', 'Écriture comptabilisée.'],
            'CONS.UI.BACK_TO_PERIMETERS' => ['← Tutti i perimetri', '← All perimeters', '← Alle Konsolidierungskreise', '← Tous les périmètres'],
            'CONS.UI.WORKSPACE_NAV' => ['Pagine del consolidamento', 'Consolidation pages', 'Seiten der Konsolidierung', 'Pages de la consolidation'],
            'CONS.UI.COL_CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'CONS.UI.COL_NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'CONS.UI.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'CONS.UI.COL_CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'CONS.UI.COL_COUNTRY' => ['Paese', 'Country', 'Land', 'Pays'],
            'CONS.UI.COL_ENTITY' => ['Società', 'Entity', 'Gesellschaft', 'Société'],
            'CONS.UI.COL_ENTITIES' => ['Società', 'Entities', 'Gesellschaften', 'Sociétés'],
            'CONS.UI.COL_METHOD' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'CONS.UI.COL_PACKAGE' => ['Reporting package', 'Reporting package', 'Reporting-Package', 'Reporting package'],
            'CONS.UI.COL_ACCOUNT' => ['Conto', 'Account', 'Konto', 'Compte'],
            'CONS.UI.COL_DEBIT' => ['Dare', 'Debit', 'Soll', 'Débit'],
            'CONS.UI.COL_CREDIT' => ['Avere', 'Credit', 'Haben', 'Crédit'],
            'CONS.UI.COL_DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'CONS.UI.COL_SOURCE' => ['Origine', 'Source', 'Quelle', 'Source'],
            'CONS.UI.COL_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'CONS.UI.COL_USER' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'CONS.UI.COL_ACTION' => ['Azione', 'Action', 'Aktion', 'Action'],
            'CONS.UI.COL_PHASE' => ['Fase', 'Phase', 'Phase', 'Phase'],
            'CONS.UI.COL_NATURE' => ['Natura', 'Nature', 'Art', 'Nature'],
            'CONS.UI.COL_FX_RATE' => ['Cambio', 'FX rate', 'Wechselkurs', 'Taux de change'],
            'CONS.UI.COL_FORMULA' => ['Formula', 'Formula', 'Formel', 'Formule'],
            'CONS.UI.COL_JOURNAL' => ['Scrittura', 'Journal', 'Buchung', 'Écriture'],
            'CONS.UI.COL_ORIGIN' => ['Origine', 'Origin', 'Herkunft', 'Origine'],
            'CONS.UI.ORIGIN_AUTOMATIC' => ['Automatica', 'Automatic', 'Automatisch', 'Automatique'],
            'CONS.UI.ORIGIN_MANUAL' => ['Manuale', 'Manual', 'Manuell', 'Manuelle'],
            'CONS.UI.AUDIT_TRAIL' => ['Audit trail', 'Audit trail', 'Audit-Trail', 'Piste d\'audit'],
            'CONS.UI.AUDIT_PERIMETER_CREATED' => ['Perimetro creato', 'Perimeter created', 'Kreis erstellt', 'Périmètre créé'],
            'CONS.UI.AUDIT_PERIMETER_UPDATED' => ['Perimetro modificato', 'Perimeter updated', 'Kreis geändert', 'Périmètre modifié'],
            'CONS.UI.AUDIT_PERIMETER_DELETED' => ['Perimetro eliminato', 'Perimeter deleted', 'Kreis gelöscht', 'Périmètre supprimé'],
            'CONS.UI.AUDIT_EXECUTED' => ['Consolidamento eseguito', 'Consolidation executed', 'Konsolidierung ausgeführt', 'Consolidation exécutée'],
            'CONS.UI.AUDIT_FINALIZED' => ['Consolidamento finalizzato', 'Consolidation finalized', 'Konsolidierung abgeschlossen', 'Consolidation finalisée'],
            'CONS.UI.AUDIT_REOPENED' => ['Consolidamento riaperto', 'Consolidation reopened', 'Konsolidierung wieder geöffnet', 'Consolidation rouverte'],
            'CONS.UI.AUDIT_NODE_CREATED' => ['Società aggiunta all\'albero', 'Entity added to the tree', 'Gesellschaft zum Baum hinzugefügt', 'Société ajoutée à l\'arbre'],
            'CONS.UI.AUDIT_NODE_UPDATED' => ['Società modificata', 'Entity updated', 'Gesellschaft geändert', 'Société modifiée'],
            'CONS.UI.AUDIT_NODE_DELETED' => ['Società rimossa dall\'albero', 'Entity removed from the tree', 'Gesellschaft aus dem Baum entfernt', 'Société retirée de l\'arbre'],
            'CONS.UI.AUDIT_PACKAGE_IMPORTED' => ['Reporting package importato', 'Reporting package imported', 'Reporting-Package importiert', 'Reporting package importé'],
            'CONS.UI.AUDIT_PACKAGE_EXTRACTED' => ['Reporting package estratto dalla contabilità', 'Reporting package extracted from the ledger', 'Reporting-Package aus der Buchhaltung extrahiert', 'Reporting package extrait de la comptabilité'],
            'CONS.UI.AUDIT_PACKAGE_DELETED' => ['Reporting package eliminato', 'Reporting package deleted', 'Reporting-Package gelöscht', 'Reporting package supprimé'],
            'CONS.UI.AUDIT_JOURNAL_POSTED' => ['Scrittura manuale registrata', 'Manual journal posted', 'Manuelle Buchung gebucht', 'Écriture manuelle comptabilisée'],
            'CONS.UI.AUDIT_JOURNAL_DELETED' => ['Scrittura manuale eliminata', 'Manual journal deleted', 'Manuelle Buchung gelöscht', 'Écriture manuelle supprimée'],
            'CONS.UI.AUDIT_IMPAIRMENT_RECORDED' => ['Svalutazione dell\'avviamento registrata', 'Goodwill impairment recorded', 'Goodwill-Wertminderung erfasst', 'Dépréciation du goodwill enregistrée'],
            'CONS.UI.AUDIT_LOT_SAVED' => ['Lotto intercompany salvato', 'Intercompany lot saved', 'Intercompany-Los gespeichert', 'Lot intragroupe enregistré'],
            'CONS.UI.AUDIT_LOT_DELETED' => ['Lotto intercompany eliminato', 'Intercompany lot deleted', 'Intercompany-Los gelöscht', 'Lot intragroupe supprimé'],
            'CONS.UI.AUDIT_RATES_SAVED' => ['Tassi di cambio salvati', 'Exchange rates saved', 'Wechselkurse gespeichert', 'Taux de change enregistrés'],
            'CONS.UI.AUDIT_MAPPINGS_SAVED' => ['Mappatura dei conti salvata', 'Account mapping saved', 'Kontenzuordnung gespeichert', 'Mapping des comptes enregistré'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function perimeters(): array
    {
        return [
            'CONS.UI.PERIMETERS_TITLE' => ['Perimetri di consolidamento', 'Consolidation perimeters', 'Konsolidierungskreise', 'Périmètres de consolidation'],
            'CONS.UI.NEW_PERIMETER' => ['Nuovo perimetro', 'New perimeter', 'Neuer Konsolidierungskreis', 'Nouveau périmètre'],
            'CONS.UI.PERIMETER_FORM' => ['Perimetro di consolidamento', 'Consolidation perimeter', 'Konsolidierungskreis', 'Périmètre de consolidation'],
            'CONS.UI.CONFIRM_DELETE_PERIMETER' => ['Eliminare il perimetro {code}?', 'Delete the perimeter {code}?', 'Konsolidierungskreis {code} löschen?', 'Supprimer le périmètre {code} ?'],
            'CONS.UI.COL_FISCAL_YEAR' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'CONS.UI.COL_STANDARD' => ['Principio contabile', 'Accounting standard', 'Rechnungslegungsstandard', 'Référentiel comptable'],
            'CONS.UI.HOLDING' => ['Capogruppo', 'Holding company', 'Obergesellschaft', 'Société mère'],
            'CONS.UI.PERIOD' => ['Periodo', 'Period', 'Periode', 'Période'],
            'CONS.UI.PERIOD_START' => ['Inizio del periodo', 'Period start', 'Periodenbeginn', 'Début de la période'],
            'CONS.UI.PERIOD_END' => ['Fine del periodo', 'Period end', 'Periodenende', 'Fin de la période'],
            'CONS.UI.FX_TOLERANCE' => ['Tolleranza differenze cambio', 'FX difference tolerance', 'Toleranz für Kursdifferenzen', 'Tolérance des écarts de change'],
            'CONS.UI.IN_TRANSIT_TOLERANCE' => ['Tolleranza merci e valori in transito', 'Goods and cash in transit tolerance', 'Toleranz für Waren und Gelder unterwegs', 'Tolérance des biens et fonds en transit'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wizard(): array
    {
        return [
            'CONS.UI.STEP_CONFIGURE' => ['1. Configurazione e cambi', '1. Configuration and rates', '1. Konfiguration und Kurse', '1. Configuration et taux'],
            'CONS.UI.STEP_PACKAGES' => ['2. Reporting package', '2. Reporting packages', '2. Reporting-Packages', '2. Reporting packages'],
            'CONS.UI.STEP_EXECUTE' => ['3. Conversione ed elisioni', '3. Translation and eliminations', '3. Umrechnung und Eliminierungen', '3. Conversion et éliminations'],
            'CONS.UI.STEP_FINALIZE' => ['4. Finalizzazione', '4. Finalization', '4. Abschluss', '4. Finalisation'],
            'CONS.UI.GO_TO_TREE' => ['Gestisci albero e package', 'Manage tree and packages', 'Baum und Packages verwalten', 'Gérer l\'arbre et les packages'],
            'CONS.UI.PACKAGE_BALANCED' => ['Bilanciato', 'Balanced', 'Ausgeglichen', 'Équilibré'],
            'CONS.UI.PACKAGE_UNBALANCED' => ['Non bilanciato', 'Unbalanced', 'Nicht ausgeglichen', 'Non équilibré'],
            'CONS.UI.PACKAGE_MISSING' => ['Mancante', 'Missing', 'Fehlt', 'Manquant'],
            'CONS.UI.CHECK_OK' => ['OK', 'OK', 'OK', 'OK'],
            'CONS.UI.REVALIDATE' => ['Ricontrolla', 'Re-run checks', 'Prüfungen wiederholen', 'Relancer les contrôles'],
            'CONS.UI.EXECUTE' => ['Converti ed elimina', 'Translate and eliminate', 'Umrechnen und eliminieren', 'Convertir et éliminer'],
            'CONS.UI.EXECUTED' => ['Consolidamento eseguito.', 'Consolidation executed.', 'Konsolidierung ausgeführt.', 'Consolidation exécutée.'],
            'CONS.UI.RESULT_JOURNALS' => ['Scritture di consolidamento generate: {count}', 'Consolidation journals generated: {count}', 'Erzeugte Konsolidierungsbuchungen: {count}', 'Écritures de consolidation générées : {count}'],
            'CONS.UI.RESULT_UPI' => ['Utili non realizzati eliminati (UPI)', 'Unrealized profit eliminated (UPI)', 'Eliminierte unrealisierte Gewinne (UPI)', 'Profits non réalisés éliminés (UPI)'],
            'CONS.UI.RESULT_DTA' => ['Imposte anticipate (DTA)', 'Deferred tax assets (DTA)', 'Aktive latente Steuern (DTA)', 'Impôts différés actifs (DTA)'],
            'CONS.UI.RESULT_GOODWILL' => ['Avviamento', 'Goodwill', 'Goodwill', 'Goodwill'],
            'CONS.UI.RESULT_NCI' => ['Patrimonio e utile di terzi (NCI)', 'Non-controlling interests (NCI)', 'Minderheitsanteile (NCI)', 'Intérêts minoritaires (NCI)'],
            'CONS.UI.RESULT_CTA' => ['Riserva di conversione (CTA)', 'Translation reserve (CTA)', 'Umrechnungsreserve (CTA)', 'Réserve de conversion (CTA)'],
            'CONS.UI.TR_CLOSING' => ['Cambio di chiusura', 'Closing rate', 'Stichtagskurs', 'Taux de clôture'],
            'CONS.UI.TR_AVERAGE' => ['Cambio medio', 'Average rate', 'Durchschnittskurs', 'Taux moyen'],
            'CONS.UI.TR_NET_ASSETS' => ['Patrimonio netto alla chiusura', 'Net assets at closing', 'Nettovermögen am Stichtag', 'Actif net à la clôture'],
            'CONS.UI.TR_CTA' => ['Riserva di conversione (CTA)', 'Translation reserve (CTA)', 'Umrechnungsreserve (CTA)', 'Réserve de conversion (CTA)'],
            'CONS.UI.FINALIZE' => ['Finalizza', 'Finalize', 'Abschliessen', 'Finaliser'],
            'CONS.UI.FINALIZED' => ['Consolidamento finalizzato.', 'Consolidation finalized.', 'Konsolidierung abgeschlossen.', 'Consolidation finalisée.'],
            'CONS.UI.CONFIRM_FINALIZE' => ['Finalizzare il consolidamento? Dopo la finalizzazione i dati non sono più modificabili.', 'Finalize the consolidation? The data can no longer be changed afterwards.', 'Konsolidierung abschliessen? Danach sind die Daten nicht mehr änderbar.', 'Finaliser la consolidation ? Les données ne seront plus modifiables.'],
            'CONS.UI.REOPEN' => ['Riapri', 'Reopen', 'Wieder öffnen', 'Rouvrir'],
            'CONS.UI.REOPENED' => ['Consolidamento riaperto.', 'Consolidation reopened.', 'Konsolidierung wieder geöffnet.', 'Consolidation rouverte.'],
            'CONS.UI.CONFIRM_REOPEN' => ['Riaprire il consolidamento finalizzato?', 'Reopen the finalized consolidation?', 'Abgeschlossene Konsolidierung wieder öffnen?', 'Rouvrir la consolidation finalisée ?'],
            'CONS.UI.FX_TITLE' => ['Tassi di cambio', 'Exchange rates', 'Wechselkurse', 'Taux de change'],
            'CONS.UI.FX_HINT' => ['Unità di {currency} per una unità di valuta estera: chiusura per attività e passività, medio per il conto economico, storico per il patrimonio netto, apertura per il rendiconto finanziario.', 'Units of {currency} per one unit of foreign currency: closing for assets and liabilities, average for the income statement, historical for equity, opening for the cash flow statement.', 'Einheiten {currency} pro Einheit Fremdwährung: Stichtagskurs für Aktiven und Passiven, Durchschnittskurs für die Erfolgsrechnung, historischer Kurs für das Eigenkapital, Eröffnungskurs für die Geldflussrechnung.', 'Unités de {currency} pour une unité de devise étrangère : clôture pour l\'actif et le passif, moyen pour le compte de résultat, historique pour les capitaux propres, ouverture pour le tableau de flux de trésorerie.'],
            'CONS.UI.FX_NOT_NEEDED' => ['Tutte le società redigono nella valuta di presentazione: non servono tassi di cambio.', 'All entities report in the presentation currency: no exchange rates are needed.', 'Alle Gesellschaften berichten in der Darstellungswährung: Es sind keine Wechselkurse nötig.', 'Toutes les sociétés présentent dans la devise de présentation : aucun taux de change n\'est nécessaire.'],
            'CONS.UI.FX_COL_CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'CONS.UI.FX_COL_TYPE' => ['Tipo di cambio', 'Rate type', 'Kursart', 'Type de taux'],
            'CONS.UI.FX_COL_ENTITY' => ['Società (cambio storico)', 'Entity (historical rate)', 'Gesellschaft (historischer Kurs)', 'Société (taux historique)'],
            'CONS.UI.FX_COL_RATE' => ['Cambio', 'Rate', 'Kurs', 'Taux'],
            'CONS.UI.FX_COL_DATE' => ['Data del cambio', 'Rate date', 'Kursdatum', 'Date du taux'],
            'CONS.UI.SAVE_RATES' => ['Salva i tassi', 'Save rates', 'Kurse speichern', 'Enregistrer les taux'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tree(): array
    {
        return [
            'CONS.UI.TREE_TITLE' => ['Albero delle partecipazioni', 'Ownership tree', 'Beteiligungsbaum', 'Arbre des participations'],
            'CONS.UI.TREE_INVALID' => ['L\'albero delle partecipazioni contiene errori da correggere prima del consolidamento.', 'The ownership tree has issues to fix before the consolidation.', 'Der Beteiligungsbaum enthält Fehler, die vor der Konsolidierung zu beheben sind.', 'L\'arbre des participations contient des erreurs à corriger avant la consolidation.'],
            'CONS.UI.ADD_ENTITY' => ['Aggiungi capogruppo o società', 'Add holding or entity', 'Obergesellschaft oder Gesellschaft hinzufügen', 'Ajouter une société mère ou une société'],
            'CONS.UI.ADD_SUBSIDIARY' => ['Aggiungi controllata', 'Add subsidiary', 'Tochtergesellschaft hinzufügen', 'Ajouter une filiale'],
            'CONS.UI.NODE_NEW' => ['Nuova società', 'New entity', 'Neue Gesellschaft', 'Nouvelle société'],
            'CONS.UI.NODE_EDIT' => ['Modifica società', 'Edit entity', 'Gesellschaft bearbeiten', 'Modifier la société'],
            'CONS.UI.CONFIRM_DELETE_NODE' => ['Rimuovere {name} dall\'albero?', 'Remove {name} from the tree?', '{name} aus dem Baum entfernen?', 'Retirer {name} de l\'arbre ?'],
            'CONS.UI.INTERNAL' => ['Interna', 'Internal', 'Intern', 'Interne'],
            'CONS.UI.EXTERNAL' => ['Esterna', 'External', 'Extern', 'Externe'],
            'CONS.UI.EXTERNAL_ENTITY' => ['Società esterna (package importato)', 'External entity (imported package)', 'Externe Gesellschaft (importiertes Package)', 'Société externe (package importé)'],
            'CONS.UI.COMPANY' => ['Società FatturaFacile', 'FatturaFacile company', 'FatturaFacile-Gesellschaft', 'Société FatturaFacile'],
            'CONS.UI.PARENT' => ['Società controllante', 'Parent entity', 'Muttergesellschaft', 'Société mère directe'],
            'CONS.UI.DIRECT_PCT' => ['Partecipazione diretta %', 'Direct ownership %', 'Direkte Beteiligung %', 'Participation directe %'],
            'CONS.UI.EFFECTIVE_PCT' => ['Partecipazione effettiva', 'Effective ownership', 'Effektive Beteiligung', 'Participation effective'],
            'CONS.UI.NCI_PCT' => ['Terzi (NCI)', 'Non-controlling (NCI)', 'Minderheiten (NCI)', 'Minoritaires (NCI)'],
            'CONS.UI.ACQUISITION_DATE' => ['Data di acquisizione', 'Acquisition date', 'Erwerbsdatum', 'Date d\'acquisition'],
            'CONS.UI.ACQUISITION_COST' => ['Costo di acquisto (valuta di presentazione)', 'Acquisition cost (presentation currency)', 'Anschaffungskosten (Darstellungswährung)', 'Coût d\'acquisition (devise de présentation)'],
            'CONS.UI.NET_EQUITY_ACQ' => ['Patrimonio netto all\'acquisizione (valuta della società)', 'Net equity at acquisition (entity currency)', 'Eigenkapital beim Erwerb (Währung der Gesellschaft)', 'Capitaux propres à l\'acquisition (devise de la société)'],
            'CONS.UI.FAIR_VALUE_STEPUP' => ['Plusvalori a fair value', 'Fair value step-up', 'Fair-Value-Aufwertung', 'Réévaluation à la juste valeur'],
            'CONS.UI.GOODWILL_POLICY' => ['Trattamento dell\'avviamento', 'Goodwill treatment', 'Behandlung des Goodwills', 'Traitement du goodwill'],
            'CONS.UI.GOODWILL_YEARS' => ['Anni di ammortamento (5-10)', 'Amortization years (5-10)', 'Abschreibungsjahre (5-10)', 'Années d\'amortissement (5-10)'],
            'CONS.UI.TAX_RATE' => ['Aliquota fiscale %', 'Tax rate %', 'Steuersatz %', 'Taux d\'impôt %'],
            'CONS.UI.PACKAGE' => ['Package', 'Package', 'Package', 'Package'],
            'CONS.UI.PACKAGE_TITLE' => ['Reporting package di {name}', 'Reporting package of {name}', 'Reporting-Package von {name}', 'Reporting package de {name}'],
            'CONS.UI.PACKAGE_IMPORT' => ['Importa CSV, Excel o JSON', 'Import CSV, Excel or JSON', 'CSV, Excel oder JSON importieren', 'Importer CSV, Excel ou JSON'],
            'CONS.UI.PACKAGE_EXTRACT' => ['Estrai dalla contabilità', 'Extract from the ledger', 'Aus der Buchhaltung extrahieren', 'Extraire de la comptabilité'],
            'CONS.UI.PACKAGE_DELETE' => ['Elimina il package', 'Delete the package', 'Package löschen', 'Supprimer le package'],
            'CONS.UI.PACKAGE_FORMAT_HINT' => ['Colonne: account_code, account_name, group_account_code, nature, debit, credit, opening_balance, counterparty, ic_tag.', 'Columns: account_code, account_name, group_account_code, nature, debit, credit, opening_balance, counterparty, ic_tag.', 'Spalten: account_code, account_name, group_account_code, nature, debit, credit, opening_balance, counterparty, ic_tag.', 'Colonnes : account_code, account_name, group_account_code, nature, debit, credit, opening_balance, counterparty, ic_tag.'],
            'CONS.UI.PACKAGE_BAD_FILE' => ['Formato non supportato: usare un file CSV, XLSX o JSON.', 'Unsupported format: use a CSV, XLSX or JSON file.', 'Nicht unterstütztes Format: CSV-, XLSX- oder JSON-Datei verwenden.', 'Format non pris en charge : utilisez un fichier CSV, XLSX ou JSON.'],
            'CONS.UI.PACKAGE_IMPORTED' => ['Package importato.', 'Package imported.', 'Package importiert.', 'Package importé.'],
            'CONS.UI.PACKAGE_EXTRACTED' => ['Package estratto dalla contabilità.', 'Package extracted from the ledger.', 'Package aus der Buchhaltung extrahiert.', 'Package extrait de la comptabilité.'],
            'CONS.UI.CONFIRM_DELETE_PACKAGE' => ['Eliminare il reporting package?', 'Delete the reporting package?', 'Reporting-Package löschen?', 'Supprimer le reporting package ?'],
            'CONS.UI.PACKAGE_SOURCE_INTERNAL' => ['Contabilità interna', 'Internal ledger', 'Interne Buchhaltung', 'Comptabilité interne'],
            'CONS.UI.PACKAGE_SOURCE_CSV' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'CONS.UI.PACKAGE_SOURCE_XLSX' => ['Excel', 'Excel', 'Excel', 'Excel'],
            'CONS.UI.PACKAGE_SOURCE_JSON' => ['JSON', 'JSON', 'JSON', 'JSON'],
            'CONS.UI.COL_GROUP_ACCOUNT' => ['Conto di gruppo', 'Group account', 'Konzernkonto', 'Compte de groupe'],
            'CONS.UI.COL_OPENING' => ['Saldo di apertura', 'Opening balance', 'Eröffnungssaldo', 'Solde d\'ouverture'],
            'CONS.UI.COL_IC_TAG' => ['Natura intercompany', 'Intercompany type', 'Intercompany-Art', 'Nature intragroupe'],
            'CONS.UI.COL_COUNTERPARTY' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'CONS.UI.MAPPINGS_TITLE' => ['Mappatura dei conti sul piano dei conti di gruppo', 'Account mapping to the group chart of accounts', 'Kontenzuordnung zum Konzernkontenplan', 'Mapping des comptes vers le plan comptable du groupe'],
            'CONS.UI.COL_SOURCE_ACCOUNT' => ['Conto di origine', 'Source account', 'Quellkonto', 'Compte source'],
            'CONS.UI.ALL_ENTITIES' => ['Tutte le società', 'All entities', 'Alle Gesellschaften', 'Toutes les sociétés'],
            'CONS.UI.ADD_MAPPING' => ['Aggiungi riga', 'Add row', 'Zeile hinzufügen', 'Ajouter une ligne'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function matrix(): array
    {
        return [
            'CONS.UI.MATRIX_TITLE' => ['Foglio di lavoro consolidato', 'Consolidation worksheet', 'Konsolidierungsarbeitsblatt', 'Feuille de travail de consolidation'],
            'CONS.UI.MATRIX_SIGN_HINT' => ['Importi con segno: dare positivo, avere negativo, nella valuta di presentazione. Clicca un importo per vedere le scritture.', 'Signed amounts: debit positive, credit negative, in the presentation currency. Click an amount to see the journals behind it.', 'Beträge mit Vorzeichen: Soll positiv, Haben negativ, in der Darstellungswährung. Auf einen Betrag klicken, um die Buchungen zu sehen.', 'Montants signés : débit positif, crédit négatif, dans la devise de présentation. Cliquez sur un montant pour voir les écritures.'],
            'CONS.UI.MATRIX_EMPTY' => ['Nessun dato: eseguire prima il consolidamento.', 'No data yet: run the consolidation first.', 'Noch keine Daten: zuerst die Konsolidierung ausführen.', 'Pas encore de données : exécutez d\'abord la consolidation.'],
            'CONS.UI.MATRIX_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'CONS.UI.MATRIX_OUT_OF_BALANCE' => ['{count} righe del foglio di lavoro non quadrano con le colonne di rettifica.', '{count} worksheet rows do not match the adjustment columns.', '{count} Zeilen des Arbeitsblatts stimmen nicht mit den Korrekturspalten überein.', '{count} lignes de la feuille de travail ne correspondent pas aux colonnes d\'ajustement.'],
            'CONS.UI.OPEN_AUDIT_TRAIL' => ['Apri l\'audit trail dell\'importo', 'Open the audit trail of the amount', 'Audit-Trail des Betrags öffnen', 'Ouvrir la piste d\'audit du montant'],
            'CONS.UI.CELL_AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'CONS.UI.CELL_TRANSLATION' => ['Conversione in valuta di presentazione', 'Translation into the presentation currency', 'Umrechnung in die Darstellungswährung', 'Conversion dans la devise de présentation'],
            'CONS.UI.CELL_ENTRIES' => ['Scritture di consolidamento', 'Consolidation journals', 'Konsolidierungsbuchungen', 'Écritures de consolidation'],
            'CONS.UI.CELL_NO_ENTRIES' => ['Nessuna scrittura di consolidamento su questo importo.', 'No consolidation journal behind this amount.', 'Keine Konsolidierungsbuchung zu diesem Betrag.', 'Aucune écriture de consolidation sur ce montant.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reconciliation(): array
    {
        return [
            'CONS.UI.RECON_TITLE' => ['Riconciliazione dei saldi intercompany', 'Intercompany balance reconciliation', 'Abstimmung der Intercompany-Salden', 'Rapprochement des soldes intragroupe'],
            'CONS.UI.RECON_PAIRS' => ['Coppie', 'Pairs', 'Paare', 'Paires'],
            'CONS.UI.RECON_TOTAL_VARIANCE' => ['Scostamento totale', 'Total variance', 'Gesamtabweichung', 'Écart total'],
            'CONS.UI.RECON_SIDE_A' => ['Società A', 'Entity A', 'Gesellschaft A', 'Société A'],
            'CONS.UI.RECON_SIDE_B' => ['Società B', 'Entity B', 'Gesellschaft B', 'Société B'],
            'CONS.UI.RECON_AMOUNT_A' => ['Importo A', 'Amount A', 'Betrag A', 'Montant A'],
            'CONS.UI.RECON_AMOUNT_B' => ['Importo B', 'Amount B', 'Betrag B', 'Montant B'],
            'CONS.UI.RECON_DIFFERENCE' => ['Differenza', 'Difference', 'Differenz', 'Écart'],
            'CONS.UI.RECON_IN_TRANSIT' => ['In transito', 'In transit', 'Unterwegs', 'En transit'],
            'CONS.UI.RECON_FX' => ['Differenza cambio', 'FX difference', 'Kursdifferenz', 'Écart de change'],
            'CONS.UI.RECON_RESIDUAL' => ['Residuo', 'Residual', 'Rest', 'Reste'],
            'CONS.UI.RECON_EMPTY' => ['Nessun saldo intercompany da riconciliare.', 'No intercompany balances to reconcile.', 'Keine Intercompany-Salden abzustimmen.', 'Aucun solde intragroupe à rapprocher.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function upi(): array
    {
        return [
            'CONS.UI.UPI_TITLE' => ['Utili non realizzati su rimanenze e immobilizzazioni (UPI)', 'Unrealized profit in inventory and fixed assets (UPI)', 'Unrealisierte Gewinne in Vorräten und Anlagen (UPI)', 'Profits non réalisés sur stocks et immobilisations (UPI)'],
            'CONS.UI.UPI_CALCULATE' => ['Calcola UPI e DTA', 'Calculate UPI and DTA', 'UPI und DTA berechnen', 'Calculer UPI et DTA'],
            'CONS.UI.UPI_NEW_LOT' => ['Nuovo lotto', 'New lot', 'Neues Los', 'Nouveau lot'],
            'CONS.UI.UPI_LOT_FORM' => ['Lotto intercompany', 'Intercompany lot', 'Intercompany-Los', 'Lot intragroupe'],
            'CONS.UI.UPI_INVENTORY' => ['UPI su rimanenze', 'UPI on inventory', 'UPI auf Vorräte', 'UPI sur stocks'],
            'CONS.UI.UPI_FIXED_ASSETS' => ['UPI su immobilizzazioni', 'UPI on fixed assets', 'UPI auf Anlagen', 'UPI sur immobilisations'],
            'CONS.UI.UPI_DEPRECIATION' => ['Rettifica ammortamenti', 'Depreciation adjustment', 'Abschreibungskorrektur', 'Ajustement des amortissements'],
            'CONS.UI.COL_LOT_KIND' => ['Tipo di lotto', 'Lot type', 'Losart', 'Type de lot'],
            'CONS.UI.COL_ITEM' => ['Articolo o cespite', 'Item or asset', 'Artikel oder Anlage', 'Article ou immobilisation'],
            'CONS.UI.COL_LOT_REFERENCE' => ['Lotto di magazzino (WMS)', 'Warehouse lot (WMS)', 'Lagerlos (WMS)', 'Lot d\'entrepôt (WMS)'],
            'CONS.UI.COL_SELLER' => ['Venditore', 'Seller', 'Verkäufer', 'Vendeur'],
            'CONS.UI.COL_BUYER' => ['Acquirente', 'Buyer', 'Käufer', 'Acheteur'],
            'CONS.UI.COL_ORIGINAL_QTY' => ['Quantità ceduta', 'Quantity transferred', 'Gelieferte Menge', 'Quantité cédée'],
            'CONS.UI.COL_REMAINING_QTY' => ['Quantità residua a fine periodo', 'Remaining quantity at period end', 'Restmenge am Periodenende', 'Quantité restante en fin de période'],
            'CONS.UI.COL_UNIT_PRICE' => ['Prezzo unitario di cessione', 'Unit transfer price', 'Verrechnungspreis je Einheit', 'Prix de cession unitaire'],
            'CONS.UI.COL_REMAINING_VALUE' => ['Valore residuo', 'Remaining value', 'Restwert', 'Valeur restante'],
            'CONS.UI.COL_MARGIN' => ['Margine del venditore %', 'Seller margin %', 'Marge des Verkäufers %', 'Marge du vendeur %'],
            'CONS.UI.COL_TAX_RATE' => ['Aliquota fiscale %', 'Tax rate %', 'Steuersatz %', 'Taux d\'impôt %'],
            'CONS.UI.COL_TRANSFER_PRICE' => ['Prezzo di cessione', 'Transfer price', 'Verrechnungspreis', 'Prix de cession'],
            'CONS.UI.COL_SELLER_CARRYING' => ['Valore contabile del venditore', 'Seller carrying value', 'Buchwert beim Verkäufer', 'Valeur comptable du vendeur'],
            'CONS.UI.COL_USEFUL_LIFE' => ['Vita utile (anni)', 'Useful life (years)', 'Nutzungsdauer (Jahre)', 'Durée d\'utilité (années)'],
            'CONS.UI.COL_YEARS_ELAPSED' => ['Anni trascorsi', 'Years elapsed', 'Vergangene Jahre', 'Années écoulées'],
            'CONS.UI.LOT_SOURCE_MANUAL' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'CONS.UI.LOT_SOURCE_WMS' => ['Magazzino WMS', 'WMS warehouse', 'WMS-Lager', 'Entrepôt WMS'],
            'CONS.UI.LOT_SOURCE_INTERCOMPANY' => ['Intercompany', 'Intercompany', 'Intercompany', 'Intragroupe'],
            'CONS.UI.LOT_SOURCE_IMPORT' => ['Importato', 'Imported', 'Importiert', 'Importé'],
            'CONS.UI.CONFIRM_DELETE_LOT' => ['Eliminare il lotto {item}?', 'Delete the lot {item}?', 'Los {item} löschen?', 'Supprimer le lot {item} ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function goodwill(): array
    {
        return [
            'CONS.UI.GOODWILL_TITLE' => ['Differenza di consolidamento e avviamento', 'Consolidation difference and goodwill', 'Konsolidierungsdifferenz und Goodwill', 'Écart de consolidation et goodwill'],
            'CONS.UI.GOODWILL_EMPTY' => ['Nessuna differenza di consolidamento: eseguire il consolidamento o inserire i dati di acquisizione.', 'No consolidation difference yet: run the consolidation or enter the acquisition data.', 'Noch keine Konsolidierungsdifferenz: Konsolidierung ausführen oder Erwerbsdaten erfassen.', 'Pas encore d\'écart de consolidation : exécutez la consolidation ou saisissez les données d\'acquisition.'],
            'CONS.UI.GOODWILL_DIFFERENCE' => ['Differenza alla prima consolidazione', 'First consolidation difference', 'Differenz bei der Erstkonsolidierung', 'Écart de première consolidation'],
            'CONS.UI.GOODWILL_KIND_GOODWILL' => ['Avviamento', 'Goodwill', 'Goodwill', 'Goodwill'],
            'CONS.UI.GOODWILL_KIND_BADWILL' => ['Riserva di consolidamento (badwill)', 'Consolidation reserve (badwill)', 'Konsolidierungsreserve (Badwill)', 'Réserve de consolidation (badwill)'],
            'CONS.UI.GOODWILL_KIND_NONE' => ['Nessuna differenza', 'No difference', 'Keine Differenz', 'Aucun écart'],
            'CONS.UI.GW_OPENING' => ['Valore iniziale', 'Opening', 'Anfangswert', 'Valeur d\'ouverture'],
            'CONS.UI.GW_AMORTIZATION' => ['Ammortamento', 'Amortization', 'Abschreibung', 'Amortissement'],
            'CONS.UI.GW_IMPAIRMENT' => ['Svalutazione', 'Impairment', 'Wertminderung', 'Dépréciation'],
            'CONS.UI.GW_ACCUMULATED' => ['Ammortamento accumulato', 'Accumulated amortization', 'Kumulierte Abschreibung', 'Amortissement cumulé'],
            'CONS.UI.GW_NBV' => ['Valore netto contabile', 'Net book value', 'Nettobuchwert', 'Valeur nette comptable'],
            'CONS.UI.GW_RECORD_IMPAIRMENT' => ['Registra una svalutazione', 'Record an impairment', 'Wertminderung erfassen', 'Enregistrer une dépréciation'],
            'CONS.UI.GW_IMPAIRMENT_AMOUNT' => ['Importo della svalutazione', 'Impairment amount', 'Betrag der Wertminderung', 'Montant de la dépréciation'],
            'CONS.UI.GW_IMPAIRMENT_REASON' => ['Motivazione', 'Reason', 'Begründung', 'Motif'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function journals(): array
    {
        return [
            'CONS.UI.JOURNALS_TITLE' => ['Scritture di consolidamento', 'Consolidation journals', 'Konsolidierungsbuchungen', 'Écritures de consolidation'],
            'CONS.UI.ALL_PHASES' => ['Tutte le fasi', 'All phases', 'Alle Phasen', 'Toutes les phases'],
            'CONS.UI.JOURNAL_NEW' => ['Nuova rettifica manuale', 'New manual adjustment', 'Neue manuelle Korrektur', 'Nouvel ajustement manuel'],
            'CONS.UI.JOURNAL_RATIONALE' => ['Motivazione della rettifica', 'Rationale of the adjustment', 'Begründung der Korrektur', 'Justification de l\'ajustement'],
            'CONS.UI.JOURNAL_ADD_LINE' => ['Aggiungi riga', 'Add line', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'CONS.UI.JOURNAL_DIFFERENCE' => ['Differenza', 'Difference', 'Differenz', 'Écart'],
            'CONS.UI.CONFIRM_DELETE_JOURNAL' => ['Eliminare la scrittura {number}?', 'Delete the journal {number}?', 'Buchung {number} löschen?', 'Supprimer l\'écriture {number} ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function statements(): array
    {
        return [
            'CONS.UI.STATEMENTS_TITLE' => ['Bilancio consolidato', 'Consolidated statements', 'Konzernabschluss', 'États financiers consolidés'],
            'CONS.UI.STMT_EMPTY' => ['Nessun bilancio: eseguire prima il consolidamento.', 'No statements yet: run the consolidation first.', 'Noch kein Abschluss: zuerst die Konsolidierung ausführen.', 'Pas encore d\'états : exécutez d\'abord la consolidation.'],
            'CONS.UI.STMT_BALANCE_SHEET' => ['Stato patrimoniale', 'Balance sheet', 'Bilanz', 'Bilan'],
            'CONS.UI.STMT_INCOME' => ['Conto economico', 'Income statement', 'Erfolgsrechnung', 'Compte de résultat'],
            'CONS.UI.STMT_CASH_FLOW' => ['Rendiconto finanziario (OIC 10 / FER 4)', 'Cash flow statement (OIC 10 / FER 4)', 'Geldflussrechnung (OIC 10 / FER 4)', 'Tableau de flux de trésorerie (OIC 10 / FER 4)'],
            'CONS.UI.STMT_CASH_FLOW_UNAVAILABLE' => ['Il rendiconto finanziario richiede i saldi di apertura nei reporting package.', 'The cash flow statement needs the opening balances in the reporting packages.', 'Die Geldflussrechnung benötigt die Eröffnungssalden in den Reporting-Packages.', 'Le tableau de flux de trésorerie requiert les soldes d\'ouverture dans les reporting packages.'],
            'CONS.UI.STMT_EQUITY' => ['Variazioni del patrimonio netto', 'Changes in equity', 'Eigenkapitalveränderungen', 'Variation des capitaux propres'],
            'CONS.UI.STMT_UNBALANCED' => ['Il bilancio non quadra: attività diverse da passività e patrimonio netto.', 'The balance sheet does not balance: assets differ from liabilities and equity.', 'Die Bilanz geht nicht auf: Aktiven weichen von Passiven und Eigenkapital ab.', 'Le bilan n\'est pas équilibré : l\'actif diffère du passif et des capitaux propres.'],
            'CONS.UI.STMT_TOTAL_ASSETS' => ['Totale attività', 'Total assets', 'Total Aktiven', 'Total actif'],
            'CONS.UI.STMT_TOTAL_LIABILITIES_EQUITY' => ['Totale passività e patrimonio netto', 'Total liabilities and equity', 'Total Passiven und Eigenkapital', 'Total passif et capitaux propres'],
            'CONS.UI.STMT_NET_INCOME' => ['Utile del periodo', 'Profit for the period', 'Periodenergebnis', 'Résultat de la période'],
            'CONS.UI.STMT_NET_INCOME_NCI' => ['di cui terzi (NCI)', 'of which non-controlling (NCI)', 'davon Minderheiten (NCI)', 'dont minoritaires (NCI)'],
            'CONS.UI.STMT_NET_INCOME_GROUP' => ['di pertinenza del gruppo', 'attributable to the group', 'Anteil des Konzerns', 'part du groupe'],
            'CONS.UI.STMT_OPENING_CASH' => ['Disponibilità iniziali', 'Opening cash', 'Anfangsbestand flüssige Mittel', 'Trésorerie d\'ouverture'],
            'CONS.UI.STMT_NET_CHANGE' => ['Variazione netta', 'Net change', 'Nettoveränderung', 'Variation nette'],
            'CONS.UI.STMT_CLOSING_CASH' => ['Disponibilità finali', 'Closing cash', 'Endbestand flüssige Mittel', 'Trésorerie de clôture'],
            'CONS.UI.STMT_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'CONS.UI.EXPORT_XLSX' => ['Scarica Excel', 'Download Excel', 'Excel herunterladen', 'Télécharger Excel'],
            'CONS.UI.EXPORT_XBRL' => ['Scarica XBRL', 'Download XBRL', 'XBRL herunterladen', 'Télécharger XBRL'],
            'CONS.UI.EXPORTED' => ['File scaricato.', 'File downloaded.', 'Datei heruntergeladen.', 'Fichier téléchargé.'],
        ];
    }
}
