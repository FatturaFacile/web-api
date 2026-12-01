<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the automated ISO 9001 vendor rating of the supplier portal (namespace VENDOR_RATING.*): dashboard,
 * scorecard, snapshot history, profile form (weights and thresholds), the supplier-side rating page with improvement hints,
 * the tier and KPI texts and the codes the API reports (VENDOR_RATING.ERROR.<CODE>, VENDOR_RATING.HINT.<CODE>).
 * Each entry is [it, en, de, fr]; placeholders use {name}. Legal and regulatory acronyms (OTIF, NCR, ISO 9001) stay untranslated.
 */
final class VendorRatingFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            // Back office additions (issue #453, frontend back office screens).
            'VENDOR_RATING.FILTER.SORT_BY' => ['Ordina per', 'Sort by', 'Sortieren nach', 'Trier par'],
            'VENDOR_RATING.PAGE.TITLE' => ['Valutazione fornitori', 'Vendor rating', 'Lieferantenbewertung', 'Évaluation des fournisseurs'],
            'VENDOR_RATING.PAGE.SUBTITLE' => ['Valutazione automatica ISO 9001 su consegne, qualità, prezzo e conformità', 'Automated ISO 9001 rating of delivery, quality, price and compliance', 'Automatische ISO-9001-Bewertung von Lieferung, Qualität, Preis und Compliance', 'Évaluation automatique ISO 9001 de la livraison, de la qualité, du prix et de la conformité'],
            'VENDOR_RATING.DASHBOARD.TITLE' => ['Cruscotto valutazione fornitori', 'Vendor rating dashboard', 'Dashboard Lieferantenbewertung', 'Tableau de bord de l’évaluation des fournisseurs'],
            'VENDOR_RATING.DASHBOARD.DISTRIBUTION' => ['Distribuzione per classe', 'Distribution by class', 'Verteilung nach Klasse', 'Répartition par classe'],
            'VENDOR_RATING.DASHBOARD.EMPTY' => ['Nessun fornitore corrisponde ai filtri.', 'No supplier matches the filters.', 'Kein Lieferant entspricht den Filtern.', 'Aucun fournisseur ne correspond aux filtres.'],
            'VENDOR_RATING.SCORECARD.TITLE' => ['Scheda di valutazione', 'Scorecard', 'Bewertungsbogen', 'Fiche d’évaluation'],
            'VENDOR_RATING.SCORECARD.NOT_RATED' => ['Questo fornitore non è ancora stato valutato: mancano dati su consegne, qualità e prezzi.', 'This supplier has not been rated yet: there is no delivery, quality or price data.', 'Dieser Lieferant wurde noch nicht bewertet: Es liegen keine Liefer-, Qualitäts- oder Preisdaten vor.', 'Ce fournisseur n’a pas encore été évalué : aucune donnée de livraison, de qualité ou de prix.'],
            'VENDOR_RATING.SCORECARD.BREAKDOWN' => ['Dettaglio dei KPI', 'KPI breakdown', 'KPI-Aufschlüsselung', 'Détail des KPI'],
            'VENDOR_RATING.SCORECARD.PERIOD' => ['Periodo valutato: dal {from} al {to}', 'Rated period: {from} to {to}', 'Bewerteter Zeitraum: {from} bis {to}', 'Période évaluée : du {from} au {to}'],
            'VENDOR_RATING.SCORECARD.BLOCKING' => ['Blocchi di conformità', 'Compliance blocks', 'Compliance-Sperren', 'Blocages de conformité'],
            'VENDOR_RATING.TREND.TITLE' => ['Andamento nel tempo', 'Trend over time', 'Verlauf im Zeitverlauf', 'Évolution dans le temps'],
            'VENDOR_RATING.TREND.EMPTY' => ['Lo storico si forma dopo il primo calcolo.', 'The history builds up after the first calculation.', 'Der Verlauf entsteht nach der ersten Berechnung.', 'L’historique se construit après le premier calcul.'],
            'VENDOR_RATING.HISTORY.TITLE' => ['Storico delle valutazioni', 'Rating history', 'Bewertungsverlauf', 'Historique des évaluations'],
            'VENDOR_RATING.COLUMN.SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'VENDOR_RATING.COLUMN.CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'VENDOR_RATING.COLUMN.SCORE' => ['Punteggio', 'Score', 'Punktzahl', 'Score'],
            'VENDOR_RATING.COLUMN.TIER' => ['Classe', 'Class', 'Klasse', 'Classe'],
            'VENDOR_RATING.COLUMN.DELTA' => ['Variazione', 'Change', 'Veränderung', 'Variation'],
            'VENDOR_RATING.COLUMN.PREVIOUS_TIER' => ['Classe precedente', 'Previous class', 'Vorherige Klasse', 'Classe précédente'],
            'VENDOR_RATING.COLUMN.UPDATED' => ['Aggiornata il', 'Updated on', 'Aktualisiert am', 'Mise à jour le'],
            'VENDOR_RATING.COLUMN.TRIGGER' => ['Origine', 'Source', 'Auslöser', 'Origine'],
            'VENDOR_RATING.COLUMN.PERIOD_END' => ['Fine periodo', 'Period end', 'Periodenende', 'Fin de période'],
            'VENDOR_RATING.COLUMN.BLOCKING' => ['Blocchi', 'Blocks', 'Sperren', 'Blocages'],
            'VENDOR_RATING.FILTER.SEARCH' => ['Cerca per nome o codice', 'Search by name or code', 'Nach Name oder Code suchen', 'Rechercher par nom ou code'],
            'VENDOR_RATING.FILTER.TIER' => ['Classe', 'Class', 'Klasse', 'Classe'],
            'VENDOR_RATING.FILTER.ALL_TIERS' => ['Tutte le classi', 'All classes', 'Alle Klassen', 'Toutes les classes'],
            'VENDOR_RATING.FILTER.MIN_SCORE' => ['Punteggio minimo', 'Minimum score', 'Mindestpunktzahl', 'Score minimum'],
            'VENDOR_RATING.FILTER.MAX_SCORE' => ['Punteggio massimo', 'Maximum score', 'Höchstpunktzahl', 'Score maximum'],
            'VENDOR_RATING.FILTER.TRIGGER' => ['Origine del calcolo', 'Calculation source', 'Berechnungsauslöser', 'Origine du calcul'],
            'VENDOR_RATING.SORT.SCORE' => ['Punteggio', 'Score', 'Punktzahl', 'Score'],
            'VENDOR_RATING.SORT.NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'VENDOR_RATING.SORT.TIER' => ['Classe', 'Class', 'Klasse', 'Classe'],
            'VENDOR_RATING.SORT.DELTA' => ['Variazione', 'Change', 'Veränderung', 'Variation'],
            'VENDOR_RATING.SORT.COMPUTED_AT' => ['Data di calcolo', 'Calculation date', 'Berechnungsdatum', 'Date de calcul'],
            'VENDOR_RATING.ACTION.RECALCULATE' => ['Ricalcola', 'Recalculate', 'Neu berechnen', 'Recalculer'],
            'VENDOR_RATING.ACTION.RECALCULATE_ALL' => ['Ricalcola tutti', 'Recalculate all', 'Alle neu berechnen', 'Tout recalculer'],
            'VENDOR_RATING.ACTION.RECALCULATE_ALL_CONFIRM' => ['Ricalcolare la valutazione di tutti i fornitori? L’operazione viene eseguita in background.', 'Recalculate the rating of every supplier? It runs in the background.', 'Die Bewertung aller Lieferanten neu berechnen? Der Vorgang läuft im Hintergrund.', 'Recalculer l’évaluation de tous les fournisseurs ? L’opération s’exécute en arrière-plan.'],
            'VENDOR_RATING.ACTION.RECALCULATE_QUEUED' => ['Ricalcolo avviato per {count} fornitori.', 'Recalculation started for {count} suppliers.', 'Neuberechnung für {count} Lieferanten gestartet.', 'Recalcul lancé pour {count} fournisseurs.'],
            'VENDOR_RATING.ACTION.RECALCULATED' => ['Valutazione ricalcolata.', 'Rating recalculated.', 'Bewertung neu berechnet.', 'Évaluation recalculée.'],
            'VENDOR_RATING.ACTION.VIEW_SCORECARD' => ['Apri la scheda', 'Open the scorecard', 'Bewertungsbogen öffnen', 'Ouvrir la fiche'],
            'VENDOR_RATING.ACTION.SAVE' => ['Salva profilo', 'Save profile', 'Profil speichern', 'Enregistrer le profil'],
            'VENDOR_RATING.ACTION.RESET_DEFAULTS' => ['Ripristina i valori predefiniti', 'Restore the defaults', 'Standardwerte wiederherstellen', 'Rétablir les valeurs par défaut'],
            'VENDOR_RATING.ACTION.SAVED' => ['Profilo di valutazione salvato.', 'Rating profile saved.', 'Bewertungsprofil gespeichert.', 'Profil d’évaluation enregistré.'],
            'VENDOR_RATING.TIER.A.NAME' => ['Classe A', 'Class A', 'Klasse A', 'Classe A'],
            'VENDOR_RATING.TIER.A.MEANING' => ['Fornitore preferenziale / strategico', 'Preferred / strategic supplier', 'Bevorzugter / strategischer Lieferant', 'Fournisseur préféré / stratégique'],
            'VENDOR_RATING.TIER.B.NAME' => ['Classe B', 'Class B', 'Klasse B', 'Classe B'],
            'VENDOR_RATING.TIER.B.MEANING' => ['Fornitore qualificato / standard', 'Qualified / standard supplier', 'Qualifizierter / Standardlieferant', 'Fournisseur qualifié / standard'],
            'VENDOR_RATING.TIER.C.NAME' => ['Classe C', 'Class C', 'Klasse C', 'Classe C'],
            'VENDOR_RATING.TIER.C.MEANING' => ['Condizionato / sotto osservazione', 'Conditional / under observation', 'Bedingt / unter Beobachtung', 'Conditionnel / sous observation'],
            'VENDOR_RATING.TIER.BLOCKED.NAME' => ['Bloccato', 'Blocked', 'Gesperrt', 'Bloqué'],
            'VENDOR_RATING.TIER.BLOCKED.MEANING' => ['Punteggio sotto il minimo o blocco critico di conformità', 'Score below the minimum or a critical compliance block', 'Punktzahl unter dem Minimum oder kritische Compliance-Sperre', 'Score sous le minimum ou blocage critique de conformité'],
            'VENDOR_RATING.TIER.UNRATED.NAME' => ['Non valutato', 'Not rated', 'Nicht bewertet', 'Non évalué'],
            'VENDOR_RATING.TIER.UNRATED.MEANING' => ['Dati insufficienti per calcolare un punteggio', 'Not enough data to compute a score', 'Zu wenig Daten für eine Punktzahl', 'Données insuffisantes pour calculer un score'],
            'VENDOR_RATING.TRIGGER.EVENT' => ['Evento', 'Event', 'Ereignis', 'Événement'],
            'VENDOR_RATING.TRIGGER.SCHEDULED' => ['Pianificato', 'Scheduled', 'Geplant', 'Planifié'],
            'VENDOR_RATING.TRIGGER.MANUAL' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'VENDOR_RATING.KPI.DELIVERY.NAME' => ['Puntualità di consegna (OTIF)', 'Delivery punctuality (OTIF)', 'Liefertreue (OTIF)', 'Ponctualité de livraison (OTIF)'],
            'VENDOR_RATING.KPI.DELIVERY.DESCRIPTION' => ['Righe d’ordine consegnate in tempo e per intero rispetto a data e quantità promesse.', 'Order lines delivered on time and in full against the promised date and quantity.', 'Pünktlich und vollständig gelieferte Bestellzeilen gegenüber zugesagtem Termin und zugesagter Menge.', 'Lignes de commande livrées à temps et en totalité par rapport à la date et à la quantité promises.'],
            'VENDOR_RATING.KPI.DELIVERY.TOOLTIP' => ['Una riga conta come puntuale e completa se entro la data promessa è arrivata almeno la quantità promessa. Le righe non ancora scadute non vengono giudicate.', 'A line counts as on time and in full when at least the promised quantity arrived by the promised date. Lines not yet due are not judged.', 'Eine Zeile gilt als pünktlich und vollständig, wenn bis zum zugesagten Termin mindestens die zugesagte Menge eingetroffen ist. Noch nicht fällige Zeilen werden nicht bewertet.', 'Une ligne est à temps et complète si au moins la quantité promise est arrivée à la date promise. Les lignes pas encore échues ne sont pas jugées.'],
            'VENDOR_RATING.KPI.QUALITY.NAME' => ['Qualità della merce in ingresso', 'Incoming goods quality', 'Qualität der Wareneingänge', 'Qualité des marchandises reçues'],
            'VENDOR_RATING.KPI.QUALITY.DESCRIPTION' => ['Merce accettata dopo il controllo, ridotta dai rapporti di non conformità (NCR).', 'Goods accepted after inspection, reduced by non-conformity reports (NCR).', 'Nach der Prüfung angenommene Ware, vermindert durch Abweichungsberichte (NCR).', 'Marchandises acceptées après contrôle, réduites par les rapports de non-conformité (NCR).'],
            'VENDOR_RATING.KPI.QUALITY.TOOLTIP' => ['Parte dalla quota di merce accettata e sottrae punti per ogni NCR del periodo: 2 (minore), 5 (maggiore), 15 (critica), la metà se chiusa, massimo 50.', 'Starts from the accepted share of goods and deducts points per NCR of the period: 2 (minor), 5 (major), 15 (critical), half once closed, at most 50.', 'Ausgangspunkt ist der Anteil angenommener Ware; je NCR des Zeitraums werden Punkte abgezogen: 2 (gering), 5 (erheblich), 15 (kritisch), nach Abschluss die Hälfte, höchstens 50.', 'Part de la part de marchandises acceptées et retire des points par NCR de la période : 2 (mineure), 5 (majeure), 15 (critique), la moitié une fois clôturée, au plus 50.'],
            'VENDOR_RATING.KPI.PRICE.NAME' => ['Competitività di prezzo', 'Price competitiveness', 'Preiswettbewerbsfähigkeit', 'Compétitivité des prix'],
            'VENDOR_RATING.KPI.PRICE.DESCRIPTION' => ['Prezzi ordinati e fatturati rispetto a listino e ordine d’acquisto.', 'Ordered and invoiced prices against the price list and the purchase order.', 'Bestellte und fakturierte Preise gegenüber Preisliste und Bestellung.', 'Prix commandés et facturés par rapport au tarif et à la commande d’achat.'],
            'VENDOR_RATING.KPI.PRICE.TOOLTIP' => ['Media del confronto ordine/listino e del confronto fattura/ordine: un prezzo fatturato sopra l’ordinato abbassa il punteggio.', 'Average of the order against price list comparison and the invoice against order comparison: an invoiced price above the ordered one lowers the score.', 'Durchschnitt aus dem Vergleich Bestellung/Preisliste und Rechnung/Bestellung: Ein fakturierter Preis über dem bestellten senkt die Punktzahl.', 'Moyenne de la comparaison commande/tarif et facture/commande : un prix facturé supérieur au prix commandé abaisse le score.'],
            'VENDOR_RATING.KPI.COMPLIANCE.NAME' => ['Documenti e conformità', 'Documents and compliance', 'Dokumente und Compliance', 'Documents et conformité'],
            'VENDOR_RATING.KPI.COMPLIANCE.DESCRIPTION' => ['Documenti richiesti approvati e non scaduti.', 'Required documents that are approved and not expired.', 'Erforderliche Dokumente, die genehmigt und nicht abgelaufen sind.', 'Documents requis approuvés et non expirés.'],
            'VENDOR_RATING.KPI.COMPLIANCE.TOOLTIP' => ['Un documento obbligatorio mancante, respinto o scaduto con criticità bloccante porta il fornitore in classe Bloccato, qualunque sia il punteggio.', 'A missing, rejected or expired mandatory document with a blocking criticality puts the supplier in the Blocked class whatever the score.', 'Ein fehlendes, abgelehntes oder abgelaufenes Pflichtdokument mit sperrender Kritikalität setzt den Lieferanten unabhängig von der Punktzahl auf Gesperrt.', 'Un document obligatoire manquant, refusé ou expiré à criticité bloquante place le fournisseur en classe Bloqué, quel que soit le score.'],
            'VENDOR_RATING.KPI.VALUE' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'VENDOR_RATING.KPI.WEIGHT' => ['Peso configurato', 'Configured weight', 'Konfiguriertes Gewicht', 'Poids configuré'],
            'VENDOR_RATING.KPI.EFFECTIVE_WEIGHT' => ['Peso effettivo', 'Effective weight', 'Effektives Gewicht', 'Poids effectif'],
            'VENDOR_RATING.KPI.EFFECTIVE_WEIGHT_TOOLTIP' => ['I KPI senza dati sono esclusi e i pesi dei restanti vengono riproporzionati a 100.', 'KPIs without data are left out and the remaining weights are scaled back to 100.', 'KPIs ohne Daten entfallen und die übrigen Gewichte werden auf 100 hochgerechnet.', 'Les KPI sans données sont exclus et les poids restants sont ramenés à 100.'],
            'VENDOR_RATING.KPI.DATA_AVAILABLE' => ['Dati disponibili', 'Data available', 'Daten vorhanden', 'Données disponibles'],
            'VENDOR_RATING.KPI.NO_DATA' => ['Nessun dato: KPI escluso dal calcolo', 'No data: KPI left out of the calculation', 'Keine Daten: KPI aus der Berechnung ausgeschlossen', 'Aucune donnée : KPI exclu du calcul'],
            'VENDOR_RATING.SAMPLE.LINES' => ['Righe valutate', 'Lines judged', 'Bewertete Zeilen', 'Lignes évaluées'],
            'VENDOR_RATING.SAMPLE.ON_TIME_LINES' => ['Righe in tempo', 'Lines on time', 'Pünktliche Zeilen', 'Lignes à temps'],
            'VENDOR_RATING.SAMPLE.IN_FULL_LINES' => ['Righe complete', 'Lines in full', 'Vollständige Zeilen', 'Lignes complètes'],
            'VENDOR_RATING.SAMPLE.OTIF_LINES' => ['Righe in tempo e complete', 'Lines on time and in full', 'Pünktliche und vollständige Zeilen', 'Lignes à temps et complètes'],
            'VENDOR_RATING.SAMPLE.LATE_OR_SHORT_LINES' => ['Righe in ritardo o incomplete', 'Late or short lines', 'Verspätete oder unvollständige Zeilen', 'Lignes en retard ou incomplètes'],
            'VENDOR_RATING.SAMPLE.RECEIPT_LINES' => ['Righe di ricevimento', 'Receipt lines', 'Wareneingangszeilen', 'Lignes de réception'],
            'VENDOR_RATING.SAMPLE.INSPECTED_LINES' => ['Righe ispezionate', 'Inspected lines', 'Geprüfte Zeilen', 'Lignes contrôlées'],
            'VENDOR_RATING.SAMPLE.REJECTED_LINES' => ['Righe con scarti', 'Lines with rejects', 'Zeilen mit Ausschuss', 'Lignes avec rebuts'],
            'VENDOR_RATING.SAMPLE.REJECTED_LINES_PERCENT' => ['Righe con scarti (%)', 'Lines with rejects (%)', 'Zeilen mit Ausschuss (%)', 'Lignes avec rebuts (%)'],
            'VENDOR_RATING.SAMPLE.ACCEPTANCE_RATE' => ['Tasso di accettazione (%)', 'Acceptance rate (%)', 'Annahmequote (%)', 'Taux d’acceptation (%)'],
            'VENDOR_RATING.SAMPLE.NCR_COUNT' => ['Rapporti NCR', 'NCR reports', 'NCR-Berichte', 'Rapports NCR'],
            'VENDOR_RATING.SAMPLE.NCR_OPEN' => ['NCR aperti', 'Open NCR', 'Offene NCR', 'NCR ouverts'],
            'VENDOR_RATING.SAMPLE.NCR_PENALTY' => ['Penalità NCR (punti)', 'NCR penalty (points)', 'NCR-Abzug (Punkte)', 'Pénalité NCR (points)'],
            'VENDOR_RATING.SAMPLE.PRICED_ORDER_LINES' => ['Righe d’ordine con listino', 'Order lines with a price list', 'Bestellzeilen mit Preisliste', 'Lignes de commande avec tarif'],
            'VENDOR_RATING.SAMPLE.QUOTED_PRICE_SCORE' => ['Ordine rispetto al listino', 'Order against the price list', 'Bestellung gegenüber Preisliste', 'Commande par rapport au tarif'],
            'VENDOR_RATING.SAMPLE.INVOICE_LINES' => ['Righe fattura confrontate', 'Invoice lines compared', 'Verglichene Rechnungszeilen', 'Lignes de facture comparées'],
            'VENDOR_RATING.SAMPLE.INVOICED_PRICE_SCORE' => ['Fattura rispetto all’ordine', 'Invoice against the order', 'Rechnung gegenüber Bestellung', 'Facture par rapport à la commande'],
            'VENDOR_RATING.SAMPLE.COMPLETENESS_PERCENT' => ['Documenti validi (%)', 'Valid documents (%)', 'Gültige Dokumente (%)', 'Documents valides (%)'],
            'VENDOR_RATING.SAMPLE.BLOCKING_ISSUES' => ['Blocchi di conformità', 'Compliance blocks', 'Compliance-Sperren', 'Blocages de conformité'],
            'VENDOR_RATING.REASON.MISSING' => ['mancante', 'missing', 'nicht vorhanden', 'manquant'],
            'VENDOR_RATING.REASON.REJECTED' => ['respinto', 'rejected', 'abgelehnt', 'refusé'],
            'VENDOR_RATING.REASON.EXPIRED' => ['scaduto', 'expired', 'abgelaufen', 'expiré'],
            'VENDOR_RATING.PROFILE.TITLE' => ['Profilo di valutazione', 'Rating profile', 'Bewertungsprofil', 'Profil d’évaluation'],
            'VENDOR_RATING.PROFILE.INTRO' => ['Pesi dei KPI e soglie delle classi dell’azienda. Le valutazioni già calcolate mantengono il profilo con cui sono state calcolate.', 'KPI weights and class thresholds of the company. Ratings already computed keep the profile they were computed with.', 'KPI-Gewichte und Klassenschwellen des Unternehmens. Bereits berechnete Bewertungen behalten das Profil, mit dem sie berechnet wurden.', 'Poids des KPI et seuils des classes de l’entreprise. Les évaluations déjà calculées conservent le profil avec lequel elles ont été calculées.'],
            'VENDOR_RATING.PROFILE.WEIGHTS' => ['Pesi dei KPI (%)', 'KPI weights (%)', 'KPI-Gewichte (%)', 'Poids des KPI (%)'],
            'VENDOR_RATING.PROFILE.WEIGHT_TOTAL' => ['Totale pesi: {total}', 'Total weight: {total}', 'Gesamtgewicht: {total}', 'Poids total : {total}'],
            'VENDOR_RATING.PROFILE.THRESHOLDS' => ['Soglie delle classi (punteggio minimo)', 'Class thresholds (minimum score)', 'Klassenschwellen (Mindestpunktzahl)', 'Seuils des classes (score minimum)'],
            'VENDOR_RATING.PROFILE.THRESHOLD_A' => ['Classe A da', 'Class A from', 'Klasse A ab', 'Classe A à partir de'],
            'VENDOR_RATING.PROFILE.THRESHOLD_B' => ['Classe B da', 'Class B from', 'Klasse B ab', 'Classe B à partir de'],
            'VENDOR_RATING.PROFILE.THRESHOLD_C' => ['Classe C da', 'Class C from', 'Klasse C ab', 'Classe C à partir de'],
            'VENDOR_RATING.PROFILE.THRESHOLD_BLOCKED_HINT' => ['Sotto la soglia C il fornitore è Bloccato.', 'Below the class C threshold the supplier is Blocked.', 'Unterhalb der Schwelle für Klasse C ist der Lieferant gesperrt.', 'Sous le seuil de la classe C, le fournisseur est bloqué.'],
            'VENDOR_RATING.PROFILE.WINDOW' => ['Finestra mobile (mesi)', 'Rolling window (months)', 'Gleitendes Zeitfenster (Monate)', 'Fenêtre glissante (mois)'],
            'VENDOR_RATING.PROFILE.WINDOW_HINT' => ['Periodo di storico considerato nel calcolo, da 1 a 60 mesi.', 'Period of history used in the calculation, from 1 to 60 months.', 'Im der Berechnung berücksichtigter Zeitraum, 1 bis 60 Monate.', 'Période d’historique prise en compte dans le calcul, de 1 à 60 mois.'],
            'VENDOR_RATING.PROFILE.READ_ONLY' => ['Solo titolari, amministratori e responsabili acquisti possono modificare il profilo.', 'Only owners, administrators and procurement managers can change the profile.', 'Nur Inhaber, Administratoren und Einkaufsleiter können das Profil ändern.', 'Seuls les propriétaires, administrateurs et responsables achats peuvent modifier le profil.'],
            'VENDOR_RATING.VALIDATION.WEIGHTS_SUM' => ['I pesi devono sommare esattamente 100.', 'The weights must add up to exactly 100.', 'Die Gewichte müssen genau 100 ergeben.', 'Les poids doivent totaliser exactement 100.'],
            'VENDOR_RATING.VALIDATION.WEIGHT_RANGE' => ['Ogni peso deve essere compreso tra 0 e 100.', 'Every weight must be between 0 and 100.', 'Jedes Gewicht muss zwischen 0 und 100 liegen.', 'Chaque poids doit être compris entre 0 et 100.'],
            'VENDOR_RATING.VALIDATION.THRESHOLDS_ORDER' => ['Le soglie devono essere decrescenti: A sopra B sopra C, tutte sopra 0 e A al massimo 100.', 'Thresholds must descend: A above B above C, all above 0 and A at most 100.', 'Die Schwellen müssen absteigen: A über B über C, alle über 0 und A höchstens 100.', 'Les seuils doivent être décroissants : A au-dessus de B au-dessus de C, tous au-dessus de 0 et A au plus 100.'],
            'VENDOR_RATING.VALIDATION.WINDOW_RANGE' => ['La finestra deve essere compresa tra 1 e 60 mesi.', 'The window must be between 1 and 60 months.', 'Das Zeitfenster muss zwischen 1 und 60 Monaten liegen.', 'La fenêtre doit être comprise entre 1 et 60 mois.'],
            'VENDOR_RATING.ERROR.WEIGHTS_MUST_SUM_TO_100' => ['I pesi dei quattro KPI devono sommare esattamente 100.', 'The weights of the four KPIs must add up to exactly 100.', 'Die Gewichte der vier KPIs müssen genau 100 ergeben.', 'Les poids des quatre KPI doivent totaliser exactement 100.'],
            'VENDOR_RATING.ERROR.WEIGHT_OUT_OF_RANGE' => ['Ogni peso deve essere compreso tra 0 e 100.', 'Every weight must be between 0 and 100.', 'Jedes Gewicht muss zwischen 0 und 100 liegen.', 'Chaque poids doit être compris entre 0 et 100.'],
            'VENDOR_RATING.ERROR.THRESHOLDS_MUST_DESCEND' => ['Le soglie devono essere decrescenti: classe A sopra B sopra C, tutte sopra 0 e la classe A al massimo 100.', 'The thresholds must descend: tier A above tier B above tier C, all above 0 and tier A at most 100.', 'Die Schwellenwerte müssen absteigend sein: Klasse A über B über C, alle über 0 und Klasse A höchstens 100.', 'Les seuils doivent être décroissants : classe A au-dessus de B au-dessus de C, tous au-dessus de 0 et la classe A au plus 100.'],
            'VENDOR_RATING.ERROR.WINDOW_OUT_OF_RANGE' => ['La finestra mobile deve essere compresa tra 1 e 60 mesi.', 'The rolling window must be between 1 and 60 months.', 'Das gleitende Zeitfenster muss zwischen 1 und 60 Monaten liegen.', 'La fenêtre glissante doit être comprise entre 1 et 60 mois.'],
            'VENDOR_RATING.HINT.WEAKEST_KPI' => ['Il KPI che le costa più punti è «{kpi}» ({value} su 100, {points_lost} punti persi).', 'The KPI that costs you the most points is “{kpi}” ({value} out of 100, {points_lost} points lost).', 'Der KPI, der Sie die meisten Punkte kostet, ist „{kpi}“ ({value} von 100, {points_lost} Punkte verloren).', 'Le KPI qui vous coûte le plus de points est « {kpi} » ({value} sur 100, {points_lost} points perdus).'],
            'VENDOR_RATING.HINT.TIP_DELIVERY' => ['Consegni la quantità promessa entro la data promessa e confermi date e quantità sull’ordine.', 'Deliver the promised quantity by the promised date, and confirm dates and quantities on the order.', 'Liefern Sie die zugesagte Menge zum zugesagten Termin und bestätigen Sie Termine und Mengen auf der Bestellung.', 'Livrez la quantité promise à la date promise et confirmez les dates et quantités sur la commande.'],
            'VENDOR_RATING.HINT.TIP_QUALITY' => ['Riduca la merce scartata e i rapporti di non conformità: controlli la merce prima della spedizione.', 'Reduce rejected goods and non-conformity reports: check the goods before shipping.', 'Verringern Sie zurückgewiesene Ware und Abweichungsberichte: Prüfen Sie die Ware vor dem Versand.', 'Réduisez les marchandises refusées et les rapports de non-conformité : contrôlez la marchandise avant l’expédition.'],
            'VENDOR_RATING.HINT.TIP_PRICE' => ['Fatturi al prezzo unitario ordinato e mantenga aggiornato il listino.', 'Invoice at the ordered unit price and keep your price list up to date.', 'Fakturieren Sie zum bestellten Einzelpreis und halten Sie Ihre Preisliste aktuell.', 'Facturez au prix unitaire commandé et tenez votre tarif à jour.'],
            'VENDOR_RATING.HINT.TIP_COMPLIANCE' => ['Carichi i documenti mancanti o scaduti e li mantenga validi.', 'Upload the missing or expired documents and keep them valid.', 'Laden Sie fehlende oder abgelaufene Dokumente hoch und halten Sie sie gültig.', 'Téléversez les documents manquants ou expirés et gardez-les valides.'],
            'VENDOR_RATING.HINT.COMPLIANCE_BLOCKED' => ['Il suo fascicolo è bloccato: il documento obbligatorio «{document}» risulta {reason}.', 'Your dossier is blocked: the mandatory document “{document}” is {reason}.', 'Ihre Akte ist gesperrt: Das Pflichtdokument „{document}“ ist {reason}.', 'Votre dossier est bloqué : le document obligatoire « {document} » est {reason}.'],
            'VENDOR_RATING.HINT.DOCUMENT_EXPIRING' => ['Il documento «{document}» scade il {date} (tra {days} giorni): carichi il rinnovo.', 'The document “{document}” expires on {date} (in {days} days): upload the renewal.', 'Das Dokument „{document}“ läuft am {date} ab (in {days} Tagen): Laden Sie die Erneuerung hoch.', 'Le document « {document} » expire le {date} (dans {days} jours) : téléversez le renouvellement.'],
            'VENDOR_RATING.HINT.KEEP_UP' => ['Nessuna azione necessaria: continui così.', 'No action needed: keep up the good work.', 'Kein Handlungsbedarf: weiter so.', 'Aucune action nécessaire : continuez ainsi.'],
            'VENDOR_RATING.PORTAL.TITLE' => ['La mia valutazione', 'My rating', 'Meine Bewertung', 'Mon évaluation'],
            'VENDOR_RATING.PORTAL.INTRO' => ['Come valutiamo le nostre consegne con lei: consegne, qualità, prezzi e documenti.', 'How we rate our work together: delivery, quality, prices and documents.', 'So bewerten wir unsere Zusammenarbeit: Lieferung, Qualität, Preise und Dokumente.', 'Comment nous évaluons notre collaboration : livraison, qualité, prix et documents.'],
            'VENDOR_RATING.PORTAL.NOT_RATED' => ['Non ha ancora una valutazione: sarà disponibile dopo le prime consegne.', 'You have no rating yet: it will appear after the first deliveries.', 'Sie haben noch keine Bewertung: Sie erscheint nach den ersten Lieferungen.', 'Vous n’avez pas encore d’évaluation : elle apparaîtra après les premières livraisons.'],
            'VENDOR_RATING.PORTAL.HINTS_TITLE' => ['Come migliorare', 'How to improve', 'So verbessern Sie sich', 'Comment s’améliorer'],
            'VENDOR_RATING.PORTAL.THRESHOLDS_TITLE' => ['Soglie delle classi', 'Class thresholds', 'Klassenschwellen', 'Seuils des classes'],
            'VENDOR_RATING.SEVERITY.INFO' => ['Informazione', 'Information', 'Information', 'Information'],
            'VENDOR_RATING.SEVERITY.MEDIUM' => ['Da migliorare', 'To improve', 'Zu verbessern', 'À améliorer'],
            'VENDOR_RATING.SEVERITY.HIGH' => ['Priorità alta', 'High priority', 'Hohe Priorität', 'Priorité élevée'],
            'VENDOR_RATING.SEVERITY.CRITICAL' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
            'VENDOR_RATING.NOTIFICATION.DOWNGRADED.TITLE' => ['Valutazione fornitore in calo: {supplier}', 'Vendor rating dropped: {supplier}', 'Lieferantenbewertung gesunken: {supplier}', 'Évaluation fournisseur en baisse : {supplier}'],
            'VENDOR_RATING.NOTIFICATION.DOWNGRADED.BODY' => ['La valutazione di {supplier} è passata da {previous} a {tier} (punteggio {score}).', 'The rating of {supplier} changed from {previous} to {tier} (score {score}).', 'Die Bewertung von {supplier} hat sich von {previous} auf {tier} geändert (Punktzahl {score}).', 'L’évaluation de {supplier} est passée de {previous} à {tier} (score {score}).'],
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
