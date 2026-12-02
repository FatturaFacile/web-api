<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the non-conformity, complaint and CAPA workspace (issue #201): the NCR register with its indicators, the
 * detail workspace (overview and containment, evidence gallery, 5 Whys / Ishikawa / 8D analyses, CAPA with the delayed
 * effectiveness check, timeline) and the CAPA register. Keys are QUALITY_NCR.*.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (SDI, PEC, AVS, LPP, QR-IBAN, P/IVA, CF, UID/IDI) and the quality acronyms (NCR, CAPA, 8D) stay untranslated.
 */
final class QualityNcrFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::labels(),
            self::actions(),
            self::messages(),
            self::enumerations(),
            self::analysisTexts(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'QUALITY_NCR.LIST_TITLE' => ['Non conformità e reclami', 'Non-conformities and complaints', 'Abweichungen und Reklamationen', 'Non-conformités et réclamations'],
            'QUALITY_NCR.LIST_SUBTITLE' => ['Registro delle non conformità interne, dei fornitori e dei reclami clienti', 'Register of internal, supplier and customer complaint non-conformities', 'Register der internen, Lieferanten- und Kundenabweichungen', 'Registre des non-conformités internes, fournisseurs et réclamations clients'],
            'QUALITY_NCR.DETAIL_TITLE' => ['Dettaglio non conformità', 'Non-conformity detail', 'Abweichungsdetail', 'Détail de la non-conformité'],
            'QUALITY_NCR.DETAIL_SUBTITLE' => ['Contenimento, evidenze, analisi delle cause e azioni CAPA', 'Containment, evidence, root cause analysis and CAPA', 'Eindämmung, Nachweise, Ursachenanalyse und CAPA', 'Confinement, preuves, analyse des causes et CAPA'],
            'QUALITY_NCR.CAPA_TITLE' => ['Registro CAPA', 'CAPA register', 'CAPA-Register', 'Registre CAPA'],
            'QUALITY_NCR.CAPA_SUBTITLE' => ['Azioni correttive e preventive con verifica dell\'efficacia a distanza di tempo', 'Corrective and preventive actions with delayed effectiveness verification', 'Korrektur- und Vorbeugemassnahmen mit zeitversetzter Wirksamkeitsprüfung', 'Actions correctives et préventives avec vérification d\'efficacité différée'],
            'QUALITY_NCR.NUMBER' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'QUALITY_NCR.TITLE' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'QUALITY_NCR.DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'QUALITY_NCR.SOURCE' => ['Origine', 'Source', 'Herkunft', 'Origine'],
            'QUALITY_NCR.SEVERITY' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'QUALITY_NCR.PRIORITY' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'QUALITY_NCR.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'QUALITY_NCR.DETECTED_AT' => ['Data rilevazione', 'Detected on', 'Festgestellt am', 'Date de détection'],
            'QUALITY_NCR.DUE_DATE' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'QUALITY_NCR.DEPARTMENT' => ['Reparto', 'Department', 'Abteilung', 'Service'],
            'QUALITY_NCR.OWNER' => ['Responsabile', 'Owner', 'Verantwortlich', 'Responsable'],
            'QUALITY_NCR.ASSIGNEE' => ['Assegnatario', 'Assignee', 'Zuständig', 'Assigné'],
            'QUALITY_NCR.PARTNER' => ['Cliente / fornitore', 'Customer / supplier', 'Kunde / Lieferant', 'Client / fournisseur'],
            'QUALITY_NCR.PRODUCT' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'QUALITY_NCR.LOT_NUMBER' => ['Lotto / matricola', 'Lot / serial number', 'Charge / Seriennummer', 'Lot / numéro de série'],
            'QUALITY_NCR.STOCK_LOT_ID' => ['ID lotto a magazzino', 'Stock lot ID', 'Lager-Chargen-ID', 'ID du lot en stock'],
            'QUALITY_NCR.PURCHASE_ORDER_ID' => ['ID ordine di acquisto', 'Purchase order ID', 'Bestell-ID', 'ID de commande d\'achat'],
            'QUALITY_NCR.SALES_ORDER_ID' => ['ID ordine di vendita', 'Sales order ID', 'Verkaufsauftrags-ID', 'ID de commande de vente'],
            'QUALITY_NCR.PRODUCTION_ORDER_ID' => ['ID ordine di produzione', 'Production order ID', 'Fertigungsauftrags-ID', 'ID d\'ordre de fabrication'],
            'QUALITY_NCR.INSPECTION_PLAN_ID' => ['ID piano di collaudo', 'Inspection plan ID', 'Prüfplan-ID', 'ID du plan de contrôle'],
            'QUALITY_NCR.SECTION_LINKS' => ['Riferimenti collegati', 'Linked references', 'Verknüpfte Referenzen', 'Références liées'],
            'QUALITY_NCR.SECTION_CONTAINMENT' => ['Contenimento e costo della non qualità', 'Containment and cost of non-quality', 'Eindämmung und Fehlerkosten', 'Confinement et coût de non-qualité'],
            'QUALITY_NCR.CONTAINMENT_TYPE' => ['Tipo di contenimento', 'Containment type', 'Art der Eindämmung', 'Type de confinement'],
            'QUALITY_NCR.CONTAINMENT_ACTION' => ['Azione immediata', 'Immediate action', 'Sofortmassnahme', 'Action immédiate'],
            'QUALITY_NCR.CONTAINMENT_COMPLETED' => ['Contenimento completato', 'Containment completed', 'Eindämmung abgeschlossen', 'Confinement terminé'],
            'QUALITY_NCR.AFFECTED_QUANTITY' => ['Quantità interessata', 'Affected quantity', 'Betroffene Menge', 'Quantité concernée'],
            'QUALITY_NCR.BLOCKED_QUANTITY' => ['Quantità bloccata', 'Blocked quantity', 'Gesperrte Menge', 'Quantité bloquée'],
            'QUALITY_NCR.NON_QUALITY_COST' => ['Costo della non qualità', 'Cost of non-quality', 'Fehlerkosten', 'Coût de non-qualité'],
            'QUALITY_NCR.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'QUALITY_NCR.ROOT_CAUSE' => ['Causa radice', 'Root cause', 'Grundursache', 'Cause racine'],
            'QUALITY_NCR.CLOSURE_NOTES' => ['Note di chiusura', 'Closure notes', 'Abschlussnotizen', 'Notes de clôture'],
            'QUALITY_NCR.CANCEL_REASON' => ['Motivo dell\'annullamento', 'Cancellation reason', 'Stornierungsgrund', 'Motif de l\'annulation'],
            'QUALITY_NCR.SEARCH' => ['Cerca per numero, titolo o lotto', 'Search by number, title or lot', 'Nach Nummer, Titel oder Charge suchen', 'Rechercher par numéro, titre ou lot'],
            'QUALITY_NCR.FROM' => ['Dal', 'From', 'Von', 'Du'],
            'QUALITY_NCR.TO' => ['Al', 'To', 'Bis', 'Au'],
            'QUALITY_NCR.OVERDUE' => ['In ritardo', 'Overdue', 'Überfällig', 'En retard'],
            'QUALITY_NCR.ONLY_OVERDUE' => ['Solo in ritardo', 'Overdue only', 'Nur überfällige', 'En retard seulement'],
            'QUALITY_NCR.ONLY_PENDING_CHECK' => ['Verifica in attesa', 'Pending check', 'Prüfung ausstehend', 'Vérification en attente'],
            'QUALITY_NCR.ONLY_CHECK_OVERDUE' => ['Verifica scaduta', 'Check overdue', 'Prüfung überfällig', 'Vérification en retard'],
            'QUALITY_NCR.KPI_OPEN' => ['NCR aperte', 'Open NCRs', 'Offene NCR', 'NCR ouvertes'],
            'QUALITY_NCR.KPI_OVERDUE_NCR' => ['NCR in ritardo', 'Overdue NCRs', 'Überfällige NCR', 'NCR en retard'],
            'QUALITY_NCR.KPI_CRITICAL' => ['NCR critiche', 'Critical NCRs', 'Kritische NCR', 'NCR critiques'],
            'QUALITY_NCR.KPI_OVERDUE_CAPA' => ['CAPA in ritardo', 'Overdue CAPAs', 'Überfällige CAPA', 'CAPA en retard'],
            'QUALITY_NCR.KPI_CAPA_OPEN' => ['CAPA aperte', 'Open CAPAs', 'Offene CAPA', 'CAPA ouvertes'],
            'QUALITY_NCR.KPI_PENDING_CHECKS' => ['Verifiche di efficacia in attesa', 'Pending effectiveness checks', 'Ausstehende Wirksamkeitsprüfungen', 'Vérifications d\'efficacité en attente'],
            'QUALITY_NCR.KPI_OVERDUE_CHECKS' => ['Verifiche di efficacia scadute', 'Overdue effectiveness checks', 'Überfällige Wirksamkeitsprüfungen', 'Vérifications d\'efficacité en retard'],
            'QUALITY_NCR.KPI_UPCOMING_CHECKS' => ['Verifiche nei prossimi 30 giorni', 'Checks due in 30 days', 'Prüfungen in 30 Tagen', 'Vérifications dans 30 jours'],
            'QUALITY_NCR.KPI_NOT_EFFECTIVE' => ['Azioni non efficaci', 'Ineffective actions', 'Unwirksame Massnahmen', 'Actions inefficaces'],
            'QUALITY_NCR.TAB_OVERVIEW' => ['Panoramica e contenimento', 'Overview and containment', 'Übersicht und Eindämmung', 'Aperçu et confinement'],
            'QUALITY_NCR.TAB_EVIDENCE' => ['Evidenze', 'Evidence', 'Nachweise', 'Preuves'],
            'QUALITY_NCR.TAB_RCA' => ['Analisi delle cause', 'Root cause analysis', 'Ursachenanalyse', 'Analyse des causes'],
            'QUALITY_NCR.TAB_CAPA' => ['CAPA e verifica efficacia', 'CAPA and effectiveness', 'CAPA und Wirksamkeit', 'CAPA et efficacité'],
            'QUALITY_NCR.TAB_TIMELINE' => ['Storico', 'Timeline', 'Verlauf', 'Historique'],
            'QUALITY_NCR.CAPA_TYPE' => ['Tipo azione', 'Action type', 'Massnahmentyp', 'Type d\'action'],
            'QUALITY_NCR.CHECK_DUE' => ['Verifica entro', 'Check due', 'Prüfung bis', 'Vérification avant'],
            'QUALITY_NCR.ACTION_PLAN' => ['Piano d\'azione', 'Action plan', 'Massnahmenplan', 'Plan d\'action'],
            'QUALITY_NCR.ROOT_CAUSE_REF' => ['Causa radice di riferimento', 'Root cause reference', 'Referenz zur Grundursache', 'Cause racine de référence'],
            'QUALITY_NCR.VERIFICATION_DELAY' => ['Verifica dopo (giorni)', 'Verify after (days)', 'Prüfung nach (Tagen)', 'Vérifier après (jours)'],
            'QUALITY_NCR.DAYS' => ['giorni', 'days', 'Tage', 'jours'],
            'QUALITY_NCR.VERIFICATION_CRITERIA' => ['Criteri e KPI di verifica', 'Verification criteria and KPIs', 'Prüfkriterien und KPIs', 'Critères et KPI de vérification'],
            'QUALITY_NCR.VERIFICATION_EVIDENCE' => ['Evidenze oggettive e note', 'Objective evidence and notes', 'Objektive Nachweise und Notizen', 'Preuves objectives et notes'],
            'QUALITY_NCR.IMPLEMENTATION_NOTES' => ['Note di implementazione', 'Implementation notes', 'Umsetzungsnotizen', 'Notes de mise en œuvre'],
            'QUALITY_NCR.RESULT_EFFECTIVE' => ['Efficace', 'Effective', 'Wirksam', 'Efficace'],
            'QUALITY_NCR.RESULT_NOT_EFFECTIVE' => ['Non efficace', 'Not effective', 'Nicht wirksam', 'Non efficace'],
            'QUALITY_NCR.RAISE_FOLLOW_UP' => ['Emetti un\'azione di seguito', 'Raise a follow-up action', 'Folgemassnahme erfassen', 'Émettre une action de suivi'],
            'QUALITY_NCR.NO_NCR' => ['Nessuna non conformità', 'No non-conformities', 'Keine Abweichungen', 'Aucune non-conformité'],
            'QUALITY_NCR.NO_CAPA' => ['Nessuna azione CAPA', 'No CAPA actions', 'Keine CAPA-Massnahmen', 'Aucune action CAPA'],
            'QUALITY_NCR.NO_EVIDENCE' => ['Nessuna evidenza caricata', 'No evidence uploaded', 'Keine Nachweise hochgeladen', 'Aucune preuve téléversée'],
            'QUALITY_NCR.NO_ANALYSES' => ['Nessuna analisi avviata', 'No analysis opened', 'Keine Analyse eröffnet', 'Aucune analyse ouverte'],
            'QUALITY_NCR.NOT_FOUND' => ['Non conformità non trovata', 'Non-conformity not found', 'Abweichung nicht gefunden', 'Non-conformité introuvable'],
            'QUALITY_NCR.EVIDENCE_CAPTION' => ['Didascalia (facoltativa)', 'Caption (optional)', 'Beschriftung (optional)', 'Légende (facultative)'],
            'QUALITY_NCR.EVIDENCE_HINT' => ['Foto JPG, PNG, WebP o documenti PDF e Office fino a 10 MB', 'JPG, PNG, WebP photos or PDF and Office documents up to 10 MB', 'JPG-, PNG-, WebP-Fotos oder PDF- und Office-Dokumente bis 10 MB', 'Photos JPG, PNG, WebP ou documents PDF et Office jusqu\'à 10 Mo'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'QUALITY_NCR.NEW_NCR' => ['Nuova non conformità', 'New non-conformity', 'Neue Abweichung', 'Nouvelle non-conformité'],
            'QUALITY_NCR.EDIT_NCR' => ['Modifica non conformità', 'Edit non-conformity', 'Abweichung bearbeiten', 'Modifier la non-conformité'],
            'QUALITY_NCR.NEW_CAPA' => ['Nuova azione CAPA', 'New CAPA action', 'Neue CAPA-Massnahme', 'Nouvelle action CAPA'],
            'QUALITY_NCR.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'QUALITY_NCR.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'QUALITY_NCR.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'QUALITY_NCR.REMOVE' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'QUALITY_NCR.BACK' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'QUALITY_NCR.DOWNLOAD' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'QUALITY_NCR.UPLOAD_EVIDENCE' => ['Carica evidenza', 'Upload evidence', 'Nachweis hochladen', 'Téléverser une preuve'],
            'QUALITY_NCR.PRINT_REPORT' => ['Stampa rapporto NCR/8D', 'Print NCR/8D report', 'NCR/8D-Bericht drucken', 'Imprimer le rapport NCR/8D'],
            'QUALITY_NCR.ACTION_INVESTIGATE' => ['Avvia indagine', 'Start investigation', 'Untersuchung starten', 'Démarrer l\'enquête'],
            'QUALITY_NCR.MOVE_TO' => ['Passa a', 'Move to', 'Wechseln zu', 'Passer à'],
            'QUALITY_NCR.COMPLETE_CONTAINMENT' => ['Completa contenimento', 'Complete containment', 'Eindämmung abschliessen', 'Terminer le confinement'],
            'QUALITY_NCR.ACTION_CLOSE' => ['Chiudi non conformità', 'Close non-conformity', 'Abweichung schliessen', 'Clôturer la non-conformité'],
            'QUALITY_NCR.ACTION_CANCEL_NCR' => ['Annulla non conformità', 'Cancel non-conformity', 'Abweichung stornieren', 'Annuler la non-conformité'],
            'QUALITY_NCR.ACTION_START' => ['Avvia', 'Start', 'Starten', 'Démarrer'],
            'QUALITY_NCR.ACTION_COMPLETE' => ['Completa', 'Complete', 'Abschliessen', 'Terminer'],
            'QUALITY_NCR.ACTION_SCHEDULE' => ['Pianifica verifica', 'Schedule check', 'Prüfung planen', 'Planifier la vérification'],
            'QUALITY_NCR.ACTION_VERIFY' => ['Verifica efficacia', 'Verify effectiveness', 'Wirksamkeit prüfen', 'Vérifier l\'efficacité'],
            'QUALITY_NCR.ACTION_CANCEL' => ['Annulla azione', 'Cancel action', 'Massnahme stornieren', 'Annuler l\'action'],
            'QUALITY_NCR.OPEN_ANALYSIS' => ['Apri analisi', 'Open analysis', 'Analyse eröffnen', 'Ouvrir l\'analyse'],
            'QUALITY_NCR.CONCLUDE_ANALYSIS' => ['Concludi analisi', 'Conclude analysis', 'Analyse abschliessen', 'Conclure l\'analyse'],
            'QUALITY_NCR.ADD_WHY' => ['Aggiungi un perché', 'Add a why', 'Warum hinzufügen', 'Ajouter un pourquoi'],
            'QUALITY_NCR.ADD_CAUSE' => ['Aggiungi causa', 'Add cause', 'Ursache hinzufügen', 'Ajouter une cause'],
            'QUALITY_NCR.ADD_SUB_CAUSE' => ['Aggiungi sotto-causa', 'Add sub-cause', 'Unterursache hinzufügen', 'Ajouter une sous-cause'],
            'QUALITY_NCR.ADD_MEMBER' => ['Aggiungi membro', 'Add member', 'Mitglied hinzufügen', 'Ajouter un membre'],
            'QUALITY_NCR.ADD_ICA' => ['Aggiungi azione di contenimento', 'Add containment action', 'Sofortmassnahme hinzufügen', 'Ajouter une action de confinement'],
            'QUALITY_NCR.ADD_PCA' => ['Aggiungi azione correttiva permanente', 'Add permanent corrective action', 'Dauerhafte Korrekturmassnahme hinzufügen', 'Ajouter une action corrective permanente'],
            'QUALITY_NCR.ADD_MEASURE' => ['Aggiungi misura preventiva', 'Add preventive measure', 'Vorbeugemassnahme hinzufügen', 'Ajouter une mesure préventive'],
            'QUALITY_NCR.CONFIRM_DELETE_ANALYSIS' => ['Eliminare questa analisi?', 'Delete this analysis?', 'Diese Analyse löschen?', 'Supprimer cette analyse ?'],
            'QUALITY_NCR.CONFIRM_DELETE_EVIDENCE' => ['Rimuovere questa evidenza?', 'Remove this evidence?', 'Diesen Nachweis entfernen?', 'Retirer cette preuve ?'],
            'QUALITY_NCR.DIALOG_CREATE' => ['Nuova azione CAPA', 'New CAPA action', 'Neue CAPA-Massnahme', 'Nouvelle action CAPA'],
            'QUALITY_NCR.DIALOG_COMPLETE' => ['Completa l\'azione', 'Complete the action', 'Massnahme abschliessen', 'Terminer l\'action'],
            'QUALITY_NCR.DIALOG_SCHEDULE' => ['Pianifica la verifica di efficacia', 'Schedule the effectiveness check', 'Wirksamkeitsprüfung planen', 'Planifier la vérification d\'efficacité'],
            'QUALITY_NCR.DIALOG_VERIFY' => ['Verifica di efficacia', 'Effectiveness check', 'Wirksamkeitsprüfung', 'Vérification d\'efficacité'],
            'QUALITY_NCR.DIALOG_EVIDENCE' => ['Evidenze di implementazione', 'Implementation evidence', 'Umsetzungsnachweise', 'Preuves de mise en œuvre'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'QUALITY_NCR.SAVED' => ['Salvato', 'Saved', 'Gespeichert', 'Enregistré'],
            'QUALITY_NCR.ACTION_ERROR' => ['Operazione non riuscita', 'The operation failed', 'Vorgang fehlgeschlagen', 'L\'opération a échoué'],
            'QUALITY_NCR.FILE_TOO_LARGE' => ['Il file supera i 10 MB', 'The file exceeds 10 MB', 'Die Datei überschreitet 10 MB', 'Le fichier dépasse 10 Mo'],
            'QUALITY_NCR.FISHBONE_ARIA' => ['Diagramma di Ishikawa a lisca di pesce', 'Ishikawa fishbone diagram', 'Ishikawa-Fischgrätendiagramm', 'Diagramme d\'Ishikawa en arête de poisson'],
            'QUALITY_NCR.EFFECT' => ['Effetto', 'Effect', 'Wirkung', 'Effet'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        $groups = [
            'SOURCE' => [
                'INTERNAL' => ['Interna', 'Internal', 'Intern', 'Interne'],
                'SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
                'CUSTOMER_COMPLAINT' => ['Reclamo cliente', 'Customer complaint', 'Kundenreklamation', 'Réclamation client'],
                'AUDIT' => ['Audit', 'Audit', 'Audit', 'Audit'],
                'MANUFACTURING' => ['Produzione', 'Manufacturing', 'Produktion', 'Production'],
            ],
            'SEVERITY' => [
                'MINOR' => ['Minore', 'Minor', 'Gering', 'Mineure'],
                'MAJOR' => ['Maggiore', 'Major', 'Schwerwiegend', 'Majeure'],
                'CRITICAL' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            ],
            'PRIORITY' => [
                'LOW' => ['Bassa', 'Low', 'Niedrig', 'Basse'],
                'MEDIUM' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
                'HIGH' => ['Alta', 'High', 'Hoch', 'Haute'],
                'URGENT' => ['Urgente', 'Urgent', 'Dringend', 'Urgente'],
            ],
            'STATUS' => [
                'OPEN' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
                'INVESTIGATING' => ['In analisi', 'Investigating', 'In Untersuchung', 'En analyse'],
                'CONTAINMENT' => ['Contenimento', 'Containment', 'Eindämmung', 'Confinement'],
                'RCA_IN_PROGRESS' => ['Analisi cause', 'Root cause analysis', 'Ursachenanalyse', 'Analyse des causes'],
                'CAPA_IN_PROGRESS' => ['CAPA in corso', 'CAPA in progress', 'CAPA in Arbeit', 'CAPA en cours'],
                'VERIFICATION' => ['Verifica', 'Verification', 'Verifizierung', 'Vérification'],
                'CLOSED' => ['Chiusa', 'Closed', 'Geschlossen', 'Clôturée'],
                'CANCELLED' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            ],
            'CAPA_STATUS' => [
                'OPEN' => ['Pianificata', 'Planned', 'Geplant', 'Planifiée'],
                'IN_PROGRESS' => ['In corso', 'In progress', 'In Arbeit', 'En cours'],
                'COMPLETED' => ['Implementata, verifica in attesa', 'Implemented, pending verification', 'Umgesetzt, Prüfung ausstehend', 'Mise en œuvre, vérification en attente'],
                'VERIFIED' => ['Verificata efficace', 'Verified effective', 'Als wirksam verifiziert', 'Vérifiée efficace'],
                'INEFFECTIVE' => ['Non efficace', 'Ineffective', 'Unwirksam', 'Inefficace'],
                'CANCELLED' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            ],
            'TYPE' => [
                'CORRECTIVE' => ['Correttiva', 'Corrective', 'Korrektiv', 'Corrective'],
                'PREVENTIVE' => ['Preventiva', 'Preventive', 'Präventiv', 'Préventive'],
            ],
            'CONTAINMENT' => [
                'QUARANTINE' => ['Quarantena', 'Quarantine', 'Quarantäne', 'Quarantaine'],
                'REWORK' => ['Rilavorazione', 'Rework', 'Nacharbeit', 'Retouche'],
                'SCRAP' => ['Scarto', 'Scrap', 'Ausschuss', 'Rebut'],
                'SORT' => ['Selezione', 'Sort', 'Sortierung', 'Tri'],
                'RETURN_TO_VENDOR' => ['Reso al fornitore', 'Return to vendor', 'Rücksendung an Lieferant', 'Retour au fournisseur'],
                'USE_AS_IS' => ['Utilizzo in deroga', 'Use as is', 'Verwendung mit Sonderfreigabe', 'Utilisation en dérogation'],
            ],
            'METHOD' => [
                'FIVE_WHYS' => ['5 Perché', '5 Whys', '5 Warum', '5 Pourquoi'],
                'ISHIKAWA' => ['Ishikawa (lisca di pesce)', 'Ishikawa (fishbone)', 'Ishikawa (Fischgräten)', 'Ishikawa (arête de poisson)'],
                'EIGHT_D' => ['Rapporto 8D', '8D report', '8D-Bericht', 'Rapport 8D'],
            ],
            'CATEGORY' => [
                'MAN' => ['Persone', 'Man', 'Mensch', 'Main-d\'œuvre'],
                'MACHINE' => ['Macchine', 'Machine', 'Maschine', 'Machine'],
                'METHOD' => ['Metodo', 'Method', 'Methode', 'Méthode'],
                'MATERIAL' => ['Materiali', 'Material', 'Material', 'Matière'],
                'MEASUREMENT' => ['Misura', 'Measurement', 'Messung', 'Mesure'],
                'ENVIRONMENT' => ['Ambiente', 'Environment', 'Umwelt', 'Milieu'],
            ],
            'ANALYSIS' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'CONCLUDED' => ['Conclusa', 'Concluded', 'Abgeschlossen', 'Conclue'],
            ],
            'EVENT' => [
                'RAISED' => ['Non conformità aperta', 'Non-conformity raised', 'Abweichung erfasst', 'Non-conformité ouverte'],
                'UPDATED' => ['Dati modificati', 'Details updated', 'Daten geändert', 'Données modifiées'],
                'STATUS_CHANGED' => ['Cambio di stato', 'Status change', 'Statuswechsel', 'Changement de statut'],
                'CLOSED' => ['Chiusa', 'Closed', 'Geschlossen', 'Clôturée'],
                'CONTAINMENT_COMPLETED' => ['Contenimento completato', 'Containment completed', 'Eindämmung abgeschlossen', 'Confinement terminé'],
                'EVIDENCE_ADDED' => ['Evidenza aggiunta', 'Evidence added', 'Nachweis hinzugefügt', 'Preuve ajoutée'],
                'EVIDENCE_REMOVED' => ['Evidenza rimossa', 'Evidence removed', 'Nachweis entfernt', 'Preuve retirée'],
                'RCA_OPENED' => ['Analisi aperta', 'Analysis opened', 'Analyse eröffnet', 'Analyse ouverte'],
                'RCA_UPDATED' => ['Analisi modificata', 'Analysis updated', 'Analyse geändert', 'Analyse modifiée'],
                'RCA_CONCLUDED' => ['Analisi conclusa', 'Analysis concluded', 'Analyse abgeschlossen', 'Analyse conclue'],
                'RCA_DELETED' => ['Analisi eliminata', 'Analysis deleted', 'Analyse gelöscht', 'Analyse supprimée'],
                'CAPA_RAISED' => ['Azione CAPA emessa', 'CAPA action raised', 'CAPA-Massnahme erfasst', 'Action CAPA émise'],
                'CAPA_IN_PROGRESS' => ['Azione CAPA avviata', 'CAPA action started', 'CAPA-Massnahme gestartet', 'Action CAPA démarrée'],
                'CAPA_COMPLETED' => ['Azione CAPA implementata', 'CAPA action implemented', 'CAPA-Massnahme umgesetzt', 'Action CAPA mise en œuvre'],
                'CAPA_VERIFIED' => ['Efficacia verificata', 'Effectiveness verified', 'Wirksamkeit verifiziert', 'Efficacité vérifiée'],
                'CAPA_INEFFECTIVE' => ['Azione non efficace', 'Action ineffective', 'Massnahme unwirksam', 'Action inefficace'],
                'CAPA_CANCELLED' => ['Azione CAPA annullata', 'CAPA action cancelled', 'CAPA-Massnahme storniert', 'Action CAPA annulée'],
                'VERIFICATION_SCHEDULED' => ['Verifica di efficacia pianificata', 'Effectiveness check scheduled', 'Wirksamkeitsprüfung geplant', 'Vérification d\'efficacité planifiée'],
            ],
        ];

        $entries = [];
        foreach ($groups as $group => $values) {
            foreach ($values as $value => $tuple) {
                $entries["QUALITY_NCR.{$group}_{$value}"] = $tuple;
            }
        }

        return $entries;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function analysisTexts(): array
    {
        $entries = [
            'QUALITY_NCR.PROBLEM_STATEMENT' => ['Enunciato del problema', 'Problem statement', 'Problembeschreibung', 'Énoncé du problème'],
            'QUALITY_NCR.WHY_N' => ['Perché', 'Why', 'Warum', 'Pourquoi'],
            'QUALITY_NCR.WHY_QUESTION' => ['Domanda (facoltativa)', 'Question (optional)', 'Frage (optional)', 'Question (facultative)'],
            'QUALITY_NCR.WHY_ANSWER' => ['Risposta', 'Answer', 'Antwort', 'Réponse'],
            'QUALITY_NCR.CAUSE' => ['Causa', 'Cause', 'Ursache', 'Cause'],
            'QUALITY_NCR.SUB_CAUSE' => ['Sotto-causa', 'Sub-cause', 'Unterursache', 'Sous-cause'],
            'QUALITY_NCR.VERIFICATION_NOTES' => ['Note di verifica', 'Verification notes', 'Verifizierungsnotizen', 'Notes de vérification'],
            'QUALITY_NCR.TEAM_LEADER' => ['Responsabile del team', 'Team leader', 'Teamleiter', 'Chef d\'équipe'],
            'QUALITY_NCR.SPONSOR' => ['Sponsor', 'Sponsor', 'Sponsor', 'Sponsor'],
            'QUALITY_NCR.TEAM_MEMBERS' => ['Membri del team interfunzionale', 'Cross-functional team members', 'Mitglieder des funktionsübergreifenden Teams', 'Membres de l\'équipe pluridisciplinaire'],
            'QUALITY_NCR.MEMBER_NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'QUALITY_NCR.MEMBER_ROLE' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'QUALITY_NCR.ICA_DESCRIPTION' => ['Azione di contenimento provvisoria', 'Interim containment action', 'Vorläufige Eindämmungsmassnahme', 'Action de confinement provisoire'],
            'QUALITY_NCR.VERIFIED' => ['Verificata', 'Verified', 'Verifiziert', 'Vérifiée'],
            'QUALITY_NCR.ESCAPE_POINT' => ['Punto di fuga (dove poteva essere intercettato)', 'Escape point (where it could have been caught)', 'Fluchtpunkt (wo der Fehler hätte entdeckt werden können)', 'Point d\'échappement (où il aurait pu être détecté)'],
            'QUALITY_NCR.LINKED_ANALYSES' => ['Analisi 5 Perché / Ishikawa collegate', 'Linked 5 Whys / Ishikawa analyses', 'Verknüpfte 5-Warum- / Ishikawa-Analysen', 'Analyses 5 Pourquoi / Ishikawa liées'],
            'QUALITY_NCR.IMPLEMENTATION' => ['Implementazione dell\'azione correttiva', 'Corrective action implementation', 'Umsetzung der Korrekturmassnahme', 'Mise en œuvre de l\'action corrective'],
            'QUALITY_NCR.VALIDATION' => ['Validazione dell\'efficacia', 'Effectiveness validation', 'Validierung der Wirksamkeit', 'Validation de l\'efficacité'],
            'QUALITY_NCR.RECOGNITION' => ['Riconoscimento del team', 'Team recognition', 'Anerkennung des Teams', 'Reconnaissance de l\'équipe'],
            'QUALITY_NCR.SIGNED_OFF_BY' => ['Approvato da', 'Signed off by', 'Freigegeben von', 'Approuvé par'],
            'QUALITY_NCR.EIGHT_D_CLOSED' => ['8D chiuso formalmente', '8D formally closed', '8D formell abgeschlossen', '8D formellement clôturé'],
            'QUALITY_NCR.EIGHT_D_D1' => ['Team', 'Team', 'Team', 'Équipe'],
            'QUALITY_NCR.EIGHT_D_D2' => ['Problema', 'Problem', 'Problem', 'Problème'],
            'QUALITY_NCR.EIGHT_D_D3' => ['Contenimento', 'Containment', 'Eindämmung', 'Confinement'],
            'QUALITY_NCR.EIGHT_D_D4' => ['Causa radice', 'Root cause', 'Grundursache', 'Cause racine'],
            'QUALITY_NCR.EIGHT_D_D5' => ['Azioni correttive', 'Corrective actions', 'Korrekturmassnahmen', 'Actions correctives'],
            'QUALITY_NCR.EIGHT_D_D6' => ['Implementazione', 'Implementation', 'Umsetzung', 'Mise en œuvre'],
            'QUALITY_NCR.EIGHT_D_D7' => ['Prevenzione', 'Prevention', 'Vorbeugung', 'Prévention'],
            'QUALITY_NCR.EIGHT_D_D8' => ['Chiusura', 'Closure', 'Abschluss', 'Clôture'],
            'QUALITY_NCR.W_WHO' => ['Chi', 'Who', 'Wer', 'Qui'],
            'QUALITY_NCR.W_WHAT' => ['Che cosa', 'What', 'Was', 'Quoi'],
            'QUALITY_NCR.W_WHERE' => ['Dove', 'Where', 'Wo', 'Où'],
            'QUALITY_NCR.W_WHEN' => ['Quando', 'When', 'Wann', 'Quand'],
            'QUALITY_NCR.W_WHY' => ['Perché', 'Why', 'Warum', 'Pourquoi'],
            'QUALITY_NCR.W_HOW' => ['Come', 'How', 'Wie', 'Comment'],
            'QUALITY_NCR.W_HOW_MANY' => ['Quanti', 'How many', 'Wie viele', 'Combien'],
            'QUALITY_NCR.MEASURE_FMEA' => ['Aggiornamento FMEA', 'FMEA update', 'FMEA-Aktualisierung', 'Mise à jour de l\'AMDEC'],
            'QUALITY_NCR.MEASURE_CONTROL_PLAN' => ['Piano di controllo', 'Control plan', 'Prüfplan', 'Plan de surveillance'],
            'QUALITY_NCR.MEASURE_SOP' => ['Procedura operativa (SOP)', 'Standard operating procedure (SOP)', 'Arbeitsanweisung (SOP)', 'Procédure opérationnelle (SOP)'],
            'QUALITY_NCR.MEASURE_TRAINING' => ['Formazione', 'Training', 'Schulung', 'Formation'],
            'QUALITY_NCR.MEASURE_OTHER' => ['Altro', 'Other', 'Andere', 'Autre'],
        ];

        return $entries;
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
