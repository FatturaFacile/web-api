<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the software house, system integrator and managed service provider vertical (Mod 281): navigation and page
 * titles, the executive dashboard, service contracts with the Monte Ore ledger, the deduction simulator and the renewal quotes,
 * the SLA matrices with the live monitor and the service credits, cloud / SaaS subscriptions with the seat changes, the pro-rata
 * preview and the pending billing, the distributor reconciliation, the CMDB inventory, the release notes, the ticket panel and
 * the customer portal pages.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (SLA, FRT, MRR, ARR, CMDB, CSP, NCE, IVA/VAT, SKU, CSV) stay untranslated.
 * Placeholders are written {name}. The enumeration labels are the keys MSP.V.<enum>.<value> and the codes of the API refusals the
 * keys MSP.ERR.<code>; both families are complete for every value and code of the API contract.
 */
final class MspUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::dashboard(),
            self::contracts(),
            self::hours(),
            self::sla(),
            self::cloud(),
            self::seatsAndBilling(),
            self::reconciliation(),
            self::assets(),
            self::releases(),
            self::ticketPanel(),
            self::portal(),
            self::enumerations(),
            self::errors(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.MSP' => ['MSP e software house', 'MSP & software house', 'MSP und Softwarehaus', 'MSP et éditeur logiciel'],
            'NAV.MSP_DASHBOARD' => ['Cruscotto', 'Dashboard', 'Übersicht', 'Tableau de bord'],
            'NAV.MSP_CONTRACTS' => ['Contratti e Monte Ore', 'Contracts & hour packs', 'Verträge und Stundenpakete', 'Contrats et forfaits d’heures'],
            'NAV.MSP_CONTRACT' => ['Dettaglio contratto', 'Contract detail', 'Vertragsdetail', 'Détail du contrat'],
            'NAV.MSP_SLA' => ['SLA', 'SLA', 'SLA', 'SLA'],
            'NAV.MSP_CLOUD' => ['Cloud e SaaS', 'Cloud & SaaS', 'Cloud und SaaS', 'Cloud et SaaS'],
            'NAV.MSP_RECONCILIATION' => ['Riconciliazione distributore', 'Distributor reconciliation', 'Distributor-Abgleich', 'Rapprochement distributeur'],
            'NAV.MSP_ASSETS' => ['Inventario CMDB', 'CMDB inventory', 'CMDB-Inventar', 'Inventaire CMDB'],
            'NAV.MSP_ASSET' => ['Scheda asset', 'Asset file', 'Asset-Akte', 'Fiche actif'],
            'NAV.MSP_RELEASE_NOTES' => ['Note di rilascio', 'Release notes', 'Release Notes', 'Notes de version'],
            'PAGE_TITLE.MSP_DASHBOARD' => ['MSP: cruscotto direzionale', 'MSP: executive dashboard', 'MSP: Management-Übersicht', 'MSP : tableau de bord de direction'],
            'PAGE_TITLE.MSP_CONTRACTS' => ['Contratti di servizio e Monte Ore', 'Service contracts and hour packs', 'Servicevorträge und Stundenpakete', 'Contrats de service et forfaits d’heures'],
            'PAGE_TITLE.MSP_CONTRACT' => ['Contratto di servizio', 'Service contract', 'Servicevertrag', 'Contrat de service'],
            'PAGE_TITLE.MSP_SLA' => ['SLA: matrici, monitor e crediti di servizio', 'SLA: matrices, monitor and service credits', 'SLA: Matrizen, Monitor und Servicegutschriften', 'SLA : matrices, suivi et avoirs de service'],
            'PAGE_TITLE.MSP_CLOUD' => ['Abbonamenti cloud e SaaS', 'Cloud and SaaS subscriptions', 'Cloud- und SaaS-Abonnements', 'Abonnements cloud et SaaS'],
            'PAGE_TITLE.MSP_RECONCILIATION' => ['Riconciliazione fatture del distributore', 'Distributor invoice reconciliation', 'Abgleich der Distributor-Rechnungen', 'Rapprochement des factures du distributeur'],
            'PAGE_TITLE.MSP_ASSETS' => ['Inventario CMDB dei clienti', 'Customer CMDB inventory', 'CMDB-Inventar der Kunden', 'Inventaire CMDB des clients'],
            'PAGE_TITLE.MSP_RELEASE_NOTES' => ['Note di rilascio dei prodotti', 'Product release notes', 'Release Notes der Produkte', 'Notes de version des produits'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'MSP.UI.action.activate' => ['Attiva', 'Activate', 'Aktivieren', 'Activer'],
            'MSP.UI.action.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'MSP.UI.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'MSP.UI.action.cancelContract' => ['Annulla il contratto', 'Cancel the contract', 'Vertrag stornieren', 'Résilier le contrat'],
            'MSP.UI.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'MSP.UI.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'MSP.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'MSP.UI.action.link' => ['Collega', 'Link', 'Verknüpfen', 'Lier'],
            'MSP.UI.action.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'MSP.UI.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'MSP.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'MSP.UI.action.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'MSP.UI.action.unlink' => ['Scollega', 'Unlink', 'Verknüpfung lösen', 'Délier'],
            'MSP.UI.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'MSP.UI.column.asset' => ['Asset', 'Asset', 'Asset', 'Actif'],
            'MSP.UI.column.contract' => ['Contratto', 'Contract', 'Vertrag', 'Contrat'],
            'MSP.UI.column.coverage' => ['Copertura', 'Coverage', 'Abdeckung', 'Couverture'],
            'MSP.UI.column.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'MSP.UI.column.hours' => ['Ore', 'Hours', 'Stunden', 'Heures'],
            'MSP.UI.column.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'MSP.UI.column.period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'MSP.UI.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'MSP.UI.column.ticket' => ['Ticket', 'Ticket', 'Ticket', 'Ticket'],
            'MSP.UI.column.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'MSP.UI.column.warrantyExpires' => ['Scadenza garanzia', 'Warranty expires', 'Garantieablauf', 'Fin de garantie'],
            'MSP.UI.field.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'MSP.UI.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'MSP.UI.field.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'MSP.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'MSP.UI.filter.search' => ['Cerca', 'Search', 'Suche', 'Recherche'],
            'MSP.UI.error.unknown' => ['Operazione non riuscita. Riprova o contatta l’assistenza.', 'The operation failed. Try again or contact support.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut oder wenden Sie sich an den Support.', 'L’opération a échoué. Réessayez ou contactez l’assistance.'],
            'MSP.UI.weekday.1' => ['Lunedì', 'Monday', 'Montag', 'Lundi'],
            'MSP.UI.weekday.2' => ['Martedì', 'Tuesday', 'Dienstag', 'Mardi'],
            'MSP.UI.weekday.3' => ['Mercoledì', 'Wednesday', 'Mittwoch', 'Mercredi'],
            'MSP.UI.weekday.4' => ['Giovedì', 'Thursday', 'Donnerstag', 'Jeudi'],
            'MSP.UI.weekday.5' => ['Venerdì', 'Friday', 'Freitag', 'Vendredi'],
            'MSP.UI.weekday.6' => ['Sabato', 'Saturday', 'Samstag', 'Samedi'],
            'MSP.UI.weekday.7' => ['Domenica', 'Sunday', 'Sonntag', 'Dimanche'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'MSP.UI.dashboard.subtitle' => ['Ricavi ricorrenti, churn, SLA, consumo ore e margini persi dei servizi gestiti.', 'Recurring revenue, churn, SLA, hours burn and leaked margin of the managed services.', 'Wiederkehrende Umsätze, Churn, SLA, Stundenverbrauch und entgangene Margen der Managed Services.', 'Revenus récurrents, attrition, SLA, consommation d’heures et marges perdues des services gérés.'],
            'MSP.UI.dashboard.takeSnapshot' => ['Registra snapshot KPI', 'Take KPI snapshot', 'KPI-Snapshot erstellen', 'Enregistrer un instantané des KPI'],
            'MSP.UI.dashboard.snapshotTaken' => ['Snapshot dei KPI registrato.', 'KPI snapshot saved.', 'KPI-Snapshot gespeichert.', 'Instantané des KPI enregistré.'],
            'MSP.UI.dashboard.trendTitle' => ['Andamento MRR e ARR', 'MRR and ARR trend', 'Entwicklung von MRR und ARR', 'Évolution du MRR et de l’ARR'],
            'MSP.UI.dashboard.trendLabel' => ['Grafico lineare dell’andamento di MRR e ARR nel tempo.', 'Line chart of the MRR and ARR trend over time.', 'Liniendiagramm der Entwicklung von MRR und ARR im Zeitverlauf.', 'Graphique linéaire de l’évolution du MRR et de l’ARR dans le temps.'],
            'MSP.UI.dashboard.trendEmpty' => ['Nessuno snapshot disponibile: registra il primo per vedere l’andamento.', 'No snapshot yet: take the first one to see the trend.', 'Noch kein Snapshot: Erstellen Sie den ersten, um die Entwicklung zu sehen.', 'Aucun instantané : enregistrez le premier pour voir l’évolution.'],
            'MSP.UI.dashboard.balancesTitle' => ['Monte Ore attivi', 'Active hour packs', 'Aktive Stundenpakete', 'Forfaits d’heures actifs'],
            'MSP.UI.dashboard.balancesEmpty' => ['Nessun contratto con Monte Ore attivo.', 'No contract with an active hour pack.', 'Kein Vertrag mit aktivem Stundenpaket.', 'Aucun contrat avec un forfait d’heures actif.'],
            'MSP.UI.dashboard.warrantiesTitle' => ['Garanzie in scadenza', 'Expiring warranties', 'Ablaufende Garantien', 'Garanties arrivant à échéance'],
            'MSP.UI.dashboard.warrantiesEmpty' => ['Nessuna garanzia in scadenza.', 'No warranty is about to expire.', 'Keine Garantie läuft demnächst ab.', 'Aucune garantie n’arrive à échéance.'],
            'MSP.UI.kpi.mrr' => ['MRR', 'MRR', 'MRR', 'MRR'],
            'MSP.UI.kpi.arr' => ['ARR', 'ARR', 'ARR', 'ARR'],
            'MSP.UI.kpi.logoChurn' => ['Churn clienti', 'Logo churn', 'Kunden-Churn', 'Attrition clients'],
            'MSP.UI.kpi.netRevenueChurn' => ['Churn netto dei ricavi', 'Net revenue churn', 'Netto-Umsatz-Churn', 'Attrition nette des revenus'],
            'MSP.UI.kpi.slaCompliance' => ['Rispetto degli SLA', 'SLA compliance', 'SLA-Einhaltung', 'Respect des SLA'],
            'MSP.UI.kpi.burnRate' => ['Consumo ore (30 giorni)', 'Hours burn rate (30 days)', 'Stundenverbrauch (30 Tage)', 'Consommation d’heures (30 jours)'],
            'MSP.UI.kpi.unbilledLeakage' => ['Ricavi non fatturati', 'Unbilled leakage', 'Nicht fakturierte Verluste', 'Fuites de facturation'],
            'MSP.UI.kpi.reviewLeakage' => ['Verifica la riconciliazione', 'Review the reconciliation', 'Abgleich prüfen', 'Vérifier le rapprochement'],
            'MSP.UI.kpi.lowBalance' => ['Contratti con saldo basso', 'Low-balance contracts', 'Verträge mit tiefem Saldo', 'Contrats à solde bas'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function contracts(): array
    {
        return [
            'MSP.UI.contracts.subtitle' => ['Contratti di servizio con pacchetto ore (Monte Ore), arrotondamenti e moltiplicatori.', 'Service contracts with an hour pack, rounding rules and multipliers.', 'Servicevorträge mit Stundenpaket, Rundungsregeln und Multiplikatoren.', 'Contrats de service avec forfait d’heures, règles d’arrondi et multiplicateurs.'],
            'MSP.UI.contracts.empty' => ['Nessun contratto trovato con questi filtri.', 'No contract found with these filters.', 'Mit diesen Filtern wurde kein Vertrag gefunden.', 'Aucun contrat trouvé avec ces filtres.'],
            'MSP.UI.contract.new' => ['Nuovo contratto', 'New contract', 'Neuer Vertrag', 'Nouveau contrat'],
            'MSP.UI.contract.edit' => ['Modifica contratto', 'Edit contract', 'Vertrag bearbeiten', 'Modifier le contrat'],
            'MSP.UI.contract.saved' => ['Contratto salvato.', 'Contract saved.', 'Vertrag gespeichert.', 'Contrat enregistré.'],
            'MSP.UI.contract.activated' => ['Contratto attivato.', 'Contract activated.', 'Vertrag aktiviert.', 'Contrat activé.'],
            'MSP.UI.contract.cancelled' => ['Contratto annullato.', 'Contract cancelled.', 'Vertrag storniert.', 'Contrat résilié.'],
            'MSP.UI.contract.deleted' => ['Contratto eliminato.', 'Contract deleted.', 'Vertrag gelöscht.', 'Contrat supprimé.'],
            'MSP.UI.contract.deleteTitle' => ['Eliminare il contratto?', 'Delete the contract?', 'Vertrag löschen?', 'Supprimer le contrat ?'],
            'MSP.UI.contract.deleteContent' => ['La bozza «{name}» sarà eliminata definitivamente.', 'The draft “{name}” will be deleted for good.', 'Der Entwurf «{name}» wird endgültig gelöscht.', 'Le brouillon « {name} » sera définitivement supprimé.'],
            'MSP.UI.contract.requiredFields' => ['Completa i campi obbligatori:', 'Fill in the required fields:', 'Füllen Sie die Pflichtfelder aus:', 'Renseignez les champs obligatoires :'],
            'MSP.UI.contract.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'MSP.UI.contract.name' => ['Nome del contratto', 'Contract name', 'Vertragsname', 'Nom du contrat'],
            'MSP.UI.contract.number' => ['Numero contratto', 'Contract number', 'Vertragsnummer', 'Numéro du contrat'],
            'MSP.UI.contract.numberAuto' => ['Assegnato automaticamente', 'Assigned automatically', 'Wird automatisch vergeben', 'Attribué automatiquement'],
            'MSP.UI.contract.slaMatrix' => ['Matrice SLA', 'SLA matrix', 'SLA-Matrix', 'Matrice SLA'],
            'MSP.UI.contract.startsOn' => ['Data di inizio', 'Start date', 'Startdatum', 'Date de début'],
            'MSP.UI.contract.endsOn' => ['Data di fine', 'End date', 'Enddatum', 'Date de fin'],
            'MSP.UI.contract.purchasedHours' => ['Ore acquistate', 'Purchased hours', 'Gekaufte Stunden', 'Heures achetées'],
            'MSP.UI.contract.lowThreshold' => ['Soglia di saldo basso (ore)', 'Low-balance threshold (hours)', 'Schwelle für tiefen Saldo (Stunden)', 'Seuil de solde bas (heures)'],
            'MSP.UI.contract.roundingTitle' => ['Arrotondamento e moltiplicatori', 'Rounding and multipliers', 'Rundung und Multiplikatoren', 'Arrondi et multiplicateurs'],
            'MSP.UI.contract.increment' => ['Incremento di arrotondamento', 'Rounding increment', 'Rundungsintervall', 'Palier d’arrondi'],
            'MSP.UI.contract.grace' => ['Tolleranza (minuti)', 'Grace (minutes)', 'Toleranz (Minuten)', 'Tolérance (minutes)'],
            'MSP.UI.contract.multiplierMode' => ['Combinazione dei moltiplicatori', 'Multiplier mode', 'Kombination der Multiplikatoren', 'Combinaison des multiplicateurs'],
            'MSP.UI.contract.bandMultipliers' => ['Moltiplicatori per fascia oraria', 'Multipliers by time band', 'Multiplikatoren je Zeitband', 'Multiplicateurs par plage horaire'],
            'MSP.UI.contract.priorityMultipliers' => ['Moltiplicatori per priorità', 'Multipliers by priority', 'Multiplikatoren je Priorität', 'Multiplicateurs par priorité'],
            'MSP.UI.contract.businessHoursTitle' => ['Orario lavorativo', 'Business hours', 'Geschäftszeiten', 'Heures ouvrées'],
            'MSP.UI.contract.businessDays' => ['Giorni lavorativi', 'Business days', 'Arbeitstage', 'Jours ouvrés'],
            'MSP.UI.contract.businessStart' => ['Inizio giornata', 'Day start', 'Beginn des Arbeitstags', 'Début de journée'],
            'MSP.UI.contract.businessEnd' => ['Fine giornata', 'Day end', 'Ende des Arbeitstags', 'Fin de journée'],
            'MSP.UI.contract.timezone' => ['Fuso orario', 'Time zone', 'Zeitzone', 'Fuseau horaire'],
            'MSP.UI.contract.holidayCountry' => ['Paese dei festivi', 'Holiday country', 'Land der Feiertage', 'Pays des jours fériés'],
            'MSP.UI.contract.holidayRegion' => ['Regione dei festivi', 'Holiday region', 'Region der Feiertage', 'Région des jours fériés'],
            'MSP.UI.contract.rolloverTitle' => ['Riporto delle ore residue', 'Rollover of the remaining hours', 'Übertrag der Reststunden', 'Report des heures restantes'],
            'MSP.UI.contract.rolloverPolicy' => ['Politica di riporto', 'Rollover policy', 'Übertragsregel', 'Règle de report'],
            'MSP.UI.contract.rolloverCap' => ['Massimo ore riportabili', 'Rollover cap (hours)', 'Maximal übertragbare Stunden', 'Plafond de report (heures)'],
            'MSP.UI.contract.renewalTitle' => ['Rinnovo', 'Renewal', 'Verlängerung', 'Renouvellement'],
            'MSP.UI.contract.autoRenewal' => ['Proponi il rinnovo con saldo basso', 'Propose a renewal when the balance is low', 'Verlängerung bei tiefem Saldo vorschlagen', 'Proposer le renouvellement quand le solde est bas'],
            'MSP.UI.contract.renewalPack' => ['Ore del pacchetto di rinnovo', 'Renewal pack hours', 'Stunden des Verlängerungspakets', 'Heures du forfait de renouvellement'],
            'MSP.UI.contract.renewalRate' => ['Tariffa oraria del rinnovo', 'Renewal hourly rate', 'Stundensatz der Verlängerung', 'Taux horaire du renouvellement'],
            'MSP.UI.contract.renewalTax' => ['Aliquota IVA del rinnovo (%)', 'Renewal VAT rate (%)', 'MwSt.-Satz der Verlängerung (%)', 'Taux de TVA du renouvellement (%)'],
            'MSP.UI.contract.financialTitle' => ['Condizioni economiche', 'Commercial terms', 'Wirtschaftliche Bedingungen', 'Conditions commerciales'],
            'MSP.UI.contract.monthlyFee' => ['Canone mensile', 'Monthly fee', 'Monatliche Pauschale', 'Forfait mensuel'],
            'MSP.UI.contract.hourlyRate' => ['Tariffa oraria', 'Hourly rate', 'Stundensatz', 'Taux horaire'],
            'MSP.UI.contract.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function hours(): array
    {
        return [
            'MSP.UI.hours.consumption' => ['Consumo del Monte Ore', 'Hour pack consumption', 'Verbrauch des Stundenpakets', 'Consommation du forfait d’heures'],
            'MSP.UI.hours.balance' => ['Saldo: {balance} h su {total} h', 'Balance: {balance} h of {total} h', 'Saldo: {balance} h von {total} h', 'Solde : {balance} h sur {total} h'],
            'MSP.UI.hours.lowBalance' => ['Saldo basso', 'Low balance', 'Tiefer Saldo', 'Solde bas'],
            'MSP.UI.hours.purchased' => ['Ore acquistate', 'Purchased hours', 'Gekaufte Stunden', 'Heures achetées'],
            'MSP.UI.hours.rollover' => ['Ore riportate', 'Rolled-over hours', 'Übertragene Stunden', 'Heures reportées'],
            'MSP.UI.hours.consumed' => ['Ore consumate', 'Consumed hours', 'Verbrauchte Stunden', 'Heures consommées'],
            'MSP.UI.hours.remaining' => ['Ore residue', 'Remaining hours', 'Verbleibende Stunden', 'Heures restantes'],
            'MSP.UI.hours.burnRate' => ['Consumo medio (30 giorni, ore)', 'Average burn (30 days, hours)', 'Durchschnittsverbrauch (30 Tage, Stunden)', 'Consommation moyenne (30 jours, heures)'],
            'MSP.UI.hours.daysToDepletion' => ['Giorni all’esaurimento', 'Days to depletion', 'Tage bis zur Erschöpfung', 'Jours avant épuisement'],
            'MSP.UI.hours.topUp' => ['Ricarica ore', 'Top up hours', 'Stunden aufladen', 'Recharger des heures'],
            'MSP.UI.hours.toppedUp' => ['Ore aggiunte al contratto.', 'Hours added to the contract.', 'Stunden zum Vertrag hinzugefügt.', 'Heures ajoutées au contrat.'],
            'MSP.UI.hours.adjustment' => ['Rettifica manuale', 'Manual adjustment', 'Manuelle Korrektur', 'Ajustement manuel'],
            'MSP.UI.hours.adjusted' => ['Rettifica registrata nel registro.', 'Adjustment recorded in the ledger.', 'Korrektur im Journal erfasst.', 'Ajustement enregistré dans le registre.'],
            'MSP.UI.hours.direction' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'MSP.UI.hours.credit' => ['Accredito di ore', 'Credit hours', 'Stunden gutschreiben', 'Créditer des heures'],
            'MSP.UI.hours.debit' => ['Addebito di ore', 'Debit hours', 'Stunden belasten', 'Débiter des heures'],
            'MSP.UI.hours.hours' => ['Ore', 'Hours', 'Stunden', 'Heures'],
            'MSP.UI.hours.reference' => ['Riferimento (ordine, fattura)', 'Reference (order, invoice)', 'Referenz (Bestellung, Rechnung)', 'Référence (commande, facture)'],
            'MSP.UI.ledger.title' => ['Registro dei consumi', 'Consumption ledger', 'Verbrauchsjournal', 'Registre des consommations'],
            'MSP.UI.ledger.kind' => ['Tipo di movimento', 'Movement type', 'Bewegungsart', 'Type de mouvement'],
            'MSP.UI.ledger.workedAt' => ['Lavorato il', 'Worked at', 'Geleistet am', 'Effectué le'],
            'MSP.UI.ledger.rawMinutes' => ['Minuti reali', 'Raw minutes', 'Effektive Minuten', 'Minutes réelles'],
            'MSP.UI.ledger.roundedMinutes' => ['Minuti arrotondati', 'Rounded minutes', 'Gerundete Minuten', 'Minutes arrondies'],
            'MSP.UI.ledger.multiplier' => ['Moltiplicatore', 'Multiplier', 'Multiplikator', 'Multiplicateur'],
            'MSP.UI.ledger.hours' => ['Ore', 'Hours', 'Stunden', 'Heures'],
            'MSP.UI.ledger.balanceAfter' => ['Saldo dopo', 'Balance after', 'Saldo danach', 'Solde après'],
            'MSP.UI.ledger.empty' => ['Nessun movimento nel registro.', 'No movement in the ledger.', 'Keine Bewegung im Journal.', 'Aucun mouvement dans le registre.'],
            'MSP.UI.ledger.isReversed' => ['Stornato', 'Reversed', 'Storniert', 'Annulé'],
            'MSP.UI.ledger.reverse' => ['Storna', 'Reverse', 'Stornieren', 'Annuler'],
            'MSP.UI.ledger.reverseTitle' => ['Stornare il movimento?', 'Reverse the movement?', 'Bewegung stornieren?', 'Annuler le mouvement ?'],
            'MSP.UI.ledger.reversed' => ['Movimento stornato: le ore sono tornate nel saldo.', 'Movement reversed: the hours are back in the balance.', 'Bewegung storniert: die Stunden sind wieder im Saldo.', 'Mouvement annulé : les heures sont revenues dans le solde.'],
            'MSP.UI.simulator.title' => ['Simulatore di scalatura', 'Deduction simulator', 'Abzugssimulator', 'Simulateur de décompte'],
            'MSP.UI.simulator.minutes' => ['Minuti lavorati', 'Minutes worked', 'Geleistete Minuten', 'Minutes travaillées'],
            'MSP.UI.simulator.at' => ['Data e ora del lavoro', 'Date and time of the work', 'Datum und Zeit der Arbeit', 'Date et heure du travail'],
            'MSP.UI.simulator.priority' => ['Priorità del ticket', 'Ticket priority', 'Priorität des Tickets', 'Priorité du ticket'],
            'MSP.UI.simulator.failed' => ['Impossibile calcolare l’anteprima.', 'The preview could not be calculated.', 'Die Vorschau konnte nicht berechnet werden.', 'L’aperçu n’a pas pu être calculé.'],
            'MSP.UI.simulator.notCovered' => ['Nessun contratto attivo copre questo ticket: nessuna ora verrà scalata.', 'No active contract covers this ticket: no hours would be deducted.', 'Kein aktiver Vertrag deckt dieses Ticket ab: es würden keine Stunden abgezogen.', 'Aucun contrat actif ne couvre ce ticket : aucune heure ne sera décomptée.'],
            'MSP.UI.simulator.detail' => ['Fascia {band}, priorità {priority}, moltiplicatori {breakdown}. {grace}', 'Time band {band}, priority {priority}, multipliers {breakdown}. {grace}', 'Zeitband {band}, Priorität {priority}, Multiplikatoren {breakdown}. {grace}', 'Plage {band}, priorité {priority}, multiplicateurs {breakdown}. {grace}'],
            'MSP.UI.simulator.graceApplied' => ['Tolleranza applicata.', 'Grace applied.', 'Toleranz angewendet.', 'Tolérance appliquée.'],
            'MSP.UI.simulator.step.raw' => ['Minuti reali', 'Raw minutes', 'Effektive Minuten', 'Minutes réelles'],
            'MSP.UI.simulator.step.rounded' => ['Arrotondati', 'Rounded', 'Gerundet', 'Arrondies'],
            'MSP.UI.simulator.step.multiplier' => ['Moltiplicatore', 'Multiplier', 'Multiplikator', 'Multiplicateur'],
            'MSP.UI.simulator.step.deducted' => ['Ore scalate', 'Hours deducted', 'Abgezogene Stunden', 'Heures décomptées'],
            'MSP.UI.simulator.step.balance' => ['Saldo dopo', 'Balance after', 'Saldo danach', 'Solde après'],
            'MSP.UI.renewal.title' => ['Preventivo di rinnovo', 'Renewal quote', 'Verlängerungsofferte', 'Devis de renouvellement'],
            'MSP.UI.renewal.pack' => ['Pacchetto da {hours} h a {price} l’ora', 'Pack of {hours} h at {price} per hour', 'Paket mit {hours} h zu {price} pro Stunde', 'Forfait de {hours} h à {price} l’heure'],
            'MSP.UI.renewal.net' => ['Imponibile', 'Net amount', 'Nettobetrag', 'Montant net'],
            'MSP.UI.renewal.tax' => ['IVA', 'VAT', 'MwSt.', 'TVA'],
            'MSP.UI.renewal.gross' => ['Totale', 'Total', 'Total', 'Total'],
            'MSP.UI.renewal.rolloverIfRenewed' => ['Ore riportate con il rinnovo', 'Hours rolled over if renewed', 'Übertragene Stunden bei Verlängerung', 'Heures reportées en cas de renouvellement'],
            'MSP.UI.renewal.notConfigured' => ['Il rinnovo non è configurato: indica ore e tariffa del pacchetto nel contratto.', 'Renewal is not configured: set the pack hours and rate in the contract.', 'Die Verlängerung ist nicht konfiguriert: Stunden und Tarif des Pakets im Vertrag festlegen.', 'Le renouvellement n’est pas configuré : indiquez les heures et le taux du forfait dans le contrat.'],
            'MSP.UI.renewal.generate' => ['Genera preventivo di rinnovo', 'Generate renewal quote', 'Verlängerungsofferte erstellen', 'Générer le devis de renouvellement'],
            'MSP.UI.renewal.generated' => ['Preventivo di rinnovo generato.', 'Renewal quote generated.', 'Verlängerungsofferte erstellt.', 'Devis de renouvellement généré.'],
            'MSP.UI.renewal.proposals' => ['Proposte di rinnovo', 'Renewal proposals', 'Verlängerungsvorschläge', 'Propositions de renouvellement'],
            'MSP.UI.renewal.noProposals' => ['Nessuna proposta di rinnovo.', 'No renewal proposal yet.', 'Noch kein Verlängerungsvorschlag.', 'Aucune proposition de renouvellement.'],
            'MSP.UI.renewal.proposalLine' => ['{hours} h per {amount} ({trigger})', '{hours} h for {amount} ({trigger})', '{hours} h für {amount} ({trigger})', '{hours} h pour {amount} ({trigger})'],
            'MSP.UI.renew.action' => ['Rinnova il contratto', 'Renew the contract', 'Vertrag verlängern', 'Renouveler le contrat'],
            'MSP.UI.renew.title' => ['Rinnovo del contratto', 'Contract renewal', 'Vertragsverlängerung', 'Renouvellement du contrat'],
            'MSP.UI.renew.hint' => ['Il nuovo contratto eredita le regole di quello attuale. Le ore non usate sono riportate secondo la politica di riporto, le altre decadono.', 'The new contract inherits the rules of the current one. Unused hours roll over according to the rollover policy and the rest lapses.', 'Der neue Vertrag übernimmt die Regeln des aktuellen. Nicht genutzte Stunden werden gemäss Übertragsregel übernommen, die übrigen verfallen.', 'Le nouveau contrat hérite des règles du contrat actuel. Les heures non utilisées sont reportées selon la règle de report, les autres expirent.'],
            'MSP.UI.renew.done' => ['Contratto rinnovato: è stato creato il nuovo contratto.', 'Contract renewed: the new contract was created.', 'Vertrag verlängert: der neue Vertrag wurde erstellt.', 'Contrat renouvelé : le nouveau contrat a été créé.'],
            'MSP.UI.renew.open' => ['Apri il nuovo contratto', 'Open the new contract', 'Neuen Vertrag öffnen', 'Ouvrir le nouveau contrat'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sla(): array
    {
        return [
            'MSP.UI.sla.subtitle' => ['Matrici SLA per priorità, monitor in tempo reale dei ticket e crediti di servizio per le violazioni.', 'SLA matrices per priority, live ticket monitor and service credits for breaches.', 'SLA-Matrizen je Priorität, Live-Monitor der Tickets und Servicegutschriften bei Verletzungen.', 'Matrices SLA par priorité, suivi en temps réel des tickets et avoirs de service en cas de violation.'],
            'MSP.UI.sla.tabMonitor' => ['Monitor ticket', 'Ticket monitor', 'Ticket-Monitor', 'Suivi des tickets'],
            'MSP.UI.sla.tabMatrices' => ['Matrici SLA', 'SLA matrices', 'SLA-Matrizen', 'Matrices SLA'],
            'MSP.UI.sla.tabCredits' => ['Crediti di servizio', 'Service credits', 'Servicegutschriften', 'Avoirs de service'],
            'MSP.UI.sla.phase' => ['Fase', 'Phase', 'Phase', 'Phase'],
            'MSP.UI.sla.outcome' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'MSP.UI.sla.priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'MSP.UI.sla.frt' => ['Prima risposta (FRT)', 'First response (FRT)', 'Erste Antwort (FRT)', 'Première réponse (FRT)'],
            'MSP.UI.sla.resolution' => ['Risoluzione', 'Resolution', 'Lösung', 'Résolution'],
            'MSP.UI.sla.remaining' => ['Restano {time}', '{time} left', 'Noch {time}', 'Reste {time}'],
            'MSP.UI.sla.overdueBy' => ['Scaduto da {time}', 'Overdue by {time}', 'Überfällig seit {time}', 'En retard de {time}'],
            'MSP.UI.sla.target' => ['Obiettivo: {time}', 'Target: {time}', 'Ziel: {time}', 'Objectif : {time}'],
            'MSP.UI.sla.scanNow' => ['Esegui la scansione ora', 'Scan now', 'Jetzt scannen', 'Lancer l’analyse maintenant'],
            'MSP.UI.sla.scanResult' => ['Ultima scansione: {warnings} avvisi, {breaches} violazioni', 'Last scan: {warnings} warnings, {breaches} breaches', 'Letzter Scan: {warnings} Warnungen, {breaches} Verletzungen', 'Dernière analyse : {warnings} alertes, {breaches} violations'],
            'MSP.UI.sla.scanned' => ['Scansione degli SLA completata.', 'SLA scan completed.', 'SLA-Scan abgeschlossen.', 'Analyse des SLA terminée.'],
            'MSP.UI.sla.monitorEmpty' => ['Nessun ticket con SLA attivo.', 'No ticket with an active SLA.', 'Kein Ticket mit aktivem SLA.', 'Aucun ticket avec un SLA actif.'],
            'MSP.UI.sla.newMatrix' => ['Nuova matrice SLA', 'New SLA matrix', 'Neue SLA-Matrix', 'Nouvelle matrice SLA'],
            'MSP.UI.sla.editMatrix' => ['Modifica matrice SLA', 'Edit SLA matrix', 'SLA-Matrix bearbeiten', 'Modifier la matrice SLA'],
            'MSP.UI.sla.matricesEmpty' => ['Nessuna matrice SLA definita.', 'No SLA matrix defined.', 'Keine SLA-Matrix definiert.', 'Aucune matrice SLA définie.'],
            'MSP.UI.sla.saved' => ['Matrice SLA salvata.', 'SLA matrix saved.', 'SLA-Matrix gespeichert.', 'Matrice SLA enregistrée.'],
            'MSP.UI.sla.deleted' => ['Matrice SLA eliminata.', 'SLA matrix deleted.', 'SLA-Matrix gelöscht.', 'Matrice SLA supprimée.'],
            'MSP.UI.sla.deleteTitle' => ['Eliminare la matrice SLA?', 'Delete the SLA matrix?', 'SLA-Matrix löschen?', 'Supprimer la matrice SLA ?'],
            'MSP.UI.sla.deleteContent' => ['La matrice «{name}» sarà eliminata se non è in uso.', 'The matrix “{name}” will be deleted if it is not in use.', 'Die Matrix «{name}» wird gelöscht, sofern sie nicht verwendet wird.', 'La matrice « {name} » sera supprimée si elle n’est pas utilisée.'],
            'MSP.UI.sla.code' => ['Codice', 'Code', 'Code', 'Code'],
            'MSP.UI.sla.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'MSP.UI.sla.businessHours' => ['Calcolo su orario lavorativo', 'Counts business hours only', 'Nur Geschäftszeiten zählen', 'Calcul sur les heures ouvrées'],
            'MSP.UI.sla.businessHoursOn' => ['Solo orario lavorativo', 'Business hours only', 'Nur Geschäftszeiten', 'Heures ouvrées uniquement'],
            'MSP.UI.sla.businessHoursOff' => ['24 ore su 24', 'Around the clock', 'Rund um die Uhr', '24 heures sur 24'],
            'MSP.UI.sla.warningPercent' => ['Soglia di avviso (%)', 'Warning threshold (%)', 'Warnschwelle (%)', 'Seuil d’alerte (%)'],
            'MSP.UI.sla.penaltyCap' => ['Tetto delle penali (%)', 'Penalty cap (%)', 'Obergrenze der Pönalen (%)', 'Plafond des pénalités (%)'],
            'MSP.UI.sla.pauseStatuses' => ['Stati che sospendono il timer', 'Statuses that pause the clock', 'Status, die die Uhr anhalten', 'Statuts qui suspendent le chronomètre'],
            'MSP.UI.sla.pause.pending_customer' => ['In attesa del cliente', 'Waiting for customer', 'Wartet auf Kunde', 'En attente du client'],
            'MSP.UI.sla.pause.waiting_third_party' => ['In attesa di terzi', 'Waiting for third party', 'Wartet auf Dritte', 'En attente d’un tiers'],
            'MSP.UI.sla.pause.on_hold' => ['In sospeso', 'On hold', 'Zurückgestellt', 'En suspens'],
            'MSP.UI.sla.isDefault' => ['Matrice predefinita', 'Default matrix', 'Standardmatrix', 'Matrice par défaut'],
            'MSP.UI.sla.isActive' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'MSP.UI.sla.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'MSP.UI.sla.inactive' => ['Non attiva', 'Inactive', 'Inaktiv', 'Inactive'],
            'MSP.UI.sla.tiers' => ['Obiettivi per priorità', 'Targets per priority', 'Ziele je Priorität', 'Objectifs par priorité'],
            'MSP.UI.sla.targets' => ['Gli obiettivi di prima risposta e risoluzione devono essere maggiori di zero', 'First response and resolution targets must be greater than zero', 'Ziele für erste Antwort und Lösung müssen grösser als null sein', 'Les objectifs de première réponse et de résolution doivent être supérieurs à zéro'],
            'MSP.UI.sla.frtMinutes' => ['Prima risposta (minuti)', 'First response (minutes)', 'Erste Antwort (Minuten)', 'Première réponse (minutes)'],
            'MSP.UI.sla.resolutionMinutes' => ['Risoluzione (minuti)', 'Resolution (minutes)', 'Lösung (Minuten)', 'Résolution (minutes)'],
            'MSP.UI.sla.penaltyType' => ['Tipo di penale', 'Penalty type', 'Pönaltyp', 'Type de pénalité'],
            'MSP.UI.sla.penaltyValue' => ['Valore della penale', 'Penalty value', 'Pönalwert', 'Valeur de la pénalité'],
            'MSP.UI.sla.periodStart' => ['Inizio periodo', 'Period start', 'Beginn des Zeitraums', 'Début de période'],
            'MSP.UI.sla.periodEnd' => ['Fine periodo', 'Period end', 'Ende des Zeitraums', 'Fin de période'],
            'MSP.UI.sla.computeCredit' => ['Calcola il credito', 'Compute the credit', 'Gutschrift berechnen', 'Calculer l’avoir'],
            'MSP.UI.sla.creditComputed' => ['Credito di servizio calcolato.', 'Service credit computed.', 'Servicegutschrift berechnet.', 'Avoir de service calculé.'],
            'MSP.UI.sla.creditApplied' => ['Credito applicato: è una riga negativa in attesa di fatturazione.', 'Credit applied: it is a negative line waiting to be invoiced.', 'Gutschrift angewendet: sie ist eine negative Position zur Fakturierung.', 'Avoir appliqué : c’est une ligne négative en attente de facturation.'],
            'MSP.UI.sla.creditWaived' => ['Credito annullato.', 'Credit waived.', 'Gutschrift erlassen.', 'Avoir annulé.'],
            'MSP.UI.sla.applyCredit' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'MSP.UI.sla.waiveCredit' => ['Annulla', 'Waive', 'Erlassen', 'Annuler'],
            'MSP.UI.sla.breachCount' => ['Violazioni', 'Breaches', 'Verletzungen', 'Violations'],
            'MSP.UI.sla.grossAmount' => ['Importo lordo penali', 'Gross penalties', 'Bruttopönalen', 'Pénalités brutes'],
            'MSP.UI.sla.creditAmount' => ['Credito', 'Credit', 'Gutschrift', 'Avoir'],
            'MSP.UI.sla.creditsEmpty' => ['Nessun credito di servizio calcolato.', 'No service credit computed.', 'Keine Servicegutschrift berechnet.', 'Aucun avoir de service calculé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cloud(): array
    {
        return [
            'MSP.UI.cloud.subtitle' => ['Licenze cloud e SaaS rivendute ai clienti: abbonamenti, variazioni di postazioni e fatturazione.', 'Cloud and SaaS licences resold to customers: subscriptions, seat changes and billing.', 'An Kunden weiterverkaufte Cloud- und SaaS-Lizenzen: Abonnements, Platzänderungen und Fakturierung.', 'Licences cloud et SaaS revendues aux clients : abonnements, changements de postes et facturation.'],
            'MSP.UI.cloud.tabSubscriptions' => ['Abbonamenti', 'Subscriptions', 'Abonnements', 'Abonnements'],
            'MSP.UI.cloud.tabRequests' => ['Richieste dei clienti', 'Customer requests', 'Kundenanfragen', 'Demandes des clients'],
            'MSP.UI.cloud.tabBilling' => ['Fatturazione', 'Billing', 'Fakturierung', 'Facturation'],
            'MSP.UI.cloud.new' => ['Nuovo abbonamento', 'New subscription', 'Neues Abonnement', 'Nouvel abonnement'],
            'MSP.UI.cloud.edit' => ['Modifica abbonamento', 'Edit subscription', 'Abonnement bearbeiten', 'Modifier l’abonnement'],
            'MSP.UI.cloud.saved' => ['Abbonamento salvato.', 'Subscription saved.', 'Abonnement gespeichert.', 'Abonnement enregistré.'],
            'MSP.UI.cloud.empty' => ['Nessun abbonamento trovato.', 'No subscription found.', 'Kein Abonnement gefunden.', 'Aucun abonnement trouvé.'],
            'MSP.UI.cloud.details' => ['Dettaglio e variazione di postazioni', 'Details and seat change', 'Details und Platzänderung', 'Détail et changement de postes'],
            'MSP.UI.cloud.cancel' => ['Annulla l’abbonamento', 'Cancel the subscription', 'Abonnement kündigen', 'Résilier l’abonnement'],
            'MSP.UI.cloud.cancelTitle' => ['Annullare l’abbonamento?', 'Cancel the subscription?', 'Abonnement kündigen?', 'Résilier l’abonnement ?'],
            'MSP.UI.cloud.cancelContent' => ['L’abbonamento «{name}» sarà annullato.', 'The subscription “{name}” will be cancelled.', 'Das Abonnement «{name}» wird gekündigt.', 'L’abonnement « {name} » sera résilié.'],
            'MSP.UI.cloud.cancelled' => ['Abbonamento annullato.', 'Subscription cancelled.', 'Abonnement gekündigt.', 'Abonnement résilié.'],
            'MSP.UI.cloud.requestApproved' => ['Richiesta approvata e applicata.', 'Request approved and applied.', 'Anfrage genehmigt und angewendet.', 'Demande approuvée et appliquée.'],
            'MSP.UI.cloud.requestRejected' => ['Richiesta rifiutata.', 'Request rejected.', 'Anfrage abgelehnt.', 'Demande refusée.'],
            'MSP.UI.cloud.requestsEmpty' => ['Nessuna richiesta in attesa di approvazione.', 'No request waiting for approval.', 'Keine Anfrage wartet auf Genehmigung.', 'Aucune demande en attente d’approbation.'],
            'MSP.UI.cloud.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'MSP.UI.cloud.vendor' => ['Fornitore', 'Vendor', 'Anbieter', 'Fournisseur'],
            'MSP.UI.cloud.sku' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'MSP.UI.cloud.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'MSP.UI.cloud.distributorRef' => ['Riferimento del distributore', 'Distributor reference', 'Distributor-Referenz', 'Référence du distributeur'],
            'MSP.UI.cloud.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'MSP.UI.cloud.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'MSP.UI.cloud.billingCycle' => ['Ciclo di fatturazione', 'Billing cycle', 'Fakturierungszyklus', 'Cycle de facturation'],
            'MSP.UI.cloud.billingAnchor' => ['Data di riferimento della fatturazione', 'Billing anchor date', 'Stichtag der Fakturierung', 'Date d’ancrage de la facturation'],
            'MSP.UI.cloud.unitPrice' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'MSP.UI.cloud.unitCost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'MSP.UI.cloud.margin' => ['Margine: {percent}%', 'Margin: {percent}%', 'Marge: {percent}%', 'Marge : {percent}%'],
            'MSP.UI.cloud.marginColumn' => ['Margine', 'Margin', 'Marge', 'Marge'],
            'MSP.UI.cloud.startedOn' => ['Data di attivazione', 'Start date', 'Aktivierungsdatum', 'Date d’activation'],
            'MSP.UI.cloud.taxRate' => ['Aliquota IVA (%)', 'VAT rate (%)', 'MwSt.-Satz (%)', 'Taux de TVA (%)'],
            'MSP.UI.cloud.monthlyEquivalent' => ['Equivalente mensile', 'Monthly equivalent', 'Monatsäquivalent', 'Équivalent mensuel'],
            'MSP.UI.cloud.currentPeriod' => ['Periodo corrente', 'Current period', 'Laufender Zeitraum', 'Période en cours'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function seatsAndBilling(): array
    {
        return [
            'MSP.UI.seats.changeTitle' => ['Variazione di postazioni o GB', 'Seat or GB change', 'Änderung von Plätzen oder GB', 'Changement de postes ou de Go'],
            'MSP.UI.seats.newQuantity' => ['Nuova quantità', 'New quantity', 'Neue Menge', 'Nouvelle quantité'],
            'MSP.UI.seats.effectiveDate' => ['Data di efficacia', 'Effective date', 'Wirksamkeitsdatum', 'Date d’effet'],
            'MSP.UI.seats.requiresApproval' => ['Richiedi l’approvazione del cliente', 'Ask for the customer’s approval', 'Genehmigung des Kunden einholen', 'Demander l’approbation du client'],
            'MSP.UI.seats.previewHint' => ['Modifica la quantità o la data per vedere il costo in proporzione ai giorni.', 'Change the quantity or the date to see the pro-rata cost.', 'Ändern Sie Menge oder Datum, um die anteilige Berechnung zu sehen.', 'Modifiez la quantité ou la date pour voir le coût au prorata.'],
            'MSP.UI.seats.apply' => ['Applica la variazione', 'Apply the change', 'Änderung anwenden', 'Appliquer le changement'],
            'MSP.UI.seats.request' => ['Invia la richiesta', 'Send the request', 'Anfrage senden', 'Envoyer la demande'],
            'MSP.UI.seats.changed' => ['Variazione registrata.', 'Change recorded.', 'Änderung erfasst.', 'Changement enregistré.'],
            'MSP.UI.seats.history' => ['Storico delle variazioni', 'Change history', 'Änderungsverlauf', 'Historique des changements'],
            'MSP.UI.seats.historyEmpty' => ['Nessuna variazione registrata.', 'No change recorded.', 'Keine Änderung erfasst.', 'Aucun changement enregistré.'],
            'MSP.UI.seats.change' => ['Variazione', 'Change', 'Änderung', 'Changement'],
            'MSP.UI.seats.prorata' => ['Importo in proporzione', 'Pro-rata amount', 'Anteiliger Betrag', 'Montant au prorata'],
            'MSP.UI.prorata.period' => ['Periodo di fatturazione', 'Billing period', 'Fakturierungszeitraum', 'Période de facturation'],
            'MSP.UI.prorata.days' => ['Giorni attivi sul periodo', 'Active days in the period', 'Aktive Tage im Zeitraum', 'Jours actifs sur la période'],
            'MSP.UI.prorata.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'MSP.UI.prorata.net' => ['Imponibile', 'Net amount', 'Nettobetrag', 'Montant net'],
            'MSP.UI.prorata.credit' => ['Credito (imponibile)', 'Credit (net)', 'Gutschrift (netto)', 'Avoir (net)'],
            'MSP.UI.prorata.vat' => ['IVA {rate}%', 'VAT {rate}%', 'MwSt. {rate}%', 'TVA {rate}%'],
            'MSP.UI.prorata.gross' => ['Totale', 'Total', 'Total', 'Total'],
            'MSP.UI.prorata.nextPeriod' => ['Dal prossimo periodo', 'From the next period', 'Ab dem nächsten Zeitraum', 'À partir de la prochaine période'],
            'MSP.UI.billing.hint' => ['Righe di canone e conguagli in attesa di fatturazione, raggruppate per cliente.', 'Recurring fees and adjustments waiting to be invoiced, grouped by customer.', 'Wiederkehrende Gebühren und Anpassungen zur Fakturierung, nach Kunde gruppiert.', 'Redevances et ajustements en attente de facturation, regroupés par client.'],
            'MSP.UI.billing.generate' => ['Genera i canoni ricorrenti', 'Generate recurring fees', 'Wiederkehrende Gebühren erzeugen', 'Générer les redevances récurrentes'],
            'MSP.UI.billing.generated' => ['Righe di canone generate: {count}.', 'Recurring lines generated: {count}.', 'Erzeugte Positionen: {count}.', 'Lignes de redevance générées : {count}.'],
            'MSP.UI.billing.createInvoice' => ['Crea bozza di fattura', 'Create draft invoice', 'Rechnungsentwurf erstellen', 'Créer un brouillon de facture'],
            'MSP.UI.billing.invoiceCreated' => ['Bozza di fattura creata.', 'Draft invoice created.', 'Rechnungsentwurf erstellt.', 'Brouillon de facture créé.'],
            'MSP.UI.billing.line' => ['Riga', 'Line', 'Position', 'Ligne'],
            'MSP.UI.billing.net' => ['Imponibile', 'Net amount', 'Nettobetrag', 'Montant net'],
            'MSP.UI.billing.total' => ['Totale imponibile', 'Net total', 'Nettototal', 'Total net'],
            'MSP.UI.billing.empty' => ['Nessuna riga in attesa di fatturazione.', 'No line waiting to be invoiced.', 'Keine Position wartet auf Fakturierung.', 'Aucune ligne en attente de facturation.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reconciliation(): array
    {
        return [
            'MSP.UI.reconciliation.subtitle' => ['Confronta le fatture del distributore con quanto fatturato ai clienti per trovare postazioni non fatturate e margini persi.', 'Compare the distributor invoices with what is billed to customers to find unbilled seats and leaked margin.', 'Vergleichen Sie die Distributor-Rechnungen mit den Kundenrechnungen, um nicht fakturierte Plätze und entgangene Margen zu finden.', 'Comparez les factures du distributeur avec ce qui est facturé aux clients pour trouver les postes non facturés et les marges perdues.'],
            'MSP.UI.reconciliation.tabInvoices' => ['Fatture del distributore', 'Distributor invoices', 'Distributor-Rechnungen', 'Factures du distributeur'],
            'MSP.UI.reconciliation.tabFindings' => ['Esiti della riconciliazione', 'Reconciliation findings', 'Abgleichsergebnisse', 'Résultats du rapprochement'],
            'MSP.UI.reconciliation.newInvoice' => ['Registra una fattura del distributore', 'Enter a distributor invoice', 'Distributor-Rechnung erfassen', 'Saisir une facture du distributeur'],
            'MSP.UI.reconciliation.distributor' => ['Distributore', 'Distributor', 'Distributor', 'Distributeur'],
            'MSP.UI.reconciliation.invoiceNumber' => ['Numero fattura', 'Invoice number', 'Rechnungsnummer', 'Numéro de facture'],
            'MSP.UI.reconciliation.lines' => ['Righe della fattura', 'Invoice lines', 'Rechnungspositionen', 'Lignes de la facture'],
            'MSP.UI.reconciliation.customerRef' => ['Riferimento cliente', 'Customer reference', 'Kundenreferenz', 'Référence client'],
            'MSP.UI.reconciliation.addLine' => ['Aggiungi riga', 'Add a line', 'Position hinzufügen', 'Ajouter une ligne'],
            'MSP.UI.reconciliation.total' => ['Totale costi: {amount}', 'Total cost: {amount}', 'Gesamtkosten: {amount}', 'Coût total : {amount}'],
            'MSP.UI.reconciliation.csvPaste' => ['Incolla righe da un foglio di calcolo', 'Paste rows from a spreadsheet', 'Zeilen aus einer Tabelle einfügen', 'Coller des lignes depuis un tableur'],
            'MSP.UI.reconciliation.csvHint' => ['SKU;riferimento cliente;quantità;costo unitario;descrizione (una riga per voce)', 'SKU;customer reference;quantity;unit cost;description (one row per line)', 'SKU;Kundenreferenz;Menge;Stückkosten;Beschreibung (eine Zeile pro Position)', 'SKU;référence client;quantité;coût unitaire;description (une ligne par poste)'],
            'MSP.UI.reconciliation.importCsv' => ['Importa le righe', 'Import the rows', 'Zeilen importieren', 'Importer les lignes'],
            'MSP.UI.reconciliation.csvEmpty' => ['Nessuna riga valida trovata nel testo incollato.', 'No valid row found in the pasted text.', 'Im eingefügten Text wurde keine gültige Zeile gefunden.', 'Aucune ligne valide trouvée dans le texte collé.'],
            'MSP.UI.reconciliation.csvImported' => ['Righe importate: {count}.', 'Rows imported: {count}.', 'Importierte Zeilen: {count}.', 'Lignes importées : {count}.'],
            'MSP.UI.reconciliation.saveInvoice' => ['Salva la fattura', 'Save the invoice', 'Rechnung speichern', 'Enregistrer la facture'],
            'MSP.UI.reconciliation.invoiceSaved' => ['Fattura del distributore salvata.', 'Distributor invoice saved.', 'Distributor-Rechnung gespeichert.', 'Facture du distributeur enregistrée.'],
            'MSP.UI.reconciliation.invoices' => ['Fatture registrate', 'Recorded invoices', 'Erfasste Rechnungen', 'Factures enregistrées'],
            'MSP.UI.reconciliation.invoicesEmpty' => ['Nessuna fattura del distributore registrata.', 'No distributor invoice recorded.', 'Keine Distributor-Rechnung erfasst.', 'Aucune facture du distributeur enregistrée.'],
            'MSP.UI.reconciliation.cost' => ['Costo', 'Cost', 'Kosten', 'Coût'],
            'MSP.UI.reconciliation.revenue' => ['Ricavo', 'Revenue', 'Ertrag', 'Revenu'],
            'MSP.UI.reconciliation.mapLines' => ['Associa i clienti', 'Map customers', 'Kunden zuordnen', 'Associer les clients'],
            'MSP.UI.reconciliation.mapTitle' => ['Righe della fattura {number}: associa ogni riga a un cliente', 'Lines of invoice {number}: map each line to a customer', 'Positionen der Rechnung {number}: jede Position einem Kunden zuordnen', 'Lignes de la facture {number} : associez chaque ligne à un client'],
            'MSP.UI.reconciliation.lineMapped' => ['Riga associata al cliente.', 'Line mapped to the customer.', 'Position dem Kunden zugeordnet.', 'Ligne associée au client.'],
            'MSP.UI.reconciliation.run' => ['Riconciliazione', 'Reconciliation', 'Abgleich', 'Rapprochement'],
            'MSP.UI.reconciliation.runDone' => ['Riconciliazione eseguita.', 'Reconciliation completed.', 'Abgleich durchgeführt.', 'Rapprochement effectué.'],
            'MSP.UI.reconciliation.minMargin' => ['Margine minimo (%)', 'Minimum margin (%)', 'Mindestmarge (%)', 'Marge minimale (%)'],
            'MSP.UI.reconciliation.deleteTitle' => ['Eliminare la fattura del distributore?', 'Delete the distributor invoice?', 'Distributor-Rechnung löschen?', 'Supprimer la facture du distributeur ?'],
            'MSP.UI.reconciliation.deleteContent' => ['La fattura {number} e le sue righe saranno eliminate.', 'Invoice {number} and its lines will be deleted.', 'Die Rechnung {number} und ihre Positionen werden gelöscht.', 'La facture {number} et ses lignes seront supprimées.'],
            'MSP.UI.reconciliation.invoiceDeleted' => ['Fattura del distributore eliminata.', 'Distributor invoice deleted.', 'Distributor-Rechnung gelöscht.', 'Facture du distributeur supprimée.'],
            'MSP.UI.reconciliation.noRun' => ['Esegui una riconciliazione da una fattura del distributore per vedere gli esiti.', 'Run a reconciliation from a distributor invoice to see the findings.', 'Führen Sie einen Abgleich einer Distributor-Rechnung durch, um die Ergebnisse zu sehen.', 'Lancez un rapprochement depuis une facture du distributeur pour voir les résultats.'],
            'MSP.UI.reconciliation.leakage' => ['Perdita totale', 'Total leakage', 'Gesamtverlust', 'Fuite totale'],
            'MSP.UI.reconciliation.flag' => ['Esito', 'Finding', 'Ergebnis', 'Résultat'],
            'MSP.UI.reconciliation.distributorQty' => ['Quantità del distributore', 'Distributor quantity', 'Menge des Distributors', 'Quantité du distributeur'],
            'MSP.UI.reconciliation.billedQty' => ['Quantità fatturata', 'Billed quantity', 'Fakturierte Menge', 'Quantité facturée'],
            'MSP.UI.reconciliation.margin' => ['Margine', 'Margin', 'Marge', 'Marge'],
            'MSP.UI.reconciliation.leak' => ['Perdita', 'Leakage', 'Verlust', 'Fuite'],
            'MSP.UI.reconciliation.findingsEmpty' => ['Nessun esito per questa riconciliazione.', 'No finding for this reconciliation.', 'Keine Ergebnisse für diesen Abgleich.', 'Aucun résultat pour ce rapprochement.'],
            'MSP.UI.reconciliation.fixed' => ['Correzione applicata.', 'Fix applied.', 'Korrektur angewendet.', 'Correction appliquée.'],
            'MSP.UI.reconciliation.fix.add_seats' => ['Aggiungi le postazioni', 'Add the seats', 'Plätze hinzufügen', 'Ajouter les postes'],
            'MSP.UI.reconciliation.fix.create_subscription' => ['Crea l’abbonamento', 'Create the subscription', 'Abonnement erstellen', 'Créer l’abonnement'],
            'MSP.UI.reconciliation.fix.dismiss' => ['Ignora', 'Dismiss', 'Ignorieren', 'Ignorer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function assets(): array
    {
        return [
            'MSP.UI.asset.subtitle' => ['Inventario CMDB degli apparati e dei servizi gestiti per i clienti, con garanzie e manutenzioni.', 'CMDB inventory of the devices and services managed for customers, with warranties and maintenance.', 'CMDB-Inventar der für Kunden verwalteten Geräte und Dienste, mit Garantien und Wartungen.', 'Inventaire CMDB des équipements et services gérés pour les clients, avec garanties et maintenances.'],
            'MSP.UI.asset.new' => ['Nuovo asset', 'New asset', 'Neues Asset', 'Nouvel actif'],
            'MSP.UI.asset.edit' => ['Modifica asset', 'Edit asset', 'Asset bearbeiten', 'Modifier l’actif'],
            'MSP.UI.asset.saved' => ['Asset salvato.', 'Asset saved.', 'Asset gespeichert.', 'Actif enregistré.'],
            'MSP.UI.asset.deleted' => ['Asset eliminato.', 'Asset deleted.', 'Asset gelöscht.', 'Actif supprimé.'],
            'MSP.UI.asset.deleteTitle' => ['Eliminare l’asset?', 'Delete the asset?', 'Asset löschen?', 'Supprimer l’actif ?'],
            'MSP.UI.asset.deleteContent' => ['L’asset «{name}» sarà eliminato.', 'The asset “{name}” will be deleted.', 'Das Asset «{name}» wird gelöscht.', 'L’actif « {name} » sera supprimé.'],
            'MSP.UI.asset.empty' => ['Nessun asset trovato con questi filtri.', 'No asset found with these filters.', 'Mit diesen Filtern wurde kein Asset gefunden.', 'Aucun actif trouvé avec ces filtres.'],
            'MSP.UI.asset.details' => ['Dettaglio dell’asset', 'Asset details', 'Asset-Details', 'Détail de l’actif'],
            'MSP.UI.asset.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'MSP.UI.asset.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'MSP.UI.asset.tag' => ['Etichetta asset', 'Asset tag', 'Asset-Tag', 'Étiquette de l’actif'],
            'MSP.UI.asset.tagAuto' => ['Assegnata automaticamente', 'Assigned automatically', 'Wird automatisch vergeben', 'Attribuée automatiquement'],
            'MSP.UI.asset.type' => ['Tipo di asset', 'Asset type', 'Asset-Typ', 'Type d’actif'],
            'MSP.UI.asset.criticality' => ['Criticità', 'Criticality', 'Kritikalität', 'Criticité'],
            'MSP.UI.asset.manufacturer' => ['Produttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'MSP.UI.asset.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'MSP.UI.asset.serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'MSP.UI.asset.hostname' => ['Nome host', 'Hostname', 'Hostname', 'Nom d’hôte'],
            'MSP.UI.asset.ip' => ['Indirizzo IP', 'IP address', 'IP-Adresse', 'Adresse IP'],
            'MSP.UI.asset.location' => ['Ubicazione', 'Location', 'Standort', 'Emplacement'],
            'MSP.UI.asset.purchasedOn' => ['Data di acquisto', 'Purchase date', 'Kaufdatum', 'Date d’achat'],
            'MSP.UI.asset.warranty' => ['Garanzia', 'Warranty', 'Garantie', 'Garantie'],
            'MSP.UI.asset.warrantyExpires' => ['Scadenza della garanzia', 'Warranty expiry', 'Ablauf der Garantie', 'Fin de la garantie'],
            'MSP.UI.asset.maintenance' => ['Manutenzione', 'Maintenance', 'Wartung', 'Maintenance'],
            'MSP.UI.asset.maintenanceExpires' => ['Scadenza della manutenzione', 'Maintenance expiry', 'Ablauf der Wartung', 'Fin de la maintenance'],
            'MSP.UI.asset.daysLeft' => ['{days} giorni', '{days} days', '{days} Tage', '{days} jours'],
            'MSP.UI.asset.attributes' => ['Attributi personalizzati', 'Custom attributes', 'Benutzerdefinierte Attribute', 'Attributs personnalisés'],
            'MSP.UI.asset.attributeKey' => ['Nome dell’attributo', 'Attribute name', 'Name des Attributs', 'Nom de l’attribut'],
            'MSP.UI.asset.attributeValue' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'MSP.UI.asset.addAttribute' => ['Aggiungi attributo', 'Add attribute', 'Attribut hinzufügen', 'Ajouter un attribut'],
            'MSP.UI.asset.noAttributes' => ['Nessun attributo personalizzato.', 'No custom attribute.', 'Kein benutzerdefiniertes Attribut.', 'Aucun attribut personnalisé.'],
            'MSP.UI.asset.lifecycle' => ['Ciclo di vita', 'Lifecycle', 'Lebenszyklus', 'Cycle de vie'],
            'MSP.UI.asset.moveTo' => ['Porta a: {status}', 'Move to: {status}', 'Wechseln zu: {status}', 'Passer à : {status}'],
            'MSP.UI.asset.transitioned' => ['Stato dell’asset aggiornato.', 'Asset status updated.', 'Asset-Status aktualisiert.', 'Statut de l’actif mis à jour.'],
            'MSP.UI.asset.linkedTickets' => ['Ticket collegati', 'Linked tickets', 'Verknüpfte Tickets', 'Tickets liés'],
            'MSP.UI.asset.noTickets' => ['Nessun ticket collegato.', 'No linked ticket.', 'Kein verknüpftes Ticket.', 'Aucun ticket lié.'],
            'MSP.UI.asset.linkTicket' => ['Collega un ticket', 'Link a ticket', 'Ticket verknüpfen', 'Lier un ticket'],
            'MSP.UI.asset.linkedContracts' => ['Contratti di manutenzione collegati', 'Linked maintenance contracts', 'Verknüpfte Wartungsverträge', 'Contrats de maintenance liés'],
            'MSP.UI.asset.noContracts' => ['Nessun contratto collegato.', 'No linked contract.', 'Kein verknüpfter Vertrag.', 'Aucun contrat lié.'],
            'MSP.UI.asset.linkContract' => ['Collega un contratto', 'Link a contract', 'Vertrag verknüpfen', 'Lier un contrat'],
            'MSP.UI.asset.linked' => ['Collegamento creato.', 'Link created.', 'Verknüpfung erstellt.', 'Lien créé.'],
            'MSP.UI.asset.unlinked' => ['Collegamento rimosso.', 'Link removed.', 'Verknüpfung entfernt.', 'Lien supprimé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function releases(): array
    {
        return [
            'MSP.UI.release.subtitle' => ['Note di rilascio dei prodotti software: scrivi la bozza in markdown e pubblicala nell’area clienti.', 'Release notes of the software products: write the draft in markdown and publish it to the customer area.', 'Release Notes der Softwareprodukte: Entwurf in Markdown schreiben und im Kundenbereich veröffentlichen.', 'Notes de version des produits logiciels : rédigez le brouillon en markdown et publiez-le dans l’espace client.'],
            'MSP.UI.release.new' => ['Nuova nota di rilascio', 'New release note', 'Neue Release Note', 'Nouvelle note de version'],
            'MSP.UI.release.edit' => ['Modifica nota di rilascio', 'Edit release note', 'Release Note bearbeiten', 'Modifier la note de version'],
            'MSP.UI.release.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'MSP.UI.release.version' => ['Versione', 'Version', 'Version', 'Version'],
            'MSP.UI.release.title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'MSP.UI.release.summary' => ['Sintesi', 'Summary', 'Zusammenfassung', 'Résumé'],
            'MSP.UI.release.body' => ['Contenuto (markdown)', 'Content (markdown)', 'Inhalt (Markdown)', 'Contenu (markdown)'],
            'MSP.UI.release.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'MSP.UI.release.previewEmpty' => ['Scrivi il contenuto per vederne l’anteprima.', 'Write the content to see its preview.', 'Schreiben Sie den Inhalt, um die Vorschau zu sehen.', 'Rédigez le contenu pour en voir l’aperçu.'],
            'MSP.UI.release.publishedAt' => ['Pubblicata il', 'Published on', 'Veröffentlicht am', 'Publiée le'],
            'MSP.UI.release.publish' => ['Pubblica', 'Publish', 'Veröffentlichen', 'Publier'],
            'MSP.UI.release.publishTitle' => ['Pubblicare la nota di rilascio?', 'Publish the release note?', 'Release Note veröffentlichen?', 'Publier la note de version ?'],
            'MSP.UI.release.publishContent' => ['«{title}» diventerà visibile ai clienti nell’area riservata e non sarà più modificabile.', '“{title}” will become visible to customers in their area and can no longer be edited.', '«{title}» wird für Kunden im Kundenbereich sichtbar und kann nicht mehr bearbeitet werden.', '« {title} » deviendra visible pour les clients dans leur espace et ne pourra plus être modifiée.'],
            'MSP.UI.release.published' => ['Nota di rilascio pubblicata.', 'Release note published.', 'Release Note veröffentlicht.', 'Note de version publiée.'],
            'MSP.UI.release.saved' => ['Nota di rilascio salvata.', 'Release note saved.', 'Release Note gespeichert.', 'Note de version enregistrée.'],
            'MSP.UI.release.deleted' => ['Nota di rilascio eliminata.', 'Release note deleted.', 'Release Note gelöscht.', 'Note de version supprimée.'],
            'MSP.UI.release.deleteTitle' => ['Eliminare la nota di rilascio?', 'Delete the release note?', 'Release Note löschen?', 'Supprimer la note de version ?'],
            'MSP.UI.release.deleteContent' => ['La bozza «{title}» sarà eliminata.', 'The draft “{title}” will be deleted.', 'Der Entwurf «{title}» wird gelöscht.', 'Le brouillon « {title} » sera supprimé.'],
            'MSP.UI.release.empty' => ['Nessuna nota di rilascio.', 'No release note.', 'Keine Release Note.', 'Aucune note de version.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ticketPanel(): array
    {
        return [
            'MSP.UI.ticket.title' => ['Servizi gestiti (MSP)', 'Managed services (MSP)', 'Managed Services (MSP)', 'Services gérés (MSP)'],
            'MSP.UI.ticket.noSla' => ['Nessun SLA attivo su questo ticket.', 'No SLA is running on this ticket.', 'Für dieses Ticket läuft kein SLA.', 'Aucun SLA n’est actif sur ce ticket.'],
            'MSP.UI.ticket.paused' => ['SLA in pausa: in attesa del cliente', 'SLA paused: waiting for the customer', 'SLA pausiert: wartet auf den Kunden', 'SLA en pause : en attente du client'],
            'MSP.UI.ticket.pausedSince' => ['dal {date}', 'since {date}', 'seit {date}', 'depuis le {date}'],
            'MSP.UI.ticket.contract' => ['Contratto Monte Ore', 'Hour pack contract', 'Vertrag mit Stundenpaket', 'Contrat avec forfait d’heures'],
            'MSP.UI.ticket.noContract' => ['Nessun contratto con Monte Ore copre questo ticket.', 'No hour pack contract covers this ticket.', 'Kein Vertrag mit Stundenpaket deckt dieses Ticket ab.', 'Aucun contrat avec forfait d’heures ne couvre ce ticket.'],
            'MSP.UI.ticket.preview' => ['Anteprima della scalatura ore', 'Hours deduction preview', 'Vorschau des Stundenabzugs', 'Aperçu du décompte d’heures'],
            'MSP.UI.ticket.assets' => ['Asset collegati', 'Linked assets', 'Verknüpfte Assets', 'Actifs liés'],
            'MSP.UI.ticket.assetsPlaceholder' => ['Seleziona gli asset interessati', 'Select the affected assets', 'Betroffene Assets auswählen', 'Sélectionnez les actifs concernés'],
            'MSP.UI.ticket.assetsSaved' => ['Asset del ticket aggiornati.', 'Ticket assets updated.', 'Assets des Tickets aktualisiert.', 'Actifs du ticket mis à jour.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function portal(): array
    {
        return [
            'MSP.PORTAL.NAV_HOURS' => ['Monte Ore', 'Hour pack', 'Stundenpaket', 'Forfait d’heures'],
            'MSP.PORTAL.NAV_LICENSES' => ['Licenze', 'Licences', 'Lizenzen', 'Licences'],
            'MSP.PORTAL.NAV_ASSETS' => ['I miei asset', 'My assets', 'Meine Assets', 'Mes actifs'],
            'MSP.PORTAL.NAV_RELEASES' => ['Novità dei prodotti', 'Product updates', 'Produktneuheiten', 'Nouveautés des produits'],
            'MSP.PORTAL.hoursTitle' => ['Il tuo Monte Ore', 'Your hour pack', 'Ihr Stundenpaket', 'Votre forfait d’heures'],
            'MSP.PORTAL.hoursEmpty' => ['Non hai contratti con un pacchetto ore.', 'You have no contract with an hour pack.', 'Sie haben keinen Vertrag mit Stundenpaket.', 'Vous n’avez aucun contrat avec forfait d’heures.'],
            'MSP.PORTAL.hoursSummary' => ['Consumate {consumed} h su {purchased} h', '{consumed} h used of {purchased} h', '{consumed} h von {purchased} h verbraucht', '{consumed} h consommées sur {purchased} h'],
            'MSP.PORTAL.ledgerTitle' => ['Dettaglio dei consumi', 'Consumption detail', 'Verbrauchsdetails', 'Détail des consommations'],
            'MSP.PORTAL.ledgerEmpty' => ['Nessun consumo registrato.', 'No consumption recorded.', 'Kein Verbrauch erfasst.', 'Aucune consommation enregistrée.'],
            'MSP.PORTAL.contract' => ['Contratto', 'Contract', 'Vertrag', 'Contrat'],
            'MSP.PORTAL.workedAt' => ['Data', 'Date', 'Datum', 'Date'],
            'MSP.PORTAL.ticket' => ['Ticket', 'Ticket', 'Ticket', 'Ticket'],
            'MSP.PORTAL.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'MSP.PORTAL.multiplier' => ['Moltiplicatore', 'Multiplier', 'Multiplikator', 'Multiplicateur'],
            'MSP.PORTAL.hours' => ['Ore', 'Hours', 'Stunden', 'Heures'],
            'MSP.PORTAL.balanceAfter' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'MSP.PORTAL.licensesTitle' => ['Le tue licenze cloud', 'Your cloud licences', 'Ihre Cloud-Lizenzen', 'Vos licences cloud'],
            'MSP.PORTAL.licensesEmpty' => ['Non hai abbonamenti cloud attivi.', 'You have no active cloud subscription.', 'Sie haben kein aktives Cloud-Abonnement.', 'Vous n’avez aucun abonnement cloud actif.'],
            'MSP.PORTAL.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'MSP.PORTAL.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'MSP.PORTAL.unitPrice' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'MSP.PORTAL.nextBilling' => ['Fine periodo', 'Period end', 'Ende des Zeitraums', 'Fin de période'],
            'MSP.PORTAL.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'MSP.PORTAL.requestChange' => ['Modifica postazioni', 'Change seats', 'Plätze ändern', 'Modifier les postes'],
            'MSP.PORTAL.changeTitle' => ['Variazione di {product}', 'Change of {product}', 'Änderung von {product}', 'Modification de {product}'],
            'MSP.PORTAL.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'MSP.PORTAL.requestSent' => ['Richiesta inviata: il fornitore la confermerà a breve.', 'Request sent: your provider will confirm it shortly.', 'Anfrage gesendet: Ihr Anbieter bestätigt sie in Kürze.', 'Demande envoyée : votre prestataire la confirmera sous peu.'],
            'MSP.PORTAL.proposalsTitle' => ['Variazioni proposte dal fornitore', 'Changes proposed by your provider', 'Vom Anbieter vorgeschlagene Änderungen', 'Changements proposés par votre prestataire'],
            'MSP.PORTAL.proposalLine' => ['{product}: da {from} a {to} dal {date}', '{product}: from {from} to {to} on {date}', '{product}: von {from} auf {to} ab {date}', '{product} : de {from} à {to} à partir du {date}'],
            'MSP.PORTAL.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'MSP.PORTAL.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'MSP.PORTAL.approved' => ['Variazione approvata.', 'Change approved.', 'Änderung genehmigt.', 'Changement approuvé.'],
            'MSP.PORTAL.rejected' => ['Variazione rifiutata.', 'Change rejected.', 'Änderung abgelehnt.', 'Changement refusé.'],
            'MSP.PORTAL.assetsTitle' => ['I tuoi asset informatici', 'Your IT assets', 'Ihre IT-Assets', 'Vos actifs informatiques'],
            'MSP.PORTAL.assetsEmpty' => ['Nessun asset registrato.', 'No asset registered.', 'Kein Asset erfasst.', 'Aucun actif enregistré.'],
            'MSP.PORTAL.asset' => ['Asset', 'Asset', 'Asset', 'Actif'],
            'MSP.PORTAL.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'MSP.PORTAL.location' => ['Ubicazione', 'Location', 'Standort', 'Emplacement'],
            'MSP.PORTAL.warranty' => ['Garanzia', 'Warranty', 'Garantie', 'Garantie'],
            'MSP.PORTAL.maintenance' => ['Manutenzione', 'Maintenance', 'Wartung', 'Maintenance'],
            'MSP.PORTAL.releasesTitle' => ['Novità dei prodotti', 'Product updates', 'Produktneuheiten', 'Nouveautés des produits'],
            'MSP.PORTAL.releasesEmpty' => ['Nessuna nota di rilascio pubblicata.', 'No release note published.', 'Keine Release Note veröffentlicht.', 'Aucune note de version publiée.'],
            'MSP.PORTAL.download' => ['Scarica (markdown)', 'Download (markdown)', 'Herunterladen (Markdown)', 'Télécharger (markdown)'],
            'MSP.PORTAL.newTicketTitle' => ['Apri una richiesta di assistenza sui tuoi asset', 'Open a support request about your assets', 'Support-Anfrage zu Ihren Assets eröffnen', 'Ouvrir une demande d’assistance sur vos actifs'],
            'MSP.PORTAL.subject' => ['Oggetto', 'Subject', 'Betreff', 'Objet'],
            'MSP.PORTAL.problem' => ['Descrivi il problema', 'Describe the problem', 'Beschreiben Sie das Problem', 'Décrivez le problème'],
            'MSP.PORTAL.priority' => ['Urgenza', 'Urgency', 'Dringlichkeit', 'Urgence'],
            'MSP.PORTAL.affectedAssets' => ['Asset interessati', 'Affected assets', 'Betroffene Assets', 'Actifs concernés'],
            'MSP.PORTAL.send' => ['Invia la richiesta', 'Send the request', 'Anfrage senden', 'Envoyer la demande'],
            'MSP.PORTAL.ticketSent' => ['Richiesta {number} aperta: ti risponderemo al più presto.', 'Request {number} opened: we will answer as soon as possible.', 'Anfrage {number} eröffnet: wir antworten so schnell wie möglich.', 'Demande {number} ouverte : nous vous répondrons au plus vite.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'MSP.V.contract_status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'MSP.V.contract_status.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'MSP.V.contract_status.depleted' => ['Esaurito', 'Depleted', 'Aufgebraucht', 'Épuisé'],
            'MSP.V.contract_status.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'MSP.V.contract_status.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Résilié'],
            'MSP.V.rollover_policy.none' => ['Nessun riporto', 'No rollover', 'Kein Übertrag', 'Aucun report'],
            'MSP.V.rollover_policy.full' => ['Riporto totale', 'Full rollover', 'Voller Übertrag', 'Report total'],
            'MSP.V.rollover_policy.capped' => ['Riporto con tetto massimo', 'Capped rollover', 'Übertrag mit Obergrenze', 'Report plafonné'],
            'MSP.V.time_band.business' => ['Orario lavorativo', 'Business hours', 'Geschäftszeiten', 'Heures ouvrées'],
            'MSP.V.time_band.after_hours' => ['Fuori orario', 'After hours', 'Ausserhalb der Geschäftszeiten', 'Hors heures ouvrées'],
            'MSP.V.time_band.weekend' => ['Fine settimana', 'Weekend', 'Wochenende', 'Week-end'],
            'MSP.V.time_band.holiday' => ['Festivo', 'Holiday', 'Feiertag', 'Jour férié'],
            'MSP.V.multiplier_mode.highest' => ['Il più alto', 'Highest wins', 'Der höchste gilt', 'Le plus élevé'],
            'MSP.V.multiplier_mode.stack' => ['Cumulati', 'Stacked', 'Kumuliert', 'Cumulés'],
            'MSP.V.priority.P1' => ['P1 · Critica', 'P1 · Critical', 'P1 · Kritisch', 'P1 · Critique'],
            'MSP.V.priority.P2' => ['P2 · Alta', 'P2 · High', 'P2 · Hoch', 'P2 · Haute'],
            'MSP.V.priority.P3' => ['P3 · Media', 'P3 · Medium', 'P3 · Mittel', 'P3 · Moyenne'],
            'MSP.V.priority.P4' => ['P4 · Bassa', 'P4 · Low', 'P4 · Tief', 'P4 · Basse'],
            'MSP.V.ledger_kind.ticket_time' => ['Tempo su ticket', 'Ticket time', 'Zeit auf Ticket', 'Temps sur ticket'],
            'MSP.V.ledger_kind.manual_debit' => ['Addebito manuale', 'Manual debit', 'Manuelle Belastung', 'Débit manuel'],
            'MSP.V.ledger_kind.manual_credit' => ['Accredito manuale', 'Manual credit', 'Manuelle Gutschrift', 'Crédit manuel'],
            'MSP.V.ledger_kind.top_up' => ['Ricarica', 'Top-up', 'Aufladung', 'Recharge'],
            'MSP.V.ledger_kind.reversal' => ['Storno', 'Reversal', 'Stornierung', 'Annulation'],
            'MSP.V.ledger_kind.rollover' => ['Riporto', 'Rollover', 'Übertrag', 'Report'],
            'MSP.V.ledger_kind.expiry' => ['Scadenza ore', 'Hours expiry', 'Verfall von Stunden', 'Expiration d’heures'],
            'MSP.V.sla_phase.running' => ['In corso', 'Running', 'Läuft', 'En cours'],
            'MSP.V.sla_phase.paused' => ['In pausa', 'Paused', 'Pausiert', 'En pause'],
            'MSP.V.sla_phase.completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'MSP.V.target_outcome.pending' => ['In attesa', 'Pending', 'Offen', 'En attente'],
            'MSP.V.target_outcome.met' => ['Rispettato', 'Met', 'Eingehalten', 'Respecté'],
            'MSP.V.target_outcome.breached' => ['Violato', 'Breached', 'Verletzt', 'Violé'],
            'MSP.V.penalty_type.none' => ['Nessuna penale', 'No penalty', 'Keine Pönale', 'Aucune pénalité'],
            'MSP.V.penalty_type.percent_of_fee' => ['Percentuale del canone', 'Percent of the fee', 'Prozent der Pauschale', 'Pourcentage du forfait'],
            'MSP.V.penalty_type.fixed' => ['Importo fisso', 'Fixed amount', 'Fixbetrag', 'Montant fixe'],
            'MSP.V.credit_status.computed' => ['Calcolato', 'Computed', 'Berechnet', 'Calculé'],
            'MSP.V.credit_status.applied' => ['Applicato', 'Applied', 'Angewendet', 'Appliqué'],
            'MSP.V.credit_status.waived' => ['Annullato', 'Waived', 'Erlassen', 'Annulé'],
            'MSP.V.cloud_vendor.microsoft_csp' => ['Microsoft CSP', 'Microsoft CSP', 'Microsoft CSP', 'Microsoft CSP'],
            'MSP.V.cloud_vendor.google_workspace' => ['Google Workspace', 'Google Workspace', 'Google Workspace', 'Google Workspace'],
            'MSP.V.cloud_vendor.backup' => ['Backup', 'Backup', 'Backup', 'Sauvegarde'],
            'MSP.V.cloud_vendor.cybersecurity' => ['Cybersicurezza', 'Cybersecurity', 'Cybersicherheit', 'Cybersécurité'],
            'MSP.V.cloud_vendor.other' => ['Altro', 'Other', 'Andere', 'Autre'],
            'MSP.V.license_unit.seat' => ['Postazioni', 'Seats', 'Plätze', 'Postes'],
            'MSP.V.license_unit.gb' => ['GB', 'GB', 'GB', 'Go'],
            'MSP.V.billing_cycle.monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuel'],
            'MSP.V.billing_cycle.quarterly' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestriel'],
            'MSP.V.billing_cycle.annual' => ['Annuale', 'Annual', 'Jährlich', 'Annuel'],
            'MSP.V.cloud_status.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'MSP.V.cloud_status.suspended' => ['Sospeso', 'Suspended', 'Ausgesetzt', 'Suspendu'],
            'MSP.V.cloud_status.cancelled' => ['Annullato', 'Cancelled', 'Gekündigt', 'Résilié'],
            'MSP.V.seat_event_type.initial' => ['Attivazione iniziale', 'Initial activation', 'Erstaktivierung', 'Activation initiale'],
            'MSP.V.seat_event_type.upgrade' => ['Aumento', 'Upgrade', 'Erhöhung', 'Augmentation'],
            'MSP.V.seat_event_type.downgrade' => ['Riduzione', 'Downgrade', 'Reduktion', 'Réduction'],
            'MSP.V.seat_event_status.pending_approval' => ['In attesa di approvazione', 'Pending approval', 'Wartet auf Genehmigung', 'En attente d’approbation'],
            'MSP.V.seat_event_status.applied' => ['Applicata', 'Applied', 'Angewendet', 'Appliqué'],
            'MSP.V.seat_event_status.rejected' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Refusé'],
            'MSP.V.billing_line_kind.seat_recurring' => ['Canone ricorrente', 'Recurring fee', 'Wiederkehrende Gebühr', 'Redevance récurrente'],
            'MSP.V.billing_line_kind.prorata_adjustment' => ['Conguaglio in proporzione', 'Pro-rata adjustment', 'Anteilige Anpassung', 'Ajustement au prorata'],
            'MSP.V.billing_line_kind.sla_credit' => ['Credito SLA', 'SLA credit', 'SLA-Gutschrift', 'Avoir SLA'],
            'MSP.V.billing_line_kind.hours_pack' => ['Pacchetto ore', 'Hour pack', 'Stundenpaket', 'Forfait d’heures'],
            'MSP.V.billing_line_kind.hours_overage' => ['Ore extra', 'Overage hours', 'Zusatzstunden', 'Heures supplémentaires'],
            'MSP.V.billing_line_status.pending' => ['Da fatturare', 'Pending', 'Zu fakturieren', 'À facturer'],
            'MSP.V.billing_line_status.invoiced' => ['Fatturata', 'Invoiced', 'Fakturiert', 'Facturée'],
            'MSP.V.billing_line_status.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'MSP.V.finding_flag.matched' => ['Corrispondente', 'Matched', 'Übereinstimmend', 'Concordant'],
            'MSP.V.finding_flag.unbilled_customer' => ['Cliente non fatturato', 'Unbilled customer', 'Nicht fakturierter Kunde', 'Client non facturé'],
            'MSP.V.finding_flag.unbilled_seats' => ['Postazioni non fatturate', 'Unbilled seats', 'Nicht fakturierte Plätze', 'Postes non facturés'],
            'MSP.V.finding_flag.over_billed' => ['Fatturato in eccesso', 'Over-billed', 'Zu viel fakturiert', 'Surfacturé'],
            'MSP.V.finding_flag.margin_leak' => ['Margine insufficiente', 'Margin leak', 'Margenverlust', 'Fuite de marge'],
            'MSP.V.finding_flag.unmapped' => ['Riga non associata', 'Unmapped line', 'Nicht zugeordnete Position', 'Ligne non associée'],
            'MSP.V.asset_type.server' => ['Server', 'Server', 'Server', 'Serveur'],
            'MSP.V.asset_type.firewall' => ['Firewall', 'Firewall', 'Firewall', 'Pare-feu'],
            'MSP.V.asset_type.nas' => ['NAS', 'NAS', 'NAS', 'NAS'],
            'MSP.V.asset_type.endpoint' => ['Postazione di lavoro', 'Endpoint', 'Arbeitsplatz-Gerät', 'Poste de travail'],
            'MSP.V.asset_type.network_device' => ['Apparato di rete', 'Network device', 'Netzwerkgerät', 'Équipement réseau'],
            'MSP.V.asset_type.cloud_tenant' => ['Tenant cloud', 'Cloud tenant', 'Cloud-Tenant', 'Tenant cloud'],
            'MSP.V.asset_type.software_license' => ['Licenza software', 'Software licence', 'Softwarelizenz', 'Licence logicielle'],
            'MSP.V.asset_type.other' => ['Altro', 'Other', 'Andere', 'Autre'],
            'MSP.V.asset_status.active' => ['In uso', 'Active', 'Aktiv', 'En service'],
            'MSP.V.asset_status.in_repair' => ['In riparazione', 'In repair', 'In Reparatur', 'En réparation'],
            'MSP.V.asset_status.stored' => ['A magazzino', 'In storage', 'Eingelagert', 'En stock'],
            'MSP.V.asset_status.retired' => ['Dismesso', 'Retired', 'Ausgemustert', 'Retiré'],
            'MSP.V.criticality.low' => ['Bassa', 'Low', 'Tief', 'Basse'],
            'MSP.V.criticality.medium' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
            'MSP.V.criticality.high' => ['Alta', 'High', 'Hoch', 'Haute'],
            'MSP.V.criticality.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'MSP.V.warranty_state.none' => ['Nessuna', 'None', 'Keine', 'Aucune'],
            'MSP.V.warranty_state.valid' => ['Valida', 'Valid', 'Gültig', 'Valide'],
            'MSP.V.warranty_state.expiring' => ['In scadenza', 'Expiring', 'Läuft bald ab', 'Bientôt échue'],
            'MSP.V.warranty_state.expired' => ['Scaduta', 'Expired', 'Abgelaufen', 'Échue'],
            'MSP.V.release_note_status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'MSP.V.release_note_status.published' => ['Pubblicata', 'Published', 'Veröffentlicht', 'Publiée'],
            'MSP.V.proposal_status.proposed' => ['Proposta', 'Proposed', 'Vorgeschlagen', 'Proposée'],
            'MSP.V.proposal_status.accepted' => ['Accettata', 'Accepted', 'Akzeptiert', 'Acceptée'],
            'MSP.V.proposal_status.dismissed' => ['Scartata', 'Dismissed', 'Verworfen', 'Écartée'],
            'MSP.V.suggested_action.add_seats' => ['Aggiungi le postazioni', 'Add the seats', 'Plätze hinzufügen', 'Ajouter les postes'],
            'MSP.V.suggested_action.create_subscription' => ['Crea l’abbonamento', 'Create the subscription', 'Abonnement erstellen', 'Créer l’abonnement'],
            'MSP.V.suggested_action.map_customer' => ['Associa il cliente', 'Map the customer', 'Kunden zuordnen', 'Associer le client'],
            'MSP.V.suggested_action.reprice' => ['Rivedi il prezzo', 'Review the price', 'Preis überprüfen', 'Revoir le prix'],
            'MSP.V.suggested_action.review' => ['Da verificare', 'To review', 'Zu prüfen', 'À vérifier'],
            'MSP.V.suggested_action.none' => ['Nessuna azione', 'No action', 'Keine Aktion', 'Aucune action'],
            'MSP.V.ticket_priority.low' => ['Bassa', 'Low', 'Tief', 'Basse'],
            'MSP.V.ticket_priority.medium' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
            'MSP.V.ticket_priority.high' => ['Alta', 'High', 'Hoch', 'Haute'],
            'MSP.V.ticket_priority.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'MSP.V.renewal_trigger.low_balance' => ['saldo basso', 'low balance', 'tiefer Saldo', 'solde bas'],
            'MSP.V.renewal_trigger.manual' => ['manuale', 'manual', 'manuell', 'manuel'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'MSP.ERR.ledger_immutable' => ['Il registro delle ore non si modifica: usa un movimento di storno o di rettifica.', 'The hours ledger cannot be edited: use a reversal or an adjustment entry.', 'Das Stundenjournal kann nicht geändert werden: verwenden Sie eine Storno- oder Korrekturbuchung.', 'Le registre des heures ne se modifie pas : utilisez un mouvement d’annulation ou d’ajustement.'],
            'MSP.ERR.balance_insufficient' => ['Il saldo del Monte Ore non basta per questo movimento.', 'The hour pack balance is not enough for this movement.', 'Das Saldo des Stundenpakets reicht für diese Bewegung nicht aus.', 'Le solde du forfait d’heures ne suffit pas pour ce mouvement.'],
            'MSP.ERR.contract_not_active' => ['Il contratto non è attivo.', 'The contract is not active.', 'Der Vertrag ist nicht aktiv.', 'Le contrat n’est pas actif.'],
            'MSP.ERR.contract_dates_invalid' => ['Le date del contratto non sono valide: la fine deve seguire l’inizio.', 'The contract dates are not valid: the end must follow the start.', 'Die Vertragsdaten sind ungültig: das Ende muss nach dem Beginn liegen.', 'Les dates du contrat ne sont pas valides : la fin doit suivre le début.'],
            'MSP.ERR.contract_not_deletable' => ['Solo un contratto in bozza può essere eliminato.', 'Only a draft contract can be deleted.', 'Nur ein Vertragsentwurf kann gelöscht werden.', 'Seul un contrat en brouillon peut être supprimé.'],
            'MSP.ERR.already_reversed' => ['Il movimento è già stato stornato.', 'The movement has already been reversed.', 'Die Bewegung wurde bereits storniert.', 'Le mouvement a déjà été annulé.'],
            'MSP.ERR.not_reversible' => ['Questo movimento non può essere stornato.', 'This movement cannot be reversed.', 'Diese Bewegung kann nicht storniert werden.', 'Ce mouvement ne peut pas être annulé.'],
            'MSP.ERR.period_invalid' => ['Il periodo indicato non è valido.', 'The period is not valid.', 'Der angegebene Zeitraum ist ungültig.', 'La période indiquée n’est pas valide.'],
            'MSP.ERR.effective_date_outside_period' => ['La data di efficacia è fuori dal periodo di fatturazione corrente.', 'The effective date is outside the current billing period.', 'Das Wirksamkeitsdatum liegt ausserhalb des laufenden Fakturierungszeitraums.', 'La date d’effet est en dehors de la période de facturation en cours.'],
            'MSP.ERR.quantity_invalid' => ['La quantità indicata non è valida.', 'The quantity is not valid.', 'Die angegebene Menge ist ungültig.', 'La quantité indiquée n’est pas valide.'],
            'MSP.ERR.quantity_unchanged' => ['La nuova quantità è uguale a quella attuale.', 'The new quantity equals the current one.', 'Die neue Menge entspricht der aktuellen.', 'La nouvelle quantité est identique à l’actuelle.'],
            'MSP.ERR.subscription_not_active' => ['L’abbonamento non è attivo.', 'The subscription is not active.', 'Das Abonnement ist nicht aktiv.', 'L’abonnement n’est pas actif.'],
            'MSP.ERR.seat_event_not_pending' => ['La richiesta non è più in attesa di approvazione.', 'The request is no longer waiting for approval.', 'Die Anfrage wartet nicht mehr auf Genehmigung.', 'La demande n’est plus en attente d’approbation.'],
            'MSP.ERR.asset_transition_invalid' => ['Questo cambio di stato dell’asset non è consentito.', 'This asset status change is not allowed.', 'Dieser Statuswechsel des Assets ist nicht erlaubt.', 'Ce changement de statut de l’actif n’est pas autorisé.'],
            'MSP.ERR.matrix_tiers_incomplete' => ['La matrice SLA deve definire le quattro priorità P1, P2, P3 e P4.', 'The SLA matrix must define the four priorities P1, P2, P3 and P4.', 'Die SLA-Matrix muss die vier Prioritäten P1, P2, P3 und P4 definieren.', 'La matrice SLA doit définir les quatre priorités P1, P2, P3 et P4.'],
            'MSP.ERR.matrix_in_use' => ['La matrice SLA è in uso da contratti o ticket e non può essere eliminata.', 'The SLA matrix is used by contracts or tickets and cannot be deleted.', 'Die SLA-Matrix wird von Verträgen oder Tickets verwendet und kann nicht gelöscht werden.', 'La matrice SLA est utilisée par des contrats ou des tickets et ne peut pas être supprimée.'],
            'MSP.ERR.line_already_invoiced' => ['Una delle righe è già stata fatturata.', 'One of the lines has already been invoiced.', 'Eine der Positionen wurde bereits fakturiert.', 'L’une des lignes a déjà été facturée.'],
            'MSP.ERR.no_pending_lines' => ['Non ci sono righe in attesa di fatturazione.', 'There are no lines waiting to be invoiced.', 'Es warten keine Positionen auf Fakturierung.', 'Il n’y a aucune ligne en attente de facturation.'],
            'MSP.ERR.renewal_not_configured' => ['Il rinnovo non è configurato nel contratto.', 'Renewal is not configured in the contract.', 'Die Verlängerung ist im Vertrag nicht konfiguriert.', 'Le renouvellement n’est pas configuré dans le contrat.'],
            'MSP.ERR.distributor_invoice_duplicate' => ['Questa fattura del distributore è già stata registrata.', 'This distributor invoice has already been recorded.', 'Diese Distributor-Rechnung wurde bereits erfasst.', 'Cette facture du distributeur a déjà été enregistrée.'],
            'MSP.ERR.finding_not_actionable' => ['Per questo esito non è possibile applicare la correzione richiesta.', 'The requested fix cannot be applied to this finding.', 'Die gewünschte Korrektur kann auf dieses Ergebnis nicht angewendet werden.', 'La correction demandée ne peut pas être appliquée à ce résultat.'],
            'MSP.ERR.customer_required' => ['Seleziona un cliente.', 'Select a customer.', 'Wählen Sie einen Kunden.', 'Sélectionnez un client.'],
            'MSP.ERR.ticket_not_found' => ['Ticket non trovato.', 'Ticket not found.', 'Ticket nicht gefunden.', 'Ticket introuvable.'],
            'MSP.ERR.sla_not_started' => ['Per questo ticket l’SLA non è ancora partito.', 'The SLA has not started for this ticket yet.', 'Für dieses Ticket wurde das SLA noch nicht gestartet.', 'Le SLA n’a pas encore démarré pour ce ticket.'],
            'MSP.ERR.release_note_not_draft' => ['Solo una nota di rilascio in bozza può essere modificata o pubblicata.', 'Only a draft release note can be edited or published.', 'Nur eine Release Note im Entwurf kann bearbeitet oder veröffentlicht werden.', 'Seule une note de version en brouillon peut être modifiée ou publiée.'],
            'MSP.ERR.forbidden_resource' => ['Non hai accesso a questa risorsa.', 'You do not have access to this resource.', 'Sie haben keinen Zugriff auf diese Ressource.', 'Vous n’avez pas accès à cette ressource.'],
            'MSP.ERR.contract_not_found' => ['Contratto non trovato.', 'Contract not found.', 'Vertrag nicht gefunden.', 'Contrat introuvable.'],
            'MSP.ERR.contract_not_renewable' => ['Questo contratto non può essere rinnovato.', 'This contract cannot be renewed.', 'Dieser Vertrag kann nicht verlängert werden.', 'Ce contrat ne peut pas être renouvelé.'],
            'MSP.ERR.invoice_total_not_positive' => ['Il totale delle righe non è positivo: la fattura non può essere creata.', 'The total of the lines is not positive: the invoice cannot be created.', 'Das Total der Positionen ist nicht positiv: die Rechnung kann nicht erstellt werden.', 'Le total des lignes n’est pas positif : la facture ne peut pas être créée.'],
            'MSP.ERR.asset_link_invalid' => ['Il collegamento richiesto non è valido per questo asset.', 'The requested link is not valid for this asset.', 'Die gewünschte Verknüpfung ist für dieses Asset nicht gültig.', 'Le lien demandé n’est pas valide pour cet actif.'],
            'MSP.ERR.asset_not_found' => ['Asset non trovato.', 'Asset not found.', 'Asset nicht gefunden.', 'Actif introuvable.'],
            'MSP.ERR.matrix_not_found' => ['Matrice SLA non trovata.', 'SLA matrix not found.', 'SLA-Matrix nicht gefunden.', 'Matrice SLA introuvable.'],
            'MSP.ERR.subscription_not_found' => ['Abbonamento non trovato.', 'Subscription not found.', 'Abonnement nicht gefunden.', 'Abonnement introuvable.'],
            'MSP.ERR.distributor_invoice_not_found' => ['Fattura del distributore non trovata.', 'Distributor invoice not found.', 'Distributor-Rechnung nicht gefunden.', 'Facture du distributeur introuvable.'],
            'MSP.ERR.reconciliation_run_not_found' => ['Riconciliazione non trovata.', 'Reconciliation not found.', 'Abgleich nicht gefunden.', 'Rapprochement introuvable.'],
            'MSP.ERR.release_note_not_found' => ['Nota di rilascio non trovata.', 'Release note not found.', 'Release Note nicht gefunden.', 'Note de version introuvable.'],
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
