<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the securities, FX hedging and group treasury workspace (Mod 166): navigation, the FX risk dashboard with the sensitivity simulator, the
 * FX contracts with mark-to-market, allocation and entries, the securities portfolio (dossier titoli), group cash pooling with the ESTV safe harbour badges,
 * the Hamburg scalar statement and the quarterly liquidation, and the compliance pages (ESTV rates, audit trail, OIC 32 / FER 27 report, account mapping).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (OIC 32, FER 27, ESTV, AFC, SDI, AVS, IBAN, ISIN, ZBA) stay untranslated. Placeholders are written {name}.
 * Keys: NAV.FX_TREASURY*, PAGE_TITLE.FX_TREASURY*, FXH.<AREA>.*, the enumeration labels FXH.ENUM.<NAME>.<value> and the API error codes FXH.ERR.<code>.
 */
final class FxHedgingTreasuryFrontendTranslations
{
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
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::common(),
            self::risk(),
            self::sensitivity(),
            self::contracts(),
            self::securities(),
            self::pools(),
            self::compliance(),
            self::messages(),
            self::reportFields(),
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
            'NAV.FX_TREASURY' => ['Tesoreria, cambi e titoli', 'Treasury, FX and securities', 'Treasury, Devisen und Wertschriften', 'Trésorerie, change et titres'],
            'NAV.FX_TREASURY_RISK' => ['Rischio di cambio', 'FX risk', 'Währungsrisiko', 'Risque de change'],
            'NAV.FX_TREASURY_CONTRACTS' => ['Contratti derivati FX', 'FX derivative contracts', 'Devisenderivate', 'Contrats dérivés de change'],
            'NAV.FX_TREASURY_SECURITIES' => ['Dossier titoli', 'Securities portfolio', 'Wertschriftendepot', 'Portefeuille titres'],
            'NAV.FX_TREASURY_CASH_POOLS' => ['Cash pooling di gruppo', 'Group cash pooling', 'Konzern-Cash-Pooling', 'Cash pooling de groupe'],
            'NAV.FX_TREASURY_COMPLIANCE' => ['Conformità tesoreria', 'Treasury compliance', 'Treasury-Compliance', 'Conformité de la trésorerie'],
            'PAGE_TITLE.FX_TREASURY' => ['Tesoreria, coperture cambi e titoli', 'Treasury, FX hedging and securities', 'Treasury, Währungsabsicherung und Wertschriften', 'Trésorerie, couvertures de change et titres'],
            'PAGE_TITLE.FX_TREASURY_RISK' => ['Esposizione valutaria e rapporto di copertura', 'Currency exposure and hedge ratio', 'Währungsexposition und Absicherungsquote', 'Exposition en devises et ratio de couverture'],
            'PAGE_TITLE.FX_TREASURY_CONTRACTS' => ['Contratti forward, swap e collar su cambi (OIC 32 / FER 27)', 'FX forward, swap and collar contracts (OIC 32 / FER 27)', 'Devisentermin-, Swap- und Collar-Kontrakte (OIC 32 / FER 27)', 'Contrats à terme, swaps et collars de change (OIC 32 / FER 27)'],
            'PAGE_TITLE.FX_TREASURY_SECURITIES' => ['Titoli e investimenti di liquidità', 'Securities and liquidity investments', 'Wertschriften und Liquiditätsanlagen', 'Titres et placements de liquidités'],
            'PAGE_TITLE.FX_TREASURY_CASH_POOLS' => ['Tesoreria di gruppo e cash pooling', 'Group treasury and cash pooling', 'Konzerntreasury und Cash Pooling', 'Trésorerie de groupe et cash pooling'],
            'PAGE_TITLE.FX_TREASURY_COMPLIANCE' => ['Safe harbour ESTV, audit trail e report OIC 32 / FER 27', 'ESTV safe harbour, audit trail and OIC 32 / FER 27 report', 'ESTV-Safe-Harbour, Audit-Trail und Bericht OIC 32 / FER 27', 'Safe harbour AFC, piste d’audit et rapport OIC 32 / FER 27'],
            'FXH.TITLE' => ['Tesoreria, cambi e titoli', 'Treasury, FX and securities', 'Treasury, Devisen und Wertschriften', 'Trésorerie, change et titres'],
            'FXH.SUBTITLE' => ['Esposizione valutaria, coperture, dossier titoli e tesoreria di gruppo', 'Currency exposure, hedges, securities portfolio and group treasury', 'Währungsexposition, Absicherungen, Wertschriftendepot und Konzerntreasury', 'Exposition en devises, couvertures, portefeuille titres et trésorerie de groupe'],
            'FXH.NAV.RISK' => ['Rischio di cambio', 'FX risk', 'Währungsrisiko', 'Risque de change'],
            'FXH.NAV.CONTRACTS' => ['Contratti', 'Contracts', 'Kontrakte', 'Contrats'],
            'FXH.NAV.SECURITIES' => ['Dossier titoli', 'Securities', 'Wertschriften', 'Titres'],
            'FXH.NAV.CASH_POOLS' => ['Cash pooling', 'Cash pooling', 'Cash Pooling', 'Cash pooling'],
            'FXH.NAV.COMPLIANCE' => ['Conformità', 'Compliance', 'Compliance', 'Conformité'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'FXH.COMMON.REFRESH' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'FXH.COMMON.OPEN' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'FXH.COMMON.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'FXH.COMMON.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'FXH.COMMON.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'FXH.COMMON.REMOVE' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'FXH.COMMON.YES' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'FXH.COMMON.NO' => ['No', 'No', 'Nein', 'Non'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function risk(): array
    {
        return [
            'FXH.RISK.AS_OF' => ['Situazione al {date}', 'Position as of {date}', 'Stand per {date}', 'Situation au {date}'],
            'FXH.RISK.REPORTING_CURRENCY' => ['Valuta di rendicontazione: {currency}', 'Reporting currency: {currency}', 'Berichtswährung: {currency}', 'Monnaie de présentation : {currency}'],
            'FXH.RISK.NET_EXPOSURE' => ['Esposizione netta', 'Net exposure', 'Nettoexposition', 'Exposition nette'],
            'FXH.RISK.FORWARD_COVERAGE' => ['Copertura con forward', 'Forward coverage', 'Absicherung durch Termingeschäfte', 'Couverture à terme'],
            'FXH.RISK.UNCOVERED' => ['Esposizione scoperta', 'Uncovered exposure', 'Ungesicherte Exposition', 'Exposition non couverte'],
            'FXH.RISK.OVERALL_RATIO' => ['Rapporto di copertura complessivo', 'Overall hedge ratio', 'Gesamte Absicherungsquote', 'Ratio de couverture global'],
            'FXH.RISK.POLICY' => ['Politica: da {min}% a {max}%', 'Policy: {min}% to {max}%', 'Richtlinie: {min}% bis {max}%', 'Politique : de {min}% à {max}%'],
            'FXH.RISK.RATE_MISSING' => ['Manca il tasso di cambio {currency}: la valuta non è inclusa nei totali.', 'The {currency} exchange rate is missing: the currency is left out of the totals.', 'Der Wechselkurs {currency} fehlt: die Währung ist in den Summen nicht enthalten.', 'Le taux de change {currency} est absent : la devise n’est pas incluse dans les totaux.'],
            'FXH.RISK.ALERTS' => ['Avvisi di copertura', 'Hedge alerts', 'Absicherungshinweise', 'Alertes de couverture'],
            'FXH.RISK.ALERT_LINE' => ['{currency} {month}: {status} (rapporto {ratio}%)', '{currency} {month}: {status} (ratio {ratio}%)', '{currency} {month}: {status} (Quote {ratio}%)', '{currency} {month} : {status} (ratio {ratio}%)'],
            'FXH.RISK.MATRIX' => ['Esposizione mensile e copertura', 'Monthly exposure and hedge coverage', 'Monatliche Exposition und Absicherung', 'Exposition mensuelle et couverture'],
            'FXH.RISK.MONTH' => ['Mese', 'Month', 'Monat', 'Mois'],
            'FXH.RISK.BANK' => ['Saldi bancari', 'Bank balances', 'Bankguthaben', 'Soldes bancaires'],
            'FXH.RISK.RECEIVABLES' => ['Crediti e ordini attivi', 'Receivables and sales orders', 'Forderungen und Verkaufsaufträge', 'Créances et commandes clients'],
            'FXH.RISK.PAYABLES' => ['Debiti e ordini passivi', 'Payables and purchase orders', 'Verbindlichkeiten und Einkaufsaufträge', 'Dettes et commandes fournisseurs'],
            'FXH.RISK.NET' => ['Esposizione netta', 'Net exposure', 'Nettoexposition', 'Exposition nette'],
            'FXH.RISK.COVERAGE' => ['Copertura forward', 'Forward coverage', 'Termindeckung', 'Couverture à terme'],
            'FXH.RISK.UNCOVERED_COL' => ['Scoperto', 'Uncovered', 'Ungesichert', 'Non couvert'],
            'FXH.RISK.HEDGE_RATIO' => ['Rapporto di copertura', 'Hedge ratio', 'Absicherungsquote', 'Ratio de couverture'],
            'FXH.RISK.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'FXH.RISK.TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sensitivity(): array
    {
        return [
            'FXH.SENS.TITLE' => ['Simulatore di sensibilità del margine', 'Margin sensitivity simulator', 'Margen-Sensitivitätssimulator', 'Simulateur de sensibilité de la marge'],
            'FXH.SENS.INTRO' => ['Applica una variazione percentuale del cambio rispetto alla valuta di rendicontazione e osserva l’effetto sul margine lordo e sull’esposizione non coperta.', 'Apply a percentage move of the exchange rate against the reporting currency and see the effect on the gross margin and on the uncovered exposure.', 'Wenden Sie eine prozentuale Wechselkursänderung gegenüber der Berichtswährung an und sehen Sie die Wirkung auf Bruttomarge und ungesicherte Exposition.', 'Appliquez une variation en pourcentage du taux de change par rapport à la monnaie de présentation et observez l’effet sur la marge brute et l’exposition non couverte.'],
            'FXH.SENS.RESET' => ['Azzera gli shock', 'Reset shocks', 'Schocks zurücksetzen', 'Réinitialiser les chocs'],
            'FXH.SENS.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'FXH.SENS.SHOCK' => ['Shock', 'Shock', 'Schock', 'Choc'],
            'FXH.SENS.UNHEDGED_PNL' => ['Risultato senza coperture', 'Unhedged result', 'Ergebnis ohne Absicherung', 'Résultat sans couverture'],
            'FXH.SENS.HEDGED_PNL' => ['Risultato con coperture', 'Hedged result', 'Ergebnis mit Absicherung', 'Résultat avec couverture'],
            'FXH.SENS.HEDGE_EFFECT' => ['Effetto della copertura', 'Hedge effect', 'Absicherungseffekt', 'Effet de la couverture'],
            'FXH.SENS.MARGIN_UNHEDGED' => ['Impatto sul margine (non coperto)', 'Margin impact (unhedged)', 'Margenwirkung (ungesichert)', 'Impact sur la marge (non couvert)'],
            'FXH.SENS.MARGIN_HEDGED' => ['Impatto sul margine (coperto)', 'Margin impact (hedged)', 'Margenwirkung (gesichert)', 'Impact sur la marge (couvert)'],
            'FXH.SENS.GROSS_MARGIN' => ['Margine lordo degli ultimi 12 mesi', 'Gross margin of the last 12 months', 'Bruttomarge der letzten 12 Monate', 'Marge brute des 12 derniers mois'],
            'FXH.SENS.MARGIN_PCT_UNHEDGED' => ['Impatto sul margine non coperto', 'Unhedged margin impact', 'Margenwirkung ungesichert', 'Impact sur la marge non couvert'],
            'FXH.SENS.MARGIN_PCT_HEDGED' => ['Impatto sul margine coperto', 'Hedged margin impact', 'Margenwirkung gesichert', 'Impact sur la marge couvert'],
            'FXH.SENS.VARIANCE' => ['Scostamento coperto rispetto a non coperto', 'Hedged versus unhedged variance', 'Abweichung gesichert gegenüber ungesichert', 'Écart couvert par rapport à non couvert'],
            'FXH.SENS.EMPTY' => ['Imposta uno shock per vedere la simulazione.', 'Set a shock to see the simulation.', 'Setzen Sie einen Schock, um die Simulation zu sehen.', 'Définissez un choc pour voir la simulation.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function contracts(): array
    {
        return [
            'FXH.CONTRACTS.NEW' => ['Nuovo contratto', 'New contract', 'Neuer Kontrakt', 'Nouveau contrat'],
            'FXH.CONTRACTS.EDIT' => ['Modifica contratto', 'Edit contract', 'Kontrakt bearbeiten', 'Modifier le contrat'],
            'FXH.CONTRACTS.CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'FXH.CONTRACTS.INSTRUMENT' => ['Strumento', 'Instrument', 'Instrument', 'Instrument'],
            'FXH.CONTRACTS.PURPOSE' => ['Designazione contabile', 'Accounting designation', 'Bilanzielle Designation', 'Désignation comptable'],
            'FXH.CONTRACTS.PAIR' => ['Coppia di valute', 'Currency pair', 'Währungspaar', 'Paire de devises'],
            'FXH.CONTRACTS.NOTIONAL' => ['Nozionale', 'Notional', 'Nominalbetrag', 'Notionnel'],
            'FXH.CONTRACTS.RATE' => ['Tasso a termine', 'Forward rate', 'Terminkurs', 'Taux à terme'],
            'FXH.CONTRACTS.MATURITY' => ['Scadenza', 'Maturity', 'Fälligkeit', 'Échéance'],
            'FXH.CONTRACTS.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'FXH.CONTRACTS.FAIR_VALUE' => ['Fair value', 'Fair value', 'Fair Value', 'Juste valeur'],
            'FXH.CONTRACTS.ALLOCATED' => ['Allocato', 'Allocated', 'Zugeordnet', 'Alloué'],
            'FXH.CONTRACTS.BUY_CURRENCY' => ['Valuta acquistata', 'Buy currency', 'Kaufwährung', 'Devise achetée'],
            'FXH.CONTRACTS.SELL_CURRENCY' => ['Valuta venduta', 'Sell currency', 'Verkaufswährung', 'Devise vendue'],
            'FXH.CONTRACTS.SPOT_AT_INCEPTION' => ['Cambio spot alla stipula', 'Spot rate at inception', 'Kassakurs bei Abschluss', 'Cours comptant à la conclusion'],
            'FXH.CONTRACTS.SWAP_POINTS' => ['Punti swap', 'Swap points', 'Swap-Punkte', 'Points de swap'],
            'FXH.CONTRACTS.CAP' => ['Tasso cap', 'Cap rate', 'Cap-Kurs', 'Taux cap'],
            'FXH.CONTRACTS.FLOOR' => ['Tasso floor', 'Floor rate', 'Floor-Kurs', 'Taux floor'],
            'FXH.CONTRACTS.TRADE_DATE' => ['Data di negoziazione', 'Trade date', 'Abschlussdatum', 'Date de négociation'],
            'FXH.CONTRACTS.VALUE_DATE' => ['Data valuta', 'Value date', 'Valutadatum', 'Date de valeur'],
            'FXH.CONTRACTS.BANK' => ['Banca controparte', 'Counterparty bank', 'Gegenpartei-Bank', 'Banque contrepartie'],
            'FXH.CONTRACTS.HEDGED_ITEM' => ['Elemento coperto', 'Hedged item', 'Grundgeschäft', 'Élément couvert'],
            'FXH.CONTRACTS.DOCUMENTATION' => ['Documentazione della copertura', 'Hedge documentation', 'Dokumentation der Absicherung', 'Documentation de la couverture'],
            'FXH.CONTRACTS.ACTIVATE' => ['Attiva', 'Activate', 'Aktivieren', 'Activer'],
            'FXH.CONTRACTS.CANCEL' => ['Annulla contratto', 'Cancel contract', 'Kontrakt stornieren', 'Annuler le contrat'],
            'FXH.CONTRACTS.CANCEL_CONFIRM' => ['Annullare il contratto?', 'Cancel the contract?', 'Kontrakt stornieren?', 'Annuler le contrat ?'],
            'FXH.CONTRACTS.EXPIRE' => ['Segna come scaduto', 'Mark as expired', 'Als abgelaufen markieren', 'Marquer comme échu'],
            'FXH.CONTRACTS.TAB_SUMMARY' => ['Riepilogo', 'Summary', 'Übersicht', 'Résumé'],
            'FXH.CONTRACTS.TAB_VALUATION' => ['Valutazione', 'Valuation', 'Bewertung', 'Évaluation'],
            'FXH.CONTRACTS.TAB_ALLOCATIONS' => ['Allocazioni', 'Allocations', 'Zuordnungen', 'Allocations'],
            'FXH.CONTRACTS.TAB_ENTRIES' => ['Scritture contabili', 'Accounting entries', 'Buchungen', 'Écritures comptables'],
            'FXH.CONTRACTS.STANDARD' => ['Principio contabile', 'Accounting standard', 'Rechnungslegungsstandard', 'Norme comptable'],
            'FXH.CONTRACTS.STANDARD_FER27' => ['Swiss GAAP FER 27 / art. 960b CO', 'Swiss GAAP FER 27 / Art. 960b CO', 'Swiss GAAP FER 27 / Art. 960b OR', 'Swiss GAAP FER 27 / art. 960b CO'],
            'FXH.CONTRACTS.STANDARD_OIC32' => ['OIC 32 / art. 2426 n. 11-bis c.c.', 'OIC 32 / art. 2426 no. 11-bis Civil Code', 'OIC 32 / Art. 2426 Nr. 11-bis ZGB (IT)', 'OIC 32 / art. 2426 n° 11-bis du Code civil'],
            'FXH.CONTRACTS.CARRYING' => ['Valore contabile', 'Carrying amount', 'Buchwert', 'Valeur comptable'],
            'FXH.CONTRACTS.EFFECTIVE' => ['Parte efficace', 'Effective portion', 'Wirksamer Teil', 'Partie efficace'],
            'FXH.CONTRACTS.INEFFECTIVE' => ['Parte inefficace', 'Ineffective portion', 'Unwirksamer Teil', 'Partie inefficace'],
            'FXH.CONTRACTS.RESERVE' => ['Riserva di copertura', 'Hedge reserve', 'Absicherungsreserve', 'Réserve de couverture'],
            'FXH.CONTRACTS.RESERVE_FER27' => ['Risultato di copertura differito (FER 27)', 'Deferred hedge result (FER 27)', 'Abgegrenztes Absicherungsergebnis (FER 27)', 'Résultat de couverture différé (FER 27)'],
            'FXH.CONTRACTS.RESERVE_OIC32' => ['Riserva per operazioni di copertura dei flussi finanziari attesi (SP A.VII)', 'Reserve for cash flow hedging transactions (balance sheet A.VII)', 'Reserve für Absicherungen künftiger Cashflows (Bilanz A.VII)', 'Réserve pour opérations de couverture de flux de trésorerie attendus (bilan A.VII)'],
            'FXH.CONTRACTS.REMAINING' => ['Nozionale residuo', 'Remaining notional', 'Restnominal', 'Notionnel restant'],
            'FXH.CONTRACTS.LAST_MTM' => ['Ultima valutazione', 'Last valuation', 'Letzte Bewertung', 'Dernière évaluation'],
            'FXH.CONTRACTS.POST_TO_LEDGER' => ['Registra in contabilità generale', 'Post to the general ledger', 'In der Finanzbuchhaltung buchen', 'Comptabiliser au grand livre'],
            'FXH.CONTRACTS.RUN_MTM' => ['Calcola mark-to-market', 'Run mark-to-market', 'Mark-to-Market berechnen', 'Calculer le mark-to-market'],
            'FXH.CONTRACTS.VALUATION_DATE' => ['Data di valutazione', 'Valuation date', 'Bewertungsdatum', 'Date d’évaluation'],
            'FXH.CONTRACTS.SPOT' => ['Spot', 'Spot', 'Kassa', 'Comptant'],
            'FXH.CONTRACTS.FORWARD' => ['Forward di mercato', 'Market forward', 'Markt-Termin', 'Terme de marché'],
            'FXH.CONTRACTS.OFFSET_RATIO' => ['Rapporto di compensazione', 'Offset ratio', 'Kompensationsquote', 'Ratio de compensation'],
            'FXH.CONTRACTS.HIERARCHY' => ['Gerarchia del fair value', 'Fair value hierarchy', 'Fair-Value-Hierarchie', 'Hiérarchie de juste valeur'],
            'FXH.CONTRACTS.IN_CORRIDOR' => ['Nel corridoio 80–125%', 'Within the 80–125% corridor', 'Im Korridor 80–125%', 'Dans le corridor 80–125%'],
            'FXH.CONTRACTS.OUT_OF_CORRIDOR' => ['Fuori dal corridoio 80–125%', 'Outside the 80–125% corridor', 'Ausserhalb des Korridors 80–125%', 'Hors du corridor 80–125%'],
            'FXH.CONTRACTS.ALLOCATE' => ['Alloca a fattura o ordine', 'Allocate to invoice or order', 'Rechnung oder Auftrag zuordnen', 'Allouer à une facture ou une commande'],
            'FXH.CONTRACTS.ITEM_TYPE' => ['Tipo di documento', 'Document type', 'Belegart', 'Type de document'],
            'FXH.CONTRACTS.ITEM_ID' => ['ID del documento', 'Document ID', 'Beleg-ID', 'ID du document'],
            'FXH.CONTRACTS.ALLOCATED_AMOUNT' => ['Importo allocato', 'Allocated amount', 'Zugeordneter Betrag', 'Montant alloué'],
            'FXH.CONTRACTS.ITEM_REFERENCE' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'FXH.CONTRACTS.LOCKED_RATE' => ['Tasso bloccato', 'Locked-in rate', 'Fixierter Kurs', 'Taux verrouillé'],
            'FXH.CONTRACTS.HEDGED_VALUE' => ['Valore coperto', 'Hedged value', 'Gesicherter Wert', 'Valeur couverte'],
            'FXH.CONTRACTS.UNHEDGED_VALUE' => ['Valore a spot (non coperto)', 'Unhedged spot value', 'Ungesicherter Kassawert', 'Valeur au comptant (non couverte)'],
            'FXH.CONTRACTS.REALIZED' => ['Risultato cambi realizzato', 'Realised FX result', 'Realisiertes Währungsergebnis', 'Résultat de change réalisé'],
            'FXH.CONTRACTS.SETTLE' => ['Regola al tasso bloccato', 'Settle at locked-in rate', 'Zum fixierten Kurs abrechnen', 'Régler au taux verrouillé'],
            'FXH.CONTRACTS.SPOT_OVERRIDE' => ['Spot del giorno (facoltativo)', 'Spot of the day (optional)', 'Tageskassakurs (optional)', 'Comptant du jour (facultatif)'],
            'FXH.CONTRACTS.SETTLE_MATURITY' => ['Regola a scadenza senza allocazione', 'Settle at maturity without allocation', 'Bei Fälligkeit ohne Zuordnung abrechnen', 'Régler à l’échéance sans allocation'],
            'FXH.CONTRACTS.SETTLEMENT_RESULT' => ['Risultato della regolazione', 'Settlement result', 'Abrechnungsergebnis', 'Résultat du règlement'],
            'FXH.CONTRACTS.SETTLEMENT_SPOT' => ['Spot alla regolazione', 'Spot at settlement', 'Kassakurs bei Abrechnung', 'Comptant au règlement'],
            'FXH.CONTRACTS.ENTRY_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'FXH.CONTRACTS.ENTRY_EVENT' => ['Evento', 'Event', 'Ereignis', 'Événement'],
            'FXH.CONTRACTS.ENTRY_LINES' => ['Righe', 'Lines', 'Zeilen', 'Lignes'],
            'FXH.CONTRACTS.ENTRY_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'FXH.CONTRACTS.POST_ENTRY' => ['Registra', 'Post', 'Buchen', 'Comptabiliser'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function securities(): array
    {
        return [
            'FXH.SEC.RECORD_YEAR_END' => ['Registra la valutazione di fine anno', 'Record the year-end valuation', 'Jahresendbewertung buchen', 'Enregistrer l’évaluation de fin d’année'],
            'FXH.SEC.REVALUE' => ['Rivaluta il portafoglio', 'Revalue the portfolio', 'Portfolio neu bewerten', 'Réévaluer le portefeuille'],
            'FXH.SEC.NEW' => ['Nuovo titolo', 'New security', 'Neue Wertschrift', 'Nouveau titre'],
            'FXH.SEC.EDIT' => ['Modifica titolo', 'Edit security', 'Wertschrift bearbeiten', 'Modifier le titre'],
            'FXH.SEC.MARKET_VALUE' => ['Valore di mercato', 'Market value', 'Marktwert', 'Valeur de marché'],
            'FXH.SEC.ACCRUED' => ['Rateo cedola', 'Accrued coupon (rateo)', 'Marchzins (Rateo)', 'Coupon couru (rateo)'],
            'FXH.SEC.UNREALIZED' => ['Plusvalenza non realizzata', 'Unrealised P&L', 'Nicht realisierter Gewinn/Verlust', 'Plus-value latente'],
            'FXH.SEC.YIELD' => ['Rendimento', 'Yield', 'Rendite', 'Rendement'],
            'FXH.SEC.RATE_MISSING' => ['Manca il cambio {currency}: le posizioni sono escluse dai totali.', 'The {currency} rate is missing: the positions are left out of the totals.', 'Der Kurs {currency} fehlt: die Positionen sind in den Summen nicht enthalten.', 'Le taux {currency} est absent : les positions sont exclues des totaux.'],
            'FXH.SEC.ISIN' => ['ISIN', 'ISIN', 'ISIN', 'ISIN'],
            'FXH.SEC.NAME' => ['Denominazione', 'Name', 'Bezeichnung', 'Désignation'],
            'FXH.SEC.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'FXH.SEC.QUANTITY' => ['Quantità / nominale', 'Quantity / nominal', 'Menge / Nominal', 'Quantité / nominal'],
            'FXH.SEC.AVG_PRICE' => ['Prezzo medio di carico', 'Average cost price', 'Durchschnittlicher Einstandskurs', 'Prix de revient moyen'],
            'FXH.SEC.PRICE' => ['Prezzo', 'Price', 'Kurs', 'Cours'],
            'FXH.SEC.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'FXH.SEC.STATUS_OPEN' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
            'FXH.SEC.STATUS_CLOSED' => ['Chiusa', 'Closed', 'Geschlossen', 'Clôturée'],
            'FXH.SEC.EMPTY' => ['Nessun titolo in portafoglio.', 'No securities in the portfolio.', 'Keine Wertschriften im Portfolio.', 'Aucun titre en portefeuille.'],
            'FXH.SEC.ISSUER' => ['Emittente', 'Issuer', 'Emittent', 'Émetteur'],
            'FXH.SEC.ASSET_CLASS' => ['Classe di attivo', 'Asset class', 'Anlageklasse', 'Classe d’actifs'],
            'FXH.SEC.COUPON_RATE' => ['Tasso cedolare (%)', 'Coupon rate (%)', 'Couponsatz (%)', 'Taux de coupon (%)'],
            'FXH.SEC.COUPON_FREQUENCY' => ['Frequenza cedola', 'Coupon frequency', 'Couponfrequenz', 'Fréquence du coupon'],
            'FXH.SEC.PURCHASE_DATE' => ['Data di acquisto', 'Purchase date', 'Kaufdatum', 'Date d’achat'],
            'FXH.SEC.MATURITY' => ['Scadenza', 'Maturity', 'Fälligkeit', 'Échéance'],
            'FXH.SEC.PRICE_DATE' => ['Data del prezzo', 'Price date', 'Kursdatum', 'Date du cours'],
            'FXH.SEC.REALIZED' => ['Risultato realizzato', 'Realised result', 'Realisiertes Ergebnis', 'Résultat réalisé'],
            'FXH.SEC.INCOME' => ['Proventi incassati', 'Income received', 'Erhaltene Erträge', 'Revenus encaissés'],
            'FXH.SEC.RECORD_TRANSACTION' => ['Registra movimento', 'Record transaction', 'Transaktion erfassen', 'Enregistrer un mouvement'],
            'FXH.SEC.TX_TYPE' => ['Tipo di movimento', 'Transaction type', 'Transaktionsart', 'Type de mouvement'],
            'FXH.SEC.TRADE_DATE' => ['Data operazione', 'Trade date', 'Handelsdatum', 'Date d’opération'],
            'FXH.SEC.COUPON_AMOUNT' => ['Importo lordo cedola', 'Gross coupon amount', 'Brutto-Couponbetrag', 'Montant brut du coupon'],
            'FXH.SEC.FEES' => ['Commissioni', 'Fees', 'Gebühren', 'Frais'],
            'FXH.SEC.ACCRUED_PAID' => ['Rateo pagato o incassato', 'Accrued interest paid or received', 'Bezahlter oder erhaltener Marchzins', 'Coupon couru payé ou reçu'],
            'FXH.SEC.NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'FXH.SEC.GROSS' => ['Importo lordo', 'Gross amount', 'Bruttobetrag', 'Montant brut'],
            'FXH.SEC.WITHHOLDING' => ['Ritenuta', 'Withholding tax', 'Quellensteuer', 'Retenue à la source'],
            'FXH.SEC.NET' => ['Importo netto', 'Net amount', 'Nettobetrag', 'Montant net'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pools(): array
    {
        return [
            'FXH.POOL.SELECT' => ['Seleziona un cash pool', 'Select a cash pool', 'Cash Pool auswählen', 'Sélectionner un cash pool'],
            'FXH.POOL.NEW' => ['Nuovo cash pool', 'New cash pool', 'Neuer Cash Pool', 'Nouveau cash pool'],
            'FXH.POOL.EMPTY' => ['Seleziona o crea un cash pool per vederne la struttura.', 'Select or create a cash pool to see its structure.', 'Wählen oder erstellen Sie einen Cash Pool, um die Struktur zu sehen.', 'Sélectionnez ou créez un cash pool pour en voir la structure.'],
            'FXH.POOL.LENDING_RATE' => ['Tasso attivo', 'Lending rate', 'Habenzins', 'Taux créditeur'],
            'FXH.POOL.BORROWING_RATE' => ['Tasso passivo', 'Borrowing rate', 'Sollzins', 'Taux débiteur'],
            'FXH.POOL.ACTIVATE' => ['Attiva il pool', 'Activate the pool', 'Pool aktivieren', 'Activer le pool'],
            'FXH.POOL.SUSPEND' => ['Sospendi', 'Suspend', 'Aussetzen', 'Suspendre'],
            'FXH.POOL.CLOSE' => ['Chiudi il pool', 'Close the pool', 'Pool schliessen', 'Clôturer le pool'],
            'FXH.POOL.CLOSE_CONFIRM' => ['Chiudere il pool?', 'Close the pool?', 'Pool schliessen?', 'Clôturer le pool ?'],
            'FXH.POOL.ADD_PARTICIPANT' => ['Aggiungi partecipante', 'Add participant', 'Teilnehmer hinzufügen', 'Ajouter un participant'],
            'FXH.POOL.BREACH_BANNER' => ['{count} partecipanti fuori dal safe harbour ESTV: rischio di prestazione valutabile in denaro con imposta preventiva del {rate}%.', '{count} participants outside the ESTV safe harbour: risk of a hidden profit distribution subject to {rate}% withholding tax.', '{count} Teilnehmer ausserhalb des ESTV-Safe-Harbour: Risiko einer geldwerten Leistung mit {rate}% Verrechnungssteuer.', '{count} participants hors du safe harbour AFC : risque de prestation appréciable en argent soumise à l’impôt anticipé de {rate}%.'],
            'FXH.POOL.MASTER' => ['Conto master della capogruppo', 'Holding master account', 'Masterkonto der Holding', 'Compte maître de la holding'],
            'FXH.POOL.INACTIVE' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'FXH.POOL.BALANCE' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'FXH.POOL.IC_BALANCE' => ['Conto corrente intercompany', 'Intercompany current account', 'Intercompany-Kontokorrent', 'Compte courant intercompany'],
            'FXH.POOL.BREACH_DETAIL' => ['Applicato {applied}% contro {reference}% (scostamento {delta} punti). Imposta preventiva a rischio: {tax} ({rate}%).', 'Applied {applied}% against {reference}% (gap {delta} points). Withholding tax at risk: {tax} ({rate}%).', 'Angewendet {applied}% gegenüber {reference}% (Abweichung {delta} Punkte). Gefährdete Verrechnungssteuer: {tax} ({rate}%).', 'Appliqué {applied}% contre {reference}% (écart {delta} points). Impôt anticipé à risque : {tax} ({rate}%).'],
            'FXH.POOL.SWEEP' => ['Sweep giornaliero', 'Daily sweep', 'Täglicher Sweep', 'Sweep quotidien'],
            'FXH.POOL.SIMULATE' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
            'FXH.POOL.EXECUTE' => ['Esegui', 'Execute', 'Ausführen', 'Exécuter'],
            'FXH.POOL.SIMULATED' => ['Simulato', 'Simulated', 'Simuliert', 'Simulé'],
            'FXH.POOL.EXECUTED' => ['Eseguito', 'Executed', 'Ausgeführt', 'Exécuté'],
            'FXH.POOL.POSTED' => ['Contabilizzato', 'Posted', 'Gebucht', 'Comptabilisé'],
            'FXH.POOL.ACCOUNT' => ['Conto bancario', 'Bank account', 'Bankkonto', 'Compte bancaire'],
            'FXH.POOL.BALANCE_BEFORE' => ['Saldo prima', 'Balance before', 'Saldo vorher', 'Solde avant'],
            'FXH.POOL.TRANSFER' => ['Trasferimento', 'Transfer', 'Übertrag', 'Transfert'],
            'FXH.POOL.DIRECTION' => ['Direzione', 'Direction', 'Richtung', 'Direction'],
            'FXH.POOL.RATE' => ['Tasso applicato', 'Applied rate', 'Angewendeter Zins', 'Taux appliqué'],
            'FXH.POOL.DAILY_INTEREST' => ['Interesse giornaliero', 'Daily interest', 'Tageszins', 'Intérêt journalier'],
            'FXH.POOL.SAFE_HARBOUR' => ['Safe harbour ESTV', 'ESTV safe harbour', 'ESTV-Safe-Harbour', 'Safe harbour AFC'],
            'FXH.POOL.NET_TO_MASTER' => ['Netto verso il conto master', 'Net to the master account', 'Netto zum Masterkonto', 'Net vers le compte maître'],
            'FXH.POOL.MASTER_AFTER' => ['Saldo master dopo lo sweep', 'Master balance after the sweep', 'Master-Saldo nach dem Sweep', 'Solde maître après le sweep'],
            'FXH.POOL.SWEEP_JOURNAL' => ['Giornale degli sweep', 'Sweep journal', 'Sweep-Journal', 'Journal des sweeps'],
            'FXH.POOL.DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'FXH.POOL.BALANCE_AFTER' => ['Saldo dopo', 'Balance after', 'Saldo nachher', 'Solde après'],
            'FXH.POOL.SCALAR' => ['Estratto conto scalare (metodo amburghese)', 'Scalar statement (Hamburg method)', 'Staffelrechnung (Hamburger Methode)', 'Relevé scalaire (méthode hambourgeoise)'],
            'FXH.POOL.LOAD_STATEMENT' => ['Calcola l’estratto', 'Compute the statement', 'Auszug berechnen', 'Calculer le relevé'],
            'FXH.POOL.FROM' => ['Dal', 'From', 'Von', 'Du'],
            'FXH.POOL.TO' => ['Al', 'To', 'Bis', 'Au'],
            'FXH.POOL.DAYS' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'FXH.POOL.NUMBERS' => ['Numeri', 'Numbers', 'Zinszahlen', 'Nombres'],
            'FXH.POOL.SIDE' => ['Lato', 'Side', 'Seite', 'Côté'],
            'FXH.POOL.CREDITOR_NUMBERS' => ['Numeri creditori', 'Credit numbers', 'Habenzinszahlen', 'Nombres créditeurs'],
            'FXH.POOL.DEBTOR_NUMBERS' => ['Numeri debitori', 'Debit numbers', 'Sollzinszahlen', 'Nombres débiteurs'],
            'FXH.POOL.CREDIT_INTEREST' => ['Interessi attivi', 'Credit interest', 'Habenzinsen', 'Intérêts créditeurs'],
            'FXH.POOL.DEBIT_INTEREST' => ['Interessi passivi', 'Debit interest', 'Sollzinsen', 'Intérêts débiteurs'],
            'FXH.POOL.NET_INTEREST' => ['Interesse netto', 'Net interest', 'Nettozins', 'Intérêt net'],
            'FXH.POOL.LIQUIDATION' => ['Liquidazione trimestrale degli interessi', 'Quarterly interest liquidation', 'Quartalsweise Zinsabrechnung', 'Liquidation trimestrielle des intérêts'],
            'FXH.POOL.POST_CONFIRM' => ['Contabilizzare la liquidazione e generare le note?', 'Post the liquidation and generate the notes?', 'Abrechnung buchen und Belege erzeugen?', 'Comptabiliser la liquidation et générer les notes ?'],
            'FXH.POOL.POST' => ['Contabilizza', 'Post', 'Buchen', 'Comptabiliser'],
            'FXH.POOL.NOTE' => ['Nota', 'Note', 'Beleg', 'Note'],
            'FXH.POOL.PARTICIPANT' => ['Partecipante', 'Participant', 'Teilnehmer', 'Participant'],
            'FXH.POOL.WITHHOLDING' => ['Ritenuta sugli interessi', 'Withholding on interest', 'Quellensteuer auf Zinsen', 'Retenue sur les intérêts'],
            'FXH.POOL.NAME' => ['Nome del pool', 'Pool name', 'Name des Pools', 'Nom du pool'],
            'FXH.POOL.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'FXH.POOL.HOLDING_COMPANY' => ['ID società capogruppo', 'Holding company ID', 'ID der Holdinggesellschaft', 'ID de la société holding'],
            'FXH.POOL.MASTER_ACCOUNT' => ['ID conto master', 'Master account ID', 'ID des Masterkontos', 'ID du compte maître'],
            'FXH.POOL.POOLING_TYPE' => ['Tecnica di pooling', 'Pooling technique', 'Pooling-Technik', 'Technique de pooling'],
            'FXH.POOL.TARGET_BALANCE' => ['Saldo obiettivo', 'Target balance', 'Zielsaldo', 'Solde cible'],
            'FXH.POOL.DAY_COUNT' => ['Convenzione di calcolo dei giorni', 'Day count convention', 'Zinstageberechnung', 'Convention de décompte des jours'],
            'FXH.POOL.ENFORCEMENT' => ['Reazione alla violazione del safe harbour', 'Reaction to a safe harbour breach', 'Reaktion auf Safe-Harbour-Verletzung', 'Réaction à une violation du safe harbour'],
            'FXH.POOL.REFERENCE' => ['tasso di riferimento', 'reference rate', 'Referenzzins', 'taux de référence'],
            'FXH.POOL.SPREAD_BPS' => ['spread in punti base', 'spread in basis points', 'Marge in Basispunkten', 'marge en points de base'],
            'FXH.POOL.COMPANY' => ['ID società', 'Company ID', 'ID der Gesellschaft', 'ID de la société'],
            'FXH.POOL.IC_ACCOUNT' => ['ID conto contabile intercompany', 'Intercompany ledger account ID', 'ID des Intercompany-Sachkontos', 'ID du compte comptable intercompany'],
            'FXH.POOL.JURISDICTION' => ['Giurisdizione', 'Jurisdiction', 'Rechtsordnung', 'Juridiction'],
            'FXH.POOL.FLOOR' => ['Soglia minima', 'Floor', 'Untergrenze', 'Plancher'],
            'FXH.POOL.CEILING' => ['Soglia massima', 'Ceiling', 'Obergrenze', 'Plafond'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function compliance(): array
    {
        return [
            'FXH.COMPLIANCE.TAB_RATES' => ['Tassi safe harbour ESTV', 'ESTV safe harbour rates', 'ESTV-Safe-Harbour-Zinssätze', 'Taux safe harbour AFC'],
            'FXH.COMPLIANCE.TAB_FINDINGS' => ['Audit trail', 'Audit trail', 'Audit-Trail', 'Piste d’audit'],
            'FXH.COMPLIANCE.TAB_REPORT' => ['Report OIC 32 / FER 27', 'OIC 32 / FER 27 report', 'Bericht OIC 32 / FER 27', 'Rapport OIC 32 / FER 27'],
            'FXH.COMPLIANCE.TAB_MAPPING' => ['Mappatura dei conti', 'Account mapping', 'Kontenzuordnung', 'Mappage des comptes'],
            'FXH.COMPLIANCE.YEAR' => ['Anno', 'Year', 'Jahr', 'Année'],
            'FXH.COMPLIANCE.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'FXH.COMPLIANCE.DIRECTION' => ['Direzione del finanziamento', 'Financing direction', 'Finanzierungsrichtung', 'Sens du financement'],
            'FXH.COMPLIANCE.CATEGORY' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'FXH.COMPLIANCE.MIN_LENDING' => ['Tasso minimo attivo', 'Minimum lending rate', 'Mindest-Habenzins', 'Taux créditeur minimum'],
            'FXH.COMPLIANCE.MAX_BORROWING' => ['Tasso massimo deducibile', 'Maximum deductible borrowing rate', 'Maximal abzugsfähiger Sollzins', 'Taux débiteur maximal déductible'],
            'FXH.COMPLIANCE.CIRCULAR' => ['Circolare di riferimento', 'Circular reference', 'Rundschreiben', 'Circulaire de référence'],
            'FXH.COMPLIANCE.MAINTAIN_RATE' => ['Aggiorna un tasso', 'Maintain a rate', 'Zinssatz pflegen', 'Mettre à jour un taux'],
            'FXH.COMPLIANCE.DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'FXH.COMPLIANCE.STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'FXH.COMPLIANCE.APPLIED' => ['Tasso applicato', 'Applied rate', 'Angewendeter Zins', 'Taux appliqué'],
            'FXH.COMPLIANCE.REFERENCE' => ['Tasso ESTV', 'ESTV rate', 'ESTV-Satz', 'Taux AFC'],
            'FXH.COMPLIANCE.DELTA' => ['Scostamento', 'Delta', 'Abweichung', 'Écart'],
            'FXH.COMPLIANCE.HIDDEN_BASE' => ['Base della distribuzione occulta', 'Hidden distribution base', 'Basis der verdeckten Gewinnausschüttung', 'Base de la distribution dissimulée'],
            'FXH.COMPLIANCE.WHT_AT_RISK' => ['Imposta preventiva a rischio', 'Withholding tax at risk', 'Gefährdete Verrechnungssteuer', 'Impôt anticipé à risque'],
            'FXH.COMPLIANCE.BLOCKED' => ['Bloccato', 'Blocked', 'Blockiert', 'Bloqué'],
            'FXH.COMPLIANCE.REPORT_TITLE' => ['{standard}: informativa al {year}', '{standard}: disclosure for {year}', '{standard}: Angaben für {year}', '{standard} : informations pour {year}'],
            'FXH.COMPLIANCE.DERIVATIVES' => ['Strumenti derivati', 'Derivative instruments', 'Derivative Finanzinstrumente', 'Instruments dérivés'],
            'FXH.COMPLIANCE.RESERVE_MOVEMENT' => ['Variazione della riserva', 'Reserve movement', 'Reservenbewegung', 'Variation de la réserve'],
            'FXH.COMPLIANCE.SAFE_HARBOUR_SUMMARY' => ['Safe harbour dell’anno', 'Safe harbour of the year', 'Safe Harbour des Jahres', 'Safe harbour de l’année'],
            'FXH.COMPLIANCE.BREACHES' => ['Violazioni', 'Breaches', 'Verletzungen', 'Violations'],
            'FXH.COMPLIANCE.MISSING_RATES' => ['Tassi mancanti', 'Missing rates', 'Fehlende Zinssätze', 'Taux manquants'],
            'FXH.COMPLIANCE.BLOCKED_OPS' => ['Operazioni bloccate', 'Blocked operations', 'Blockierte Vorgänge', 'Opérations bloquées'],
            'FXH.COMPLIANCE.ROLE' => ['Ruolo contabile', 'Posting role', 'Buchungsrolle', 'Rôle comptable'],
            'FXH.COMPLIANCE.STATEMENT_LINE' => ['Voce di bilancio', 'Statement line', 'Position im Abschluss', 'Poste des états financiers'],
            'FXH.COMPLIANCE.SUGGESTED_CODE' => ['Codice suggerito', 'Suggested code', 'Vorgeschlagener Code', 'Code suggéré'],
            'FXH.COMPLIANCE.ACCOUNT' => ['Conto', 'Account', 'Konto', 'Compte'],
            'FXH.COMPLIANCE.ACCOUNT_ID' => ['ID conto contabile', 'Ledger account ID', 'ID des Sachkontos', 'ID du compte comptable'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'FXH.MSG.CONTRACT_SAVED' => ['Contratto salvato.', 'Contract saved.', 'Kontrakt gespeichert.', 'Contrat enregistré.'],
            'FXH.MSG.CONTRACT_ACTIVATE' => ['Contratto attivato.', 'Contract activated.', 'Kontrakt aktiviert.', 'Contrat activé.'],
            'FXH.MSG.CONTRACT_CANCEL' => ['Contratto annullato.', 'Contract cancelled.', 'Kontrakt storniert.', 'Contrat annulé.'],
            'FXH.MSG.CONTRACT_EXPIRE' => ['Contratto segnato come scaduto.', 'Contract marked as expired.', 'Kontrakt als abgelaufen markiert.', 'Contrat marqué comme échu.'],
            'FXH.MSG.MTM_DONE' => ['Valutazione mark-to-market calcolata.', 'Mark-to-market valuation computed.', 'Mark-to-Market-Bewertung berechnet.', 'Évaluation mark-to-market calculée.'],
            'FXH.MSG.ALLOCATED' => ['Contratto allocato al documento.', 'Contract allocated to the document.', 'Kontrakt dem Beleg zugeordnet.', 'Contrat alloué au document.'],
            'FXH.MSG.ALLOCATION_CANCELLED' => ['Allocazione annullata.', 'Allocation cancelled.', 'Zuordnung storniert.', 'Allocation annulée.'],
            'FXH.MSG.SETTLED' => ['Regolazione registrata.', 'Settlement recorded.', 'Abrechnung erfasst.', 'Règlement enregistré.'],
            'FXH.MSG.ENTRY_POSTED' => ['Scrittura registrata in contabilità generale.', 'Entry posted to the general ledger.', 'Buchung in der Finanzbuchhaltung gebucht.', 'Écriture comptabilisée au grand livre.'],
            'FXH.MSG.HOLDING_SAVED' => ['Titolo salvato.', 'Security saved.', 'Wertschrift gespeichert.', 'Titre enregistré.'],
            'FXH.MSG.TRANSACTION_RECORDED' => ['Movimento registrato.', 'Transaction recorded.', 'Transaktion erfasst.', 'Mouvement enregistré.'],
            'FXH.MSG.PORTFOLIO_REVALUED' => ['Portafoglio rivalutato.', 'Portfolio revalued.', 'Portfolio neu bewertet.', 'Portefeuille réévalué.'],
            'FXH.MSG.POOL_SAVED' => ['Cash pool salvato.', 'Cash pool saved.', 'Cash Pool gespeichert.', 'Cash pool enregistré.'],
            'FXH.MSG.POOL_ACTIVATE' => ['Cash pool attivato.', 'Cash pool activated.', 'Cash Pool aktiviert.', 'Cash pool activé.'],
            'FXH.MSG.POOL_SUSPEND' => ['Cash pool sospeso.', 'Cash pool suspended.', 'Cash Pool ausgesetzt.', 'Cash pool suspendu.'],
            'FXH.MSG.POOL_CLOSE' => ['Cash pool chiuso.', 'Cash pool closed.', 'Cash Pool geschlossen.', 'Cash pool clôturé.'],
            'FXH.MSG.PARTICIPANT_SAVED' => ['Partecipante salvato.', 'Participant saved.', 'Teilnehmer gespeichert.', 'Participant enregistré.'],
            'FXH.MSG.PARTICIPANT_REMOVED' => ['Partecipante rimosso.', 'Participant removed.', 'Teilnehmer entfernt.', 'Participant retiré.'],
            'FXH.MSG.SWEEP_SIMULATED' => ['Sweep simulato: nessun movimento registrato.', 'Sweep simulated: nothing was recorded.', 'Sweep simuliert: nichts wurde gebucht.', 'Sweep simulé : rien n’a été enregistré.'],
            'FXH.MSG.SWEEP_EXECUTED' => ['Sweep eseguito.', 'Sweep executed.', 'Sweep ausgeführt.', 'Sweep exécuté.'],
            'FXH.MSG.LIQUIDATION_SIMULATED' => ['Liquidazione simulata: nessuna scrittura registrata.', 'Liquidation simulated: no entry was posted.', 'Abrechnung simuliert: keine Buchung erfolgt.', 'Liquidation simulée : aucune écriture comptabilisée.'],
            'FXH.MSG.LIQUIDATION_POSTED' => ['Liquidazione contabilizzata e note generate.', 'Liquidation posted and notes generated.', 'Abrechnung gebucht und Belege erzeugt.', 'Liquidation comptabilisée et notes générées.'],
            'FXH.MSG.RATE_SAVED' => ['Tasso salvato.', 'Rate saved.', 'Zinssatz gespeichert.', 'Taux enregistré.'],
            'FXH.MSG.MAPPINGS_SAVED' => ['Mappatura dei conti salvata.', 'Account mapping saved.', 'Kontenzuordnung gespeichert.', 'Mappage des comptes enregistré.'],
        ];
    }

    /**
     * Labels of the fields of the OIC 32 / FER 27 disclosure returned by the compliance report.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reportFields(): array
    {
        return [
            'FXH.REPORT.FIELD.standard' => ['Principio contabile', 'Accounting standard', 'Rechnungslegungsstandard', 'Norme comptable'],
            'FXH.REPORT.FIELD.legal_reference' => ['Riferimento normativo', 'Legal reference', 'Rechtsgrundlage', 'Référence légale'],
            'FXH.REPORT.FIELD.year' => ['Esercizio', 'Year', 'Geschäftsjahr', 'Exercice'],
            'FXH.REPORT.FIELD.positive_fair_value_total' => ['Fair value positivo', 'Positive fair value', 'Positiver Fair Value', 'Juste valeur positive'],
            'FXH.REPORT.FIELD.negative_fair_value_total' => ['Fair value negativo', 'Negative fair value', 'Negativer Fair Value', 'Juste valeur négative'],
            'FXH.REPORT.FIELD.net_fair_value_total' => ['Fair value netto', 'Net fair value', 'Netto-Fair-Value', 'Juste valeur nette'],
            'FXH.REPORT.FIELD.positive_replacement_value_total' => ['Valori di rimpiazzo positivi', 'Positive replacement values', 'Positive Wiederbeschaffungswerte', 'Valeurs de remplacement positives'],
            'FXH.REPORT.FIELD.negative_replacement_value_total' => ['Valori di rimpiazzo negativi', 'Negative replacement values', 'Negative Wiederbeschaffungswerte', 'Valeurs de remplacement négatives'],
            'FXH.REPORT.FIELD.net_replacement_value_total' => ['Valori di rimpiazzo netti', 'Net replacement values', 'Netto-Wiederbeschaffungswerte', 'Valeurs de remplacement nettes'],
            'FXH.REPORT.FIELD.unrecognised_gains' => ['Utili non contabilizzati', 'Unrecognised gains', 'Nicht erfasste Gewinne', 'Gains non comptabilisés'],
            'FXH.REPORT.FIELD.deferred_hedge_result' => ['Risultato di copertura differito', 'Deferred hedge result', 'Abgegrenztes Absicherungsergebnis', 'Résultat de couverture différé'],
            'FXH.REPORT.FIELD.notional_by_pair' => ['Nozionale per coppia di valute', 'Notional by currency pair', 'Nominal je Währungspaar', 'Notionnel par paire de devises'],
            'FXH.REPORT.FIELD.contract_volume_by_pair' => ['Volume dei contratti per coppia di valute', 'Contract volume by currency pair', 'Kontraktvolumen je Währungspaar', 'Volume des contrats par paire de devises'],
            'FXH.REPORT.FIELD.fair_value_hierarchy' => ['Gerarchia del fair value (numero di strumenti)', 'Fair value hierarchy (number of instruments)', 'Fair-Value-Hierarchie (Anzahl Instrumente)', 'Hiérarchie de juste valeur (nombre d’instruments)'],
            'FXH.REPORT.FIELD.cash_flow_hedge_reserve' => ['Riserva per operazioni di copertura dei flussi finanziari attesi', 'Cash flow hedge reserve', 'Reserve für Cashflow-Absicherungen', 'Réserve de couverture de flux de trésorerie'],
            'FXH.REPORT.FIELD.income_statement_references' => ['Voci di conto economico', 'Income statement lines', 'Positionen der Erfolgsrechnung', 'Postes du compte de résultat'],
            'FXH.REPORT.FIELD.measurement_basis' => ['Criteri di valutazione', 'Measurement basis', 'Bewertungsgrundlagen', 'Bases d’évaluation'],
            'FXH.REPORT.FIELD.balance_sheet_reference' => ['Voce di stato patrimoniale', 'Balance sheet line', 'Bilanzposition', 'Poste du bilan'],
            'FXH.REPORT.FIELD.opening' => ['Saldo iniziale', 'Opening balance', 'Anfangsbestand', 'Solde d’ouverture'],
            'FXH.REPORT.FIELD.increase' => ['Incrementi', 'Increases', 'Zunahmen', 'Augmentations'],
            'FXH.REPORT.FIELD.release' => ['Rilasci a conto economico', 'Releases to income', 'Auflösungen zulasten der Erfolgsrechnung', 'Reprises en résultat'],
            'FXH.REPORT.FIELD.closing' => ['Saldo finale', 'Closing balance', 'Schlussbestand', 'Solde de clôture'],
            'FXH.REPORT.FIELD.deferred_tax_rate' => ['Aliquota delle imposte differite (%)', 'Deferred tax rate (%)', 'Satz der latenten Steuern (%)', 'Taux d’impôt différé (%)'],
            'FXH.REPORT.FIELD.deferred_tax_on_closing' => ['Imposte differite sul saldo finale', 'Deferred tax on the closing balance', 'Latente Steuern auf dem Schlussbestand', 'Impôt différé sur le solde de clôture'],
            'FXH.REPORT.FIELD.revaluations' => ['Rivalutazioni (D.18.d)', 'Revaluations (D.18.d)', 'Aufwertungen (D.18.d)', 'Réévaluations (D.18.d)'],
            'FXH.REPORT.FIELD.write_downs' => ['Svalutazioni (D.19.d)', 'Write-downs (D.19.d)', 'Abwertungen (D.19.d)', 'Dépréciations (D.19.d)'],
            'FXH.REPORT.FIELD.market_value' => ['Valore di mercato (art. 960b cpv. 1 CO)', 'Market value (Art. 960b para. 1 CO)', 'Marktwert (Art. 960b Abs. 1 OR)', 'Valeur de marché (art. 960b al. 1 CO)'],
            'FXH.REPORT.FIELD.lower_of_cost_or_market' => ['Minore tra costo e mercato (art. 960b cpv. 2 CO)', 'Lower of cost or market (Art. 960b para. 2 CO)', 'Niederstwertprinzip (Art. 960b Abs. 2 OR)', 'Valeur la plus basse entre coût et marché (art. 960b al. 2 CO)'],
            'FXH.REPORT.FIELD.level_1' => ['Livello 1', 'Level 1', 'Stufe 1', 'Niveau 1'],
            'FXH.REPORT.FIELD.level_2' => ['Livello 2', 'Level 2', 'Stufe 2', 'Niveau 2'],
            'FXH.REPORT.FIELD.level_3' => ['Livello 3', 'Level 3', 'Stufe 3', 'Niveau 3'],
        ];
    }

    /**
     * @param  array<string, array{0: string, 1: string, 2: string, 3: string}>  $values  value => [it, en, de, fr]
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumeration(string $name, array $values): array
    {
        $out = [];

        foreach ($values as $value => $tuple) {
            $out['FXH.ENUM.'.$name.'.'.$value] = $tuple;
        }

        return $out;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return array_merge(
            self::enumeration('INSTRUMENT_TYPE', [
                'fx_forward_outright' => ['Forward outright', 'FX forward outright', 'Devisentermingeschäft (Outright)', 'Terme sec de change'],
                'fx_swap' => ['Swap su cambi', 'FX swap', 'Devisenswap', 'Swap de change'],
                'fx_option_collar' => ['Collar su opzioni', 'FX option collar', 'Devisenoptions-Collar', 'Collar d’options de change'],
            ]),
            self::enumeration('HEDGE_PURPOSE', [
                'cash_flow_hedge' => ['Copertura di flussi finanziari (cash flow hedge)', 'Cash flow hedge', 'Absicherung von Zahlungsströmen (Cash Flow Hedge)', 'Couverture de flux de trésorerie (cash flow hedge)'],
                'fair_value_hedge' => ['Copertura di fair value', 'Fair value hedge', 'Absicherung des Fair Value', 'Couverture de juste valeur'],
                'speculative_non_hedge' => ['Speculativo (non di copertura)', 'Speculative (non-hedging)', 'Spekulativ (keine Absicherung)', 'Spéculatif (hors couverture)'],
            ]),
            self::enumeration('CONTRACT_STATUS', [
                'draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'partially_allocated' => ['Allocato', 'Allocated', 'Zugeordnet', 'Alloué'],
                'settled' => ['Regolato', 'Settled', 'Abgerechnet', 'Réglé'],
                'expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Échu'],
                'cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            ]),
            self::enumeration('COMMERCIAL_ITEM', [
                'customer_invoice' => ['Fattura cliente', 'Customer invoice', 'Kundenrechnung', 'Facture client'],
                'supplier_invoice' => ['Fattura fornitore', 'Supplier invoice', 'Lieferantenrechnung', 'Facture fournisseur'],
                'sales_order' => ['Ordine cliente', 'Sales order', 'Kundenauftrag', 'Commande client'],
                'purchase_order' => ['Ordine fornitore', 'Purchase order', 'Lieferantenbestellung', 'Commande fournisseur'],
            ]),
            self::enumeration('ALLOCATION_STATUS', [
                'open' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
                'settled' => ['Regolata', 'Settled', 'Abgerechnet', 'Réglée'],
                'cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            ]),
            self::enumeration('ASSET_CLASS', [
                'time_deposit' => ['Depositi a termine', 'Time deposits', 'Termineinlagen', 'Dépôts à terme'],
                'government_bond' => ['Titoli di Stato', 'Government bonds', 'Staatsanleihen', 'Obligations d’État'],
                'corporate_bond' => ['Obbligazioni societarie', 'Corporate bonds', 'Unternehmensanleihen', 'Obligations d’entreprise'],
                'money_market_fund' => ['Fondi monetari', 'Money market funds', 'Geldmarktfonds', 'Fonds monétaires'],
                'equity' => ['Azioni', 'Equities', 'Aktien', 'Actions'],
            ]),
            self::enumeration('SECURITY_TRANSACTION', [
                'buy' => ['Acquisto', 'Buy', 'Kauf', 'Achat'],
                'sell' => ['Vendita', 'Sell', 'Verkauf', 'Vente'],
                'coupon_receipt' => ['Incasso cedola', 'Coupon receipt', 'Coupon-Zahlung', 'Encaissement de coupon'],
                'maturity_redemption' => ['Rimborso a scadenza', 'Maturity redemption', 'Rückzahlung bei Fälligkeit', 'Remboursement à l’échéance'],
                'year_end_valuation' => ['Valutazione di fine anno', 'Year-end valuation', 'Jahresendbewertung', 'Évaluation de fin d’année'],
            ]),
            self::enumeration('COUPON_FREQUENCY', [
                'none' => ['Nessuna', 'None', 'Keine', 'Aucune'],
                'at_maturity' => ['A scadenza', 'At maturity', 'Bei Fälligkeit', 'À l’échéance'],
                'annual' => ['Annuale', 'Annual', 'Jährlich', 'Annuelle'],
                'semiannual' => ['Semestrale', 'Semi-annual', 'Halbjährlich', 'Semestrielle'],
                'quarterly' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
                'monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
            ]),
            self::enumeration('POOLING_TYPE', [
                'physical_zero_balancing' => ['Pooling fisico con azzeramento (ZBA)', 'Physical zero balancing (ZBA)', 'Physisches Zero Balancing (ZBA)', 'Pooling physique à solde zéro (ZBA)'],
                'target_balancing' => ['Pooling a saldo obiettivo', 'Target balancing', 'Target Balancing', 'Pooling à solde cible'],
                'notional_pooling' => ['Pooling nozionale', 'Notional pooling', 'Notional Pooling', 'Pooling notionnel'],
            ]),
            self::enumeration('DAY_COUNT', [
                'act_360' => ['ACT/360', 'ACT/360', 'ACT/360', 'ACT/360'],
                'act_365' => ['ACT/365', 'ACT/365', 'ACT/365', 'ACT/365'],
                'thirty_360' => ['30/360', '30/360', '30/360', '30/360'],
            ]),
            self::enumeration('POOL_STATUS', [
                'draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'suspended' => ['Sospeso', 'Suspended', 'Ausgesetzt', 'Suspendu'],
                'closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clôturé'],
            ]),
            self::enumeration('SWEEP_DIRECTION', [
                'upstream' => ['Verso il master', 'Upstream to master', 'Aufwärts zum Master', 'Vers le maître'],
                'downstream' => ['Dal master al partecipante', 'Downstream to participant', 'Abwärts zum Teilnehmer', 'Du maître au participant'],
                'virtual' => ['Compensazione virtuale', 'Virtual offset', 'Virtuelle Verrechnung', 'Compensation virtuelle'],
                'none' => ['Nessun movimento', 'No movement', 'Keine Bewegung', 'Aucun mouvement'],
            ]),
            self::enumeration('SAFE_HARBOUR_STATUS', [
                'compliant' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
                'breach' => ['Violazione', 'Breach', 'Verletzung', 'Violation'],
                'not_applicable' => ['Non applicabile', 'Not applicable', 'Nicht anwendbar', 'Non applicable'],
                'missing_rate' => ['Tasso ESTV mancante', 'ESTV rate missing', 'ESTV-Satz fehlt', 'Taux AFC manquant'],
            ]),
            self::enumeration('SAFE_HARBOUR_DIRECTION', [
                'loan_from_related' => ['Finanziamento ricevuto da parti correlate', 'Loan from related parties', 'Darlehen von nahestehenden Personen', 'Prêt de parties liées'],
                'advance_to_related' => ['Anticipo a parti correlate', 'Advance to related parties', 'Vorschuss an nahestehende Personen', 'Avance à des parties liées'],
            ]),
            self::enumeration('SAFE_HARBOUR_ENFORCEMENT', [
                'warn' => ['Avviso', 'Warn', 'Warnen', 'Avertir'],
                'block' => ['Blocca l’operazione', 'Block the operation', 'Vorgang blockieren', 'Bloquer l’opération'],
            ]),
            self::enumeration('FINANCING_CATEGORY', [
                'operational' => ['Finanziamento operativo', 'Operational financing', 'Betriebliche Finanzierung', 'Financement opérationnel'],
                'real_estate' => ['Finanziamento immobiliare', 'Real estate financing', 'Immobilienfinanzierung', 'Financement immobilier'],
            ]),
            self::enumeration('RATE_SOURCE', [
                'ecb' => ['BCE', 'ECB', 'EZB', 'BCE'],
                'snb' => ['BNS', 'SNB', 'SNB', 'BNS'],
                'manual' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
                'seed' => ['Dato di riferimento', 'Reference data', 'Referenzdaten', 'Données de référence'],
            ]),
            self::enumeration('ENTRY_EVENT', [
                'valuation' => ['Valutazione', 'Valuation', 'Bewertung', 'Évaluation'],
                'settlement' => ['Regolazione', 'Settlement', 'Abrechnung', 'Règlement'],
                'recycling' => ['Rilascio della riserva', 'Reserve recycling', 'Reserve-Auflösung', 'Reprise de la réserve'],
            ]),
            self::enumeration('ENTRY_STATUS', [
                'proposed' => ['Proposta', 'Proposed', 'Vorgeschlagen', 'Proposée'],
                'posted' => ['Registrata', 'Posted', 'Gebucht', 'Comptabilisée'],
            ]),
            self::enumeration('HEDGE_RATIO_STATUS', [
                'no_exposure' => ['Nessuna esposizione', 'No exposure', 'Keine Exposition', 'Aucune exposition'],
                'under_hedged' => ['Sotto-coperto', 'Under-hedged', 'Unterabgesichert', 'Sous-couvert'],
                'within_policy' => ['Nella politica', 'Within policy', 'Innerhalb der Richtlinie', 'Conforme à la politique'],
                'over_hedged' => ['Sovra-coperto', 'Over-hedged', 'Überabgesichert', 'Sur-couvert'],
                'reporting_currency' => ['Valuta di rendicontazione', 'Reporting currency', 'Berichtswährung', 'Monnaie de présentation'],
            ]),
            self::enumeration('HIERARCHY_LEVEL', [
                'level_1' => ['Livello 1 (prezzi quotati)', 'Level 1 (quoted prices)', 'Stufe 1 (Kurse)', 'Niveau 1 (prix cotés)'],
                'level_2' => ['Livello 2 (dati di mercato osservabili)', 'Level 2 (observable market data)', 'Stufe 2 (beobachtbare Marktdaten)', 'Niveau 2 (données de marché observables)'],
                'level_3' => ['Livello 3 (stime, parità dei tassi)', 'Level 3 (estimates, interest rate parity)', 'Stufe 3 (Schätzungen, Zinsparität)', 'Niveau 3 (estimations, parité des taux)'],
            ]),
            self::enumeration('NOTE_TYPE', [
                'credit_note' => ['Nota di accredito', 'Credit note', 'Gutschrift', 'Note de crédit'],
                'debit_note' => ['Nota di addebito', 'Debit note', 'Belastungsanzeige', 'Note de débit'],
            ]),
            self::enumeration('SCALAR_SIDE', [
                'credit' => ['Creditore', 'Credit', 'Haben', 'Créditeur'],
                'debit' => ['Debitore', 'Debit', 'Soll', 'Débiteur'],
                'none' => ['Saldo zero', 'Zero balance', 'Nullsaldo', 'Solde nul'],
            ]),
            self::enumeration('JURISDICTION', [
                'CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
                'IT' => ['Italia', 'Italy', 'Italien', 'Italie'],
            ]),
            self::enumeration('ACCOUNT_ROLE', [
                'derivative_asset' => ['Strumenti derivati attivi', 'Derivative assets', 'Derivative Aktiven', 'Dérivés actifs'],
                'derivative_liability' => ['Strumenti derivati passivi', 'Derivative liabilities', 'Derivative Passiven', 'Dérivés passifs'],
                'cash_flow_hedge_reserve' => ['Riserva di copertura dei flussi finanziari', 'Cash flow hedge reserve', 'Cashflow-Hedge-Reserve', 'Réserve de couverture de flux'],
                'deferred_hedge_result' => ['Risultato di copertura differito', 'Deferred hedge result', 'Abgegrenztes Absicherungsergebnis', 'Résultat de couverture différé'],
                'deferred_tax_liability' => ['Imposte differite', 'Deferred taxes', 'Latente Steuern', 'Impôts différés'],
                'derivative_gain' => ['Rivalutazioni di derivati (D.18.d)', 'Derivative gains (D.18.d)', 'Gewinne aus Derivaten (D.18.d)', 'Gains sur dérivés (D.18.d)'],
                'derivative_loss' => ['Svalutazioni di derivati (D.19.d)', 'Derivative losses (D.19.d)', 'Verluste aus Derivaten (D.19.d)', 'Pertes sur dérivés (D.19.d)'],
                'hedged_item_adjustment' => ['Rettifica dell’elemento coperto', 'Hedged item adjustment', 'Anpassung des Grundgeschäfts', 'Ajustement de l’élément couvert'],
                'realized_fx_result' => ['Risultato cambi realizzato', 'Realised FX result', 'Realisiertes Währungsergebnis', 'Résultat de change réalisé'],
                'bank_clearing' => ['Banca (regolazione)', 'Bank (clearing)', 'Bank (Abwicklung)', 'Banque (règlement)'],
                'interest_income_intercompany' => ['Interessi attivi intercompany', 'Intercompany interest income', 'Intercompany-Zinsertrag', 'Produits d’intérêts intercompany'],
                'interest_expense_intercompany' => ['Interessi passivi intercompany', 'Intercompany interest expense', 'Intercompany-Zinsaufwand', 'Charges d’intérêts intercompany'],
                'withholding_tax_receivable' => ['Credito per ritenute', 'Withholding tax receivable', 'Verrechnungssteuerguthaben', 'Créance d’impôt retenu'],
                'withholding_tax_payable' => ['Debito per ritenute', 'Withholding tax payable', 'Quellensteuerverbindlichkeit', 'Dette d’impôt retenu'],
            ]),
            self::enumeration('COMPLIANCE_CODE', [
                'safe_harbour_compliant' => ['Tasso entro il safe harbour ESTV', 'Rate within the ESTV safe harbour', 'Zinssatz innerhalb des ESTV-Safe-Harbour', 'Taux dans le safe harbour AFC'],
                'safe_harbour_breach_min_lending' => ['Tasso attivo inferiore al minimo ESTV: rischio di prestazione valutabile in denaro', 'Lending rate below the ESTV minimum: risk of a hidden profit distribution', 'Habenzins unter dem ESTV-Minimum: Risiko einer geldwerten Leistung', 'Taux créditeur inférieur au minimum AFC : risque de prestation appréciable en argent'],
                'safe_harbour_breach_max_borrowing' => ['Tasso passivo superiore al massimo ESTV: interessi eccedenti non deducibili', 'Borrowing rate above the ESTV maximum: excess interest not deductible', 'Sollzins über dem ESTV-Maximum: übersetzter Zins nicht abzugsfähig', 'Taux débiteur supérieur au maximum AFC : intérêts excédentaires non déductibles'],
                'safe_harbour_rate_missing' => ['Tasso ESTV dell’anno non disponibile', 'ESTV rate of the year not available', 'ESTV-Satz des Jahres nicht verfügbar', 'Taux AFC de l’année non disponible'],
                'it_no_safe_harbour' => ['Nessun safe harbour per l’Italia: verifica di mercato non eseguita', 'No safe harbour for Italy: arm’s length not checked', 'Kein Safe Harbour für Italien: Drittvergleich nicht geprüft', 'Pas de safe harbour pour l’Italie : prix de pleine concurrence non vérifié'],
                'no_withholding' => ['Nessuna ritenuta', 'No withholding', 'Keine Quellensteuer', 'Aucune retenue'],
                'it_interest_resident_no_withholding' => ['Interessi tra società residenti: nessuna ritenuta', 'Interest between resident companies: no withholding', 'Zinsen zwischen ansässigen Gesellschaften: keine Quellensteuer', 'Intérêts entre sociétés résidentes : aucune retenue'],
                'it_interest_associated_directive' => ['Società associate: esenzione (direttiva interessi e canoni / accordo UE-CH)', 'Associated companies: exempt (interest and royalties directive / EU-CH agreement)', 'Verbundene Gesellschaften: befreit (Zins- und Lizenzgebührenrichtlinie / Abkommen EU-CH)', 'Sociétés associées : exonération (directive intérêts et redevances / accord UE-CH)'],
                'it_interest_non_resident_26' => ['Interessi a non residenti: ritenuta del 26%', 'Interest to non-residents: 26% withholding', 'Zinsen an Nichtansässige: 26% Quellensteuer', 'Intérêts à des non-résidents : retenue de 26%'],
                'ch_interest_intercompany_no_vt' => ['Interessi intercompany a condizioni di mercato: nessuna imposta preventiva', 'Arm’s length intercompany interest: no withholding tax', 'Marktkonforme Intercompany-Zinsen: keine Verrechnungssteuer', 'Intérêts intercompany à des conditions de marché : pas d’impôt anticipé'],
                'ch_securities_vt' => ['Imposta preventiva svizzera del 35% (rimborsabile)', 'Swiss withholding tax of 35% (refundable)', '35% schweizerische Verrechnungssteuer (rückforderbar)', 'Impôt anticipé suisse de 35% (remboursable)'],
                'it_securities_time_deposit' => ['Ritenuta del 26% su depositi a termine', '26% withholding on time deposits', '26% Quellensteuer auf Termineinlagen', 'Retenue de 26% sur les dépôts à terme'],
                'it_securities_government_bond' => ['Ritenuta del 12,5% su titoli di Stato', '12.5% withholding on government bonds', '12,5% Quellensteuer auf Staatsanleihen', 'Retenue de 12,5% sur les obligations d’État'],
                'it_securities_corporate_bond' => ['Ritenuta del 26% su obbligazioni societarie', '26% withholding on corporate bonds', '26% Quellensteuer auf Unternehmensanleihen', 'Retenue de 26% sur les obligations d’entreprise'],
                'it_securities_money_market_fund' => ['Ritenuta del 26% su fondi monetari', '26% withholding on money market funds', '26% Quellensteuer auf Geldmarktfonds', 'Retenue de 26% sur les fonds monétaires'],
                'it_securities_equity' => ['Ritenuta del 26% su dividendi', '26% withholding on dividends', '26% Quellensteuer auf Dividenden', 'Retenue de 26% sur les dividendes'],
            ]),
        );
    }

    /**
     * Codes of the API problems (FxHedgingException): the client translates them as FXH.ERR.<code>.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'FXH.ERR.generic' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'FXH.ERR.account_mapping_missing' => ['Mappatura dei conti mancante: associa i ruoli contabili ai conti del piano dei conti.', 'Account mapping missing: map the posting roles to ledger accounts.', 'Kontenzuordnung fehlt: ordnen Sie die Buchungsrollen Sachkonten zu.', 'Mappage des comptes manquant : associez les rôles comptables aux comptes du plan comptable.'],
            'FXH.ERR.account_not_found' => ['Conto contabile non trovato.', 'Ledger account not found.', 'Sachkonto nicht gefunden.', 'Compte comptable introuvable.'],
            'FXH.ERR.allocation_amount_invalid' => ['L’importo da allocare deve essere positivo.', 'The amount to allocate must be positive.', 'Der zuzuordnende Betrag muss positiv sein.', 'Le montant à allouer doit être positif.'],
            'FXH.ERR.allocation_exceeds_contract' => ['L’allocazione supera il nozionale libero del contratto.', 'The allocation exceeds the free notional of the contract.', 'Die Zuordnung übersteigt das freie Nominal des Kontrakts.', 'L’allocation dépasse le notionnel libre du contrat.'],
            'FXH.ERR.allocation_exceeds_item' => ['L’allocazione supera l’importo ancora aperto del documento.', 'The allocation exceeds the amount still open on the document.', 'Die Zuordnung übersteigt den offenen Betrag des Belegs.', 'L’allocation dépasse le montant encore ouvert du document.'],
            'FXH.ERR.allocation_not_found' => ['Allocazione non trovata.', 'Allocation not found.', 'Zuordnung nicht gefunden.', 'Allocation introuvable.'],
            'FXH.ERR.allocation_not_open' => ['L’allocazione non è aperta.', 'The allocation is not open.', 'Die Zuordnung ist nicht offen.', 'L’allocation n’est pas ouverte.'],
            'FXH.ERR.bank_account_not_found' => ['Conto bancario non trovato.', 'Bank account not found.', 'Bankkonto nicht gefunden.', 'Compte bancaire introuvable.'],
            'FXH.ERR.collar_bounds_invalid' => ['Il collar richiede cap e floor, con il cap non inferiore al floor.', 'The collar needs a cap and a floor, with the cap not below the floor.', 'Der Collar braucht Cap und Floor, wobei der Cap nicht unter dem Floor liegt.', 'Le collar exige un cap et un floor, le cap n’étant pas inférieur au floor.'],
            'FXH.ERR.company_not_found' => ['Società non trovata.', 'Company not found.', 'Gesellschaft nicht gefunden.', 'Société introuvable.'],
            'FXH.ERR.contract_code_taken' => ['Il codice del contratto esiste già.', 'The contract code already exists.', 'Der Kontraktcode existiert bereits.', 'Le code du contrat existe déjà.'],
            'FXH.ERR.contract_dates_invalid' => ['Le date devono rispettare l’ordine negoziazione, valuta, scadenza.', 'The dates must follow the order trade, value, maturity.', 'Die Daten müssen der Reihenfolge Abschluss, Valuta, Fälligkeit folgen.', 'Les dates doivent respecter l’ordre négociation, valeur, échéance.'],
            'FXH.ERR.contract_fully_settled' => ['Il contratto è già interamente regolato.', 'The contract is already fully settled.', 'Der Kontrakt ist bereits vollständig abgerechnet.', 'Le contrat est déjà entièrement réglé.'],
            'FXH.ERR.contract_has_settlements' => ['Il contratto ha regolazioni e non può essere annullato.', 'The contract has settlements and cannot be cancelled.', 'Der Kontrakt hat Abrechnungen und kann nicht storniert werden.', 'Le contrat a des règlements et ne peut pas être annulé.'],
            'FXH.ERR.contract_not_allocatable' => ['Il contratto deve essere attivo per essere allocato.', 'The contract must be active to be allocated.', 'Der Kontrakt muss aktiv sein, um zugeordnet zu werden.', 'Le contrat doit être actif pour être alloué.'],
            'FXH.ERR.contract_not_cancellable' => ['Il contratto non può essere annullato in questo stato.', 'The contract cannot be cancelled in this state.', 'Der Kontrakt kann in diesem Status nicht storniert werden.', 'Le contrat ne peut pas être annulé dans cet état.'],
            'FXH.ERR.contract_not_draft' => ['Solo un contratto in bozza può essere attivato.', 'Only a draft contract can be activated.', 'Nur ein Entwurf kann aktiviert werden.', 'Seul un contrat en brouillon peut être activé.'],
            'FXH.ERR.contract_not_editable' => ['Solo un contratto in bozza può essere modificato.', 'Only a draft contract can be edited.', 'Nur ein Entwurf kann bearbeitet werden.', 'Seul un contrat en brouillon peut être modifié.'],
            'FXH.ERR.contract_not_expirable' => ['Il contratto non è scaduto o non è attivo.', 'The contract has not matured or is not active.', 'Der Kontrakt ist nicht fällig oder nicht aktiv.', 'Le contrat n’est pas échu ou n’est pas actif.'],
            'FXH.ERR.contract_not_found' => ['Contratto non trovato.', 'Contract not found.', 'Kontrakt nicht gefunden.', 'Contrat introuvable.'],
            'FXH.ERR.contract_not_settleable' => ['Il contratto deve essere attivo per essere regolato.', 'The contract must be active to be settled.', 'Der Kontrakt muss aktiv sein, um abgerechnet zu werden.', 'Le contrat doit être actif pour être réglé.'],
            'FXH.ERR.contract_not_valuable' => ['Il contratto deve essere attivo per essere valutato.', 'The contract must be active to be valued.', 'Der Kontrakt muss aktiv sein, um bewertet zu werden.', 'Le contrat doit être actif pour être évalué.'],
            'FXH.ERR.coupon_amount_required' => ['Indica l’importo lordo della cedola.', 'Enter the gross coupon amount.', 'Geben Sie den Brutto-Couponbetrag an.', 'Indiquez le montant brut du coupon.'],
            'FXH.ERR.coupon_frequency_invalid' => ['Frequenza della cedola non valida.', 'Invalid coupon frequency.', 'Ungültige Couponfrequenz.', 'Fréquence de coupon invalide.'],
            'FXH.ERR.currencies_must_differ' => ['Le valute acquistata e venduta devono essere diverse.', 'The buy and sell currencies must differ.', 'Kauf- und Verkaufswährung müssen verschieden sein.', 'Les devises achetée et vendue doivent être différentes.'],
            'FXH.ERR.entry_not_balanced' => ['La scrittura non è in pareggio.', 'The entry is not balanced.', 'Die Buchung ist nicht ausgeglichen.', 'L’écriture n’est pas équilibrée.'],
            'FXH.ERR.entry_not_found' => ['Scrittura non trovata.', 'Entry not found.', 'Buchung nicht gefunden.', 'Écriture introuvable.'],
            'FXH.ERR.fiscal_period_unavailable' => ['Nessun periodo contabile aperto per la data.', 'No open fiscal period for the date.', 'Keine offene Buchungsperiode für das Datum.', 'Aucune période comptable ouverte pour la date.'],
            'FXH.ERR.header_currency_mismatch' => ['La valuta del conto master non coincide con quella del pool.', 'The master account currency differs from the pool currency.', 'Die Währung des Masterkontos weicht von der des Pools ab.', 'La devise du compte maître diffère de celle du pool.'],
            'FXH.ERR.hedge_documentation_required' => ['Una copertura richiede la descrizione dell’elemento coperto prima dell’attivazione.', 'A hedge needs the description of the hedged item before activation.', 'Eine Absicherung braucht vor der Aktivierung die Beschreibung des Grundgeschäfts.', 'Une couverture exige la description de l’élément couvert avant l’activation.'],
            'FXH.ERR.holding_closed' => ['La posizione è chiusa.', 'The position is closed.', 'Die Position ist geschlossen.', 'La position est clôturée.'],
            'FXH.ERR.holding_not_found' => ['Titolo non trovato.', 'Security not found.', 'Wertschrift nicht gefunden.', 'Titre introuvable.'],
            'FXH.ERR.intercompany_account_missing' => ['Un partecipante non ha il conto contabile intercompany.', 'A participant has no intercompany ledger account.', 'Ein Teilnehmer hat kein Intercompany-Sachkonto.', 'Un participant n’a pas de compte comptable intercompany.'],
            'FXH.ERR.isin_invalid' => ['Codice ISIN non valido.', 'Invalid ISIN code.', 'Ungültiger ISIN-Code.', 'Code ISIN invalide.'],
            'FXH.ERR.item_currency_mismatch' => ['La valuta del documento non coincide con quella del contratto.', 'The document currency does not match the contract.', 'Die Währung des Belegs passt nicht zum Kontrakt.', 'La devise du document ne correspond pas au contrat.'],
            'FXH.ERR.item_not_found' => ['Documento non trovato.', 'Document not found.', 'Beleg nicht gefunden.', 'Document introuvable.'],
            'FXH.ERR.item_not_open' => ['Il documento non è aperto o è già saldato.', 'The document is not open or already paid.', 'Der Beleg ist nicht offen oder bereits bezahlt.', 'Le document n’est pas ouvert ou déjà payé.'],
            'FXH.ERR.ledger_posting_failed' => ['La contabilità generale ha rifiutato la scrittura.', 'The general ledger refused the entry.', 'Die Finanzbuchhaltung hat die Buchung abgelehnt.', 'Le grand livre a refusé l’écriture.'],
            'FXH.ERR.liquidation_already_posted' => ['La liquidazione del trimestre è già contabilizzata.', 'The liquidation of the quarter is already posted.', 'Die Abrechnung des Quartals ist bereits gebucht.', 'La liquidation du trimestre est déjà comptabilisée.'],
            'FXH.ERR.liquidation_before_last_movement' => ['Esistono movimenti successivi alla fine del trimestre.', 'There are movements after the end of the quarter.', 'Es gibt Bewegungen nach Quartalsende.', 'Il existe des mouvements après la fin du trimestre.'],
            'FXH.ERR.liquidation_nothing_to_settle' => ['Nessun interesse da liquidare nel trimestre.', 'No interest to settle in the quarter.', 'Keine Zinsen im Quartal abzurechnen.', 'Aucun intérêt à liquider dans le trimestre.'],
            'FXH.ERR.notional_not_positive' => ['Il nozionale deve essere positivo.', 'The notional must be positive.', 'Das Nominal muss positiv sein.', 'Le notionnel doit être positif.'],
            'FXH.ERR.participant_already_in_pool' => ['Il conto partecipa già al pool.', 'The account already takes part in the pool.', 'Das Konto nimmt bereits am Pool teil.', 'Le compte participe déjà au pool.'],
            'FXH.ERR.participant_band_invalid' => ['La soglia minima non può superare la massima.', 'The floor cannot exceed the ceiling.', 'Die Untergrenze darf die Obergrenze nicht übersteigen.', 'Le plancher ne peut pas dépasser le plafond.'],
            'FXH.ERR.participant_currency_mismatch' => ['La valuta del conto non coincide con quella del pool.', 'The account currency differs from the pool currency.', 'Die Kontowährung weicht von der des Pools ab.', 'La devise du compte diffère de celle du pool.'],
            'FXH.ERR.participant_has_history' => ['Il partecipante ha uno storico: disattivalo invece di rimuoverlo.', 'The participant has history: deactivate it instead of removing it.', 'Der Teilnehmer hat eine Historie: deaktivieren statt entfernen.', 'Le participant a un historique : désactivez-le au lieu de le retirer.'],
            'FXH.ERR.participant_is_master_account' => ['Il conto master non può essere un partecipante.', 'The master account cannot be a participant.', 'Das Masterkonto kann kein Teilnehmer sein.', 'Le compte maître ne peut pas être un participant.'],
            'FXH.ERR.participant_not_found' => ['Partecipante non trovato.', 'Participant not found.', 'Teilnehmer nicht gefunden.', 'Participant introuvable.'],
            'FXH.ERR.pool_closed' => ['Il pool è chiuso.', 'The pool is closed.', 'Der Pool ist geschlossen.', 'Le pool est clôturé.'],
            'FXH.ERR.pool_code_taken' => ['Il codice del pool esiste già.', 'The pool code already exists.', 'Der Pool-Code existiert bereits.', 'Le code du pool existe déjà.'],
            'FXH.ERR.pool_currency_locked' => ['La valuta non si può cambiare dopo i primi movimenti.', 'The currency cannot change after the first movements.', 'Die Währung kann nach den ersten Bewegungen nicht geändert werden.', 'La devise ne peut pas changer après les premiers mouvements.'],
            'FXH.ERR.pool_not_activatable' => ['Il pool non può essere attivato in questo stato.', 'The pool cannot be activated in this state.', 'Der Pool kann in diesem Status nicht aktiviert werden.', 'Le pool ne peut pas être activé dans cet état.'],
            'FXH.ERR.pool_not_active' => ['Il pool non è attivo.', 'The pool is not active.', 'Der Pool ist nicht aktiv.', 'Le pool n’est pas actif.'],
            'FXH.ERR.pool_not_found' => ['Cash pool non trovato.', 'Cash pool not found.', 'Cash Pool nicht gefunden.', 'Cash pool introuvable.'],
            'FXH.ERR.pool_without_participants' => ['Il pool non ha partecipanti attivi.', 'The pool has no active participants.', 'Der Pool hat keine aktiven Teilnehmer.', 'Le pool n’a aucun participant actif.'],
            'FXH.ERR.price_required' => ['Indica il prezzo.', 'Enter the price.', 'Geben Sie den Kurs an.', 'Indiquez le cours.'],
            'FXH.ERR.quantity_and_price_required' => ['Indica quantità e prezzo positivi.', 'Enter a positive quantity and price.', 'Geben Sie positive Menge und Kurs an.', 'Indiquez une quantité et un cours positifs.'],
            'FXH.ERR.quantity_exceeds_holding' => ['La quantità supera quella in portafoglio.', 'The quantity exceeds the holding.', 'Die Menge übersteigt den Bestand.', 'La quantité dépasse la position détenue.'],
            'FXH.ERR.quarter_invalid' => ['Trimestre non valido.', 'Invalid quarter.', 'Ungültiges Quartal.', 'Trimestre invalide.'],
            'FXH.ERR.rate_not_found' => ['Tasso non trovato.', 'Rate not found.', 'Kurs nicht gefunden.', 'Taux introuvable.'],
            'FXH.ERR.rate_not_positive' => ['Il tasso deve essere positivo.', 'The rate must be positive.', 'Der Kurs muss positiv sein.', 'Le taux doit être positif.'],
            'FXH.ERR.rate_same_currency' => ['Le due valute devono essere diverse.', 'The two currencies must differ.', 'Die beiden Währungen müssen verschieden sein.', 'Les deux devises doivent être différentes.'],
            'FXH.ERR.rate_source_not_importable' => ['La fonte non è importabile.', 'The source cannot be imported.', 'Die Quelle kann nicht importiert werden.', 'La source n’est pas importable.'],
            'FXH.ERR.rate_unavailable' => ['Tasso di cambio non disponibile per la data: inseriscilo in Dati di mercato.', 'Exchange rate not available for the date: enter it in the market data.', 'Wechselkurs für das Datum nicht verfügbar: in den Marktdaten erfassen.', 'Taux de change indisponible pour la date : saisissez-le dans les données de marché.'],
            'FXH.ERR.safe_harbour_breach_blocked' => ['Operazione bloccata: i tassi intercompany violano il safe harbour ESTV (rischio di imposta preventiva del 35%).', 'Operation blocked: the intercompany rates breach the ESTV safe harbour (35% withholding tax risk).', 'Vorgang blockiert: die Intercompany-Zinsen verletzen das ESTV-Safe-Harbour (Risiko 35% Verrechnungssteuer).', 'Opération bloquée : les taux intercompany violent le safe harbour AFC (risque d’impôt anticipé de 35%).'],
            'FXH.ERR.settlement_amount_invalid' => ['Importo di regolazione non valido.', 'Invalid settlement amount.', 'Ungültiger Abrechnungsbetrag.', 'Montant de règlement invalide.'],
            'FXH.ERR.settlement_exceeds_contract' => ['La regolazione supera il nozionale residuo del contratto.', 'The settlement exceeds the remaining notional of the contract.', 'Die Abrechnung übersteigt das Restnominal des Kontrakts.', 'Le règlement dépasse le notionnel restant du contrat.'],
            'FXH.ERR.speculative_cannot_be_allocated' => ['Un derivato speculativo non può essere allocato a documenti.', 'A speculative derivative cannot be allocated to documents.', 'Ein spekulatives Derivat kann Belegen nicht zugeordnet werden.', 'Un dérivé spéculatif ne peut pas être alloué à des documents.'],
            'FXH.ERR.strike_required' => ['Indica il tasso a termine (o spot e punti swap).', 'Enter the forward rate (or spot and swap points).', 'Geben Sie den Terminkurs an (oder Kassakurs und Swap-Punkte).', 'Indiquez le taux à terme (ou le comptant et les points de swap).'],
            'FXH.ERR.swap_needs_spot' => ['Lo swap richiede il cambio spot alla stipula.', 'The swap needs the spot rate at inception.', 'Der Swap braucht den Kassakurs bei Abschluss.', 'Le swap exige le cours comptant à la conclusion.'],
            'FXH.ERR.sweep_already_executed' => ['Lo sweep della data è già stato eseguito.', 'The sweep of this date was already executed.', 'Der Sweep dieses Datums wurde bereits ausgeführt.', 'Le sweep de cette date a déjà été exécuté.'],
            'FXH.ERR.sweep_date_before_last_movement' => ['Esistono movimenti con data successiva: non si può eseguire uno sweep retrodatato.', 'There are later movements: a back-dated sweep cannot run.', 'Es gibt spätere Bewegungen: ein rückdatierter Sweep ist nicht möglich.', 'Il existe des mouvements postérieurs : un sweep antidaté est impossible.'],
            'FXH.ERR.target_balance_invalid' => ['Il saldo obiettivo non può essere negativo.', 'The target balance cannot be negative.', 'Der Zielsaldo darf nicht negativ sein.', 'Le solde cible ne peut pas être négatif.'],
            'FXH.ERR.tenant_missing' => ['Nessuna società attiva.', 'No active company.', 'Keine aktive Gesellschaft.', 'Aucune société active.'],
            'FXH.ERR.unsupported_jurisdiction' => ['Giurisdizione non supportata: sono previste solo Svizzera e Italia.', 'Unsupported jurisdiction: only Switzerland and Italy are covered.', 'Nicht unterstützte Rechtsordnung: nur Schweiz und Italien sind abgedeckt.', 'Juridiction non prise en charge : seules la Suisse et l’Italie sont couvertes.'],
        ];
    }
}
