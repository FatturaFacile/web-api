<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the job cost allocation module (Mod 204, issue 450) in it / en / de / fr: API errors (JOBCOST.ERR), API messages (JOBCOST.MSG), the column
 * labels of the WIP valuation export (JOBCOST.EXPORT) and, merged from JobCostAllocationUiTranslations, the labels of the Angular screens. Each entry is
 * [it, en, de, fr]. The Italian text serves it-IT and it-CH, the German text de-CH and the French text fr-CH. Legal acronyms (OIC 23, Swiss GAAP FER 22, WIP)
 * stay untranslated. Placeholders are written {name}.
 */
final class JobCostAllocationTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            JobCostAllocationUiTranslations::definitions(),
            self::errors(),
            self::messages(),
            self::export(),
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
    private static function errors(): array
    {
        return [
            'JOBCOST.ERR.NO_ALLOCATION_TARGETS' => ['Nessuna commessa a cui ripartire i costi.', 'There is no job order to allocate the costs to.', 'Es gibt keinen Auftrag, auf den die Kosten verteilt werden könnten.', 'Aucune commande à laquelle répartir les coûts.'],
            'JOBCOST.ERR.NEGATIVE_DRIVER_BASE' => ['La base della chiave di ripartizione non può essere negativa.', 'The base of an allocation key cannot be negative.', 'Die Basis eines Verteilschlüssels darf nicht negativ sein.', 'La base d’une clé de répartition ne peut pas être négative.'],
            'JOBCOST.ERR.DRIVER_BASES_ALL_ZERO' => ['Tutte le basi della chiave di ripartizione sono a zero: il costo non può essere ripartito.', 'Every base of the allocation key is zero: the cost cannot be allocated.', 'Alle Basen des Verteilschlüssels sind null: die Kosten können nicht verteilt werden.', 'Toutes les bases de la clé de répartition sont à zéro : le coût ne peut pas être réparti.'],
            'JOBCOST.ERR.NO_ELIGIBLE_JOBS' => ['Nessuna commessa attiva rispetta i filtri di idoneità del pool.', 'No active job order matches the eligibility filters of the pool.', 'Kein aktiver Auftrag erfüllt die Zulassungsfilter des Pools.', 'Aucune commande active ne correspond aux filtres d’éligibilité du pool.'],
            'JOBCOST.ERR.POSTING_IS_IMMUTABLE' => ['Le registrazioni di ribaltamento sono immutabili: usare lo storno del giro.', 'Allocation postings are immutable: reverse the run instead.', 'Verteilbuchungen sind unveränderbar: den Lauf stattdessen stornieren.', 'Les écritures de répartition sont immuables : extourner plutôt le traitement.'],
            'JOBCOST.ERR.POOL_HAS_POSTINGS' => ['Il pool {code} ha già registrazioni di ribaltamento: disattivarlo invece di eliminarlo.', 'Pool {code} already has allocation postings: deactivate it instead of deleting it.', 'Der Pool {code} hat bereits Verteilbuchungen: deaktivieren statt löschen.', 'Le pool {code} a déjà des écritures de répartition : le désactiver plutôt que le supprimer.'],
            'JOBCOST.ERR.POOL_NEEDS_A_SOURCE' => ['Indicare almeno un conto di contabilità generale o un centro di costo di origine.', 'Give at least one source general ledger account or cost center.', 'Mindestens ein Quellkonto der Finanzbuchhaltung oder eine Kostenstelle angeben.', 'Indiquer au moins un compte de comptabilité générale ou un centre de coûts source.'],
            'JOBCOST.ERR.FALLBACK_EQUALS_DRIVER' => ['La chiave alternativa deve essere diversa dalla chiave principale.', 'The fallback key must differ from the main key.', 'Der Ersatzschlüssel muss sich vom Hauptschlüssel unterscheiden.', 'La clé de repli doit être différente de la clé principale.'],
            'JOBCOST.ERR.DRIVER_IS_NOT_MANUAL' => ['La chiave {driver} è calcolata dal sistema: i pesi manuali valgono solo per ore macchina, metri quadri officina e pesi personalizzati.', 'The key {driver} is computed by the system: manual weights only apply to machine hours, workshop square meters and custom weights.', 'Der Schlüssel {driver} wird vom System berechnet: manuelle Gewichte gelten nur für Maschinenstunden, Werkstattfläche und eigene Gewichte.', 'La clé {driver} est calculée par le système : les poids manuels ne valent que pour les heures machine, les mètres carrés d’atelier et les poids personnalisés.'],
            'JOBCOST.ERR.RUN_NOT_DRAFT' => ['Solo una simulazione in bozza può essere consolidata (stato attuale: {status}).', 'Only a draft simulation can be consolidated (current status: {status}).', 'Nur eine Entwurfssimulation kann konsolidiert werden (aktueller Status: {status}).', 'Seule une simulation en brouillon peut être consolidée (statut actuel : {status}).'],
            'JOBCOST.ERR.RUN_NOT_CONSOLIDATED' => ['Solo un giro consolidato può essere stornato (stato attuale: {status}).', 'Only a consolidated run can be reversed (current status: {status}).', 'Nur ein konsolidierter Lauf kann storniert werden (aktueller Status: {status}).', 'Seul un traitement consolidé peut être extourné (statut actuel : {status}).'],
            'JOBCOST.ERR.PERIOD_ALREADY_CONSOLIDATED' => ['Il periodo {period} è già consolidato: stornare il giro prima di rielaborarlo.', 'The period {period} is already consolidated: reverse the run before running it again.', 'Die Periode {period} ist bereits konsolidiert: den Lauf zuerst stornieren.', 'La période {period} est déjà consolidée : extourner le traitement avant de le relancer.'],
            'JOBCOST.ERR.NO_ACTIVE_JOBS' => ['Nessuna commessa attiva nel periodo: nulla da ribaltare.', 'There is no active job order in the period: nothing to allocate.', 'Im Zeitraum gibt es keinen aktiven Auftrag: nichts zu verteilen.', 'Aucune commande active sur la période : rien à répartir.'],
            'JOBCOST.ERR.UNALLOCATED_POOLS' => ['Impossibile consolidare: i pool {pools} hanno un importo ma nessuna base di ripartizione.', 'Cannot consolidate: the pools {pools} carry an amount but have no allocation base.', 'Konsolidierung nicht möglich: die Pools {pools} haben einen Betrag, aber keine Verteilbasis.', 'Consolidation impossible : les pools {pools} ont un montant mais aucune base de répartition.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'JOBCOST.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'JOBCOST.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'JOBCOST.MSG.pool_saved' => ['Pool di costi salvato.', 'Cost pool saved.', 'Kostenpool gespeichert.', 'Pool de coûts enregistré.'],
            'JOBCOST.MSG.pool_deleted' => ['Pool di costi eliminato.', 'Cost pool deleted.', 'Kostenpool gelöscht.', 'Pool de coûts supprimé.'],
            'JOBCOST.MSG.weights_saved' => ['Pesi della chiave di ripartizione salvati.', 'Allocation key weights saved.', 'Gewichte des Verteilschlüssels gespeichert.', 'Poids de la clé de répartition enregistrés.'],
            'JOBCOST.MSG.simulation_done' => ['Simulazione what-if completata: nessuna registrazione è stata generata.', 'What-if simulation completed: no posting was created.', 'What-if-Simulation abgeschlossen: es wurde keine Buchung erzeugt.', 'Simulation what-if terminée : aucune écriture n’a été créée.'],
            'JOBCOST.MSG.run_consolidated' => ['Giro consolidato: le registrazioni analitiche sono ora immutabili.', 'Run consolidated: the analytical postings are now immutable.', 'Lauf konsolidiert: die analytischen Buchungen sind nun unveränderbar.', 'Traitement consolidé : les écritures analytiques sont désormais immuables.'],
            'JOBCOST.MSG.run_reversed' => ['Giro stornato con registrazioni di segno opposto.', 'Run reversed with opposite postings.', 'Lauf mit gegenläufigen Buchungen storniert.', 'Traitement extourné par des écritures de sens contraire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function export(): array
    {
        return [
            'JOBCOST.EXPORT.PROJECT_NUMBER' => ['Commessa', 'Job order', 'Auftrag', 'Commande'],
            'JOBCOST.EXPORT.PROJECT_NAME' => ['Descrizione', 'Description', 'Bezeichnung', 'Désignation'],
            'JOBCOST.EXPORT.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'JOBCOST.EXPORT.PROGRESS_PERCENTAGE' => ['Avanzamento %', 'Progress %', 'Fortschritt %', 'Avancement %'],
            'JOBCOST.EXPORT.REVENUE' => ['Ricavi maturati', 'Accrued revenue', 'Aufgelaufene Erlöse', 'Produits acquis'],
            'JOBCOST.EXPORT.DIRECT_MATERIALS' => ['Materiali diretti', 'Direct materials', 'Direktes Material', 'Matières directes'],
            'JOBCOST.EXPORT.DIRECT_LABOR' => ['Ore dirette', 'Direct labor', 'Direkte Arbeit', 'Main-d’œuvre directe'],
            'JOBCOST.EXPORT.SUBCONTRACTING' => ['Subappalti', 'Subcontracting', 'Fremdleistungen', 'Sous-traitance'],
            'JOBCOST.EXPORT.INDIRECT_LABOR' => ['Ore indirette', 'Indirect labor', 'Indirekte Arbeit', 'Main-d’œuvre indirecte'],
            'JOBCOST.EXPORT.INDUSTRIAL_OVERHEAD' => ['Spese generali industriali', 'Industrial overhead', 'Fertigungsgemeinkosten', 'Frais généraux industriels'],
            'JOBCOST.EXPORT.GENERAL_ADMIN' => ['Spese generali amministrative (non capitalizzate)', 'General and administrative overhead (not capitalised)', 'Verwaltungsgemeinkosten (nicht aktiviert)', 'Frais généraux administratifs (non activés)'],
            'JOBCOST.EXPORT.WIP_VALUATION' => ['Valore lavori in corso', 'Work in progress value', 'Wert der angefangenen Arbeiten', 'Valeur des travaux en cours'],
            'JOBCOST.EXPORT.FRAMEWORK' => ['Principio contabile', 'Accounting standard', 'Rechnungslegungsstandard', 'Norme comptable'],
        ];
    }
}
