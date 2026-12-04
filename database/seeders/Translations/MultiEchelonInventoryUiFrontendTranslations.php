<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the multi-echelon inventory optimization workspace (Mod 235): the ABC/XYZ matrix, the dynamic safety stock / reorder point /
 * EOQ parameters with the seasonality and lead time breakdown, the branch balancing workbench (transfer versus buy), the working capital,
 * inventory turnover and SLOB analytics with the what-if service level simulator, and the policy configuration drawer.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (ABC, XYZ, SLOB, EOQ, ROP, ITR, DSI, CV, COGS) stay untranslated. Placeholders are written {name}.
 * The enumeration labels are the MEIO.V.* keys; the texts of the API (errors) come from the lang/inventory_optimization.php files.
 */
final class MultiEchelonInventoryUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::values(),
            self::quadrants(),
            self::general(),
            self::matrix(),
            self::parameters(),
            self::balancing(),
            self::capital(),
            self::policy(),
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
            'NAV.WMS_INVENTORY_OPTIMIZATION' => ['Ottimizzazione scorte', 'Inventory optimization', 'Bestandsoptimierung', 'Optimisation des stocks'],
            'PAGE_TITLE.WMS_INVENTORY_OPTIMIZATION' => ['Ottimizzazione scorte multi-echelon', 'Multi-echelon inventory optimization', 'Mehrstufige Bestandsoptimierung', 'Optimisation des stocks multi-échelons'],
        ];
    }

    /**
     * Labels of the enumeration values (MEIO.V.<value>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        $values = [
            'MEIO.V.abc_A' => ['Classe A · alto valore', 'Class A · high value', 'Klasse A · hoher Wert', 'Classe A · valeur élevée'],
            'MEIO.V.abc_B' => ['Classe B · valore medio', 'Class B · medium value', 'Klasse B · mittlerer Wert', 'Classe B · valeur moyenne'],
            'MEIO.V.abc_C' => ['Classe C · basso valore', 'Class C · low value', 'Klasse C · niedriger Wert', 'Classe C · faible valeur'],
            'MEIO.V.xyz_X' => ['X · domanda regolare', 'X · regular demand', 'X · regelmässiger Bedarf', 'X · demande régulière'],
            'MEIO.V.xyz_Y' => ['Y · domanda stagionale', 'Y · seasonal demand', 'Y · saisonaler Bedarf', 'Y · demande saisonnière'],
            'MEIO.V.xyz_Z' => ['Z · domanda erratica', 'Z · erratic demand', 'Z · sporadischer Bedarf', 'Z · demande erratique'],
            'MEIO.V.action_OK' => ['Scorta adeguata', 'Stock adequate', 'Bestand ausreichend', 'Stock suffisant'],
            'MEIO.V.action_INTERNAL_TRANSFER' => ['Trasferimento interno', 'Internal transfer', 'Interne Umlagerung', 'Transfert interne'],
            'MEIO.V.action_EXTERNAL_PO' => ['Ordine al fornitore', 'Supplier purchase order', 'Lieferantenbestellung', 'Commande fournisseur'],
            'MEIO.V.reorder_below_rop' => ['Sotto ROP', 'Below ROP', 'Unter ROP', 'Sous le ROP'],
            'MEIO.V.reorder_ok' => ['OK', 'OK', 'OK', 'OK'],
            'MEIO.V.status_PENDING' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'MEIO.V.status_APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'MEIO.V.status_REJECTED' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'MEIO.V.status_EXECUTED' => ['Eseguito', 'Executed', 'Ausgeführt', 'Exécuté'],
            'MEIO.V.criterion_revenue' => ['Fatturato', 'Revenue', 'Umsatz', 'Chiffre d’affaires'],
            'MEIO.V.criterion_contribution_margin' => ['Margine di contribuzione', 'Contribution margin', 'Deckungsbeitrag', 'Marge de contribution'],
            'MEIO.V.criterion_pick_frequency' => ['Frequenza di prelievo', 'Pick frequency', 'Entnahmehäufigkeit', 'Fréquence de prélèvement'],
            'MEIO.V.lt_history' => ['Storico ordini e ricevimenti', 'Purchase order and receipt history', 'Bestell- und Wareneingangshistorie', 'Historique des commandes et réceptions'],
            'MEIO.V.lt_catalog' => ['Catalogo fornitore', 'Supplier catalog', 'Lieferantenkatalog', 'Catalogue fournisseur'],
            'MEIO.V.lt_policy' => ['Valore predefinito del policy', 'Policy default', 'Standardwert der Richtlinie', 'Valeur par défaut de la politique'],
            'MEIO.V.slob_90' => ['Nessun movimento da 90+ giorni', 'No movement for 90+ days', 'Keine Bewegung seit 90+ Tagen', 'Aucun mouvement depuis 90+ jours'],
            'MEIO.V.slob_180' => ['Nessun movimento da 180+ giorni', 'No movement for 180+ days', 'Keine Bewegung seit 180+ Tagen', 'Aucun mouvement depuis 180+ jours'],
            'MEIO.V.slob_365' => ['Nessun movimento da 365+ giorni', 'No movement for 365+ days', 'Keine Bewegung seit 365+ Tagen', 'Aucun mouvement depuis 365+ jours'],
        ];

        $months = [
            1 => ['Gennaio', 'January', 'Januar', 'Janvier'],
            2 => ['Febbraio', 'February', 'Februar', 'Février'],
            3 => ['Marzo', 'March', 'März', 'Mars'],
            4 => ['Aprile', 'April', 'April', 'Avril'],
            5 => ['Maggio', 'May', 'Mai', 'Mai'],
            6 => ['Giugno', 'June', 'Juni', 'Juin'],
            7 => ['Luglio', 'July', 'Juli', 'Juillet'],
            8 => ['Agosto', 'August', 'August', 'Août'],
            9 => ['Settembre', 'September', 'September', 'Septembre'],
            10 => ['Ottobre', 'October', 'Oktober', 'Octobre'],
            11 => ['Novembre', 'November', 'November', 'Novembre'],
            12 => ['Dicembre', 'December', 'Dezember', 'Décembre'],
        ];

        foreach ($months as $number => $tuple) {
            $values['MEIO.V.month_'.$number] = $tuple;
        }

        return $values;
    }

    /**
     * Name and description of each of the nine ABC x XYZ quadrants (MEIO.V.<quadrant> and MEIO.V.<quadrant>_desc).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function quadrants(): array
    {
        return [
            'MEIO.V.AX' => ['AX · Pilastri', 'AX · Pillars', 'AX · Säulen', 'AX · Piliers'],
            'MEIO.V.AX_desc' => ['Alto valore, domanda regolare: livello di servizio massimo e scorta di sicurezza ridotta.', 'High value, regular demand: top service level with a lean safety stock.', 'Hoher Wert, regelmässiger Bedarf: höchster Servicegrad bei schlankem Sicherheitsbestand.', 'Valeur élevée, demande régulière : service maximal avec un stock de sécurité réduit.'],
            'MEIO.V.AY' => ['AY · Stagionali di pregio', 'AY · Seasonal premium', 'AY · Saisonale Premiumartikel', 'AY · Premium saisonniers'],
            'MEIO.V.AY_desc' => ['Alto valore, domanda stagionale: scorta guidata dall’indice stagionale.', 'High value, seasonal demand: stock driven by the seasonality index.', 'Hoher Wert, saisonaler Bedarf: Bestand nach Saisonindex.', 'Valeur élevée, demande saisonnière : stock piloté par l’indice saisonnier.'],
            'MEIO.V.AZ' => ['AZ · Critici irregolari', 'AZ · Critical erratic', 'AZ · Kritisch sporadisch', 'AZ · Critiques erratiques'],
            'MEIO.V.AZ_desc' => ['Alto valore, domanda erratica: richiede attenzione manuale e previsione di Croston.', 'High value, erratic demand: needs manual attention and Croston forecasting.', 'Hoher Wert, sporadischer Bedarf: manuelle Prüfung und Croston-Prognose erforderlich.', 'Valeur élevée, demande erratique : attention manuelle et prévision de Croston requises.'],
            'MEIO.V.BX' => ['BX · Standard stabili', 'BX · Stable standard', 'BX · Stabile Standardartikel', 'BX · Standards stables'],
            'MEIO.V.BX_desc' => ['Valore medio, domanda regolare: riordino automatico.', 'Medium value, regular demand: automatic replenishment.', 'Mittlerer Wert, regelmässiger Bedarf: automatische Nachbestellung.', 'Valeur moyenne, demande régulière : réapprovisionnement automatique.'],
            'MEIO.V.BY' => ['BY · Standard stagionali', 'BY · Seasonal standard', 'BY · Saisonale Standardartikel', 'BY · Standards saisonniers'],
            'MEIO.V.BY_desc' => ['Valore medio, domanda stagionale: riordino con correzione stagionale.', 'Medium value, seasonal demand: replenishment with seasonal correction.', 'Mittlerer Wert, saisonaler Bedarf: Nachbestellung mit Saisonkorrektur.', 'Valeur moyenne, demande saisonnière : réapprovisionnement avec correction saisonnière.'],
            'MEIO.V.BZ' => ['BZ · Standard irregolari', 'BZ · Erratic standard', 'BZ · Sporadische Standardartikel', 'BZ · Standards erratiques'],
            'MEIO.V.BZ_desc' => ['Valore medio, domanda erratica: scorta prudente, ordini a fabbisogno.', 'Medium value, erratic demand: prudent stock, orders on demand.', 'Mittlerer Wert, sporadischer Bedarf: vorsichtiger Bestand, Bestellung nach Bedarf.', 'Valeur moyenne, demande erratique : stock prudent, commandes à la demande.'],
            'MEIO.V.CX' => ['CX · Coda lunga stabile', 'CX · Stable long tail', 'CX · Stabiler Long Tail', 'CX · Longue traîne stable'],
            'MEIO.V.CX_desc' => ['Basso valore, domanda regolare: automatizzare e ridurre l’impegno gestionale.', 'Low value, regular demand: automate and minimise handling effort.', 'Niedriger Wert, regelmässiger Bedarf: automatisieren und Aufwand minimieren.', 'Faible valeur, demande régulière : automatiser et réduire l’effort de gestion.'],
            'MEIO.V.CY' => ['CY · Coda lunga stagionale', 'CY · Seasonal long tail', 'CY · Saisonaler Long Tail', 'CY · Longue traîne saisonnière'],
            'MEIO.V.CY_desc' => ['Basso valore, domanda stagionale: scorta contenuta fuori stagione.', 'Low value, seasonal demand: keep stock low off-season.', 'Niedriger Wert, saisonaler Bedarf: ausserhalb der Saison wenig Bestand.', 'Faible valeur, demande saisonnière : stock réduit hors saison.'],
            'MEIO.V.CZ' => ['CZ · Candidati a rimozione', 'CZ · Phase-out candidates', 'CZ · Auslaufkandidaten', 'CZ · Candidats au retrait'],
            'MEIO.V.CZ_desc' => ['Basso valore, domanda erratica: ordinare solo su richiesta, valutare l’eliminazione.', 'Low value, erratic demand: order only on request, consider delisting.', 'Niedriger Wert, sporadischer Bedarf: nur auf Anfrage bestellen, Auslistung prüfen.', 'Faible valeur, demande erratique : commander sur demande, envisager le retrait.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'MEIO.UI.common.title' => ['Ottimizzazione scorte multi-echelon', 'Multi-echelon inventory optimization', 'Mehrstufige Bestandsoptimierung', 'Optimisation des stocks multi-échelons'],
            'MEIO.UI.common.subtitle' => ['Matrice ABC/XYZ, scorta di sicurezza dinamica stagionale e bilanciamento tra filiali (trasferire o acquistare).', 'ABC/XYZ matrix, seasonal dynamic safety stock and balancing between branches (transfer or buy).', 'ABC/XYZ-Matrix, saisonaler dynamischer Sicherheitsbestand und Ausgleich zwischen Filialen (umlagern oder kaufen).', 'Matrice ABC/XYZ, stock de sécurité dynamique saisonnier et équilibrage entre succursales (transférer ou acheter).'],
            'MEIO.UI.common.warehouse' => ['Magazzino / filiale', 'Warehouse / branch', 'Lager / Filiale', 'Entrepôt / succursale'],
            'MEIO.UI.common.allWarehouses' => ['Tutti i magazzini', 'All warehouses', 'Alle Lager', 'Tous les entrepôts'],
            'MEIO.UI.common.search' => ['Cerca per codice o nome', 'Search by code or name', 'Nach Code oder Name suchen', 'Rechercher par code ou nom'],
            'MEIO.UI.common.recalculate' => ['Ricalcola ora', 'Recalculate now', 'Jetzt neu berechnen', 'Recalculer maintenant'],
            'MEIO.UI.common.recalculating' => ['Calcolo in corso…', 'Calculating…', 'Berechnung läuft…', 'Calcul en cours…'],
            'MEIO.UI.common.policy' => ['Policy di ottimizzazione', 'Optimization policy', 'Optimierungsrichtlinie', 'Politique d’optimisation'],
            'MEIO.UI.common.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'MEIO.UI.common.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'MEIO.UI.common.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'MEIO.UI.common.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'MEIO.UI.common.loading' => ['Caricamento…', 'Loading…', 'Wird geladen…', 'Chargement…'],
            'MEIO.UI.common.empty' => ['Nessun dato disponibile. Esegui un ricalcolo per generare la prima analisi.', 'No data yet. Run a recalculation to generate the first analysis.', 'Noch keine Daten. Starten Sie eine Neuberechnung, um die erste Analyse zu erzeugen.', 'Aucune donnée. Lancez un recalcul pour générer la première analyse.'],
            'MEIO.UI.common.period' => ['Periodo {month}/{year}', 'Period {month}/{year}', 'Periode {month}/{year}', 'Période {month}/{year}'],
            'MEIO.UI.common.lastCalculated' => ['Ultimo calcolo: {date}', 'Last calculation: {date}', 'Letzte Berechnung: {date}', 'Dernier calcul : {date}'],
            'MEIO.UI.common.never' => ['Nessun calcolo eseguito', 'No calculation yet', 'Noch keine Berechnung', 'Aucun calcul effectué'],
            'MEIO.UI.common.sku' => ['Codice', 'Code', 'Code', 'Code'],
            'MEIO.UI.common.name' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'MEIO.UI.common.quadrant' => ['Quadrante', 'Quadrant', 'Quadrant', 'Quadrant'],
            'MEIO.UI.common.allQuadrants' => ['Tutti i quadranti', 'All quadrants', 'Alle Quadranten', 'Tous les quadrants'],
            'MEIO.UI.common.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'MEIO.UI.common.tabs' => ['Sezioni dell’ottimizzazione scorte', 'Inventory optimization sections', 'Bereiche der Bestandsoptimierung', 'Sections de l’optimisation des stocks'],
            'MEIO.UI.tab.matrix' => ['Matrice ABC/XYZ', 'ABC/XYZ matrix', 'ABC/XYZ-Matrix', 'Matrice ABC/XYZ'],
            'MEIO.UI.tab.parameters' => ['Parametri dinamici', 'Dynamic parameters', 'Dynamische Parameter', 'Paramètres dynamiques'],
            'MEIO.UI.tab.balancing' => ['Bilanciamento filiali', 'Branch balancing', 'Filialausgleich', 'Équilibrage des succursales'],
            'MEIO.UI.tab.capital' => ['Capitale e simulatore', 'Capital and simulator', 'Kapital und Simulator', 'Capital et simulateur'],
            'MEIO.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Réessayez.'],
            'MEIO.UI.error.forbidden' => ['Non hai i permessi per modificare l’ottimizzazione scorte.', 'You do not have permission to change the inventory optimization.', 'Sie haben keine Berechtigung, die Bestandsoptimierung zu ändern.', 'Vous n’avez pas l’autorisation de modifier l’optimisation des stocks.'],
            'MEIO.UI.error.load' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'MEIO.UI.toast.recalculated' => ['Ricalcolo completato: {classified} articoli classificati, {calculated} parametri, {transfers} proposte di trasferimento.', 'Recalculation done: {classified} items classified, {calculated} parameter sets, {transfers} transfer proposals.', 'Neuberechnung abgeschlossen: {classified} Artikel klassifiziert, {calculated} Parametersätze, {transfers} Umlagerungsvorschläge.', 'Recalcul terminé : {classified} articles classés, {calculated} jeux de paramètres, {transfers} propositions de transfert.'],
            'MEIO.UI.toast.policySaved' => ['Policy salvato. Ricalcola per applicare le nuove soglie.', 'Policy saved. Recalculate to apply the new thresholds.', 'Richtlinie gespeichert. Neu berechnen, um die neuen Schwellen anzuwenden.', 'Politique enregistrée. Recalculez pour appliquer les nouveaux seuils.'],
            'MEIO.UI.toast.simulationApplied' => ['Livelli di servizio applicati al policy.', 'Service levels applied to the policy.', 'Servicegrade in die Richtlinie übernommen.', 'Niveaux de service appliqués à la politique.'],
            'MEIO.UI.toast.approved' => ['Trasferimento approvato: ordine di trasferimento creato.', 'Transfer approved: transfer order created.', 'Umlagerung genehmigt: Umlagerungsauftrag erstellt.', 'Transfert approuvé : ordre de transfert créé.'],
            'MEIO.UI.toast.rejected' => ['Proposta rifiutata: la carenza passa all’ordine esterno.', 'Proposal rejected: the shortage falls back to an external purchase order.', 'Vorschlag abgelehnt: der Fehlbestand geht in die externe Bestellung.', 'Proposition rejetée : le manque repasse en commande externe.'],
            'MEIO.UI.toast.bulkApproved' => ['{approved} trasferimenti approvati.', '{approved} transfers approved.', '{approved} Umlagerungen genehmigt.', '{approved} transferts approuvés.'],
            'MEIO.UI.toast.bulkPartial' => ['{approved} trasferimenti approvati, {failed} non riusciti.', '{approved} transfers approved, {failed} failed.', '{approved} Umlagerungen genehmigt, {failed} fehlgeschlagen.', '{approved} transferts approuvés, {failed} en échec.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function matrix(): array
    {
        return [
            'MEIO.UI.matrix.title' => ['Matrice ABC × XYZ', 'ABC × XYZ matrix', 'ABC × XYZ-Matrix', 'Matrice ABC × XYZ'],
            'MEIO.UI.matrix.hint' => ['Le righe sono il valore (ABC), le colonne la regolarità della domanda (XYZ). Seleziona un quadrante per vedere gli articoli.', 'Rows are value (ABC), columns are demand regularity (XYZ). Select a quadrant to see its items.', 'Zeilen zeigen den Wert (ABC), Spalten die Regelmässigkeit des Bedarfs (XYZ). Wählen Sie einen Quadranten, um die Artikel zu sehen.', 'Les lignes indiquent la valeur (ABC), les colonnes la régularité de la demande (XYZ). Sélectionnez un quadrant pour voir les articles.'],
            'MEIO.UI.matrix.items' => ['{count} articoli', '{count} items', '{count} Artikel', '{count} articles'],
            'MEIO.UI.matrix.stockValue' => ['Valore scorte', 'Stock value', 'Bestandswert', 'Valeur du stock'],
            'MEIO.UI.matrix.share' => ['Quota sul totale', 'Share of total', 'Anteil am Total', 'Part du total'],
            'MEIO.UI.matrix.serviceLevel' => ['Livello di servizio', 'Service level', 'Servicegrad', 'Niveau de service'],
            'MEIO.UI.matrix.intermittent' => ['{count} intermittenti (Croston)', '{count} intermittent (Croston)', '{count} sporadisch (Croston)', '{count} intermittents (Croston)'],
            'MEIO.UI.matrix.croston' => ['Croston', 'Croston', 'Croston', 'Croston'],
            'MEIO.UI.matrix.crostonTip' => ['Domanda intermittente: la domanda media è stimata con il metodo di Croston.', 'Intermittent demand: the average demand is estimated with Croston’s method.', 'Sporadischer Bedarf: der Durchschnittsbedarf wird nach Crostons Methode geschätzt.', 'Demande intermittente : la demande moyenne est estimée avec la méthode de Croston.'],
            'MEIO.UI.matrix.totals' => ['Totale: {items} articoli, valore {value}', 'Total: {items} items, value {value}', 'Total: {items} Artikel, Wert {value}', 'Total : {items} articles, valeur {value}'],
            'MEIO.UI.matrix.openQuadrant' => ['Apri gli articoli del quadrante {quadrant}', 'Open the items of quadrant {quadrant}', 'Artikel des Quadranten {quadrant} öffnen', 'Ouvrir les articles du quadrant {quadrant}'],
            'MEIO.UI.matrix.drawerTitle' => ['Articoli del quadrante {quadrant}', 'Items of quadrant {quadrant}', 'Artikel des Quadranten {quadrant}', 'Articles du quadrant {quadrant}'],
            'MEIO.UI.matrix.metric' => ['Metrica', 'Metric', 'Kennzahl', 'Indicateur'],
            'MEIO.UI.matrix.cumulative' => ['% cumulata', 'Cumulative %', 'Kumulativ %', '% cumulé'],
            'MEIO.UI.matrix.meanDemand' => ['Domanda media', 'Mean demand', 'Mittlerer Bedarf', 'Demande moyenne'],
            'MEIO.UI.matrix.stdDev' => ['Deviazione std', 'Std deviation', 'Standardabw.', 'Écart type'],
            'MEIO.UI.matrix.cv' => ['CV', 'CV', 'CV', 'CV'],
            'MEIO.UI.matrix.zScore' => ['Z', 'Z', 'Z', 'Z'],
            'MEIO.UI.matrix.axisAbc' => ['Valore (ABC)', 'Value (ABC)', 'Wert (ABC)', 'Valeur (ABC)'],
            'MEIO.UI.matrix.axisXyz' => ['Regolarità della domanda (XYZ)', 'Demand regularity (XYZ)', 'Regelmässigkeit des Bedarfs (XYZ)', 'Régularité de la demande (XYZ)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function parameters(): array
    {
        return [
            'MEIO.UI.params.title' => ['Scorta di sicurezza, punto di riordino ed EOQ', 'Safety stock, reorder point and EOQ', 'Sicherheitsbestand, Meldebestand und EOQ', 'Stock de sécurité, point de commande et EOQ'],
            'MEIO.UI.params.hint' => ['SS = Z · √(LT · σD² + D² · σLT²); ROP = D stagionale · LT + SS; EOQ di Wilson.', 'SS = Z · √(LT · σD² + D² · σLT²); ROP = seasonal D · LT + SS; Wilson EOQ.', 'SS = Z · √(LT · σD² + D² · σLT²); ROP = saisonales D · LT + SS; Wilson-EOQ.', 'SS = Z · √(LT · σD² + D² · σLT²) ; ROP = D saisonnier · LT + SS ; EOQ de Wilson.'],
            'MEIO.UI.params.filterStatus' => ['Stato riordino', 'Reorder status', 'Nachbestellstatus', 'Statut de réapprovisionnement'],
            'MEIO.UI.params.filterAction' => ['Azione suggerita', 'Suggested action', 'Empfohlene Aktion', 'Action suggérée'],
            'MEIO.UI.params.allStatuses' => ['Tutti gli stati', 'All statuses', 'Alle Status', 'Tous les statuts'],
            'MEIO.UI.params.allActions' => ['Tutte le azioni', 'All actions', 'Alle Aktionen', 'Toutes les actions'],
            'MEIO.UI.params.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'MEIO.UI.params.avgDemand' => ['Domanda/giorno', 'Demand/day', 'Bedarf/Tag', 'Demande/jour'],
            'MEIO.UI.params.seasonalDemand' => ['Domanda stagionale/giorno', 'Seasonal demand/day', 'Saisonaler Bedarf/Tag', 'Demande saisonnière/jour'],
            'MEIO.UI.params.stdDev' => ['σ domanda', 'Demand σ', 'Bedarfs-σ', 'σ demande'],
            'MEIO.UI.params.leadTime' => ['LT medio (gg)', 'Mean LT (days)', 'Mittl. LT (Tage)', 'DA moyen (j)'],
            'MEIO.UI.params.leadTimeStdDev' => ['σ LT (gg)', 'LT σ (days)', 'LT-σ (Tage)', 'σ DA (j)'],
            'MEIO.UI.params.serviceLevel' => ['Servizio %', 'Service %', 'Service %', 'Service %'],
            'MEIO.UI.params.safetyStock' => ['Scorta di sicurezza', 'Safety stock', 'Sicherheitsbestand', 'Stock de sécurité'],
            'MEIO.UI.params.reorderPoint' => ['ROP', 'ROP', 'ROP', 'ROP'],
            'MEIO.UI.params.eoq' => ['EOQ', 'EOQ', 'EOQ', 'EOQ'],
            'MEIO.UI.params.annualDemand' => ['Domanda annua', 'Annual demand', 'Jahresbedarf', 'Demande annuelle'],
            'MEIO.UI.params.stock' => ['Giacenza', 'On hand', 'Bestand', 'Stock'],
            'MEIO.UI.params.action' => ['Azione', 'Action', 'Aktion', 'Action'],
            'MEIO.UI.params.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'MEIO.UI.params.viewDetail' => ['Dettaglio stagionalità e lead time', 'Seasonality and lead time detail', 'Details zu Saisonalität und Lieferzeit', 'Détail de la saisonnalité et du délai'],
            'MEIO.UI.params.detailTitle' => ['{sku} · {warehouse}', '{sku} · {warehouse}', '{sku} · {warehouse}', '{sku} · {warehouse}'],
            'MEIO.UI.params.seasonality' => ['Indice stagionale mensile', 'Monthly seasonality index', 'Monatlicher Saisonindex', 'Indice saisonnier mensuel'],
            'MEIO.UI.params.seasonalityChart' => ['Grafico dell’indice stagionale dei 12 mesi (1,00 = media)', 'Chart of the 12-month seasonality index (1.00 = average)', 'Diagramm des Saisonindex über 12 Monate (1,00 = Durchschnitt)', 'Graphique de l’indice saisonnier sur 12 mois (1,00 = moyenne)'],
            'MEIO.UI.params.month' => ['Mese', 'Month', 'Monat', 'Mois'],
            'MEIO.UI.params.seasonalIndex' => ['Indice', 'Index', 'Index', 'Indice'],
            'MEIO.UI.params.historicalAvg' => ['Domanda storica', 'Historical demand', 'Historischer Bedarf', 'Demande historique'],
            'MEIO.UI.params.deSeasonalized' => ['Destagionalizzata', 'De-seasonalized', 'Saisonbereinigt', 'Désaisonnalisée'],
            'MEIO.UI.params.ltBreakdown' => ['Lead time del fornitore e σ LT', 'Supplier lead time and LT σ', 'Lieferantenlieferzeit und LT-σ', 'Délai fournisseur et σ DA'],
            'MEIO.UI.params.ltMean' => ['Lead time medio', 'Mean lead time', 'Mittlere Lieferzeit', 'Délai moyen'],
            'MEIO.UI.params.ltStdDev' => ['Deviazione standard', 'Standard deviation', 'Standardabweichung', 'Écart type'],
            'MEIO.UI.params.ltSampleSize' => ['Campioni', 'Samples', 'Stichproben', 'Échantillons'],
            'MEIO.UI.params.ltSource' => ['Fonte', 'Source', 'Quelle', 'Source'],
            'MEIO.UI.params.ltSupplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'MEIO.UI.params.ltPo' => ['Ordine', 'Order', 'Bestellung', 'Commande'],
            'MEIO.UI.params.ltOrdered' => ['Ordinato il', 'Ordered on', 'Bestellt am', 'Commandé le'],
            'MEIO.UI.params.ltReceived' => ['Ricevuto il', 'Received on', 'Erhalten am', 'Reçu le'],
            'MEIO.UI.params.ltDays' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'MEIO.UI.params.ltNoSamples' => ['Nessun ricevimento storico: si usa il lead time del catalogo o del policy e σ LT = 0.', 'No receipt history: the catalog or policy lead time is used and LT σ = 0.', 'Keine Wareneingangshistorie: es gilt die Lieferzeit aus Katalog oder Richtlinie und LT-σ = 0.', 'Aucun historique de réception : le délai du catalogue ou de la politique est utilisé et σ DA = 0.'],
            'MEIO.UI.params.detailError' => ['Impossibile caricare il dettaglio.', 'The detail could not be loaded.', 'Das Detail konnte nicht geladen werden.', 'Impossible de charger le détail.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function balancing(): array
    {
        return [
            'MEIO.UI.balancing.title' => ['Trasferire o acquistare', 'Transfer or buy', 'Umlagern oder kaufen', 'Transférer ou acheter'],
            'MEIO.UI.balancing.hint' => ['Le scorte in eccesso di una filiale coprono la carenza di un’altra prima di emettere un ordine al fornitore.', 'Excess stock of one branch covers the shortage of another before a supplier order is issued.', 'Überbestand einer Filiale deckt den Fehlbestand einer anderen, bevor eine Lieferantenbestellung ausgelöst wird.', 'Le stock excédentaire d’une succursale couvre le manque d’une autre avant toute commande fournisseur.'],
            'MEIO.UI.balancing.filterStatus' => ['Stato proposta', 'Proposal status', 'Vorschlagsstatus', 'Statut de la proposition'],
            'MEIO.UI.balancing.allStatuses' => ['Tutti gli stati', 'All statuses', 'Alle Status', 'Tous les statuts'],
            'MEIO.UI.balancing.source' => ['Origine (eccesso)', 'Source (excess)', 'Quelle (Überbestand)', 'Origine (excédent)'],
            'MEIO.UI.balancing.destination' => ['Destinazione (carenza)', 'Destination (shortage)', 'Ziel (Fehlbestand)', 'Destination (manque)'],
            'MEIO.UI.balancing.quantity' => ['Q.tà da trasferire', 'Qty to transfer', 'Umlagermenge', 'Qté à transférer'],
            'MEIO.UI.balancing.sourceAvailable' => ['Disponibile in origine', 'Available at source', 'Verfügbar an der Quelle', 'Disponible à l’origine'],
            'MEIO.UI.balancing.sourceExcess' => ['Eccesso in origine', 'Excess at source', 'Überbestand an der Quelle', 'Excédent à l’origine'],
            'MEIO.UI.balancing.destinationStock' => ['Giacenza destinazione', 'Destination stock', 'Zielbestand', 'Stock destination'],
            'MEIO.UI.balancing.destinationRop' => ['ROP destinazione', 'Destination ROP', 'Ziel-ROP', 'ROP destination'],
            'MEIO.UI.balancing.transferCost' => ['Costo trasferimento', 'Transfer cost', 'Umlagerungskosten', 'Coût du transfert'],
            'MEIO.UI.balancing.poSavings' => ['Risparmio vs ordine', 'Savings vs PO', 'Ersparnis ggü. Bestellung', 'Économie vs commande'],
            'MEIO.UI.balancing.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'MEIO.UI.balancing.approve' => ['Approva trasferimento', 'Approve transfer', 'Umlagerung genehmigen', 'Approuver le transfert'],
            'MEIO.UI.balancing.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Rejeter'],
            'MEIO.UI.balancing.bulkApprove' => ['Approva selezionati ({count})', 'Approve selected ({count})', 'Ausgewählte genehmigen ({count})', 'Approuver la sélection ({count})'],
            'MEIO.UI.balancing.selectRow' => ['Seleziona la proposta di {sku}', 'Select the proposal for {sku}', 'Vorschlag für {sku} auswählen', 'Sélectionner la proposition pour {sku}'],
            'MEIO.UI.balancing.rejectTitle' => ['Rifiuta la proposta di trasferimento', 'Reject the transfer proposal', 'Umlagerungsvorschlag ablehnen', 'Rejeter la proposition de transfert'],
            'MEIO.UI.balancing.rejectReason' => ['Motivo (facoltativo)', 'Reason (optional)', 'Grund (optional)', 'Motif (facultatif)'],
            'MEIO.UI.balancing.rejectHint' => ['La carenza resta coperta da un ordine al fornitore.', 'The shortage stays covered by a supplier purchase order.', 'Der Fehlbestand bleibt durch eine Lieferantenbestellung gedeckt.', 'Le manque reste couvert par une commande fournisseur.'],
            'MEIO.UI.balancing.confirmReject' => ['Conferma rifiuto', 'Confirm rejection', 'Ablehnung bestätigen', 'Confirmer le rejet'],
            'MEIO.UI.balancing.transferOrder' => ['Ordine {number}', 'Order {number}', 'Auftrag {number}', 'Ordre {number}'],
            'MEIO.UI.balancing.totalSavings' => ['Risparmio potenziale sulle proposte in attesa: {amount}', 'Potential savings on pending proposals: {amount}', 'Mögliche Ersparnis bei ausstehenden Vorschlägen: {amount}', 'Économie potentielle sur les propositions en attente : {amount}'],
            'MEIO.UI.balancing.excessTip' => ['Eccesso = disponibile − max(ROP, domanda stagionale × giorni di eccesso).', 'Excess = available − max(ROP, seasonal demand × excess days).', 'Überbestand = verfügbar − max(ROP, saisonaler Bedarf × Überbestandstage).', 'Excédent = disponible − max(ROP, demande saisonnière × jours d’excédent).'],
            'MEIO.UI.balancing.empty' => ['Nessuna proposta di trasferimento: nessuna filiale ha eccedenze per coprire le carenze.', 'No transfer proposals: no branch has excess stock to cover the shortages.', 'Keine Umlagerungsvorschläge: keine Filiale hat Überbestand für die Fehlbestände.', 'Aucune proposition de transfert : aucune succursale n’a d’excédent pour couvrir les manques.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function capital(): array
    {
        return [
            'MEIO.UI.capital.immobilized' => ['Capitale immobilizzato', 'Immobilized capital', 'Gebundenes Kapital', 'Capital immobilisé'],
            'MEIO.UI.capital.itr' => ['Rotazione scorte (ITR)', 'Inventory turnover (ITR)', 'Lagerumschlag (ITR)', 'Rotation des stocks (ITR)'],
            'MEIO.UI.capital.dsi' => ['Giorni di scorta (DSI)', 'Days of inventory (DSI)', 'Lagerreichweite (DSI)', 'Jours de stock (DSI)'],
            'MEIO.UI.capital.slob' => ['Valore SLOB', 'SLOB value', 'SLOB-Wert', 'Valeur SLOB'],
            'MEIO.UI.capital.safetyStock' => ['Valore scorte di sicurezza', 'Safety stock value', 'Wert des Sicherheitsbestands', 'Valeur du stock de sécurité'],
            'MEIO.UI.capital.cogs' => ['COGS annuo', 'Annual COGS', 'Jährliche COGS', 'COGS annuel'],
            'MEIO.UI.capital.averageInventory' => ['Valore medio scorte', 'Average inventory value', 'Durchschnittlicher Lagerwert', 'Valeur moyenne du stock'],
            'MEIO.UI.capital.days' => ['{days} giorni', '{days} days', '{days} Tage', '{days} jours'],
            'MEIO.UI.capital.slobTitle' => ['Invecchiamento SLOB (slow-moving e obsoleto)', 'SLOB ageing (slow-moving and obsolete)', 'SLOB-Alterung (langsam drehend und obsolet)', 'Vieillissement SLOB (lent et obsolète)'],
            'MEIO.UI.capital.slobShare' => ['{pct}% del valore delle scorte', '{pct}% of the stock value', '{pct}% des Bestandswerts', '{pct}% de la valeur du stock'],
            'MEIO.UI.capital.slobItems' => ['{count} articoli', '{count} items', '{count} Artikel', '{count} articles'],
            'MEIO.UI.capital.deadStockZ' => ['Scorte morte classe Z', 'Class Z dead stock', 'Toter Bestand der Klasse Z', 'Stock mort de classe Z'],
            'MEIO.UI.capital.simulatorTitle' => ['Simulatore what-if dei livelli di servizio', 'Service level what-if simulator', 'What-if-Simulator der Servicegrade', 'Simulateur what-if des niveaux de service'],
            'MEIO.UI.capital.simulatorHint' => ['Muovi i cursori per quadrante: l’impatto sul capitale si aggiorna senza modificare il policy finché non lo applichi.', 'Move the sliders per quadrant: the capital impact updates without changing the policy until you apply it.', 'Regler je Quadrant verschieben: die Kapitalwirkung wird aktualisiert, ohne die Richtlinie zu ändern, bis Sie sie anwenden.', 'Déplacez les curseurs par quadrant : l’impact sur le capital se met à jour sans modifier la politique tant que vous ne l’appliquez pas.'],
            'MEIO.UI.capital.sliderLabel' => ['Livello di servizio del quadrante {quadrant}', 'Service level of quadrant {quadrant}', 'Servicegrad des Quadranten {quadrant}', 'Niveau de service du quadrant {quadrant}'],
            'MEIO.UI.capital.currentSafetyStock' => ['Scorta di sicurezza attuale', 'Current safety stock', 'Aktueller Sicherheitsbestand', 'Stock de sécurité actuel'],
            'MEIO.UI.capital.projectedSafetyStock' => ['Scorta di sicurezza simulata', 'Simulated safety stock', 'Simulierter Sicherheitsbestand', 'Stock de sécurité simulé'],
            'MEIO.UI.capital.projectedInventory' => ['Valore medio scorte simulato', 'Simulated average inventory value', 'Simulierter durchschnittlicher Lagerwert', 'Valeur moyenne du stock simulée'],
            'MEIO.UI.capital.delta' => ['Capitale circolante richiesto', 'Working capital required', 'Benötigtes Betriebskapital', 'Fonds de roulement requis'],
            'MEIO.UI.capital.deltaQuadrant' => ['Variazione', 'Change', 'Veränderung', 'Variation'],
            'MEIO.UI.capital.noChange' => ['Nessuna modifica rispetto al policy attuale.', 'No change compared with the current policy.', 'Keine Änderung gegenüber der aktuellen Richtlinie.', 'Aucun changement par rapport à la politique actuelle.'],
            'MEIO.UI.capital.apply' => ['Applica al policy', 'Apply to policy', 'In Richtlinie übernehmen', 'Appliquer à la politique'],
            'MEIO.UI.capital.reset' => ['Ripristina valori del policy', 'Reset to policy values', 'Auf Richtlinienwerte zurücksetzen', 'Rétablir les valeurs de la politique'],
            'MEIO.UI.capital.confirmApply' => ['Applicare i livelli di servizio simulati al policy? Il prossimo ricalcolo li userà.', 'Apply the simulated service levels to the policy? The next recalculation will use them.', 'Die simulierten Servicegrade in die Richtlinie übernehmen? Die nächste Neuberechnung verwendet sie.', 'Appliquer les niveaux de service simulés à la politique ? Le prochain recalcul les utilisera.'],
            'MEIO.UI.capital.simulating' => ['Simulazione in corso…', 'Simulating…', 'Simulation läuft…', 'Simulation en cours…'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function policy(): array
    {
        return [
            'MEIO.UI.policy.title' => ['Configurazione del policy di ottimizzazione', 'Optimization policy configuration', 'Konfiguration der Optimierungsrichtlinie', 'Configuration de la politique d’optimisation'],
            'MEIO.UI.policy.scope' => ['Ambito', 'Scope', 'Geltungsbereich', 'Périmètre'],
            'MEIO.UI.policy.scopeDefault' => ['Predefinito del tenant (tutti i magazzini)', 'Tenant default (all warehouses)', 'Standard des Mandanten (alle Lager)', 'Valeur par défaut du tenant (tous les entrepôts)'],
            'MEIO.UI.policy.sectionAbc' => ['Classificazione ABC', 'ABC classification', 'ABC-Klassifizierung', 'Classification ABC'],
            'MEIO.UI.policy.sectionXyz' => ['Classificazione XYZ e Croston', 'XYZ classification and Croston', 'XYZ-Klassifizierung und Croston', 'Classification XYZ et Croston'],
            'MEIO.UI.policy.sectionService' => ['Livelli di servizio per quadrante', 'Service levels per quadrant', 'Servicegrade je Quadrant', 'Niveaux de service par quadrant'],
            'MEIO.UI.policy.sectionCosts' => ['Costi, eccesso e riordino', 'Costs, excess and replenishment', 'Kosten, Überbestand und Nachbestellung', 'Coûts, excédent et réapprovisionnement'],
            'MEIO.UI.policy.criterion' => ['Criterio ABC', 'ABC criterion', 'ABC-Kriterium', 'Critère ABC'],
            'MEIO.UI.policy.abcA' => ['Classe A (% del valore)', 'Class A (% of value)', 'Klasse A (% des Werts)', 'Classe A (% de la valeur)'],
            'MEIO.UI.policy.abcB' => ['Classe B (% del valore)', 'Class B (% of value)', 'Klasse B (% des Werts)', 'Classe B (% de la valeur)'],
            'MEIO.UI.policy.abcC' => ['Classe C (% del valore)', 'Class C (% of value)', 'Klasse C (% des Werts)', 'Classe C (% de la valeur)'],
            'MEIO.UI.policy.abcSum' => ['Le tre quote devono sommare 100%.', 'The three shares must add up to 100%.', 'Die drei Anteile müssen zusammen 100% ergeben.', 'Les trois parts doivent totaliser 100 %.'],
            'MEIO.UI.policy.lookback' => ['Finestra storica (mesi)', 'Lookback window (months)', 'Historienfenster (Monate)', 'Fenêtre historique (mois)'],
            'MEIO.UI.policy.xyzX' => ['Soglia X: CV massimo', 'X threshold: maximum CV', 'X-Schwelle: maximaler CV', 'Seuil X : CV maximal'],
            'MEIO.UI.policy.xyzY' => ['Soglia Y: CV massimo', 'Y threshold: maximum CV', 'Y-Schwelle: maximaler CV', 'Seuil Y : CV maximal'],
            'MEIO.UI.policy.xyzOrder' => ['La soglia Y deve essere maggiore della soglia X.', 'The Y threshold must be greater than the X threshold.', 'Die Y-Schwelle muss grösser als die X-Schwelle sein.', 'Le seuil Y doit être supérieur au seuil X.'],
            'MEIO.UI.policy.intermittent' => ['Quota di giorni senza domanda per Croston', 'Share of zero-demand days for Croston', 'Anteil bedarfsloser Tage für Croston', 'Part de jours sans demande pour Croston'],
            'MEIO.UI.policy.croston' => ['Alfa di Croston (0,1–0,3)', 'Croston alpha (0.1–0.3)', 'Croston-Alpha (0,1–0,3)', 'Alpha de Croston (0,1–0,3)'],
            'MEIO.UI.policy.serviceLevel' => ['Livello di servizio {quadrant} (%)', 'Service level {quadrant} (%)', 'Servicegrad {quadrant} (%)', 'Niveau de service {quadrant} (%)'],
            'MEIO.UI.policy.excessDays' => ['Giorni di eccesso (N)', 'Excess stock days (N)', 'Überbestandstage (N)', 'Jours d’excédent (N)'],
            'MEIO.UI.policy.orderingCost' => ['Costo di emissione ordine (S)', 'Ordering cost (S)', 'Bestellkosten (S)', 'Coût de passation (S)'],
            'MEIO.UI.policy.holdingCost' => ['Tasso di mantenimento annuo (H %)', 'Annual holding cost rate (H %)', 'Jährlicher Lagerhaltungskostensatz (H %)', 'Taux annuel de possession (H %)'],
            'MEIO.UI.policy.reviewPeriod' => ['Periodo di revisione (giorni)', 'Review period (days)', 'Überprüfungszeitraum (Tage)', 'Période de revue (jours)'],
            'MEIO.UI.policy.defaultLeadTime' => ['Lead time predefinito (giorni)', 'Default lead time (days)', 'Standardlieferzeit (Tage)', 'Délai par défaut (jours)'],
            'MEIO.UI.policy.active' => ['Policy attivo', 'Policy active', 'Richtlinie aktiv', 'Politique active'],
            'MEIO.UI.policy.required' => ['Valore obbligatorio.', 'A value is required.', 'Ein Wert ist erforderlich.', 'Une valeur est requise.'],
            'MEIO.UI.policy.range' => ['Valori fuori intervallo: alfa di Croston tra 0,1 e 0,3, livelli di servizio tra 50% e 99,99%.', 'Values out of range: Croston alpha between 0.1 and 0.3, service levels between 50% and 99.99%.', 'Werte ausserhalb des Bereichs: Croston-Alpha zwischen 0,1 und 0,3, Servicegrade zwischen 50% und 99,99%.', 'Valeurs hors plage : alpha de Croston entre 0,1 et 0,3, niveaux de service entre 50 % et 99,99 %.'],
            'MEIO.UI.policy.noPermission' => ['Solo i responsabili di magazzino possono salvare il policy.', 'Only warehouse managers can save the policy.', 'Nur Lagerverantwortliche können die Richtlinie speichern.', 'Seuls les responsables d’entrepôt peuvent enregistrer la politique.'],
        ];
    }
}
