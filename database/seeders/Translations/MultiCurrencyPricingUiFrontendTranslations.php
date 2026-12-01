<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the dynamic multi-currency price list screens (Issue #455): navigation and page titles, the price list list and form, the
 * price list detail with its items, FX corridor and FX clause preview, the rounding profiles with the tier editor and the live rounding
 * tester, the FX corridor breach banner with the guided repricing wizard and the margin protection panel of quotes and sales orders.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Legal and
 * regulatory acronyms (BNS / SNB, BCE / ECB, ESTV / AFC, CHF, EUR, USD, GBP) stay untranslated. Placeholders are written {name}.
 * The enumeration labels are the FXP.V.* keys and the error codes the FXP.ERR.* keys of MultiCurrencyPricingCatalogTranslations; the
 * texts of the API (messages, the printed FX clause) come from the lang/fx_pricing.php files of the API.
 */
final class MultiCurrencyPricingUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::lists(),
            self::detail(),
            self::items(),
            self::corridor(),
            self::clause(),
            self::profiles(),
            self::tester(),
            self::banner(),
            self::wizard(),
            self::guard(),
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
            'NAV.FX_PRICING' => ['Listini multi-valuta', 'Multi-currency price lists', 'Mehrwährungs-Preislisten', 'Listes de prix multidevises'],
            'NAV.FX_PRICING_LISTS' => ['Listini in valuta', 'Currency price lists', 'Währungspreislisten', 'Listes de prix en devises'],
            'NAV.FX_PRICING_PROFILES' => ['Profili di arrotondamento', 'Rounding profiles', 'Rundungsprofile', 'Profils d’arrondi'],
            'NAV.FX_PRICING_DETAIL' => ['Dettaglio listino', 'Price list detail', 'Preislistendetail', 'Détail de la liste de prix'],
            'PAGE_TITLE.FX_PRICING_LISTS' => ['Listini multi-valuta dinamici', 'Dynamic multi-currency price lists', 'Dynamische Mehrwährungs-Preislisten', 'Listes de prix multidevises dynamiques'],
            'PAGE_TITLE.FX_PRICING_DETAIL' => ['Dettaglio del listino in valuta', 'Currency price list detail', 'Detail der Währungspreisliste', 'Détail de la liste de prix en devises'],
            'PAGE_TITLE.FX_PRICING_PROFILES' => ['Profili di arrotondamento commerciale', 'Commercial rounding profiles', 'Kaufmännische Rundungsprofile', 'Profils d’arrondi commercial'],
        ];
    }

    /**
     * Buttons, field labels, column headers, filters, states, hints, empty states, tabs and notifications shared by the screens.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'FXP.UI.btn.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'FXP.UI.btn.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'FXP.UI.btn.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'FXP.UI.btn.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'FXP.UI.btn.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'FXP.UI.btn.duplicate' => ['Duplica', 'Duplicate', 'Duplizieren', 'Dupliquer'],
            'FXP.UI.btn.view' => ['Visualizza', 'View', 'Anzeigen', 'Afficher'],
            'FXP.UI.btn.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'FXP.UI.btn.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'FXP.UI.btn.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'FXP.UI.btn.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'FXP.UI.btn.backToLists' => ['Torna ai listini', 'Back to the price lists', 'Zurück zu den Preislisten', 'Retour aux listes de prix'],
            'FXP.UI.btn.useSpot' => ['Usa l’ultimo tasso spot', 'Use the latest spot rate', 'Letzten Kassakurs übernehmen', 'Utiliser le dernier taux au comptant'],

            'FXP.UI.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'FXP.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'FXP.UI.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'FXP.UI.field.default' => ['Predefinito', 'Default', 'Standard', 'Par défaut'],
            'FXP.UI.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'FXP.UI.field.baseCurrency' => ['Valuta di base', 'Base currency', 'Basiswährung', 'Devise de base'],
            'FXP.UI.field.targetCurrency' => ['Valuta del listino', 'Price list currency', 'Währung der Preisliste', 'Devise de la liste de prix'],
            'FXP.UI.field.pegSource' => ['Ancoraggio del prezzo', 'Price peg', 'Preisanbindung', 'Ancrage du prix'],
            'FXP.UI.field.basePriceList' => ['Listino base', 'Base price list', 'Basispreisliste', 'Liste de prix de base'],
            'FXP.UI.field.peggedRate' => ['Tasso di cambio ancorato', 'Pegged exchange rate', 'Gekoppelter Wechselkurs', 'Taux de change ancré'],
            'FXP.UI.field.fxSource' => ['Fonte del cambio', 'Exchange rate source', 'Kursquelle', 'Source du taux de change'],
            'FXP.UI.field.markup' => ['Ricarico', 'Markup', 'Aufschlag', 'Majoration'],
            'FXP.UI.field.roundingProfile' => ['Profilo di arrotondamento', 'Rounding profile', 'Rundungsprofil', 'Profil d’arrondi'],
            'FXP.UI.field.minMargin' => ['Margine minimo', 'Minimum margin', 'Mindestmarge', 'Marge minimale'],
            'FXP.UI.field.clauseEnabled' => ['Clausola di adeguamento cambio nelle offerte', 'Exchange rate adjustment clause on quotes', 'Wechselkursanpassungsklausel in Offerten', 'Clause d’adaptation du taux de change dans les offres'],
            'FXP.UI.field.clauseThreshold' => ['Soglia di scostamento della clausola', 'Deviation threshold of the clause', 'Abweichungsschwelle der Klausel', 'Seuil d’écart de la clause'],
            'FXP.UI.field.clauseTemplate' => ['Modello della clausola', 'Clause template', 'Klauselvorlage', 'Modèle de clause'],
            'FXP.UI.field.validFrom' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valide dès le'],
            'FXP.UI.field.validTo' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valide jusqu’au'],
            'FXP.UI.field.corridorStatus' => ['Stato del corridoio', 'Corridor status', 'Korridorstatus', 'État du corridor'],
            'FXP.UI.field.strategy' => ['Strategia', 'Strategy', 'Strategie', 'Stratégie'],
            'FXP.UI.field.direction' => ['Direzione', 'Direction', 'Richtung', 'Direction'],
            'FXP.UI.field.step' => ['Passo', 'Step', 'Schrittweite', 'Pas'],
            'FXP.UI.field.decimals' => ['Decimali', 'Decimals', 'Dezimalstellen', 'Décimales'],

            'FXP.UI.col.code' => ['Codice', 'Code', 'Code', 'Code'],
            'FXP.UI.col.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'FXP.UI.col.pair' => ['Coppia di valute', 'Currency pair', 'Währungspaar', 'Paire de devises'],
            'FXP.UI.col.rate' => ['Tasso', 'Rate', 'Kurs', 'Taux'],
            'FXP.UI.col.corridor' => ['Corridoio', 'Corridor', 'Korridor', 'Corridor'],
            'FXP.UI.col.items' => ['Articoli', 'Items', 'Artikel', 'Articles'],
            'FXP.UI.col.state' => ['Stato', 'Status', 'Status', 'Statut'],
            'FXP.UI.col.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'FXP.UI.col.date' => ['Data', 'Date', 'Datum', 'Date'],
            'FXP.UI.col.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'FXP.UI.col.rawPrice' => ['Prezzo calcolato', 'Raw price', 'Rechenpreis', 'Prix calculé'],
            'FXP.UI.col.roundedPrice' => ['Prezzo arrotondato', 'Rounded price', 'Gerundeter Preis', 'Prix arrondi'],
            'FXP.UI.col.minMargin' => ['Margine minimo (%)', 'Minimum margin (%)', 'Mindestmarge (%)', 'Marge minimale (%)'],
            'FXP.UI.col.margin' => ['Margine reale', 'Live margin', 'Aktuelle Marge', 'Marge réelle'],
            'FXP.UI.col.lastSync' => ['Ultimo allineamento', 'Last sync', 'Letzter Abgleich', 'Dernière synchronisation'],
            'FXP.UI.col.oldPrice' => ['Prezzo attuale', 'Current price', 'Aktueller Preis', 'Prix actuel'],
            'FXP.UI.col.newRaw' => ['Nuovo prezzo calcolato', 'New raw price', 'Neuer Rechenpreis', 'Nouveau prix calculé'],
            'FXP.UI.col.newRounded' => ['Nuovo prezzo arrotondato', 'New rounded price', 'Neuer gerundeter Preis', 'Nouveau prix arrondi'],
            'FXP.UI.col.delta' => ['Variazione', 'Change', 'Veränderung', 'Variation'],
            'FXP.UI.col.marginBefore' => ['Margine prima', 'Margin before', 'Marge vorher', 'Marge avant'],
            'FXP.UI.col.marginAfter' => ['Margine dopo', 'Margin after', 'Marge nachher', 'Marge après'],
            'FXP.UI.col.action' => ['Azione', 'Action', 'Aktion', 'Action'],

            'FXP.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'FXP.UI.filter.activeOnly' => ['Solo attivi', 'Active only', 'Nur aktive', 'Actifs uniquement'],
            'FXP.UI.filter.inactiveOnly' => ['Solo non attivi', 'Inactive only', 'Nur inaktive', 'Inactifs uniquement'],

            'FXP.UI.state.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'FXP.UI.state.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],

            'FXP.UI.hint.searchLists' => ['Codice o nome del listino', 'Price list code or name', 'Code oder Name der Preisliste', 'Code ou nom de la liste de prix'],
            'FXP.UI.hint.searchItems' => ['SKU o nome del prodotto', 'Product SKU or name', 'SKU oder Name des Produkts', 'SKU ou nom du produit'],
            'FXP.UI.hint.searchProfiles' => ['Codice o nome del profilo', 'Profile code or name', 'Code oder Name des Profils', 'Code ou nom du profil'],
            'FXP.UI.hint.minMargin' => ['Se vuoto vale il minimo predefinito ({value} %).', 'When empty the default minimum applies ({value} %).', 'Ohne Angabe gilt das Standardminimum ({value} %).', 'Si vide, le minimum par défaut s’applique ({value} %).'],
            'FXP.UI.hint.clause' => ['Se attiva, il PDF dell’offerta in questa valuta riporta la clausola contrattuale di adeguamento del cambio.', 'When on, the quote PDF in this currency prints the contractual exchange rate adjustment clause.', 'Wenn aktiv, enthält das Offert-PDF in dieser Währung die vertragliche Wechselkursanpassungsklausel.', 'Si elle est activée, le PDF de l’offre dans cette devise reprend la clause contractuelle d’adaptation du taux de change.'],

            'FXP.UI.empty.lists' => ['Nessun listino in valuta.', 'No currency price lists.', 'Keine Währungspreislisten.', 'Aucune liste de prix en devises.'],
            'FXP.UI.empty.items' => ['Nessun articolo nel listino: generali dal listino base o aggiungine uno.', 'No items in the price list: generate them from the base price list or add one.', 'Keine Artikel in der Preisliste: aus der Basispreisliste erzeugen oder einen hinzufügen.', 'Aucun article dans la liste de prix : générez-les depuis la liste de base ou ajoutez-en un.'],
            'FXP.UI.empty.proposals' => ['Nessuna proposta di riprezzamento.', 'No repricing proposals.', 'Keine Neupreisungsvorschläge.', 'Aucune proposition de retarification.'],
            'FXP.UI.empty.profiles' => ['Nessun profilo di arrotondamento.', 'No rounding profiles.', 'Keine Rundungsprofile.', 'Aucun profil d’arrondi.'],

            'FXP.UI.tab.items' => ['Articoli', 'Items', 'Artikel', 'Articles'],
            'FXP.UI.tab.corridor' => ['Corridoio di cambio', 'FX corridor', 'Wechselkurskorridor', 'Corridor de change'],
            'FXP.UI.tab.clause' => ['Clausola di cambio', 'FX clause', 'Wechselkursklausel', 'Clause de change'],

            'FXP.UI.feedback.unknown' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'FXP.UI.feedback.listSaved' => ['Listino salvato.', 'Price list saved.', 'Preisliste gespeichert.', 'Liste de prix enregistrée.'],
            'FXP.UI.feedback.listDeleted' => ['Listino eliminato.', 'Price list deleted.', 'Preisliste gelöscht.', 'Liste de prix supprimée.'],
            'FXP.UI.feedback.itemSaved' => ['Articolo salvato.', 'Item saved.', 'Artikel gespeichert.', 'Article enregistré.'],
            'FXP.UI.feedback.itemDeleted' => ['Articolo rimosso dal listino.', 'Item removed from the price list.', 'Artikel aus der Preisliste entfernt.', 'Article retiré de la liste de prix.'],
            'FXP.UI.feedback.overrideReset' => ['Override annullato: l’articolo riprende il prezzo calcolato.', 'Override removed: the item takes the calculated price again.', 'Anpassung aufgehoben: Der Artikel übernimmt wieder den berechneten Preis.', 'Dérogation annulée : l’article reprend le prix calculé.'],
            'FXP.UI.feedback.generated' => ['Prezzi generati.', 'Prices generated.', 'Preise erzeugt.', 'Prix générés.'],
            'FXP.UI.feedback.corridorSaved' => ['Corridoio salvato.', 'Corridor saved.', 'Korridor gespeichert.', 'Corridor enregistré.'],
            'FXP.UI.feedback.corridorEvaluated' => ['Corridoio valutato.', 'Corridor evaluated.', 'Korridor ausgewertet.', 'Corridor évalué.'],
            'FXP.UI.feedback.proposalDismissed' => ['Proposta scartata.', 'Proposal dismissed.', 'Vorschlag verworfen.', 'Proposition écartée.'],
            'FXP.UI.feedback.repriced' => ['Listino riprezzato con il nuovo tasso.', 'Price list repriced at the new rate.', 'Preisliste mit dem neuen Kurs neu bepreist.', 'Liste de prix retarifée au nouveau taux.'],
            'FXP.UI.feedback.profileSaved' => ['Profilo salvato.', 'Profile saved.', 'Profil gespeichert.', 'Profil enregistré.'],
            'FXP.UI.feedback.profileDeleted' => ['Profilo eliminato.', 'Profile deleted.', 'Profil gelöscht.', 'Profil supprimé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function lists(): array
    {
        return [
            'FXP.UI.lists.subtitle' => ['Listini ancorati al listino base o al costo, con corridoio di cambio, protezione del margine e arrotondamento commerciale.', 'Price lists pegged to a base price list or to the cost, with an FX corridor, margin protection and commercial rounding.', 'Preislisten, die an eine Basispreisliste oder an die Kosten gekoppelt sind, mit Wechselkurskorridor, Margenschutz und kaufmännischer Rundung.', 'Listes de prix adossées à une liste de base ou au coût, avec corridor de change, protection de la marge et arrondi commercial.'],
            'FXP.UI.lists.new' => ['Nuovo listino in valuta', 'New currency price list', 'Neue Währungspreisliste', 'Nouvelle liste de prix en devises'],
            'FXP.UI.lists.edit' => ['Modifica listino', 'Edit price list', 'Preisliste bearbeiten', 'Modifier la liste de prix'],
            'FXP.UI.lists.deleteConfirm' => ['Eliminare il listino con i suoi articoli e il corridoio?', 'Delete the price list with its items and corridor?', 'Die Preisliste mit ihren Artikeln und dem Korridor löschen?', 'Supprimer la liste de prix avec ses articles et son corridor ?'],

            'FXP.UI.form.sectionIdentity' => ['Identificazione', 'Identification', 'Identifikation', 'Identification'],
            'FXP.UI.form.sectionPeg' => ['Ancoraggio e cambio', 'Peg and exchange rate', 'Kopplung und Wechselkurs', 'Ancrage et taux de change'],
            'FXP.UI.form.sectionRounding' => ['Arrotondamento e margine', 'Rounding and margin', 'Rundung und Marge', 'Arrondi et marge'],
            'FXP.UI.form.sectionClause' => ['Clausola di adeguamento cambio', 'Exchange rate adjustment clause', 'Wechselkursanpassungsklausel', 'Clause d’adaptation du taux de change'],
            'FXP.UI.form.sectionValidity' => ['Validità', 'Validity', 'Gültigkeit', 'Validité'],
            'FXP.UI.form.basePriceListPlaceholder' => ['Scegli il listino base', 'Choose the base price list', 'Basispreisliste wählen', 'Choisir la liste de base'],
            'FXP.UI.form.spotInfo' => ['Tasso spot {pair}: {rate} del {date} (fonte {source}).', 'Spot rate {pair}: {rate} of {date} (source {source}).', 'Kassakurs {pair}: {rate} vom {date} (Quelle {source}).', 'Taux au comptant {pair} : {rate} du {date} (source {source}).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function detail(): array
    {
        return [
            'FXP.UI.detail.subtitle' => ['Articoli con margine in tempo reale, corridoio di cambio e anteprima della clausola.', 'Items with a live margin, the FX corridor and the clause preview.', 'Artikel mit aktueller Marge, Wechselkurskorridor und Klauselvorschau.', 'Articles avec marge en temps réel, corridor de change et aperçu de la clause.'],
            'FXP.UI.detail.lastRepriced' => ['Ultimo riprezzamento', 'Last repriced', 'Zuletzt neu bepreist', 'Dernière retarification'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function items(): array
    {
        return [
            'FXP.UI.items.add' => ['Aggiungi prodotto', 'Add product', 'Produkt hinzufügen', 'Ajouter un produit'],
            'FXP.UI.items.generate' => ['Genera dal listino base', 'Generate from the base', 'Aus der Basis erzeugen', 'Générer depuis la base'],
            'FXP.UI.items.generateRun' => ['Genera prezzi', 'Generate prices', 'Preise erzeugen', 'Générer les prix'],
            'FXP.UI.items.generateText' => ['I prezzi dei prodotti del listino base (o del costo) sono ricalcolati con il tasso ancorato, il ricarico e il profilo di arrotondamento.', 'The prices of the products of the base price list (or of the cost) are calculated with the pegged rate, the markup and the rounding profile.', 'Die Preise der Produkte der Basispreisliste (oder der Kosten) werden mit dem gekoppelten Kurs, dem Aufschlag und dem Rundungsprofil berechnet.', 'Les prix des produits de la liste de base (ou du coût) sont calculés avec le taux ancré, la majoration et le profil d’arrondi.'],
            'FXP.UI.items.overwriteOverrides' => ['Sovrascrivi anche i prezzi modificati a mano', 'Overwrite manually changed prices too', 'Auch manuell geänderte Preise überschreiben', 'Écraser aussi les prix modifiés à la main'],
            'FXP.UI.items.overwriteHint' => ['Se disattivato, i prezzi con override manuale restano invariati.', 'When off, the prices with a manual override stay as they are.', 'Wenn deaktiviert, bleiben Preise mit manueller Anpassung unverändert.', 'Si désactivé, les prix avec dérogation manuelle restent inchangés.'],
            'FXP.UI.items.generated' => ['Generazione completata', 'Generation completed', 'Erzeugung abgeschlossen', 'Génération terminée'],
            'FXP.UI.items.generatedText' => ['Creati: {created}. Aggiornati: {updated}. Override mantenuti: {skipped}. Senza base di prezzo: {withoutBase}.', 'Created: {created}. Updated: {updated}. Overrides kept: {skipped}. Without a price base: {withoutBase}.', 'Erstellt: {created}. Aktualisiert: {updated}. Anpassungen beibehalten: {skipped}. Ohne Preisbasis: {withoutBase}.', 'Créés : {created}. Mis à jour : {updated}. Dérogations conservées : {skipped}. Sans base de prix : {withoutBase}.'],
            'FXP.UI.items.manualOverride' => ['Override manuale', 'Manual override', 'Manuelle Anpassung', 'Dérogation manuelle'],
            'FXP.UI.items.overridesOnly' => ['Solo override manuali', 'Manual overrides only', 'Nur manuelle Anpassungen', 'Dérogations manuelles uniquement'],
            'FXP.UI.items.resetOverride' => ['Ripristina calcolo', 'Reset to calculated', 'Auf Berechnung zurücksetzen', 'Rétablir le calcul'],
            'FXP.UI.items.resetConfirm' => ['Annullare l’override e riprendere il prezzo calcolato?', 'Remove the override and take the calculated price again?', 'Die Anpassung aufheben und den berechneten Preis wieder übernehmen?', 'Annuler la dérogation et reprendre le prix calculé ?'],
            'FXP.UI.items.deleteConfirm' => ['Rimuovere l’articolo dal listino?', 'Remove the item from the price list?', 'Den Artikel aus der Preisliste entfernen?', 'Retirer l’article de la liste de prix ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function corridor(): array
    {
        return [
            'FXP.UI.corridor.none' => ['Nessun corridoio', 'No corridor', 'Kein Korridor', 'Aucun corridor'],
            'FXP.UI.corridor.rule' => ['Regola del corridoio', 'Corridor rule', 'Korridorregel', 'Règle du corridor'],
            'FXP.UI.corridor.reference' => ['Tasso di riferimento', 'Reference rate', 'Referenzkurs', 'Taux de référence'],
            'FXP.UI.corridor.lowerBound' => ['Limite inferiore', 'Lower bound', 'Untergrenze', 'Limite basse'],
            'FXP.UI.corridor.upperBound' => ['Limite superiore', 'Upper bound', 'Obergrenze', 'Limite haute'],
            'FXP.UI.corridor.lowerTolerance' => ['Tolleranza inferiore', 'Lower tolerance', 'Untere Toleranz', 'Tolérance basse'],
            'FXP.UI.corridor.upperTolerance' => ['Tolleranza superiore', 'Upper tolerance', 'Obere Toleranz', 'Tolérance haute'],
            'FXP.UI.corridor.daysThreshold' => ['Giorni consecutivi fuori corridoio prima della proposta', 'Consecutive days outside the corridor before a proposal', 'Aufeinanderfolgende Tage ausserhalb des Korridors bis zum Vorschlag', 'Jours consécutifs hors du corridor avant une proposition'],
            'FXP.UI.corridor.autoPropose' => ['Proponi automaticamente il riprezzamento', 'Propose the repricing automatically', 'Neupreisung automatisch vorschlagen', 'Proposer automatiquement la retarification'],
            'FXP.UI.corridor.lastSpot' => ['Ultimo tasso spot', 'Latest spot rate', 'Letzter Kassakurs', 'Dernier taux au comptant'],
            'FXP.UI.corridor.lastEvaluated' => ['Data dell’ultima valutazione', 'Date of the last evaluation', 'Datum der letzten Auswertung', 'Date de la dernière évaluation'],
            'FXP.UI.corridor.streak' => ['Giorni consecutivi fuori corridoio', 'Consecutive days outside the corridor', 'Aufeinanderfolgende Tage ausserhalb des Korridors', 'Jours consécutifs hors du corridor'],
            'FXP.UI.corridor.evaluate' => ['Valuta ora', 'Evaluate now', 'Jetzt auswerten', 'Évaluer maintenant'],
            'FXP.UI.corridor.evaluationText' => ['Tasso spot {spot} del {date}, scostamento dal riferimento {deviation}.', 'Spot rate {spot} of {date}, deviation from the reference {deviation}.', 'Kassakurs {spot} vom {date}, Abweichung vom Referenzkurs {deviation}.', 'Taux au comptant {spot} du {date}, écart par rapport à la référence {deviation}.'],
            'FXP.UI.corridor.proposals' => ['Storico delle proposte di riprezzamento', 'Repricing proposals history', 'Verlauf der Neupreisungsvorschläge', 'Historique des propositions de retarification'],
            'FXP.UI.corridor.position.inside' => ['Tasso spot nel corridoio', 'Spot rate inside the corridor', 'Kassakurs im Korridor', 'Taux au comptant dans le corridor'],
            'FXP.UI.corridor.position.above' => ['Tasso spot sopra il corridoio', 'Spot rate above the corridor', 'Kassakurs über dem Korridor', 'Taux au comptant au-dessus du corridor'],
            'FXP.UI.corridor.position.below' => ['Tasso spot sotto il corridoio', 'Spot rate below the corridor', 'Kassakurs unter dem Korridor', 'Taux au comptant sous le corridor'],

            'FXP.UI.outcome.EVALUATED' => ['Valutazione eseguita con il tasso spot più recente.', 'Evaluated against the latest spot rate.', 'Mit dem aktuellsten Kassakurs ausgewertet.', 'Évalué avec le taux au comptant le plus récent.'],
            'FXP.UI.outcome.ALREADY_EVALUATED' => ['Il corridoio è già stato valutato con questo tasso.', 'The corridor was already evaluated with this rate.', 'Der Korridor wurde mit diesem Kurs bereits ausgewertet.', 'Le corridor a déjà été évalué avec ce taux.'],
            'FXP.UI.outcome.NO_RATE' => ['Nessun tasso spot recente disponibile per la coppia.', 'No recent spot rate is available for the pair.', 'Für das Währungspaar ist kein aktueller Kassakurs verfügbar.', 'Aucun taux au comptant récent n’est disponible pour la paire.'],
            'FXP.UI.outcome.INACTIVE' => ['Il corridoio non è attivo.', 'The corridor is not active.', 'Der Korridor ist nicht aktiv.', 'Le corridor n’est pas actif.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function clause(): array
    {
        return [
            'FXP.UI.clause.disabled' => ['La clausola non è attiva per questo listino: le offerte non la riportano. L’anteprima mostra comunque il testo.', 'The clause is not active for this price list: quotes do not print it. The preview still shows the text.', 'Die Klausel ist für diese Preisliste nicht aktiv: Offerten drucken sie nicht. Die Vorschau zeigt den Text trotzdem.', 'La clause n’est pas active pour cette liste de prix : les offres ne l’impriment pas. L’aperçu montre quand même le texte.'],
            'FXP.UI.clause.language' => ['Lingua del PDF', 'PDF language', 'Sprache des PDF', 'Langue du PDF'],
            'FXP.UI.clause.lang.it' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'FXP.UI.clause.lang.de' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'FXP.UI.clause.lang.fr' => ['Francese', 'French', 'Französisch', 'Français'],
            'FXP.UI.clause.lang.en' => ['Inglese', 'English', 'Englisch', 'Anglais'],
            'FXP.UI.clause.rate' => ['Tasso di riferimento', 'Reference rate', 'Referenzkurs', 'Taux de référence'],
            'FXP.UI.clause.threshold' => ['Soglia di scostamento', 'Deviation threshold', 'Abweichungsschwelle', 'Seuil d’écart'],
            'FXP.UI.clause.configured' => ['Tasso del listino {rate}, soglia configurata {threshold}.', 'Price list rate {rate}, configured threshold {threshold}.', 'Kurs der Preisliste {rate}, konfigurierte Schwelle {threshold}.', 'Taux de la liste de prix {rate}, seuil configuré {threshold}.'],
            'FXP.UI.clause.empty' => ['Nessun testo disponibile per la lingua scelta.', 'No text is available for the chosen language.', 'Für die gewählte Sprache ist kein Text verfügbar.', 'Aucun texte n’est disponible pour la langue choisie.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function profiles(): array
    {
        return [
            'FXP.UI.profiles.subtitle' => ['I profili forniti sono di sola lettura: duplicali per adattarli. Le fasce di prezzo applicano regole diverse a intervalli di importo.', 'The shipped profiles are read-only: duplicate them to adapt them. Price tiers apply different rules to ranges of amounts.', 'Die mitgelieferten Profile sind schreibgeschützt: Duplizieren Sie sie, um sie anzupassen. Preisstufen wenden je Betragsbereich andere Regeln an.', 'Les profils fournis sont en lecture seule : dupliquez-les pour les adapter. Les paliers de prix appliquent des règles différentes selon les tranches de montant.'],
            'FXP.UI.profiles.new' => ['Nuovo profilo di arrotondamento', 'New rounding profile', 'Neues Rundungsprofil', 'Nouveau profil d’arrondi'],
            'FXP.UI.profiles.edit' => ['Modifica profilo di arrotondamento', 'Edit rounding profile', 'Rundungsprofil bearbeiten', 'Modifier le profil d’arrondi'],
            'FXP.UI.profiles.view' => ['Profilo di arrotondamento fornito', 'Shipped rounding profile', 'Mitgeliefertes Rundungsprofil', 'Profil d’arrondi fourni'],
            'FXP.UI.profiles.shipped' => ['Fornito', 'Shipped', 'Mitgeliefert', 'Fourni'],
            'FXP.UI.profiles.deleteConfirm' => ['Eliminare il profilo? Non deve essere usato da alcun listino.', 'Delete the profile? No price list may use it.', 'Das Profil löschen? Keine Preisliste darf es verwenden.', 'Supprimer le profil ? Aucune liste de prix ne doit l’utiliser.'],
            'FXP.UI.profiles.tiers' => ['Fasce di prezzo', 'Price tiers', 'Preisstufen', 'Paliers de prix'],
            'FXP.UI.profiles.tiersHint' => ['Ogni fascia vale da un importo fino a un altro (l’ultima può restare aperta). Fuori dalle fasce vale la regola di base.', 'Each tier applies from one amount up to another (the last one may stay open). Outside the tiers the base rule applies.', 'Jede Stufe gilt von einem Betrag bis zu einem anderen (die letzte darf offen bleiben). Ausserhalb der Stufen gilt die Basisregel.', 'Chaque palier s’applique d’un montant à un autre (le dernier peut rester ouvert). En dehors des paliers, la règle de base s’applique.'],
            'FXP.UI.profiles.tiersInvalid' => ['Le fasce devono essere in ordine, senza sovrapposizioni, con il limite superiore maggiore dell’inferiore e un passo per la strategia a passo personalizzato.', 'The tiers must be in order and not overlap, each upper bound above its lower bound, with a step for the custom step strategy.', 'Die Stufen müssen geordnet sein und sich nicht überschneiden, jede Obergrenze über ihrer Untergrenze, mit einer Schrittweite für die eigene Schrittweite.', 'Les paliers doivent être ordonnés et ne pas se chevaucher, chaque limite haute au-dessus de sa limite basse, avec un pas pour la stratégie à pas personnalisé.'],
            'FXP.UI.profiles.tierFrom' => ['Da importo', 'From amount', 'Ab Betrag', 'À partir de'],
            'FXP.UI.profiles.tierTo' => ['Fino a importo', 'Up to amount', 'Bis Betrag', 'Jusqu’à'],
            'FXP.UI.profiles.addTier' => ['Aggiungi fascia', 'Add tier', 'Stufe hinzufügen', 'Ajouter un palier'],
            'FXP.UI.profiles.inheritDirection' => ['Come la regola di base', 'As the base rule', 'Wie die Basisregel', 'Comme la règle de base'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tester(): array
    {
        return [
            'FXP.UI.tester.title' => ['Prova di arrotondamento', 'Live rounding tester', 'Rundungstest', 'Test d’arrondi'],
            'FXP.UI.tester.amount' => ['Importo da provare', 'Amount to try', 'Zu testender Betrag', 'Montant à tester'],
            'FXP.UI.tester.hint' => ['Digita un importo: il risultato si aggiorna mentre scrivi.', 'Type an amount: the result updates as you type.', 'Geben Sie einen Betrag ein: Das Ergebnis aktualisiert sich beim Tippen.', 'Saisissez un montant : le résultat se met à jour pendant la saisie.'],
            'FXP.UI.tester.raw' => ['Importo grezzo', 'Raw amount', 'Rohbetrag', 'Montant brut'],
            'FXP.UI.tester.rounded' => ['Importo arrotondato', 'Rounded amount', 'Gerundeter Betrag', 'Montant arrondi'],
            'FXP.UI.tester.delta' => ['Differenza', 'Difference', 'Differenz', 'Différence'],
            'FXP.UI.tester.strategy' => ['Strategia applicata', 'Strategy applied', 'Angewandte Strategie', 'Stratégie appliquée'],
            'FXP.UI.tester.tierApplied' => ['Fascia di prezzo', 'Price tier', 'Preisstufe', 'Palier de prix'],
            'FXP.UI.tester.empty' => ['Inserisci un importo per vedere il risultato.', 'Enter an amount to see the result.', 'Geben Sie einen Betrag ein, um das Ergebnis zu sehen.', 'Saisissez un montant pour voir le résultat.'],
            'FXP.UI.tester.pickProfile' => ['Scegli un profilo di arrotondamento per provarlo con un importo.', 'Choose a rounding profile to try it with an amount.', 'Wählen Sie ein Rundungsprofil, um es mit einem Betrag zu testen.', 'Choisissez un profil d’arrondi pour l’essayer avec un montant.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function banner(): array
    {
        return [
            'FXP.UI.banner.title' => ['Il cambio {pair} è fuori corridoio per il listino {code}', 'The {pair} rate is outside the corridor for price list {code}', 'Der Kurs {pair} liegt für die Preisliste {code} ausserhalb des Korridors', 'Le taux {pair} est hors du corridor pour la liste de prix {code}'],
            'FXP.UI.banner.textAbove' => ['Da {days} giorni consecutivi il tasso spot supera il limite superiore (scostamento {deviation}). Si propone di riprezzare il listino.', 'For {days} consecutive days the spot rate has been above the upper bound (deviation {deviation}). Repricing the price list is proposed.', 'Seit {days} aufeinanderfolgenden Tagen liegt der Kassakurs über der Obergrenze (Abweichung {deviation}). Eine Neupreisung der Preisliste wird vorgeschlagen.', 'Depuis {days} jours consécutifs, le taux au comptant dépasse la limite haute (écart {deviation}). Il est proposé de retarifer la liste de prix.'],
            'FXP.UI.banner.textBelow' => ['Da {days} giorni consecutivi il tasso spot è sotto il limite inferiore (scostamento {deviation}). Si propone di riprezzare il listino.', 'For {days} consecutive days the spot rate has been below the lower bound (deviation {deviation}). Repricing the price list is proposed.', 'Seit {days} aufeinanderfolgenden Tagen liegt der Kassakurs unter der Untergrenze (Abweichung {deviation}). Eine Neupreisung der Preisliste wird vorgeschlagen.', 'Depuis {days} jours consécutifs, le taux au comptant est sous la limite basse (écart {deviation}). Il est proposé de retarifer la liste de prix.'],
            'FXP.UI.banner.days' => ['Giorni fuori corridoio', 'Days outside the corridor', 'Tage ausserhalb des Korridors', 'Jours hors du corridor'],
            'FXP.UI.banner.deviation' => ['Scostamento', 'Deviation', 'Abweichung', 'Écart'],
            'FXP.UI.banner.reference' => ['Tasso di riferimento', 'Reference rate', 'Referenzkurs', 'Taux de référence'],
            'FXP.UI.banner.spot' => ['Tasso spot rilevato', 'Detected spot rate', 'Erfasster Kassakurs', 'Taux au comptant constaté'],
            'FXP.UI.banner.proposed' => ['Nuovo tasso proposto', 'Proposed new rate', 'Vorgeschlagener neuer Kurs', 'Nouveau taux proposé'],
            'FXP.UI.banner.reprice' => ['Avvia il riprezzamento guidato', 'Start guided repricing', 'Geführte Neupreisung starten', 'Lancer la retarification guidée'],
            'FXP.UI.banner.dismiss' => ['Scarta la proposta', 'Dismiss the proposal', 'Vorschlag verwerfen', 'Écarter la proposition'],
            'FXP.UI.banner.dismissConfirm' => ['Scartare la proposta? I prezzi restano invariati.', 'Dismiss the proposal? The prices stay as they are.', 'Den Vorschlag verwerfen? Die Preise bleiben unverändert.', 'Écarter la proposition ? Les prix restent inchangés.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wizard(): array
    {
        return [
            'FXP.UI.wizard.title' => ['Riprezzamento guidato del listino', 'Guided repricing of the price list', 'Geführte Neupreisung der Preisliste', 'Retarification guidée de la liste de prix'],
            'FXP.UI.wizard.step1' => ['Scostamento e nuovo tasso', 'Deviation and new rate', 'Abweichung und neuer Kurs', 'Écart et nouveau taux'],
            'FXP.UI.wizard.step2' => ['Anteprima dell’impatto', 'Impact preview', 'Auswirkungsvorschau', 'Aperçu de l’impact'],
            'FXP.UI.wizard.step3' => ['Conferma e applicazione', 'Confirm and apply', 'Bestätigen und anwenden', 'Confirmer et appliquer'],
            'FXP.UI.wizard.currentRate' => ['Tasso ancorato attuale', 'Current pegged rate', 'Aktueller gekoppelter Kurs', 'Taux ancré actuel'],
            'FXP.UI.wizard.newRate' => ['Nuovo tasso di cambio', 'New exchange rate', 'Neuer Wechselkurs', 'Nouveau taux de change'],
            'FXP.UI.wizard.useProposed' => ['Usa il tasso proposto', 'Use the proposed rate', 'Vorgeschlagenen Kurs übernehmen', 'Utiliser le taux proposé'],
            'FXP.UI.wizard.showImpact' => ['Mostra l’impatto', 'Show the impact', 'Auswirkung anzeigen', 'Afficher l’impact'],
            'FXP.UI.wizard.preserveOverrides' => ['Mantieni i prezzi modificati a mano', 'Preserve manual overrides', 'Manuelle Anpassungen beibehalten', 'Conserver les dérogations manuelles'],
            'FXP.UI.wizard.preserveHint' => ['Se disattivato, anche i prezzi con override manuale sono ricalcolati con il nuovo tasso.', 'When off, the prices with a manual override are recalculated at the new rate too.', 'Wenn deaktiviert, werden auch Preise mit manueller Anpassung mit dem neuen Kurs neu berechnet.', 'Si désactivé, les prix avec dérogation manuelle sont eux aussi recalculés au nouveau taux.'],
            'FXP.UI.wizard.sumTotal' => ['Articoli del listino', 'Items in the list', 'Artikel der Liste', 'Articles de la liste'],
            'FXP.UI.wizard.sumUpdated' => ['Aggiornati', 'Updated', 'Aktualisiert', 'Mis à jour'],
            'FXP.UI.wizard.sumPreserved' => ['Override mantenuti', 'Overrides preserved', 'Anpassungen beibehalten', 'Dérogations conservées'],
            'FXP.UI.wizard.sumRecalculated' => ['Override ricalcolati', 'Overrides recalculated', 'Anpassungen neu berechnet', 'Dérogations recalculées'],
            'FXP.UI.wizard.sumBreaches' => ['Righe sotto il margine minimo', 'Lines below the minimum margin', 'Zeilen unter der Mindestmarge', 'Lignes sous la marge minimale'],
            'FXP.UI.wizard.sumAverage' => ['Variazione media', 'Average change', 'Durchschnittliche Veränderung', 'Variation moyenne'],
            'FXP.UI.wizard.breachWarning' => ['Con il nuovo tasso {count} articoli scendono sotto il margine minimo.', 'At the new rate {count} items fall below the minimum margin.', 'Mit dem neuen Kurs fallen {count} Artikel unter die Mindestmarge.', 'Au nouveau taux, {count} articles passent sous la marge minimale.'],
            'FXP.UI.wizard.noRows' => ['Nessun articolo da riprezzare.', 'No items to reprice.', 'Keine Artikel neu zu bepreisen.', 'Aucun article à retarifer.'],
            'FXP.UI.wizard.confirmTitle' => ['Applicare il nuovo tasso?', 'Apply the new rate?', 'Neuen Kurs anwenden?', 'Appliquer le nouveau taux ?'],
            'FXP.UI.wizard.confirmText' => ['Il listino {code} passa dal tasso {from} al tasso {to}. Sono interessati {count} articoli; il corridoio di riferimento si riallinea al nuovo tasso.', 'Price list {code} moves from rate {from} to rate {to}. {count} items are affected; the reference corridor realigns to the new rate.', 'Die Preisliste {code} wechselt von Kurs {from} auf Kurs {to}. {count} Artikel sind betroffen; der Referenzkorridor richtet sich am neuen Kurs aus.', 'La liste de prix {code} passe du taux {from} au taux {to}. {count} articles sont concernés ; le corridor de référence se réaligne sur le nouveau taux.'],
            'FXP.UI.wizard.confirmPreserve' => ['I prezzi con override manuale restano invariati.', 'The prices with a manual override stay unchanged.', 'Preise mit manueller Anpassung bleiben unverändert.', 'Les prix avec dérogation manuelle restent inchangés.'],
            'FXP.UI.wizard.confirmRecalculate' => ['Anche i prezzi con override manuale sono ricalcolati.', 'The prices with a manual override are recalculated too.', 'Auch Preise mit manueller Anpassung werden neu berechnet.', 'Les prix avec dérogation manuelle sont eux aussi recalculés.'],
            'FXP.UI.wizard.apply' => ['Applica il riprezzamento', 'Apply the repricing', 'Neupreisung anwenden', 'Appliquer la retarification'],
            'FXP.UI.wizard.resultTitle' => ['Riprezzamento applicato', 'Repricing applied', 'Neupreisung angewendet', 'Retarification appliquée'],
            'FXP.UI.wizard.resultText' => ['Nuovo tasso {rate}: {count} articoli aggiornati. Il contatore dei giorni fuori corridoio è stato azzerato.', 'New rate {rate}: {count} items updated. The days-outside-corridor counter was reset.', 'Neuer Kurs {rate}: {count} Artikel aktualisiert. Der Zähler der Tage ausserhalb des Korridors wurde zurückgesetzt.', 'Nouveau taux {rate} : {count} articles mis à jour. Le compteur de jours hors du corridor a été remis à zéro.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function guard(): array
    {
        return [
            'FXP.UI.guard.title' => ['Protezione del margine', 'Margin protection', 'Margenschutz', 'Protection de la marge'],
            'FXP.UI.guard.line' => ['Riga', 'Line', 'Zeile', 'Ligne'],
            'FXP.UI.guard.sellingPrice' => ['Prezzo netto di vendita', 'Net selling price', 'Nettoverkaufspreis', 'Prix de vente net'],
            'FXP.UI.guard.supplierCost' => ['Costo fornitore', 'Supplier cost', 'Lieferantenkosten', 'Coût fournisseur'],
            'FXP.UI.guard.costBasis' => ['Base del costo', 'Cost basis', 'Kostenbasis', 'Base du coût'],
            'FXP.UI.guard.spotRate' => ['Tasso spot applicato', 'Spot rate applied', 'Angewandter Kassakurs', 'Taux au comptant appliqué'],
            'FXP.UI.guard.spotDate' => ['Data e fonte del tasso', 'Rate date and source', 'Datum und Quelle des Kurses', 'Date et source du taux'],
            'FXP.UI.guard.convertedCost' => ['Costo convertito', 'Converted cost', 'Umgerechnete Kosten', 'Coût converti'],
            'FXP.UI.guard.realMargin' => ['Margine reale', 'Real margin', 'Reale Marge', 'Marge réelle'],
            'FXP.UI.guard.requiredMargin' => ['Margine minimo richiesto', 'Minimum margin required', 'Geforderte Mindestmarge', 'Marge minimale requise'],
            'FXP.UI.guard.thresholdSource' => ['Origine della soglia', 'Threshold source', 'Quelle der Schwelle', 'Origine du seuil'],
            'FXP.UI.guard.breakdownTitle' => ['Conversione del costo e margine', 'Cost conversion and margin', 'Kostenumrechnung und Marge', 'Conversion du coût et marge'],
            'FXP.UI.guard.showBreakdown' => ['Dettaglio', 'Details', 'Details', 'Détails'],
            'FXP.UI.guard.noReason' => ['Margine non calcolabile.', 'The margin cannot be calculated.', 'Die Marge kann nicht berechnet werden.', 'La marge ne peut pas être calculée.'],
            'FXP.UI.guard.blockedTitle' => ['{count} righe sotto il margine minimo: il documento è bloccato', '{count} lines below the minimum margin: the document is blocked', '{count} Zeilen unter der Mindestmarge: Das Dokument ist gesperrt', '{count} lignes sous la marge minimale : le document est bloqué'],
            'FXP.UI.guard.blockedManager' => ['Approvazione, accettazione e conferma sono disabilitate. Puoi sbloccare il documento indicando il motivo.', 'Approval, acceptance and confirmation are disabled. You can unlock the document by giving a reason.', 'Genehmigung, Annahme und Bestätigung sind deaktiviert. Sie können das Dokument unter Angabe einer Begründung freigeben.', 'L’approbation, l’acceptation et la confirmation sont désactivées. Vous pouvez débloquer le document en indiquant un motif.'],
            'FXP.UI.guard.managerRequired' => ['Approvazione, accettazione e conferma sono disabilitate: serve lo sblocco di un responsabile con il permesso di approvare le deroghe di margine.', 'Approval, acceptance and confirmation are disabled: a manager with the permission to approve margin overrides must unlock the document.', 'Genehmigung, Annahme und Bestätigung sind deaktiviert: Eine Führungskraft mit der Berechtigung für Margenfreigaben muss das Dokument freigeben.', 'L’approbation, l’acceptation et la confirmation sont désactivées : un responsable autorisé à approuver les dérogations de marge doit débloquer le document.'],
            'FXP.UI.guard.unlockButton' => ['Sblocco margine del responsabile', 'Manager margin unlock', 'Margenfreigabe durch die Leitung', 'Déblocage de marge par le responsable'],
            'FXP.UI.guard.unlockTitle' => ['Sblocca il documento sotto il margine minimo', 'Unlock the document below the minimum margin', 'Dokument unter der Mindestmarge freigeben', 'Débloquer le document sous la marge minimale'],
            'FXP.UI.guard.unlockText' => ['Lo sblocco vale per {count} righe sotto il margine minimo ed è registrato con il tuo nome e il motivo.', 'The unlock covers {count} lines below the minimum margin and is recorded with your name and the reason.', 'Die Freigabe gilt für {count} Zeilen unter der Mindestmarge und wird mit Ihrem Namen und der Begründung protokolliert.', 'Le déblocage couvre {count} lignes sous la marge minimale et est enregistré avec votre nom et le motif.'],
            'FXP.UI.guard.reasonLabel' => ['Motivo dello sblocco', 'Reason for the unlock', 'Begründung der Freigabe', 'Motif du déblocage'],
            'FXP.UI.guard.reasonHint' => ['Almeno {min} caratteri ({count} inseriti).', 'At least {min} characters ({count} entered).', 'Mindestens {min} Zeichen ({count} eingegeben).', 'Au moins {min} caractères ({count} saisis).'],
            'FXP.UI.guard.unlockConfirm' => ['Sblocca', 'Unlock', 'Freigeben', 'Débloquer'],
            'FXP.UI.guard.unlocked' => ['Documento sbloccato: puoi procedere.', 'Document unlocked: you can proceed.', 'Dokument freigegeben: Sie können fortfahren.', 'Document débloqué : vous pouvez poursuivre.'],
        ];
    }
}
