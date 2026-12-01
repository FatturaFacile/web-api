<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

final class ProjectPortfolioFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'projects.menu.portfolio' => ['Portafoglio Progetti', 'Project Portfolio', 'Projektportfolio', 'Portefeuille de Projets'],
            'projects.title' => ['Portafoglio Progetti e WBS', 'Project Portfolio & WBS', 'Projektportfolio & PSP', 'Portefeuille de Projets & OTP'],
            'projects.kpi.total' => ['Progetti Totali', 'Total Projects', 'Projekte Gesamt', 'Projets Totaux'],
            'projects.kpi.active' => ['Progetti Attivi', 'Active Projects', 'Aktive Projekte', 'Projets Actifs'],
            'projects.kpi.plannedRevenue' => ['Ricavi Pianificati', 'Planned Revenue', 'Geplanter Umsatz', 'Revenus Planifiés'],
            'projects.kpi.avgProgress' => ['Avanzamento Medio', 'Average Progress', 'Durchschn. Fortschritt', 'Avancement Moyen'],
            'projects.actions.create' => ['Nuovo Progetto', 'New Project', 'Neues Projekt', 'Nouveau Projet'],
            'projects.actions.createFromTemplate' => ['Da Template', 'From Template', 'Aus Vorlage', 'Depuis Modèle'],
            'projects.actions.saveBaseline' => ['Salva Baseline', 'Save Baseline', 'Baseline Speichern', 'Enregistrer Baseline'],
            'projects.actions.saveAsTemplate' => ['Salva come Template', 'Save as Template', 'Als Vorlage Speichern', 'Enregistrer comme Modèle'],
            'projects.actions.recalculateCpm' => ['Ricalcola CPM', 'Recalculate CPM', 'CPM Neu Berechnen', 'Recalculer CPM'],
            'projects.actions.addPhase' => ['Aggiungi Fase', 'Add Phase', 'Phase Hinzufügen', 'Ajouter Phase'],
            'projects.actions.addChild' => ['Aggiungi Attività', 'Add Task', 'Aufgabe Hinzufügen', 'Ajouter Tâche'],
            'projects.actions.addMilestone' => ['Aggiungi Milestone', 'Add Milestone', 'Meilenstein Hinzufügen', 'Ajouter Jalon'],
            'projects.actions.indent' => ['Rientra', 'Indent', 'Einrücken', 'Indenter'],
            'projects.actions.outdent' => ['Sporgi', 'Outdent', 'Ausrücken', 'Désindenter'],
            'projects.fields.code' => ['Codice Progetto', 'Project Code', 'Projektcode', 'Code Projet'],
            'projects.fields.name' => ['Nome Progetto', 'Project Name', 'Projektname', 'Nom du Projet'],
            'projects.fields.type' => ['Tipo Progetto', 'Project Type', 'Projekttyp', 'Type de Projet'],
            'projects.fields.billingModel' => ['Modello Fatturazione', 'Billing Model', 'Abrechnungsmodell', 'Modèle de Facturation'],
            'projects.fields.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'projects.fields.startDate' => ['Data Inizio', 'Start Date', 'Startdatum', 'Date de Début'],
            'projects.fields.targetEndDate' => ['Data Fine Prevista', 'Target End Date', 'Geplantes Enddatum', 'Date de Fin Prévue'],
            'projects.fields.cup' => ['Codice CUP', 'CUP Code', 'CUP-Code', 'Code CUP'],
            'projects.fields.cig' => ['Codice CIG', 'CIG Code', 'CIG-Code', 'Code CIG'],
            'projects.fields.progress' => ['Avanzamento', 'Progress', 'Fortschritt', 'Avancement'],
            'projects.status.Planning' => ['Pianificazione', 'Planning', 'Planung', 'Planification'],
            'projects.status.Active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'projects.status.OnHold' => ['In Sospeso', 'On Hold', 'Pausiert', 'En Attente'],
            'projects.status.Completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'projects.status.Cancelled' => ['Annullato', 'Cancelled', 'Abgebrochen', 'Annulé'],
            'projects.wbs.code' => ['WBS', 'WBS', 'PSP', 'OTP'],
            'projects.wbs.title' => ['Attività / Nodo', 'Task / Node', 'Aufgabe / Knoten', 'Tâche / Nœud'],
            'projects.wbs.duration' => ['Durata (gg)', 'Duration (d)', 'Dauer (T)', 'Durée (j)'],
            'projects.wbs.float' => ['Scorrimento', 'Float', 'Puffer', 'Marge'],
            'projects.wbs.criticalOnly' => ['Solo Percorso Critico', 'Critical Path Only', 'Nur Kritischer Pfad', 'Chemin Critique Uniquement'],
            'projects.tabs.gantt' => ['WBS & Gantt', 'WBS & Gantt', 'PSP & Gantt', 'OTP & Gantt'],
            'projects.tabs.baseline' => ['Varianza Baseline', 'Baseline Variance', 'Baseline-Abweichung', 'Écart de Référence'],
            'projects.tabs.kanban' => ['Bacheca Kanban', 'Kanban Board', 'Kanban-Board', 'Tableau Kanban'],
            'projects.kanban.todo' => ['Da Fare', 'To Do', 'Zu Erledigen', 'À Faire'],
            'projects.kanban.in_progress' => ['In Corso', 'In Progress', 'In Bearbeitung', 'En Cours'],
            'projects.kanban.review' => ['In Revisione', 'In Review', 'In Prüfung', 'En Révision'],
            'projects.kanban.done' => ['Completato', 'Done', 'Erledigt', 'Terminé'],
            'projects.zoom.day' => ['Giorno', 'Day', 'Tag', 'Jour'],
            'projects.zoom.week' => ['Settimana', 'Week', 'Woche', 'Semaine'],
            'projects.zoom.month' => ['Mese', 'Month', 'Monat', 'Mois'],
            'projects.zoom.quarter' => ['Trimestre', 'Quarter', 'Quartal', 'Trimestre'],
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
            default => 1,
        };

        return array_map(static fn (array $texts): string => $texts[$index], self::definitions());
    }
}
