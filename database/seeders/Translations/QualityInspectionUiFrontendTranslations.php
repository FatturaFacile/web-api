<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the Angular screens of the quality inspection module (Mod 066): the control plan designer, the inspection queue
 * and measurement entry, the SPC dashboard, the NCR and 8D boards and the COPQ dashboard. The keys are QI.F.<field>, QI.A.<action>,
 * QI.S.<section>, QI.M.<message>, QI.KPI.<name> and QI.HINT.<name>; the navigation entries, page titles, enumeration values (QI.V.*),
 * disciplines (QI.DISCIPLINE.*), certificate types and API error codes (QI.ERR.*) live in QualityInspectionFrontendTranslations.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Acronyms (AQL, SPC, NCR, 8D, CAPA, COPQ, LSL, USL, UCL, LCL, EN 10204) stay untranslated.
 */
final class QualityInspectionUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::fields(),
            self::actions(),
            self::sections(),
            self::messages(),
            self::indicators(),
            self::hints(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'QI.F.accept_number' => ['Accettazione (Ac)', 'Accept number (Ac)', 'Annahmezahl (Ac)', 'Nombre d’acceptation (Ac)'],
            'QI.F.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'QI.F.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'QI.F.admin_cost' => ['Costi amministrativi', 'Administrative cost', 'Administrative Kosten', 'Coûts administratifs'],
            'QI.F.all_stages' => ['Tutte le fasi', 'All stages', 'Alle Stufen', 'Toutes les étapes'],
            'QI.F.aql' => ['AQL', 'AQL', 'AQL', 'AQL'],
            'QI.F.assignee' => ['Assegnatario', 'Assignee', 'Verantwortlich', 'Responsable'],
            'QI.F.blocks_release' => ['Blocca il rilascio', 'Blocks release', 'Blockiert Freigabe', 'Bloque la libération'],
            'QI.F.category' => ['Categoria prodotto', 'Product category', 'Produktkategorie', 'Catégorie de produit'],
            'QI.F.certificate_type' => ['Tipo di certificato', 'Certificate type', 'Zeugnisart', 'Type de certificat'],
            'QI.F.check_type' => ['Tipo di controllo', 'Check type', 'Prüfart', 'Type de contrôle'],
            'QI.F.cl' => ['CL', 'CL', 'CL', 'CL'],
            'QI.F.code' => ['Codice', 'Code', 'Code', 'Code'],
            'QI.F.code_letter' => ['Lettera codice', 'Code letter', 'Kennbuchstabe', 'Lettre code'],
            'QI.F.concession_granted' => ['Concessione accordata', 'Concession granted', 'Sonderfreigabe erteilt', 'Dérogation accordée'],
            'QI.F.concession_notes' => ['Motivazione della concessione', 'Concession notes', 'Begründung der Sonderfreigabe', 'Motif de la dérogation'],
            'QI.F.control_plan' => ['Piano di controllo', 'Control plan', 'Prüfplan', 'Plan de contrôle'],
            'QI.F.copq_administrative' => ['Amministrativi', 'Administrative', 'Administrativ', 'Administratifs'],
            'QI.F.copq_return' => ['Resi al fornitore', 'Returns', 'Rücksendungen', 'Retours'],
            'QI.F.copq_rework' => ['Rilavorazione', 'Rework', 'Nacharbeit', 'Retouche'],
            'QI.F.copq_scrap' => ['Scarto', 'Scrap', 'Ausschuss', 'Rebut'],
            'QI.F.created_at' => ['Creato il', 'Created', 'Erstellt', 'Créé le'],
            'QI.F.critical' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
            'QI.F.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'QI.F.disposition_notes' => ['Note sulla disposizione', 'Disposition notes', 'Notizen zur Disposition', 'Notes sur la disposition'],
            'QI.F.due_date' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'QI.F.effectiveness_check_date' => ['Data della verifica di efficacia', 'Effectiveness check date', 'Datum der Wirksamkeitsprüfung', 'Date de vérification d’efficacité'],
            'QI.F.every_n' => ['Controlla un’unità ogni N', 'Check one unit every N', 'Jede N-te Einheit prüfen', 'Contrôler une unité sur N'],
            'QI.F.evidence' => ['Evidenza', 'Evidence', 'Nachweis', 'Preuve'],
            'QI.F.file_size' => ['Dimensione', 'Size', 'Größe', 'Taille'],
            'QI.F.from' => ['Dal', 'From', 'Von', 'Du'],
            'QI.F.gauge' => ['Misurazione rispetto ai limiti di tolleranza', 'Measurement against the tolerance limits', 'Messwert gegenüber den Toleranzgrenzen', 'Mesure par rapport aux limites de tolérance'],
            'QI.F.generated_at' => ['Generato il', 'Generated', 'Erzeugt', 'Généré le'],
            'QI.F.implementation_notes' => ['Note di implementazione', 'Implementation notes', 'Notizen zur Umsetzung', 'Notes de mise en œuvre'],
            'QI.F.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'QI.F.inspected_at' => ['Ispezionato il', 'Inspected', 'Geprüft am', 'Inspecté le'],
            'QI.F.inspection' => ['Ispezione', 'Inspection', 'Prüfung', 'Inspection'],
            'QI.F.inspection_level' => ['Livello di ispezione', 'Inspection level', 'Prüfniveau', 'Niveau d’inspection'],
            'QI.F.inspector' => ['Ispettore', 'Inspector', 'Prüfer', 'Inspecteur'],
            'QI.F.instructions' => ['Istruzioni di controllo', 'Inspection instructions', 'Prüfanweisung', 'Instructions de contrôle'],
            'QI.F.instrument_type' => ['Tipo di strumento', 'Instrument type', 'Messmittelart', 'Type d’instrument'],
            'QI.F.lang_de' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'QI.F.lang_en' => ['Inglese', 'English', 'Englisch', 'Anglais'],
            'QI.F.lang_fr' => ['Francese', 'French', 'Französisch', 'Français'],
            'QI.F.lang_it' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'QI.F.language' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'QI.F.lcl' => ['LCL', 'LCL', 'LCL', 'LCL'],
            'QI.F.lead_owner' => ['Responsabile (lead)', 'Lead owner', 'Verantwortlicher (Lead)', 'Pilote (lead)'],
            'QI.F.link_ncr' => ['Collega un’altra NCR', 'Link another NCR', 'Weitere NCR verknüpfen', 'Lier une autre NCR'],
            'QI.F.linked_ncrs' => ['NCR collegate', 'Linked NCRs', 'Verknüpfte NCR', 'NCR liées'],
            'QI.F.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'QI.F.lot_quantity' => ['Quantità del lotto', 'Lot quantity', 'Chargenmenge', 'Quantité du lot'],
            'QI.F.lsl' => ['LSL', 'LSL', 'LSL', 'LSL'],
            'QI.F.mandatory' => ['Obbligatorio', 'Mandatory', 'Verpflichtend', 'Obligatoire'],
            'QI.F.measured_value' => ['Valore misurato', 'Measured value', 'Messwert', 'Valeur mesurée'],
            'QI.F.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'QI.F.new_cause' => ['Nuova causa', 'New cause', 'Neue Ursache', 'Nouvelle cause'],
            'QI.F.nominal' => ['Nominale', 'Nominal', 'Nennwert', 'Nominal'],
            'QI.F.note' => ['Nota', 'Note', 'Notiz', 'Note'],
            'QI.F.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'QI.F.opened_at' => ['Aperta il', 'Opened', 'Eröffnet am', 'Ouverte le'],
            'QI.F.out_of_control' => ['Fuori controllo', 'Out of control', 'Außer Kontrolle', 'Hors contrôle'],
            'QI.F.out_of_spec' => ['Fuori specifica', 'Out of spec', 'Außerhalb der Spezifikation', 'Hors spécification'],
            'QI.F.out_of_tolerance' => ['Fuori tolleranza', 'Out of tolerance', 'Außerhalb der Toleranz', 'Hors tolérance'],
            'QI.F.overdue' => ['In ritardo', 'Overdue', 'Überfällig', 'En retard'],
            'QI.F.parameter' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'QI.F.parameter_name' => ['Nome del parametro', 'Parameter name', 'Parametername', 'Nom du paramètre'],
            'QI.F.parameters' => ['Parametri', 'Parameters', 'Parameter', 'Paramètres'],
            'QI.F.preview_lot_size' => ['Dimensione del lotto (anteprima)', 'Lot size (preview)', 'Losgröße (Vorschau)', 'Taille du lot (aperçu)'],
            'QI.F.problem' => ['Problema', 'Problem', 'Problem', 'Problème'],
            'QI.F.problem_how' => ['Come (How)', 'How', 'Wie (How)', 'Comment (How)'],
            'QI.F.problem_how_many' => ['Quanti (How many)', 'How many', 'Wie viele (How many)', 'Combien (How many)'],
            'QI.F.problem_what' => ['Cosa (What)', 'What', 'Was (What)', 'Quoi (What)'],
            'QI.F.problem_when' => ['Quando (When)', 'When', 'Wann (When)', 'Quand (When)'],
            'QI.F.problem_where' => ['Dove (Where)', 'Where', 'Wo (Where)', 'Où (Where)'],
            'QI.F.problem_who' => ['Chi (Who)', 'Who', 'Wer (Who)', 'Qui (Who)'],
            'QI.F.problem_why' => ['Perché (Why)', 'Why', 'Warum (Why)', 'Pourquoi (Why)'],
            'QI.F.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'QI.F.progress' => ['Avanzamento', 'Progress', 'Fortschritt', 'Avancement'],
            'QI.F.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'QI.F.quarantined' => ['In quarantena', 'Quarantined', 'In Quarantäne', 'En quarantaine'],
            'QI.F.range' => ['Range (R)', 'Range (R)', 'Spannweite (R)', 'Étendue (R)'],
            'QI.F.reject_number' => ['Rifiuto (Re)', 'Reject number (Re)', 'Rückweisezahl (Re)', 'Nombre de rejet (Re)'],
            'QI.F.release' => ['Rilascio', 'Release', 'Freigabe', 'Libération'],
            'QI.F.released' => ['Rilasciato', 'Released', 'Freigegeben', 'Libéré'],
            'QI.F.result' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'QI.F.return_cost' => ['Costi di reso', 'Return cost', 'Rücksendekosten', 'Coûts de retour'],
            'QI.F.rework_labor_cost' => ['Manodopera di rilavorazione', 'Rework labor', 'Nacharbeit Arbeitskosten', 'Main-d’œuvre de retouche'],
            'QI.F.rework_material_cost' => ['Materiale di rilavorazione', 'Rework material', 'Nacharbeit Materialkosten', 'Matériel de retouche'],
            'QI.F.rework_order' => ['Ordine di produzione di rilavorazione', 'Rework production order', 'Nacharbeits-Fertigungsauftrag', 'Ordre de fabrication de retouche'],
            'QI.F.root_cause_found' => ['Causa radice a cui porta la catena', 'Root cause the chain leads to', 'Grundursache, zu der die Kette führt', 'Cause racine à laquelle mène la chaîne'],
            'QI.F.root_cause_summary' => ['Sintesi della causa radice', 'Root cause summary', 'Zusammenfassung der Grundursache', 'Synthèse de la cause racine'],
            'QI.F.sample' => ['Campione', 'Sample', 'Stichprobe', 'Échantillon'],
            'QI.F.sample_size' => ['Dimensione del campione', 'Sample size', 'Stichprobenumfang', 'Taille de l’échantillon'],
            'QI.F.samples' => ['campioni', 'samples', 'Stichproben', 'échantillons'],
            'QI.F.sampling_method' => ['Metodo di campionamento', 'Sampling method', 'Stichprobenverfahren', 'Méthode d’échantillonnage'],
            'QI.F.scope' => ['Ambito', 'Scope', 'Geltungsbereich', 'Périmètre'],
            'QI.F.scope_category' => ['Categoria di prodotto', 'Product category', 'Produktkategorie', 'Catégorie de produit'],
            'QI.F.scope_product' => ['Singolo prodotto', 'Single product', 'Einzelnes Produkt', 'Produit unique'],
            'QI.F.scrap_cost' => ['Costo di scarto', 'Scrap cost', 'Ausschusskosten', 'Coût du rebut'],
            'QI.F.scrap_writeoff' => ['Rettifica di inventario per scarto', 'Scrap inventory write-off', 'Bestandsabschreibung (Ausschuss)', 'Sortie de stock pour rebut'],
            'QI.F.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'QI.F.serial_number' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'QI.F.severity' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'QI.F.signed_off_at' => ['Firmato il', 'Signed off', 'Abgezeichnet am', 'Validé le'],
            'QI.F.source_reference' => ['Riferimento documento di origine', 'Source document reference', 'Referenz des Ursprungsbelegs', 'Référence du document d’origine'],
            'QI.F.source_type' => ['Origine', 'Source', 'Quelle', 'Origine'],
            'QI.F.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'QI.F.subgroups' => ['sottogruppi', 'subgroups', 'Untergruppen', 'sous-groupes'],
            'QI.F.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'QI.F.supplier_return' => ['Reso a fornitore (acquisti)', 'Purchase return', 'Lieferantenrücksendung', 'Retour fournisseur'],
            'QI.F.systemic_notes' => ['Misure sistemiche per evitare la ricorrenza', 'Systemic measures to prevent recurrence', 'Systemische Maßnahmen gegen Wiederholung', 'Mesures systémiques contre la récurrence'],
            'QI.F.task_description' => ['Descrizione dell’attività', 'Task description', 'Aufgabenbeschreibung', 'Description de la tâche'],
            'QI.F.team' => ['Team', 'Team', 'Team', 'Équipe'],
            'QI.F.title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'QI.F.to' => ['Al', 'To', 'Bis', 'Au'],
            'QI.F.tolerance' => ['Tolleranza', 'Tolerance', 'Toleranz', 'Tolérance'],
            'QI.F.total_copq' => ['COPQ totale', 'Total COPQ', 'COPQ gesamt', 'COPQ total'],
            'QI.F.trigger_stage' => ['Fase di controllo', 'Trigger stage', 'Prüfstufe', 'Étape de contrôle'],
            'QI.F.ucl' => ['UCL', 'UCL', 'UCL', 'UCL'],
            'QI.F.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'QI.F.unit_cost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'QI.F.usl' => ['USL', 'USL', 'USL', 'USL'],
            'QI.F.validation_notes' => ['Note di validazione', 'Validation notes', 'Validierungsnotizen', 'Notes de validation'],
            'QI.F.verdict' => ['Esito', 'Verdict', 'Urteil', 'Verdict'],
            'QI.F.verification_notes' => ['Note di verifica', 'Verification notes', 'Verifizierungsnotizen', 'Notes de vérification'],
            'QI.F.verification_outcome' => ['Esito della verifica di efficacia', 'Effectiveness verification outcome', 'Ergebnis der Wirksamkeitsprüfung', 'Résultat de la vérification d’efficacité'],
            'QI.F.version' => ['Versione', 'Version', 'Version', 'Version'],
            'QI.F.why_answer' => ['Risposta', 'Answer', 'Antwort', 'Réponse'],
            'QI.F.why_question' => ['Perché?', 'Why?', 'Warum?', 'Pourquoi ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'QI.A.add_cause' => ['Aggiungi causa', 'Add cause', 'Ursache hinzufügen', 'Ajouter la cause'],
            'QI.A.add_parameter' => ['Aggiungi parametro', 'Add parameter', 'Parameter hinzufügen', 'Ajouter un paramètre'],
            'QI.A.add_task' => ['Aggiungi attività', 'Add task', 'Aufgabe hinzufügen', 'Ajouter la tâche'],
            'QI.A.add_why' => ['Aggiungi un perché', 'Add a why', 'Weiteres Warum hinzufügen', 'Ajouter un pourquoi'],
            'QI.A.advance_discipline' => ['Avanza alla disciplina successiva', 'Advance to the next discipline', 'Zur nächsten Disziplin', 'Passer à la discipline suivante'],
            'QI.A.back_to_board' => ['Torna alla bacheca', 'Back to the board', 'Zurück zum Board', 'Retour au tableau'],
            'QI.A.back_to_queue' => ['Torna alla coda', 'Back to the queue', 'Zurück zur Warteschlange', 'Retour à la file'],
            'QI.A.cancel_inspection' => ['Annulla l’ispezione', 'Cancel the inspection', 'Prüfung stornieren', 'Annuler l’inspection'],
            'QI.A.close_ncr' => ['Chiudi la NCR', 'Close the NCR', 'NCR schließen', 'Clôturer la NCR'],
            'QI.A.complete_inspection' => ['Completa e valuta', 'Complete and evaluate', 'Abschließen und bewerten', 'Terminer et évaluer'],
            'QI.A.concede' => ['Registra la concessione', 'Record the concession', 'Sonderfreigabe erfassen', 'Enregistrer la dérogation'],
            'QI.A.create_eight_d' => ['Crea 8D', 'Create 8D', '8D anlegen', 'Créer un 8D'],
            'QI.A.create_ncr' => ['Apri la NCR', 'Open the NCR', 'NCR eröffnen', 'Ouvrir la NCR'],
            'QI.A.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'QI.A.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'QI.A.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'QI.A.execute_disposition' => ['Esegui la disposizione', 'Execute the disposition', 'Disposition ausführen', 'Exécuter la disposition'],
            'QI.A.generate_certificate' => ['Genera il certificato', 'Generate the certificate', 'Zeugnis erzeugen', 'Générer le certificat'],
            'QI.A.link_ncr' => ['Collega', 'Link', 'Verknüpfen', 'Lier'],
            'QI.A.move_down' => ['Sposta in basso', 'Move down', 'Nach unten', 'Descendre'],
            'QI.A.move_up' => ['Sposta in alto', 'Move up', 'Nach oben', 'Monter'],
            'QI.A.new_eight_d' => ['Nuovo 8D', 'New 8D', 'Neues 8D', 'Nouveau 8D'],
            'QI.A.new_ncr' => ['Nuova NCR', 'New NCR', 'Neue NCR', 'Nouvelle NCR'],
            'QI.A.new_plan' => ['Nuovo piano', 'New plan', 'Neuer Plan', 'Nouveau plan'],
            'QI.A.new_version' => ['Nuova versione', 'New version', 'Neue Version', 'Nouvelle version'],
            'QI.A.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'QI.A.open_eight_d' => ['Apri l’8D', 'Open the 8D', '8D öffnen', 'Ouvrir le 8D'],
            'QI.A.open_inspection' => ['Apri l’ispezione', 'Open the inspection', 'Prüfung öffnen', 'Ouvrir l’inspection'],
            'QI.A.open_ncr' => ['Apri la NCR', 'Open the NCR', 'NCR öffnen', 'Ouvrir la NCR'],
            'QI.A.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'QI.A.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'QI.A.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'QI.A.save_costs' => ['Salva i costi', 'Save the costs', 'Kosten speichern', 'Enregistrer les coûts'],
            'QI.A.save_measurements' => ['Salva le misure', 'Save the measurements', 'Messwerte speichern', 'Enregistrer les mesures'],
            'QI.A.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'QI.A.show_more_samples' => ['Mostra altri campioni', 'Show more samples', 'Weitere Stichproben anzeigen', 'Afficher plus d’échantillons'],
            'QI.A.sign_off' => ['Firma la verifica', 'Sign off the verification', 'Verifizierung abzeichnen', 'Valider la vérification'],
            'QI.A.trigger_inspection' => ['Avvia un’ispezione', 'Trigger an inspection', 'Prüfung auslösen', 'Déclencher une inspection'],
            'QI.A.upload_file' => ['Carica un file', 'Upload a file', 'Datei hochladen', 'Téléverser un fichier'],
            'QI.A.use_chain_root_cause' => ['Usa la causa della catena', 'Use the cause of the chain', 'Ursache der Kette übernehmen', 'Utiliser la cause de la chaîne'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sections(): array
    {
        return [
            'QI.S.by_disposition' => ['COPQ per disposizione', 'COPQ by disposition', 'COPQ nach Disposition', 'COPQ par disposition'],
            'QI.S.by_period' => ['COPQ per periodo', 'COPQ by period', 'COPQ nach Periode', 'COPQ par période'],
            'QI.S.by_severity' => ['COPQ per gravità', 'COPQ by severity', 'COPQ nach Schweregrad', 'COPQ par gravité'],
            'QI.S.by_source' => ['COPQ per origine', 'COPQ by source', 'COPQ nach Quelle', 'COPQ par origine'],
            'QI.S.certificates' => ['Certificati EN 10204', 'EN 10204 certificates', 'EN 10204 Zeugnisse', 'Certificats EN 10204'],
            'QI.S.concession' => ['Concessione', 'Concession', 'Sonderfreigabe', 'Dérogation'],
            'QI.S.copq' => ['Costo della non qualità (COPQ)', 'Cost of poor quality (COPQ)', 'Kosten der Nichtqualität (COPQ)', 'Coût de la non-qualité (COPQ)'],
            'QI.S.copq_breakdown' => ['Ripartizione dei costi', 'Cost breakdown', 'Kostenaufteilung', 'Répartition des coûts'],
            'QI.S.disposition' => ['Disposizione', 'Disposition', 'Disposition', 'Disposition'],
            'QI.S.edit_plan' => ['Piano di controllo', 'Control plan', 'Prüfplan', 'Plan de contrôle'],
            'QI.S.eight_d' => ['Indagini 8D / CAPA', '8D / CAPA investigations', '8D / CAPA Untersuchungen', 'Enquêtes 8D / CAPA'],
            'QI.S.fishbone' => ['Diagramma di Ishikawa', 'Ishikawa diagram', 'Ishikawa-Diagramm', 'Diagramme d’Ishikawa'],
            'QI.S.five_whys' => ['Catena dei 5 Perché', '5 Whys chain', '5-Why-Kette', 'Chaîne des 5 Pourquoi'],
            'QI.S.ishikawa' => ['Ishikawa 6M', 'Ishikawa 6M', 'Ishikawa 6M', 'Ishikawa 6M'],
            'QI.S.ncr_detail' => ['Dettaglio NCR', 'NCR detail', 'NCR-Details', 'Détail de la NCR'],
            'QI.S.new_eight_d' => ['Nuova indagine 8D', 'New 8D investigation', 'Neue 8D-Untersuchung', 'Nouvelle enquête 8D'],
            'QI.S.new_ncr' => ['Nuova NCR', 'New NCR', 'Neue NCR', 'Nouvelle NCR'],
            'QI.S.new_plan' => ['Nuovo piano di controllo', 'New control plan', 'Neuer Prüfplan', 'Nouveau plan de contrôle'],
            'QI.S.parameters' => ['Parametri di controllo', 'Check parameters', 'Prüfmerkmale', 'Paramètres de contrôle'],
            'QI.S.range_chart' => ['Carta R (range)', 'R chart (range)', 'R-Karte (Spannweite)', 'Carte R (étendue)'],
            'QI.S.subgroups' => ['Sottogruppi', 'Subgroups', 'Untergruppen', 'Sous-groupes'],
            'QI.S.top_products' => ['COPQ per prodotto (primi 10)', 'COPQ by product (top 10)', 'COPQ nach Produkt (Top 10)', 'COPQ par produit (top 10)'],
            'QI.S.top_suppliers' => ['COPQ per fornitore (primi 10)', 'COPQ by supplier (top 10)', 'COPQ nach Lieferant (Top 10)', 'COPQ par fournisseur (top 10)'],
            'QI.S.trigger_inspection' => ['Avvia un’ispezione', 'Trigger an inspection', 'Prüfung auslösen', 'Déclencher une inspection'],
            'QI.S.xbar_chart' => ['Carta X-bar (medie dei sottogruppi)', 'X-bar chart (subgroup means)', 'X-quer-Karte (Untergruppenmittel)', 'Carte X-barre (moyennes des sous-groupes)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'QI.M.certificate_generated' => ['Certificato generato.', 'Certificate generated.', 'Zeugnis erzeugt.', 'Certificat généré.'],
            'QI.M.concession_recorded' => ['Concessione registrata: l’ispezione non blocca più il rilascio.', 'Concession recorded: the inspection no longer blocks the release.', 'Sonderfreigabe erfasst: Die Prüfung blockiert die Freigabe nicht mehr.', 'Dérogation enregistrée : l’inspection ne bloque plus la libération.'],
            'QI.M.confirm_advance' => ['Passare alla disciplina successiva? Il contenuto di quella attuale viene salvato prima.', 'Move to the next discipline? The content of the current one is saved first.', 'Zur nächsten Disziplin wechseln? Der Inhalt der aktuellen wird zuvor gespeichert.', 'Passer à la discipline suivante ? Le contenu de l’actuelle est d’abord enregistré.'],
            'QI.M.confirm_cancel_inspection' => ['Annullare questa ispezione?', 'Cancel this inspection?', 'Diese Prüfung stornieren?', 'Annuler cette inspection ?'],
            'QI.M.confirm_complete' => ['Completare e valutare l’ispezione? Un esito negativo apre una NCR e blocca il rilascio.', 'Complete and evaluate the inspection? A failure opens an NCR and blocks the release.', 'Prüfung abschließen und bewerten? Ein Fehlschlag eröffnet eine NCR und blockiert die Freigabe.', 'Terminer et évaluer l’inspection ? Un échec ouvre une NCR et bloque la libération.'],
            'QI.M.confirm_delete_plan' => ['Eliminare il piano? È possibile solo se nessuna ispezione lo ha usato.', 'Delete the plan? This is only possible while no inspection has used it.', 'Plan löschen? Nur möglich, solange keine Prüfung ihn verwendet hat.', 'Supprimer le plan ? Possible uniquement si aucune inspection ne l’a utilisé.'],
            'QI.M.confirm_new_version' => ['Creare una nuova versione del piano? La versione attuale viene disattivata.', 'Create a new version of the plan? The current version is deactivated.', 'Neue Planversion anlegen? Die aktuelle Version wird deaktiviert.', 'Créer une nouvelle version du plan ? La version actuelle est désactivée.'],
            'QI.M.deleted' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'QI.M.discipline_advanced' => ['Disciplina avanzata.', 'Discipline advanced.', 'Disziplin fortgeschritten.', 'Discipline avancée.'],
            'QI.M.disposition_executed' => ['Disposizione eseguita.', 'Disposition executed.', 'Disposition ausgeführt.', 'Disposition exécutée.'],
            'QI.M.eight_d_created' => ['Indagine 8D aperta.', '8D investigation opened.', '8D-Untersuchung eröffnet.', 'Enquête 8D ouverte.'],
            'QI.M.error_generic' => ['Operazione non riuscita. Riprovi.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'],
            'QI.M.evidence_uploaded' => ['File caricato.', 'File uploaded.', 'Datei hochgeladen.', 'Fichier téléversé.'],
            'QI.M.full_inspection' => ['Controllo al 100% del lotto', '100% inspection of the lot', '100-%-Prüfung der Charge', 'Contrôle à 100 % du lot'],
            'QI.M.inspection_cancelled' => ['Ispezione annullata.', 'Inspection cancelled.', 'Prüfung storniert.', 'Inspection annulée.'],
            'QI.M.inspection_completed' => ['Ispezione completata e valutata.', 'Inspection completed and evaluated.', 'Prüfung abgeschlossen und bewertet.', 'Inspection terminée et évaluée.'],
            'QI.M.inspection_opened' => ['Ispezione aperta.', 'Inspection opened.', 'Prüfung eröffnet.', 'Inspection ouverte.'],
            'QI.M.inspections_opened' => ['{count} ispezioni aperte.', '{count} inspections opened.', '{count} Prüfungen eröffnet.', '{count} inspections ouvertes.'],
            'QI.M.ncr_closed' => ['NCR chiusa.', 'NCR closed.', 'NCR geschlossen.', 'NCR clôturée.'],
            'QI.M.ncr_linked' => ['NCR collegata.', 'NCR linked.', 'NCR verknüpft.', 'NCR liée.'],
            'QI.M.ncr_opened' => ['NCR aperta: il lotto è in quarantena.', 'NCR opened: the lot is in quarantine.', 'NCR eröffnet: Die Charge ist in Quarantäne.', 'NCR ouverte : le lot est en quarantaine.'],
            'QI.M.no_certificates' => ['Nessun certificato generato.', 'No certificate generated yet.', 'Noch kein Zeugnis erzeugt.', 'Aucun certificat généré.'],
            'QI.M.no_data' => ['Nessun dato per il periodo.', 'No data for the period.', 'Keine Daten für den Zeitraum.', 'Aucune donnée pour la période.'],
            'QI.M.no_inspections' => ['Nessuna ispezione corrisponde ai filtri.', 'No inspection matches the filters.', 'Keine Prüfung entspricht den Filtern.', 'Aucune inspection ne correspond aux filtres.'],
            'QI.M.no_investigations' => ['Nessuna indagine', 'No investigation', 'Keine Untersuchung', 'Aucune enquête'],
            'QI.M.no_ncrs' => ['Nessuna NCR', 'No NCR', 'Keine NCR', 'Aucune NCR'],
            'QI.M.no_parameters' => ['Il piano non ha ancora parametri.', 'The plan has no parameters yet.', 'Der Plan hat noch keine Prüfmerkmale.', 'Le plan n’a pas encore de paramètres.'],
            'QI.M.no_plan_applies' => ['Nessun piano di controllo attivo si applica a questa fase e a questo prodotto.', 'No active control plan applies to this stage and product.', 'Für diese Stufe und dieses Produkt gilt kein aktiver Prüfplan.', 'Aucun plan de contrôle actif ne s’applique à cette étape et à ce produit.'],
            'QI.M.no_plans' => ['Nessun piano di controllo.', 'No control plans.', 'Keine Prüfpläne.', 'Aucun plan de contrôle.'],
            'QI.M.no_spc_data' => ['Nessuna ispezione completata con misure per questo parametro nel periodo.', 'No completed inspection with measurements for this parameter in the period.', 'Keine abgeschlossene Prüfung mit Messwerten für dieses Merkmal im Zeitraum.', 'Aucune inspection terminée avec des mesures pour ce paramètre sur la période.'],
            'QI.M.no_tasks' => ['Nessuna attività.', 'No tasks.', 'Keine Aufgaben.', 'Aucune tâche.'],
            'QI.M.parameter_limit_required' => ['Un parametro quantitativo richiede almeno un limite (LSL o USL).', 'A quantitative parameter needs at least one limit (LSL or USL).', 'Ein quantitatives Merkmal braucht mindestens eine Grenze (LSL oder USL).', 'Un paramètre quantitatif exige au moins une limite (LSL ou USL).'],
            'QI.M.parameter_name_required' => ['Ogni parametro ha bisogno di un nome.', 'Every parameter needs a name.', 'Jedes Merkmal braucht einen Namen.', 'Chaque paramètre doit avoir un nom.'],
            'QI.M.pick_parameter' => ['Scelga un parametro quantitativo per vedere le carte di controllo.', 'Pick a quantitative parameter to see the control charts.', 'Wählen Sie ein quantitatives Merkmal, um die Regelkarten zu sehen.', 'Choisissez un paramètre quantitatif pour voir les cartes de contrôle.'],
            'QI.M.plan_incomplete' => ['Compili codice e nome del piano.', 'Fill in the code and the name of the plan.', 'Code und Name des Plans ausfüllen.', 'Renseignez le code et le nom du plan.'],
            'QI.M.release_blocked' => ['Il documento di origine non può essere rilasciato: ispezioni bloccanti', 'The source document cannot be released: blocking inspections', 'Der Ursprungsbeleg kann nicht freigegeben werden: blockierende Prüfungen', 'Le document d’origine ne peut pas être libéré : inspections bloquantes'],
            'QI.M.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'QI.M.task_added' => ['Attività aggiunta.', 'Task added.', 'Aufgabe hinzugefügt.', 'Tâche ajoutée.'],
            'QI.M.task_removed' => ['Attività rimossa.', 'Task removed.', 'Aufgabe entfernt.', 'Tâche retirée.'],
            'QI.M.verification_effective' => ['Verifica firmata: azione efficace, 8D chiuso.', 'Verification signed: the action is effective, 8D closed.', 'Verifizierung abgezeichnet: Maßnahme wirksam, 8D geschlossen.', 'Vérification validée : l’action est efficace, 8D clôturé.'],
            'QI.M.verification_not_effective' => ['Verifica firmata: azione non efficace, l’8D torna a D4.', 'Verification signed: the action is not effective, the 8D returns to D4.', 'Verifizierung abgezeichnet: Maßnahme unwirksam, das 8D geht zurück zu D4.', 'Vérification validée : l’action n’est pas efficace, le 8D revient à D4.'],
            'QI.M.version_created' => ['Nuova versione creata; la precedente è stata disattivata.', 'New version created; the previous one was deactivated.', 'Neue Version angelegt; die vorherige wurde deaktiviert.', 'Nouvelle version créée ; la précédente a été désactivée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function indicators(): array
    {
        return [
            'QI.KPI.active_8d' => ['8D attivi', 'Active 8D', 'Aktive 8D', '8D actifs'],
            'QI.KPI.first_pass_yield' => ['First pass yield', 'First pass yield', 'First Pass Yield', 'First pass yield'],
            'QI.KPI.inspections_completed' => ['ispezioni completate', 'inspections completed', 'abgeschlossene Prüfungen', 'inspections terminées'],
            'QI.KPI.mean' => ['Media', 'Mean', 'Mittelwert', 'Moyenne'],
            'QI.KPI.open_ncrs' => ['NCR aperte', 'Open NCRs', 'Offene NCR', 'NCR ouvertes'],
            'QI.KPI.out_of_spec_pct' => ['Fuori specifica', 'Out of spec', 'Außerhalb der Spezifikation', 'Hors spécification'],
            'QI.KPI.quarantine_value' => ['Valore a stock in quarantena', 'Quarantine stock value', 'Wert des Quarantänebestands', 'Valeur du stock en quarantaine'],
            'QI.KPI.std_dev' => ['Deviazione standard', 'Standard deviation', 'Standardabweichung', 'Écart type'],
            'QI.KPI.total_copq' => ['COPQ totale', 'Total COPQ', 'COPQ gesamt', 'COPQ total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function hints(): array
    {
        return [
            'QI.HINT.aql_preview' => ['Indichi un AQL e la dimensione del lotto per vedere il piano ISO 2859-1.', 'Pick an AQL and a lot size to see the ISO 2859-1 plan.', 'AQL und Losgröße wählen, um den ISO-2859-1-Plan zu sehen.', 'Choisissez un AQL et une taille de lot pour voir le plan ISO 2859-1.'],
            'QI.HINT.control_plans' => ['Piani di controllo per prodotto o categoria, fase di controllo e metodo di campionamento, con parametri e tolleranze.', 'Control plans per product or category, trigger stage and sampling method, with parameters and tolerances.', 'Prüfpläne je Produkt oder Kategorie, Prüfstufe und Stichprobenverfahren, mit Merkmalen und Toleranzen.', 'Plans de contrôle par produit ou catégorie, étape de contrôle et méthode d’échantillonnage, avec paramètres et tolérances.'],
            'QI.HINT.copq' => ['Costo della non qualità, NCR e 8D aperti, first pass yield e valore a stock in quarantena.', 'Cost of poor quality, open NCRs and 8D, first pass yield and quarantine stock value.', 'Kosten der Nichtqualität, offene NCR und 8D, First Pass Yield und Wert des Quarantänebestands.', 'Coût de la non-qualité, NCR et 8D ouverts, first pass yield et valeur du stock en quarantaine.'],
            'QI.HINT.cpk_scale' => ['Rosso < 1,00 · ambra 1,00-1,33 · verde ≥ 1,33', 'Red < 1.00 · amber 1.00-1.33 · green ≥ 1.33', 'Rot < 1,00 · Gelb 1,00-1,33 · Grün ≥ 1,33', 'Rouge < 1,00 · ambre 1,00-1,33 · vert ≥ 1,33'],
            'QI.HINT.disposition_rework' => ['Apre un ordine di produzione di rilavorazione', 'Opens a rework production order', 'Eröffnet einen Nacharbeits-Fertigungsauftrag', 'Ouvre un ordre de fabrication de retouche'],
            'QI.HINT.disposition_restricted' => ['La disposizione è riservata a titolari, amministratori e approvatori della qualità.', 'The disposition is reserved to owners, administrators and quality approvers.', 'Die Disposition ist Inhabern, Administratoren und Qualitätsfreigebern vorbehalten.', 'La disposition est réservée aux propriétaires, administrateurs et approbateurs qualité.'],
            'QI.HINT.disposition_return_to_vendor' => ['Genera un reso a fornitore (acquisti)', 'Generates a purchase return to the supplier', 'Erzeugt eine Lieferantenrücksendung', 'Génère un retour fournisseur'],
            'QI.HINT.disposition_scrap' => ['Registra una rettifica di inventario per scarto', 'Posts an inventory write-off for the scrap', 'Bucht eine Bestandsabschreibung für den Ausschuss', 'Enregistre une sortie de stock pour rebut'],
            'QI.HINT.disposition_use_as_is' => ['Concessione: il lotto è usato così com’è, con motivazione', 'Concession: the lot is used as is, with a justification', 'Sonderfreigabe: Die Charge wird unverändert verwendet, mit Begründung', 'Dérogation : le lot est utilisé en l’état, avec justification'],
            'QI.HINT.eight_d_board' => ['Indagini 8D / CAPA per disciplina da D1 a D8.', '8D / CAPA investigations per discipline from D1 to D8.', '8D / CAPA Untersuchungen je Disziplin von D1 bis D8.', 'Enquêtes 8D / CAPA par discipline de D1 à D8.'],
            'QI.HINT.inspections' => ['Coda delle ispezioni per fase, con misure per campione, esito e certificati EN 10204.', 'Inspection queue per stage, with measurements per sample, result and EN 10204 certificates.', 'Prüfwarteschlange je Stufe, mit Messwerten je Stichprobe, Ergebnis und EN 10204 Zeugnissen.', 'File d’inspections par étape, avec mesures par échantillon, résultat et certificats EN 10204.'],
            'QI.HINT.max_whys' => ['Al massimo {max} perché.', 'At most {max} whys.', 'Höchstens {max} Warum.', 'Au plus {max} pourquoi.'],
            'QI.HINT.ncr_board' => ['Non conformità per stato: aperte, con disposizione, chiuse.', 'Non-conformances by status: open, dispositioned, closed.', 'Nichtkonformitäten nach Status: offen, disponiert, geschlossen.', 'Non-conformités par statut : ouvertes, avec disposition, clôturées.'],
            'QI.HINT.spc' => ['Carte X-bar e R, Cp e Cpk di un parametro quantitativo dei piani di controllo.', 'X-bar and R charts, Cp and Cpk of a quantitative parameter of the control plans.', 'X-quer- und R-Karte, Cp und Cpk eines quantitativen Merkmals der Prüfpläne.', 'Cartes X-barre et R, Cp et Cpk d’un paramètre quantitatif des plans de contrôle.'],
            'QI.HINT.verification' => ['Efficace chiude l’8D; non efficace lo riporta a D4.', 'Effective closes the 8D; not effective returns it to D4.', 'Wirksam schließt das 8D; unwirksam führt es zu D4 zurück.', 'Efficace clôture le 8D ; non efficace le renvoie à D4.'],
            'QI.HINT.verification_locked' => ['La verifica si firma in D8, dopo le altre discipline.', 'The verification is signed in D8, after the other disciplines.', 'Die Verifizierung wird in D8 nach den übrigen Disziplinen abgezeichnet.', 'La vérification se valide en D8, après les autres disciplines.'],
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
