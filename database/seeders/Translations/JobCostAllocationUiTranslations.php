<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Labels of the Angular screens of the job cost allocation module (Mod 204, issue 450) in it / en / de / fr: navigation (NAV.JOBCOST*), page titles
 * (PAGE_TITLE.JOBCOST*), interface texts (JOBCOST.UI) and enumeration labels (JOBCOST.V). Each entry is [it, en, de, fr]. Legal and technical acronyms
 * (OIC 23, Swiss GAAP FER 22, WIP, GL) stay untranslated. Placeholders are written {name}. The error, message and export keys (JOBCOST.ERR, JOBCOST.MSG,
 * JOBCOST.EXPORT) are owned by the backend dictionary. These keys are served by the frontend dictionary only.
 */
final class JobCostAllocationUiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::screens(),
            self::columns(),
            self::messages(),
            self::values(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.JOBCOST' => ['Costi di commessa e full costing', 'Job costing and full costing', 'Auftragskosten und Vollkostenrechnung', 'Coûts d’affaire et coûts complets'],
            'NAV.JOBCOST_POOLS' => ['Pool e chiavi di allocazione', 'Pools and allocation keys', 'Pools und Verteilschlüssel', 'Pools et clés de répartition'],
            'NAV.JOBCOST_SIMULATION' => ['Simulazione', 'Simulation', 'Simulation', 'Simulation'],
            'NAV.JOBCOST_STATEMENT' => ['Conto economico di commessa', 'Job income statement', 'Auftragserfolgsrechnung', 'Compte de résultat par affaire'],
            'PAGE_TITLE.JOBCOST' => ['Costi di commessa e full costing a tre livelli', 'Job costing and three level full costing', 'Auftragskosten und dreistufige Vollkostenrechnung', 'Coûts d’affaire et coûts complets à trois niveaux'],
            'PAGE_TITLE.JOBCOST_POOLS' => ['Pool di costo e chiavi di allocazione', 'Cost pools and allocation keys', 'Kostenpools und Verteilschlüssel', 'Pools de coûts et clés de répartition'],
            'PAGE_TITLE.JOBCOST_SIMULATION' => ['Simulazione what-if dell’allocazione dei costi indiretti', 'What-if simulation of the indirect cost allocation', 'What-if-Simulation der Gemeinkostenverteilung', 'Simulation what-if de la répartition des coûts indirects'],
            'PAGE_TITLE.JOBCOST_STATEMENT' => ['Conto economico di commessa a tre margini', 'Three margin job income statement', 'Auftragserfolgsrechnung mit drei Margen', 'Compte de résultat par affaire à trois marges'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'JOBCOST.UI.pools_hint' => ['Pool di costi indiretti tecnici/industriali (2° margine) e generali/amministrativi (3° margine) con la chiave di allocazione sulle commesse.', 'Pools of technical/industrial overhead (2nd margin) and general/administrative overhead (3rd margin) with their allocation key across the job orders.', 'Pools für technische/industrielle Gemeinkosten (2. Marge) und allgemeine Verwaltungskosten (3. Marge) mit ihrem Verteilschlüssel auf die Aufträge.', 'Pools de frais généraux techniques/industriels (2e marge) et généraux/administratifs (3e marge) avec leur clé de répartition sur les affaires.'],
            'JOBCOST.UI.simulation_hint' => ['Simula l’allocazione mensile senza registrare nulla, controlla la matrice, i flussi e le ore indirette, poi consolida in scritture immutabili.', 'Simulate the monthly allocation without posting anything, review the matrix, the flows and the indirect hours, then consolidate into immutable postings.', 'Simulieren Sie die monatliche Verteilung ohne Buchung, prüfen Sie Matrix, Flüsse und indirekte Stunden und konsolidieren Sie dann in unveränderliche Buchungen.', 'Simulez la répartition mensuelle sans rien comptabiliser, contrôlez la matrice, les flux et les heures indirectes, puis consolidez en écritures immuables.'],
            'JOBCOST.UI.statement_hint' => ['Confronto standard e consuntivo dei mesi consolidati: ricavi, costi diretti, 1° margine (contribuzione), 2° margine (industriale) e 3° margine (netto di commessa).', 'Standard against actual of the consolidated months: revenue, direct costs, 1st margin (contribution), 2nd margin (industrial) and 3rd margin (net job margin).', 'Standard gegen Ist der konsolidierten Monate: Erlöse, direkte Kosten, 1. Marge (Deckungsbeitrag), 2. Marge (industriell) und 3. Marge (Nettomarge des Auftrags).', 'Standard et réel des mois consolidés : produits, coûts directs, 1re marge (contribution), 2e marge (industrielle) et 3e marge (marge nette de l’affaire).'],
            'JOBCOST.UI.new_pool' => ['Nuovo pool di costo', 'New cost pool', 'Neuer Kostenpool', 'Nouveau pool de coûts'],
            'JOBCOST.UI.edit_pool' => ['Modifica pool di costo', 'Edit cost pool', 'Kostenpool bearbeiten', 'Modifier le pool de coûts'],
            'JOBCOST.UI.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'JOBCOST.UI.account_filters' => ['Filtri sui conti di contabilità generale', 'General ledger account filters', 'Filter auf Sachkonten', 'Filtres sur les comptes du grand livre'],
            'JOBCOST.UI.account_filters_hint' => ['Un codice conto o prefisso per riga; un asterisco finale (es. 61*) include tutti i conti che iniziano con il prefisso.', 'One account code or prefix per line; a trailing asterisk (e.g. 61*) includes every account that starts with the prefix.', 'Ein Kontocode oder Präfix pro Zeile; ein Stern am Ende (z. B. 61*) umfasst alle Konten, die mit dem Präfix beginnen.', 'Un code de compte ou préfixe par ligne ; un astérisque final (p. ex. 61*) inclut tous les comptes commençant par le préfixe.'],
            'JOBCOST.UI.account_filters_invalid' => ['Usare un codice conto o un prefisso con asterisco finale (es. 6100*).', 'Use an account code or a prefix with a trailing asterisk (e.g. 6100*).', 'Verwenden Sie einen Kontocode oder ein Präfix mit Stern am Ende (z. B. 6100*).', 'Utilisez un code de compte ou un préfixe avec astérisque final (p. ex. 6100*).'],
            'JOBCOST.UI.cost_centers' => ['Centri di costo di origine', 'Source cost centers', 'Ursprungskostenstellen', 'Centres de coûts d’origine'],
            'JOBCOST.UI.eligible_types' => ['Tipi di commessa ammessi', 'Eligible job types', 'Zulässige Auftragsarten', 'Types d’affaires admis'],
            'JOBCOST.UI.eligible_statuses' => ['Stati di commessa ammessi', 'Eligible job statuses', 'Zulässige Auftragsstatus', 'Statuts d’affaires admis'],
            'JOBCOST.UI.excluded_jobs' => ['Commesse escluse', 'Excluded job orders', 'Ausgeschlossene Aufträge', 'Affaires exclues'],
            'JOBCOST.UI.manual_driver_hint' => ['Chiave manuale: le basi si inseriscono per ogni periodo nell’editor dei pesi.', 'Manual key: the bases are typed in for every period in the weights editor.', 'Manueller Schlüssel: Die Basiswerte werden für jede Periode im Gewichtseditor erfasst.', 'Clé manuelle : les bases se saisissent pour chaque période dans l’éditeur de poids.'],
            'JOBCOST.UI.fallback_same' => ['La chiave di riserva deve essere diversa dalla chiave principale.', 'The fallback key must differ from the primary key.', 'Der Ersatzschlüssel muss sich vom Hauptschlüssel unterscheiden.', 'La clé de secours doit différer de la clé principale.'],
            'JOBCOST.UI.fallback_used' => ['Chiave di riserva', 'Fallback key', 'Ersatzschlüssel', 'Clé de secours'],
            'JOBCOST.UI.delete_confirm' => ['Eliminare questo pool di costo?', 'Delete this cost pool?', 'Diesen Kostenpool löschen?', 'Supprimer ce pool de coûts ?'],
            'JOBCOST.UI.weights_title' => ['Pesi della chiave manuale', 'Weights of the manual key', 'Gewichte des manuellen Schlüssels', 'Poids de la clé manuelle'],
            'JOBCOST.UI.weights_total' => ['Totale pesi', 'Weights total', 'Summe der Gewichte', 'Total des poids'],
            'JOBCOST.UI.weights_valid' => ['Pesi = 100%', 'Weights = 100%', 'Gewichte = 100%', 'Poids = 100 %'],
            'JOBCOST.UI.weights_invalid' => ['I pesi devono sommare 100%', 'Weights must total 100%', 'Die Gewichte müssen 100% ergeben', 'Les poids doivent totaliser 100 %'],
            'JOBCOST.UI.base_invalid' => ['Valore non valido: usare un numero positivo.', 'Invalid value: use a positive number.', 'Ungültiger Wert: Verwenden Sie eine positive Zahl.', 'Valeur invalide : utilisez un nombre positif.'],
            'JOBCOST.UI.no_jobs' => ['Nessuna commessa attiva nel periodo.', 'No active job orders in the period.', 'Keine aktiven Aufträge in der Periode.', 'Aucune affaire active sur la période.'],
            'JOBCOST.UI.run_simulation' => ['Esegui simulazione what-if', 'Run what-if simulation', 'What-if-Simulation ausführen', 'Lancer la simulation what-if'],
            'JOBCOST.UI.matrix_title' => ['Matrice pool × commesse', 'Pool × job order matrix', 'Matrix Pools × Aufträge', 'Matrice pools × affaires'],
            'JOBCOST.UI.cell_tooltip' => ['Base: {base} · Peso: {weight}%', 'Base: {base} · Weight: {weight}%', 'Basis: {base} · Gewicht: {weight}%', 'Base : {base} · Poids : {weight} %'],
            'JOBCOST.UI.sankey_heading' => ['Flussi di allocazione', 'Allocation flows', 'Verteilungsflüsse', 'Flux de répartition'],
            'JOBCOST.UI.sankey_title' => ['Flusso dei costi: pool, chiavi di allocazione e commesse', 'Cost flow: pools, allocation keys and job orders', 'Kostenfluss: Pools, Verteilschlüssel und Aufträge', 'Flux des coûts : pools, clés de répartition et affaires'],
            'JOBCOST.UI.sankey_description' => ['Diagramma di Sankey: la larghezza di ogni flusso è proporzionale all’importo allocato.', 'Sankey diagram: the width of every flow is proportional to the allocated amount.', 'Sankey-Diagramm: Die Breite jedes Flusses ist proportional zum verteilten Betrag.', 'Diagramme de Sankey : la largeur de chaque flux est proportionnelle au montant réparti.'],
            'JOBCOST.UI.sankey_empty' => ['Nessun flusso da mostrare.', 'No flows to show.', 'Keine Flüsse anzuzeigen.', 'Aucun flux à afficher.'],
            'JOBCOST.UI.sankey_unbalanced' => ['Attenzione: gli importi in uscita dai pool non coincidono con quelli ricevuti dalle commesse.', 'Warning: the amounts leaving the pools do not match what the job orders receive.', 'Achtung: Die von den Pools abgehenden Beträge stimmen nicht mit den bei den Aufträgen eingehenden überein.', 'Attention : les montants sortant des pools ne correspondent pas à ceux reçus par les affaires.'],
            'JOBCOST.UI.no_run' => ['Selezionare il periodo ed eseguire una simulazione what-if, oppure aprire un’esecuzione dallo storico.', 'Select the period and run a what-if simulation, or open a run from the history.', 'Wählen Sie die Periode und führen Sie eine What-if-Simulation aus oder öffnen Sie einen Lauf aus dem Verlauf.', 'Sélectionnez la période et lancez une simulation what-if, ou ouvrez un traitement de l’historique.'],
            'JOBCOST.UI.no_preview' => ['Anteprima non disponibile per questa esecuzione.', 'No preview is available for this run.', 'Für diesen Lauf ist keine Vorschau verfügbar.', 'Aucun aperçu disponible pour ce traitement.'],
            'JOBCOST.UI.history_title' => ['Storico simulazioni e consolidamenti', 'Simulation and consolidation history', 'Verlauf der Simulationen und Konsolidierungen', 'Historique des simulations et consolidations'],
            'JOBCOST.UI.consolidate_title' => ['Consolidare la simulazione?', 'Consolidate the simulation?', 'Simulation konsolidieren?', 'Consolider la simulation ?'],
            'JOBCOST.UI.consolidate_intro' => ['Il consolidamento registra le scritture dei costi indiretti sulle commesse del periodo. Impatto contabile:', 'Consolidation posts the indirect cost entries on the job orders of the period. Accounting impact:', 'Die Konsolidierung bucht die Gemeinkosten auf die Aufträge der Periode. Buchhalterische Auswirkung:', 'La consolidation comptabilise les écritures de coûts indirects sur les affaires de la période. Impact comptable :'],
            'JOBCOST.UI.postings_immutable' => ['Dopo il consolidamento le registrazioni diventano immutabili: potranno essere corrette solo con uno storno.', 'After consolidation the postings become immutable: they can only be corrected with a reversal.', 'Nach der Konsolidierung sind die Buchungen unveränderlich: Sie können nur durch eine Stornierung korrigiert werden.', 'Après la consolidation, les écritures deviennent immuables : elles ne peuvent être corrigées que par une contre-passation.'],
            'JOBCOST.UI.reverse_title' => ['Stornare il consolidamento?', 'Reverse the consolidation?', 'Konsolidierung stornieren?', 'Contre-passer la consolidation ?'],
            'JOBCOST.UI.reverse_intro' => ['Lo storno registra scritture contrarie a quelle consolidate. Il motivo è obbligatorio.', 'The reversal posts entries opposite to the consolidated ones. The reason is required.', 'Die Stornierung bucht gegenläufige Buchungen zu den konsolidierten. Die Begründung ist erforderlich.', 'La contre-passation comptabilise des écritures inverses de celles consolidées. Le motif est obligatoire.'],
            'JOBCOST.UI.reason_required' => ['Indicare un motivo di almeno 3 caratteri.', 'Enter a reason of at least 3 characters.', 'Geben Sie eine Begründung mit mindestens 3 Zeichen an.', 'Indiquez un motif d’au moins 3 caractères.'],
            'JOBCOST.UI.reconciliation_title' => ['Riconciliazione ore indirette', 'Indirect hours reconciliation', 'Abstimmung der indirekten Stunden', 'Rapprochement des heures indirectes'],
            'JOBCOST.UI.indirect_distribution' => ['Ripartizione pro rata della manodopera indiretta sulle commesse', 'Pro rata distribution of the indirect labor across the job orders', 'Anteilige Verteilung der indirekten Arbeitskosten auf die Aufträge', 'Répartition au prorata de la main-d’œuvre indirecte sur les affaires'],
            'JOBCOST.UI.blended_rate' => ['Tariffa oraria media ponderata', 'Blended hourly cost rate', 'Gewichteter durchschnittlicher Stundensatz', 'Taux horaire moyen pondéré'],
            'JOBCOST.UI.by_job' => ['Per commessa', 'By job order', 'Nach Auftrag', 'Par affaire'],
            'JOBCOST.UI.statement_empty' => ['Nessun dato consolidato per i filtri scelti.', 'No consolidated data for the chosen filters.', 'Keine konsolidierten Daten für die gewählten Filter.', 'Aucune donnée consolidée pour les filtres choisis.'],
            'JOBCOST.UI.project_manager_placeholder' => ['ID utente (UUID)', 'User ID (UUID)', 'Benutzer-ID (UUID)', 'ID utilisateur (UUID)'],
            'JOBCOST.UI.uuid_invalid' => ['Inserire un UUID valido.', 'Enter a valid UUID.', 'Geben Sie eine gültige UUID ein.', 'Saisissez un UUID valide.'],
            'JOBCOST.UI.wip_export' => ['Esporta valutazione WIP', 'Export WIP valuation', 'WIP-Bewertung exportieren', 'Exporter la valorisation WIP'],
            'JOBCOST.UI.wip_preview' => ['Anteprima valutazione WIP', 'Preview WIP valuation', 'Vorschau der WIP-Bewertung', 'Aperçu de la valorisation WIP'],
            'JOBCOST.UI.wip_year' => ['Anno di chiusura', 'Closing year', 'Abschlussjahr', 'Exercice de clôture'],
            'JOBCOST.UI.wip_format' => ['Formato', 'Format', 'Format', 'Format'],
            'JOBCOST.UI.wip_total' => ['Valutazione WIP', 'WIP valuation', 'WIP-Bewertung', 'Valorisation WIP'],
            'JOBCOST.UI.wip_jobs' => ['Commesse aperte', 'Open job orders', 'Offene Aufträge', 'Affaires ouvertes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'JOBCOST.UI.col_code' => ['Codice', 'Code', 'Code', 'Code'],
            'JOBCOST.UI.col_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'JOBCOST.UI.col_tier' => ['Livello di costo', 'Cost tier', 'Kostenstufe', 'Niveau de coûts'],
            'JOBCOST.UI.col_driver' => ['Chiave di allocazione', 'Allocation key', 'Verteilschlüssel', 'Clé de répartition'],
            'JOBCOST.UI.col_fallback' => ['Chiave di riserva', 'Fallback key', 'Ersatzschlüssel', 'Clé de secours'],
            'JOBCOST.UI.col_accounts' => ['Conti', 'Accounts', 'Konten', 'Comptes'],
            'JOBCOST.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'JOBCOST.UI.col_actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'JOBCOST.UI.col_job' => ['Commessa', 'Job order', 'Auftrag', 'Affaire'],
            'JOBCOST.UI.col_raw_base' => ['Base', 'Raw base', 'Rohbasis', 'Base brute'],
            'JOBCOST.UI.col_weight' => ['Peso %', 'Weight %', 'Gewicht %', 'Poids %'],
            'JOBCOST.UI.col_base' => ['Base', 'Base', 'Basis', 'Base'],
            'JOBCOST.UI.col_amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'JOBCOST.UI.col_pool' => ['Pool di costo', 'Cost pool', 'Kostenpool', 'Pool de coûts'],
            'JOBCOST.UI.col_pool_amount' => ['Importo del pool', 'Pool amount', 'Poolbetrag', 'Montant du pool'],
            'JOBCOST.UI.col_allocated' => ['Allocato', 'Allocated', 'Verteilt', 'Réparti'],
            'JOBCOST.UI.col_employee' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Employé'],
            'JOBCOST.UI.col_payroll_hours' => ['Ore a libro paga', 'Payroll hours', 'Lohnstunden', 'Heures de paie'],
            'JOBCOST.UI.col_direct_hours' => ['Ore su commessa', 'Hours booked on jobs', 'Auf Aufträge gebuchte Stunden', 'Heures imputées aux affaires'],
            'JOBCOST.UI.col_indirect_hours' => ['Ore indirette', 'Indirect hours', 'Indirekte Stunden', 'Heures indirectes'],
            'JOBCOST.UI.col_overbooked' => ['Ore in eccesso', 'Overbooked hours', 'Überbuchte Stunden', 'Heures excédentaires'],
            'JOBCOST.UI.col_cost_rate' => ['Tariffa oraria', 'Hourly cost rate', 'Stundensatz', 'Taux horaire'],
            'JOBCOST.UI.col_indirect_cost' => ['Costo ore indirette', 'Indirect hours cost', 'Kosten der indirekten Stunden', 'Coût des heures indirectes'],
            'JOBCOST.UI.col_line' => ['Voce', 'Line', 'Position', 'Poste'],
            'JOBCOST.UI.col_standard' => ['Standard', 'Standard', 'Standard', 'Standard'],
            'JOBCOST.UI.col_actual' => ['Consuntivo', 'Actual', 'Ist', 'Réel'],
            'JOBCOST.UI.col_variance' => ['Scostamento', 'Variance', 'Abweichung', 'Écart'],
            'JOBCOST.UI.col_variance_pct' => ['Scostamento %', 'Variance %', 'Abweichung %', 'Écart %'],
            'JOBCOST.UI.total_pools' => ['Totale pool di costo', 'Total cost pools', 'Summe der Kostenpools', 'Total des pools de coûts'],
            'JOBCOST.UI.total_indirect_labor' => ['Manodopera indiretta', 'Indirect labor', 'Indirekte Arbeitskosten', 'Main-d’œuvre indirecte'],
            'JOBCOST.UI.total_allocated' => ['Totale allocato', 'Total allocated', 'Summe verteilt', 'Total réparti'],
            'JOBCOST.UI.total_indirect_hours' => ['Ore indirette totali', 'Total indirect hours', 'Indirekte Stunden gesamt', 'Total des heures indirectes'],
            'JOBCOST.UI.jobs_count' => ['Commesse', 'Job orders', 'Aufträge', 'Affaires'],
            'JOBCOST.UI.totals' => ['Totale', 'Total', 'Gesamt', 'Total'],
            'JOBCOST.UI.period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'JOBCOST.UI.period_range' => ['Intervallo di mesi', 'Month range', 'Monatsbereich', 'Plage de mois'],
            'JOBCOST.UI.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'JOBCOST.UI.project_manager' => ['Responsabile di commessa', 'Project manager', 'Projektleitung', 'Chef de projet'],
            'JOBCOST.UI.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'JOBCOST.UI.journal' => ['Registrazione', 'Journal entry', 'Buchung', 'Écriture'],
            'JOBCOST.UI.reversal' => ['Storno', 'Reversal', 'Storno', 'Contre-passation'],
            'JOBCOST.UI.reversal_reason' => ['Motivo dello storno', 'Reversal reason', 'Stornogrund', 'Motif de la contre-passation'],
            'JOBCOST.UI.overbooked' => ['Eccesso', 'Overbooked', 'Überbucht', 'Excédent'],
            'JOBCOST.UI.manual' => ['Manuale', 'Manual', 'Manuell', 'Manuelle'],
            'JOBCOST.UI.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'JOBCOST.UI.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'JOBCOST.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'JOBCOST.UI.save_weights' => ['Salva pesi', 'Save weights', 'Gewichte speichern', 'Enregistrer les poids'],
            'JOBCOST.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'JOBCOST.UI.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'JOBCOST.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'JOBCOST.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'JOBCOST.UI.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'JOBCOST.UI.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'JOBCOST.UI.weights' => ['Pesi', 'Weights', 'Gewichte', 'Poids'],
            'JOBCOST.UI.consolidate' => ['Consolida', 'Consolidate', 'Konsolidieren', 'Consolider'],
            'JOBCOST.UI.consolidate_confirm' => ['Consolida e registra', 'Consolidate and post', 'Konsolidieren und buchen', 'Consolider et comptabiliser'],
            'JOBCOST.UI.reverse' => ['Storna', 'Reverse', 'Stornieren', 'Contre-passer'],
            'JOBCOST.UI.reverse_confirm' => ['Storna il consolidamento', 'Reverse the consolidation', 'Konsolidierung stornieren', 'Contre-passer la consolidation'],
            'JOBCOST.UI.reverse_reason' => ['Motivo', 'Reason', 'Begründung', 'Motif'],
            'JOBCOST.UI.reconciliation' => ['Riconciliazione ore indirette', 'Indirect hours reconciliation', 'Abstimmung indirekte Stunden', 'Rapprochement des heures indirectes'],
            'JOBCOST.UI.empty' => ['Nessun dato disponibile.', 'No data available.', 'Keine Daten verfügbar.', 'Aucune donnée disponible.'],
            'JOBCOST.UI.load_error' => ['Caricamento non riuscito.', 'Loading failed.', 'Laden fehlgeschlagen.', 'Échec du chargement.'],
            'JOBCOST.UI.save_error' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'JOBCOST.UI.export_error' => ['Esportazione non riuscita.', 'Export failed.', 'Export fehlgeschlagen.', 'Échec de l’export.'],
            'JOBCOST.UI.saved' => ['Pool salvato.', 'Pool saved.', 'Pool gespeichert.', 'Pool enregistré.'],
            'JOBCOST.UI.deleted' => ['Pool eliminato.', 'Pool deleted.', 'Pool gelöscht.', 'Pool supprimé.'],
            'JOBCOST.UI.weights_saved' => ['Pesi salvati.', 'Weights saved.', 'Gewichte gespeichert.', 'Poids enregistrés.'],
            'JOBCOST.UI.simulation_done' => ['Simulazione what-if eseguita: nessuna registrazione contabile.', 'What-if simulation done: nothing has been posted.', 'What-if-Simulation ausgeführt: Es wurde nichts gebucht.', 'Simulation what-if effectuée : rien n’a été comptabilisé.'],
            'JOBCOST.UI.consolidated' => ['Simulazione consolidata: le registrazioni sono state create.', 'Simulation consolidated: the postings have been created.', 'Simulation konsolidiert: Die Buchungen wurden erstellt.', 'Simulation consolidée : les écritures ont été créées.'],
            'JOBCOST.UI.reversed' => ['Consolidamento stornato.', 'Consolidation reversed.', 'Konsolidierung storniert.', 'Consolidation contre-passée.'],
            'JOBCOST.UI.code_invalid' => ['Codice obbligatorio (max 40 caratteri: lettere, cifre, punto, trattino e underscore).', 'Code required (max 40 characters: letters, digits, dot, hyphen and underscore).', 'Code erforderlich (max. 40 Zeichen: Buchstaben, Ziffern, Punkt, Bindestrich und Unterstrich).', 'Code obligatoire (40 caractères max. : lettres, chiffres, point, tiret et tiret bas).'],
            'JOBCOST.UI.name_required' => ['Il nome è obbligatorio.', 'The name is required.', 'Der Name ist erforderlich.', 'Le nom est obligatoire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'JOBCOST.V.DRIVER.direct_labor_hours' => ['% Ore dirette', '% Direct hours', '% Direkte Stunden', '% Heures directes'],
            'JOBCOST.V.DRIVER.machine_hours' => ['% Ore macchina', '% Machine hours', '% Maschinenstunden', '% Heures machine'],
            'JOBCOST.V.DRIVER.direct_material_cost' => ['% Materiali acquistati (costo dei materiali diretti)', '% Purchased materials (direct material cost)', '% Eingekaufte Materialien (direkte Materialkosten)', '% Matières achetées (coût des matières directes)'],
            'JOBCOST.V.DRIVER.accrued_job_revenue' => ['% Ricavi maturati', '% Accrued revenue', '% Aufgelaufene Erlöse', '% Produits acquis'],
            'JOBCOST.V.DRIVER.production_value' => ['% Valore della produzione', '% Production value', '% Produktionswert', '% Valeur de production'],
            'JOBCOST.V.DRIVER.workshop_square_meters' => ['% mq officina', '% Workshop sqm', '% Werkstattfläche (m²)', '% m² d’atelier'],
            'JOBCOST.V.DRIVER.custom_weight_percentage' => ['Pesi personalizzati', 'Custom weights', 'Benutzerdefinierte Gewichte', 'Poids personnalisés'],
            'JOBCOST.V.TIER.industrial_overhead' => ['Tecnico/Industriale', 'Technical/Industrial', 'Technisch/Industriell', 'Technique/Industriel'],
            'JOBCOST.V.TIER.general_admin' => ['Generale/Amministrativo', 'General/Administrative', 'Allgemein/Verwaltung', 'Général/Administratif'],
            'JOBCOST.V.STATUS.draft_simulation' => ['Simulazione (bozza)', 'Simulation (draft)', 'Simulation (Entwurf)', 'Simulation (brouillon)'],
            'JOBCOST.V.STATUS.consolidated' => ['Consolidata', 'Consolidated', 'Konsolidiert', 'Consolidée'],
            'JOBCOST.V.STATUS.reversed' => ['Stornata', 'Reversed', 'Storniert', 'Contre-passée'],
            'JOBCOST.V.POOL.INDIRECT_LABOR' => ['Manodopera indiretta (ore indirette)', 'Indirect labor (indirect hours)', 'Indirekte Arbeitskosten (indirekte Stunden)', 'Main-d’œuvre indirecte (heures indirectes)'],
            'JOBCOST.V.FRAMEWORK.oic_23' => ['OIC 23 (lavori in corso su ordinazione)', 'OIC 23 (contract work in progress)', 'OIC 23 (Aufträge in Arbeit)', 'OIC 23 (travaux en cours sur commande)'],
            'JOBCOST.V.FRAMEWORK.swiss_gaap_fer_22' => ['Swiss GAAP FER 22 (commesse a lungo termine)', 'Swiss GAAP FER 22 (long-term contracts)', 'Swiss GAAP FER 22 (langfristige Aufträge)', 'Swiss GAAP FER 22 (contrats à long terme)'],
            'JOBCOST.V.LINE.revenue' => ['Ricavi', 'Revenue', 'Erlöse', 'Produits'],
            'JOBCOST.V.LINE.direct_materials' => ['Materiali diretti', 'Direct materials', 'Direktes Material', 'Matières directes'],
            'JOBCOST.V.LINE.direct_labor' => ['Manodopera diretta (ore)', 'Direct labor (hours)', 'Direkte Arbeit (Stunden)', 'Main-d’œuvre directe (heures)'],
            'JOBCOST.V.LINE.subcontracting' => ['Subappalti', 'Subcontracting', 'Subunternehmerleistungen', 'Sous-traitance'],
            'JOBCOST.V.LINE.direct_costs' => ['Costi diretti', 'Direct costs', 'Direkte Kosten', 'Coûts directs'],
            'JOBCOST.V.LINE.first_margin' => ['Margine di contribuzione (1° margine)', 'Contribution margin (1st margin)', 'Deckungsbeitrag (1. Marge)', 'Marge de contribution (1re marge)'],
            'JOBCOST.V.LINE.first_margin_pct' => ['% Margine di contribuzione', '% Contribution margin', '% Deckungsbeitrag', '% Marge de contribution'],
            'JOBCOST.V.LINE.indirect_labor' => ['Manodopera indiretta (ore indirette)', 'Indirect labor (indirect hours)', 'Indirekte Arbeitskosten (indirekte Stunden)', 'Main-d’œuvre indirecte (heures indirectes)'],
            'JOBCOST.V.LINE.industrial_overhead' => ['Spese generali tecniche/industriali', 'Technical/industrial overhead', 'Technische/industrielle Gemeinkosten', 'Frais généraux techniques/industriels'],
            'JOBCOST.V.LINE.second_margin' => ['Margine industriale (2° margine)', 'Industrial margin (2nd margin)', 'Industrielle Marge (2. Marge)', 'Marge industrielle (2e marge)'],
            'JOBCOST.V.LINE.second_margin_pct' => ['% Margine industriale', '% Industrial margin', '% Industrielle Marge', '% Marge industrielle'],
            'JOBCOST.V.LINE.general_admin' => ['Spese generali e amministrative', 'General and administrative overhead', 'Allgemeine Verwaltungs- und Gemeinkosten', 'Frais généraux et administratifs'],
            'JOBCOST.V.LINE.third_margin' => ['Margine netto di commessa (3° margine)', 'Net job margin (3rd margin)', 'Nettomarge des Auftrags (3. Marge)', 'Marge nette de l’affaire (3e marge)'],
            'JOBCOST.V.LINE.third_margin_pct' => ['% Margine netto di commessa', '% Net job margin', '% Nettomarge des Auftrags', '% Marge nette de l’affaire'],
        ];
    }
}
