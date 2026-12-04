<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the non-profit area of the associations module (Mod 107): the menu, the dashboard of the year, the annual membership fee campaign wizard,
 * the donations form with the Italian cash rule, and the labels of the declarative pages (member register, funds, donor certificates and statutory accounts).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (ETS, RUNTS, FER 21, QR-Bill, SEPA, FatturaPA, TWINT) stay untranslated. Placeholders are written {name}.
 */
final class NonProfitUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::dashboard(),
            self::wizard(),
            self::donations(),
            self::resources(),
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
            'NAV.NONPROFIT' => ['Non-profit e quote', 'Non-profit & fees', 'Non-Profit & Beiträge', 'Non-profit et cotisations'],
            'NAV.NONPROFIT_DASHBOARD' => ['Cruscotto non-profit', 'Non-profit dashboard', 'Non-Profit-Übersicht', 'Tableau de bord non-profit'],
            'NAV.NONPROFIT_MEMBERS' => ['Libro soci e nuclei', 'Member register & households', 'Mitgliederverzeichnis & Haushalte', 'Registre des membres et ménages'],
            'NAV.NONPROFIT_FEE_CAMPAIGN' => ['Campagna quote annuali', 'Annual fee campaign', 'Jahresbeitragskampagne', 'Campagne de cotisations annuelles'],
            'NAV.NONPROFIT_DONATIONS' => ['Erogazioni liberali', 'Donations', 'Spenden', 'Dons et libéralités'],
            'NAV.NONPROFIT_FUNDS' => ['Fondi vincolati', 'Restricted funds', 'Zweckgebundene Fonds', 'Fonds affectés'],
            'NAV.NONPROFIT_CERTIFICATES' => ['Attestazioni donatori', 'Donor certificates', 'Spendenbescheinigungen', 'Attestations de dons'],
            'NAV.NONPROFIT_STATEMENTS' => ['Bilancio ETS e FER 21', 'ETS & FER 21 accounts', 'ETS- und FER-21-Abschluss', 'Comptes ETS et RPC 21'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'NONPROFIT.DASH.TITLE' => ['Cruscotto dell\'ente non-profit', 'Non-profit dashboard', 'Übersicht der Non-Profit-Organisation', 'Tableau de bord de l\'organisme non-profit'],
            'NONPROFIT.DASH.SUBTITLE' => ['Soci, quote, fondi e donazioni deducibili dell\'anno', 'Members, dues, funds and deductible donations of the year', 'Mitglieder, Beiträge, Fonds und abzugsfähige Spenden des Jahres', 'Membres, cotisations, fonds et dons déductibles de l\'année'],
            'NONPROFIT.DASH.YEAR' => ['Anno', 'Year', 'Jahr', 'Année'],
            'NONPROFIT.DASH.LOAD_ERROR' => ['Impossibile caricare i dati del cruscotto.', 'The dashboard data could not be loaded.', 'Die Übersichtsdaten konnten nicht geladen werden.', 'Les données du tableau de bord n\'ont pas pu être chargées.'],
            'NONPROFIT.DASH.ACTIVE_MEMBERS' => ['Soci attivi', 'Active members', 'Aktive Mitglieder', 'Membres actifs'],
            'NONPROFIT.DASH.VOTING_MEMBERS' => ['Soci con diritto di voto', 'Voting members', 'Stimmberechtigte Mitglieder', 'Membres avec droit de vote'],
            'NONPROFIT.DASH.DONATIONS_COUNT' => ['Donazioni dell\'anno', 'Donations of the year', 'Spenden des Jahres', 'Dons de l\'année'],
            'NONPROFIT.DASH.DEDUCTIBLE_DONATIONS' => ['Donazioni deducibili (da inizio anno)', 'Deductible donations (year to date)', 'Abzugsfähige Spenden (seit Jahresbeginn)', 'Dons déductibles (depuis le début de l\'année)'],
            'NONPROFIT.DASH.NON_DEDUCTIBLE' => ['Non deducibili', 'Not deductible', 'Nicht abzugsfähig', 'Non déductibles'],
            'NONPROFIT.DASH.DUES' => ['Quote associative', 'Membership dues', 'Mitgliederbeiträge', 'Cotisations'],
            'NONPROFIT.DASH.COLLECTED' => ['Incassato', 'Collected', 'Eingezogen', 'Encaissé'],
            'NONPROFIT.DASH.BILLED' => ['Fatturato', 'Billed', 'Verrechnet', 'Facturé'],
            'NONPROFIT.DASH.FUNDS' => ['Fondi', 'Funds', 'Fonds', 'Fonds'],
            'NONPROFIT.DASH.RESTRICTED' => ['Fondi vincolati', 'Restricted funds', 'Zweckgebundene Fonds', 'Fonds affectés'],
            'NONPROFIT.DASH.UNRESTRICTED' => ['Fondo libero', 'Unrestricted fund', 'Freies Kapital', 'Fonds libre'],
            'NONPROFIT.DASH.FUND_BREAKDOWN' => ['Fondo libero e fondi vincolati', 'Unrestricted and restricted funds', 'Freies Kapital und zweckgebundene Fonds', 'Fonds libre et fonds affectés'],
            'NONPROFIT.DASH.BALANCE' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'NONPROFIT.DASH.TARGET' => ['Obiettivo', 'Target', 'Ziel', 'Objectif'],
            'NONPROFIT.FUND.FREE' => ['Fondo libero', 'Unrestricted fund', 'Freies Kapital', 'Fonds libre'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wizard(): array
    {
        return [
            'NONPROFIT.WIZARD.TITLE' => ['Campagna delle quote associative annuali', 'Annual membership fee campaign', 'Kampagne der jährlichen Mitgliederbeiträge', 'Campagne des cotisations annuelles'],
            'NONPROFIT.WIZARD.SUBTITLE' => ['Calcola, fattura e invia in un solo lotto le quote di tutti i soci', 'Calculate, bill and send the fees of all members in a single batch', 'Beiträge aller Mitglieder in einem Lauf berechnen, verrechnen und versenden', 'Calculer, facturer et envoyer en un seul lot les cotisations de tous les membres'],
            'NONPROFIT.WIZARD.STEP_CONFIGURE' => ['Impostazioni', 'Settings', 'Einstellungen', 'Paramètres'],
            'NONPROFIT.WIZARD.STEP_PREVIEW' => ['Anteprima delle quote', 'Fee preview', 'Beitragsvorschau', 'Aperçu des cotisations'],
            'NONPROFIT.WIZARD.STEP_RUN' => ['Esecuzione', 'Run', 'Ausführung', 'Exécution'],
            'NONPROFIT.WIZARD.FISCAL_YEAR' => ['Anno', 'Year', 'Jahr', 'Année'],
            'NONPROFIT.WIZARD.CAMPAIGN_NAME' => ['Nome della campagna', 'Campaign name', 'Name der Kampagne', 'Nom de la campagne'],
            'NONPROFIT.WIZARD.BILLING_DATE' => ['Data di fatturazione', 'Billing date', 'Rechnungsdatum', 'Date de facturation'],
            'NONPROFIT.WIZARD.DUE_DATE' => ['Data di scadenza', 'Due date', 'Fälligkeitsdatum', 'Date d\'échéance'],
            'NONPROFIT.WIZARD.DUE_AFTER_BILLING' => ['La scadenza non può precedere la data di fatturazione.', 'The due date cannot be before the billing date.', 'Die Fälligkeit darf nicht vor dem Rechnungsdatum liegen.', 'L\'échéance ne peut pas précéder la date de facturation.'],
            'NONPROFIT.WIZARD.CATEGORIES' => ['Categorie di soci', 'Member categories', 'Mitgliederkategorien', 'Catégories de membres'],
            'NONPROFIT.WIZARD.ALL_CATEGORIES' => ['Tutte le categorie', 'All categories', 'Alle Kategorien', 'Toutes les catégories'],
            'NONPROFIT.WIZARD.CHANNEL' => ['Canale di pagamento', 'Payment channel', 'Zahlungskanal', 'Canal de paiement'],
            'NONPROFIT.WIZARD.OPEN_AMOUNT' => ['Bollettino per donazione a importo libero', 'Open-amount donation slip', 'Einzahlungsschein für freie Spende', 'Bulletin de don à montant libre'],
            'NONPROFIT.WIZARD.OPEN_AMOUNT_HINT' => ['Aggiunge a ogni avviso una QR-fattura senza importo, per una donazione volontaria.', 'Adds to every notice a QR-bill without an amount for a voluntary donation.', 'Fügt jeder Zahlungsaufforderung eine QR-Rechnung ohne Betrag für eine freiwillige Spende bei.', 'Ajoute à chaque avis une QR-facture sans montant pour un don volontaire.'],
            'NONPROFIT.WIZARD.NEXT' => ['Calcola l\'anteprima', 'Calculate the preview', 'Vorschau berechnen', 'Calculer l\'aperçu'],
            'NONPROFIT.WIZARD.BACK' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'NONPROFIT.WIZARD.MEMBERS' => ['Soci', 'Members', 'Mitglieder', 'Membres'],
            'NONPROFIT.WIZARD.PAYING' => ['Da fatturare', 'To bill', 'Zu verrechnen', 'À facturer'],
            'NONPROFIT.WIZARD.WAIVED' => ['Esentati', 'Exempt', 'Befreit', 'Exemptés'],
            'NONPROFIT.WIZARD.TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'NONPROFIT.WIZARD.HOUSEHOLD_POSITION' => ['Nucleo: {position}° componente', 'Household: member no. {position}', 'Haushalt: Mitglied Nr. {position}', 'Ménage : membre n° {position}'],
            'NONPROFIT.WIZARD.TO_BILL' => ['Da fatturare', 'To bill', 'Zu verrechnen', 'À facturer'],
            'NONPROFIT.WIZARD.RUN' => ['Esegui il lotto', 'Run the batch', 'Lauf starten', 'Lancer le lot'],
            'NONPROFIT.WIZARD.GENERATED' => ['Avvisi generati', 'Notices generated', 'Erstellte Aufforderungen', 'Avis générés'],
            'NONPROFIT.WIZARD.BILLED' => ['Fatturato', 'Billed', 'Verrechnet', 'Facturé'],
            'NONPROFIT.WIZARD.COLLECTED' => ['Incassato', 'Collected', 'Eingezogen', 'Encaissé'],
            'NONPROFIT.WIZARD.COLLECTION_RATE' => ['Tasso di incasso', 'Collection rate', 'Einzugsquote', 'Taux d\'encaissement'],
            'NONPROFIT.WIZARD.SOME_FAILED' => ['{count} quote non sono state addebitate: controlla i motivi e riprova.', '{count} fees could not be charged: check the reasons and try again.', '{count} Beiträge konnten nicht verrechnet werden: Gründe prüfen und erneut versuchen.', '{count} cotisations n\'ont pas pu être facturées : vérifier les motifs et réessayer.'],
            'NONPROFIT.WIZARD.RETRY' => ['Riprova le quote fallite', 'Retry the failed fees', 'Fehlgeschlagene Beiträge erneut versuchen', 'Réessayer les cotisations échouées'],
            'NONPROFIT.WIZARD.DOWNLOAD_NOTICES' => ['Scarica tutti gli avvisi (PDF)', 'Download all notices (PDF)', 'Alle Aufforderungen herunterladen (PDF)', 'Télécharger tous les avis (PDF)'],
            'NONPROFIT.WIZARD.NOTICE' => ['Avviso', 'Notice', 'Aufforderung', 'Avis'],
            'NONPROFIT.WIZARD.PREVIEW_ERROR' => ['Impossibile calcolare l\'anteprima.', 'The preview could not be calculated.', 'Die Vorschau konnte nicht berechnet werden.', 'L\'aperçu n\'a pas pu être calculé.'],
            'NONPROFIT.WIZARD.RUN_ERROR' => ['Impossibile eseguire la campagna.', 'The campaign could not be run.', 'Die Kampagne konnte nicht ausgeführt werden.', 'La campagne n\'a pas pu être exécutée.'],
            'NONPROFIT.WIZARD.NOTICES_ERROR' => ['Impossibile generare gli avvisi di pagamento.', 'The payment notices could not be generated.', 'Die Zahlungsaufforderungen konnten nicht erstellt werden.', 'Les avis de paiement n\'ont pas pu être générés.'],
            'NONPROFIT.COL.member' => ['Socio', 'Member', 'Mitglied', 'Membre'],
            'NONPROFIT.COL.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'NONPROFIT.COL.household' => ['Nucleo', 'Household', 'Haushalt', 'Ménage'],
            'NONPROFIT.COL.base' => ['Quota', 'Fee', 'Beitrag', 'Cotisation'],
            'NONPROFIT.COL.discount' => ['Sconto', 'Discount', 'Rabatt', 'Rabais'],
            'NONPROFIT.COL.final' => ['Da pagare', 'To pay', 'Zu bezahlen', 'À payer'],
            'NONPROFIT.COL.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'NONPROFIT.COL.channel' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'NONPROFIT.COL.date' => ['Data', 'Date', 'Datum', 'Date'],
            'NONPROFIT.COL.donor' => ['Donatore', 'Donor', 'Spender', 'Donateur'],
            'NONPROFIT.COL.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'NONPROFIT.COL.fund' => ['Fondo', 'Fund', 'Fonds', 'Fonds'],
            'NONPROFIT.COL.tax' => ['Trattamento fiscale', 'Tax treatment', 'Steuerliche Behandlung', 'Traitement fiscal'],
            'NONPROFIT.CHANNEL.swiss_qr_bill' => ['QR-fattura svizzera', 'Swiss QR-bill', 'Schweizer QR-Rechnung', 'QR-facture suisse'],
            'NONPROFIT.CHANNEL.sepa_sdd' => ['Addebito diretto SEPA', 'SEPA direct debit', 'SEPA-Lastschrift', 'Prélèvement SEPA'],
            'NONPROFIT.CHANNEL.fattura_pa' => ['FatturaPA', 'FatturaPA', 'FatturaPA', 'FatturaPA'],
            'NONPROFIT.CHANNEL.stripe' => ['Link di pagamento Stripe', 'Stripe payment link', 'Stripe-Zahlungslink', 'Lien de paiement Stripe'],
            'NONPROFIT.CHANNEL.manual' => ['Manuale (segreteria o bonifico)', 'Manual (office or transfer)', 'Manuell (Sekretariat oder Überweisung)', 'Manuel (secrétariat ou virement)'],
            'NONPROFIT.STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'NONPROFIT.STATUS.processing' => ['In elaborazione', 'Processing', 'In Bearbeitung', 'En cours'],
            'NONPROFIT.STATUS.completed' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'NONPROFIT.STATUS.partially_failed' => ['Completata con errori', 'Completed with errors', 'Mit Fehlern abgeschlossen', 'Terminée avec erreurs'],
            'NONPROFIT.ITEM.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'NONPROFIT.ITEM.invoiced' => ['Fatturata', 'Billed', 'Verrechnet', 'Facturée'],
            'NONPROFIT.ITEM.paid' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
            'NONPROFIT.ITEM.waived' => ['Esentata', 'Waived', 'Erlassen', 'Exemptée'],
            'NONPROFIT.ITEM.failed' => ['Non riuscita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
            'NONPROFIT.WAIVE.honorary' => ['Socio onorario', 'Honorary member', 'Ehrenmitglied', 'Membre d\'honneur'],
            'NONPROFIT.WAIVE.no_fee' => ['Nessuna quota prevista', 'No fee set', 'Kein Beitrag vorgesehen', 'Aucune cotisation prévue'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function donations(): array
    {
        return [
            'NONPROFIT.DONATIONS.TITLE' => ['Erogazioni liberali e donazioni', 'Donations and gifts', 'Spenden und Zuwendungen', 'Dons et libéralités'],
            'NONPROFIT.DONATIONS.SUBTITLE' => ['Registro delle donazioni con il trattamento fiscale di ciascuna', 'Register of the donations with the tax treatment of each', 'Spendenverzeichnis mit der steuerlichen Behandlung jeder Spende', 'Registre des dons avec le traitement fiscal de chacun'],
            'NONPROFIT.DONATIONS.NEW' => ['Registra una donazione', 'Record a donation', 'Spende erfassen', 'Enregistrer un don'],
            'NONPROFIT.DONATIONS.DEDUCTIBLE' => ['Deducibile', 'Deductible', 'Abzugsfähig', 'Déductible'],
            'NONPROFIT.DONATIONS.RECEIPT' => ['Ricevuta', 'Receipt', 'Quittung', 'Reçu'],
            'NONPROFIT.DONATIONS.KIND' => ['Tipo di donazione', 'Kind of donation', 'Art der Spende', 'Type de don'],
            'NONPROFIT.DONATIONS.KIND_MONEY' => ['In denaro', 'Money', 'Geld', 'Argent'],
            'NONPROFIT.DONATIONS.KIND_IN_KIND' => ['In natura', 'In kind', 'Sachspende', 'En nature'],
            'NONPROFIT.DONATIONS.AMOUNT_INVALID' => ['Indicare un importo valido, con al massimo due decimali.', 'Enter a valid amount with at most two decimals.', 'Gültigen Betrag mit höchstens zwei Dezimalstellen angeben.', 'Indiquer un montant valide avec au plus deux décimales.'],
            'NONPROFIT.DONATIONS.IN_KIND_DESCRIPTION' => ['Descrizione del bene donato', 'Description of the gift', 'Beschreibung der Sachspende', 'Description du bien donné'],
            'NONPROFIT.DONATIONS.CASH_WARNING' => ['Contanti: la donazione viene registrata come entrata del fondo, ma non è deducibile né detraibile perché il pagamento non è tracciabile (art. 83 D.Lgs. 117/2017).', 'Cash: the donation is recorded as income of the fund, but it is not deductible because the payment is not traceable (art. 83 D.Lgs. 117/2017).', 'Bargeld: Die Spende wird als Einnahme des Fonds erfasst, ist aber nicht abzugsfähig, weil die Zahlung nicht nachvollziehbar ist (Art. 83 D.Lgs. 117/2017).', 'Espèces : le don est enregistré comme recette du fonds, mais n\'est pas déductible car le paiement n\'est pas traçable (art. 83 D.Lgs. 117/2017).'],
            'NONPROFIT.DONATIONS.FUND_HINT' => ['Senza fondo la donazione va al fondo libero.', 'Without a fund the donation goes to the unrestricted fund.', 'Ohne Fonds geht die Spende ins freie Kapital.', 'Sans fonds, le don va au fonds libre.'],
            'NONPROFIT.DONATIONS.PURPOSE' => ['Finalità', 'Purpose', 'Zweck', 'Destination'],
            'NONPROFIT.DONATIONS.SAVED' => ['Donazione registrata.', 'Donation recorded.', 'Spende erfasst.', 'Don enregistré.'],
            'NONPROFIT.DONATIONS.SAVE_ERROR' => ['La donazione non è stata registrata.', 'The donation was not recorded.', 'Die Spende wurde nicht erfasst.', 'Le don n\'a pas été enregistré.'],
            'NONPROFIT.DONATIONS.RECEIPT_ISSUED' => ['Ricevuta emessa.', 'Receipt issued.', 'Quittung ausgestellt.', 'Reçu émis.'],
            'NONPROFIT.DONATIONS.RECEIPT_ERROR' => ['La ricevuta non è stata emessa: serve un donatore e non ne deve esistere già una valida.', 'The receipt was not issued: a donor is needed and no valid receipt may exist yet.', 'Die Quittung wurde nicht ausgestellt: Es braucht eine spendende Person und es darf noch keine gültige geben.', 'Le reçu n\'a pas été émis : un donateur est nécessaire et aucun reçu valide ne doit exister.'],
            'NONPROFIT.DONATION_CHANNEL.bank_transfer' => ['Bonifico bancario', 'Bank transfer', 'Banküberweisung', 'Virement bancaire'],
            'NONPROFIT.DONATION_CHANNEL.qr_bill' => ['QR-fattura', 'QR-bill', 'QR-Rechnung', 'QR-facture'],
            'NONPROFIT.DONATION_CHANNEL.twint' => ['TWINT', 'TWINT', 'TWINT', 'TWINT'],
            'NONPROFIT.DONATION_CHANNEL.card' => ['Carta', 'Card', 'Karte', 'Carte'],
            'NONPROFIT.DONATION_CHANNEL.sepa_sdd' => ['Addebito diretto SEPA', 'SEPA direct debit', 'SEPA-Lastschrift', 'Prélèvement SEPA'],
            'NONPROFIT.DONATION_CHANNEL.cash' => ['Contanti', 'Cash', 'Bargeld', 'Espèces'],
            'NONPROFIT.REASON.cash_not_traceable_art_83' => ['Contanti: non tracciabile (art. 83)', 'Cash: not traceable (art. 83)', 'Bargeld: nicht nachvollziehbar (Art. 83)', 'Espèces : non traçable (art. 83)'],
            'NONPROFIT.REASON.in_kind_not_deductible_ch' => ['In natura: non deducibile in Svizzera', 'In kind: not deductible in Switzerland', 'Sachspende: in der Schweiz nicht abzugsfähig', 'En nature : non déductible en Suisse'],
            'NONPROFIT.REASON.other' => ['Non deducibile', 'Not deductible', 'Nicht abzugsfähig', 'Non déductible'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function resources(): array
    {
        return [
            'RES.PAGE.NONPROFIT_MEMBERS' => ['Libro soci e nuclei familiari', 'Member register and households', 'Mitgliederverzeichnis und Haushalte', 'Registre des membres et ménages'],
            'RES.PAGE.NONPROFIT_FUNDS' => ['Fondi vincolati e fondo libero', 'Restricted funds and unrestricted fund', 'Zweckgebundene Fonds und freies Kapital', 'Fonds affectés et fonds libre'],
            'RES.PAGE.NONPROFIT_CERTIFICATES' => ['Attestazioni annuali dei donatori', 'Annual donor certificates', 'Jährliche Spendenbescheinigungen', 'Attestations annuelles des donateurs'],
            'RES.PAGE.NONPROFIT_STATEMENTS' => ['Bilancio ETS e Swiss GAAP FER 21', 'ETS accounts and Swiss GAAP FER 21', 'ETS-Abschluss und Swiss GAAP FER 21', 'Comptes ETS et Swiss GAAP RPC 21'],
            'RES.P.nonprofit_directory' => ['Libro soci', 'Member register', 'Mitgliederverzeichnis', 'Registre des membres'],
            'RES.P.nonprofit_defaults' => ['Categorie di soci', 'Member categories', 'Mitgliederkategorien', 'Catégories de membres'],
            'RES.P.nonprofit_funds' => ['Fondi', 'Funds', 'Fonds', 'Fonds'],
            'RES.P.nonprofit_fund_balances' => ['Saldi dei fondi', 'Fund balances', 'Fondsbestände', 'Soldes des fonds'],
            'RES.P.nonprofit_fund_movements' => ['Movimenti del fondo', 'Fund movements', 'Fondsbewegungen', 'Mouvements du fonds'],
            'RES.P.nonprofit_certificate_preview' => ['Anteprima delle attestazioni', 'Certificate preview', 'Vorschau der Bescheinigungen', 'Aperçu des attestations'],
            'RES.P.nonprofit_certificates' => ['Attestazioni emesse', 'Issued certificates', 'Ausgestellte Bescheinigungen', 'Attestations émises'],
            'RES.P.nonprofit_fer21' => ['Swiss GAAP FER 21', 'Swiss GAAP FER 21', 'Swiss GAAP FER 21', 'Swiss GAAP RPC 21'],
            'RES.P.nonprofit_runts' => ['Bilancio ETS (RUNTS, modelli A, B, C, D)', 'ETS accounts (RUNTS, models A, B, C, D)', 'ETS-Abschluss (RUNTS, Modelle A, B, C, D)', 'Comptes ETS (RUNTS, modèles A, B, C, D)'],
            'RES.A.nonprofit_open_member' => ['Scheda socio', 'Member file', 'Mitgliederdossier', 'Dossier du membre'],
            'RES.A.nonprofit_household' => ['Nucleo e diritto di voto', 'Household and voting right', 'Haushalt und Stimmrecht', 'Ménage et droit de vote'],
            'RES.A.nonprofit_export_register' => ['Esporta il libro soci (CSV)', 'Export the register (CSV)', 'Verzeichnis exportieren (CSV)', 'Exporter le registre (CSV)'],
            'RES.A.nonprofit_register_pdf' => ['Libro soci (PDF)', 'Member register (PDF)', 'Mitgliederverzeichnis (PDF)', 'Registre des membres (PDF)'],
            'RES.A.nonprofit_apply_defaults' => ['Crea le categorie predefinite', 'Create the default categories', 'Standardkategorien erstellen', 'Créer les catégories par défaut'],
            'RES.A.nonprofit_new_fund' => ['Nuovo fondo', 'New fund', 'Neuer Fonds', 'Nouveau fonds'],
            'RES.A.nonprofit_fund_movement' => ['Assegna o utilizza', 'Allocate or release', 'Zuweisen oder verwenden', 'Attribuer ou utiliser'],
            'RES.A.nonprofit_generate_certificates' => ['Emetti le attestazioni dell\'anno', 'Issue the certificates of the year', 'Bescheinigungen des Jahres ausstellen', 'Émettre les attestations de l\'année'],
            'RES.A.nonprofit_export_ade' => ['Comunicazione erogazioni liberali all\'Agenzia delle Entrate (XML)', 'Liberal donations communication to the Agenzia delle Entrate (XML)', 'Meldung der freiwilligen Zuwendungen an die Agenzia delle Entrate (XML)', 'Communication des libéralités à l\'Agenzia delle Entrate (XML)'],
            'RES.A.nonprofit_cancel_certificate' => ['Annulla l\'attestazione', 'Cancel the certificate', 'Bescheinigung annullieren', 'Annuler l\'attestation'],
            'RES.A.nonprofit_fer21_csv' => ['FER 21 (CSV)', 'FER 21 (CSV)', 'FER 21 (CSV)', 'RPC 21 (CSV)'],
            'RES.A.nonprofit_fer21_pdf' => ['FER 21 (PDF)', 'FER 21 (PDF)', 'FER 21 (PDF)', 'RPC 21 (PDF)'],
            'RES.F.dues' => ['Quote', 'Dues', 'Beiträge', 'Cotisations'],
            'RES.F.voting_rights' => ['Diritto di voto', 'Voting right', 'Stimmrecht', 'Droit de vote'],
            'RES.F.household' => ['Nucleo', 'Household', 'Haushalt', 'Ménage'],
            'RES.F.family_id' => ['Nucleo familiare (ID)', 'Household (ID)', 'Haushalt (ID)', 'Ménage (ID)'],
            'RES.F.is_household_head' => ['Capofamiglia', 'Household head', 'Haushaltsvorstand', 'Chef de ménage'],
            'RES.F.amounts' => ['Quote annuali per categoria (JSON)', 'Annual fees by category (JSON)', 'Jahresbeiträge je Kategorie (JSON)', 'Cotisations annuelles par catégorie (JSON)'],
            'RES.F.family_discount_percentage' => ['Sconto nucleo familiare (%)', 'Household discount (%)', 'Haushaltsrabatt (%)', 'Rabais de ménage (%)'],
            'RES.F.fund_templates' => ['Crea i fondi di esempio', 'Create the sample funds', 'Beispielfonds erstellen', 'Créer les fonds d\'exemple'],
            'RES.F.fund_type' => ['Tipo di fondo', 'Fund type', 'Fondsart', 'Type de fonds'],
            'RES.F.moved_on' => ['Data del movimento', 'Movement date', 'Bewegungsdatum', 'Date du mouvement'],
            'RES.F.fund_id' => ['Fondo', 'Fund', 'Fonds', 'Fonds'],
            'RES.F.donor_name' => ['Donatore', 'Donor', 'Spender', 'Donateur'],
            'RES.F.donations_count' => ['Donazioni', 'Donations', 'Spenden', 'Dons'],
            'RES.F.total_deductible_amount' => ['Totale deducibile', 'Total deductible', 'Total abzugsfähig', 'Total déductible'],
            'RES.F.total_non_deductible_amount' => ['Totale non deducibile', 'Total not deductible', 'Total nicht abzugsfähig', 'Total non déductible'],
            'RES.F.can_issue' => ['Emettibile', 'Can be issued', 'Ausstellbar', 'Émissible'],
            'RES.F.missing_tax_code' => ['Codice fiscale mancante', 'Tax code missing', 'Steuernummer fehlt', 'Code fiscal manquant'],
            'RES.F.jurisdiction' => ['Giurisdizione', 'Jurisdiction', 'Rechtsordnung', 'Juridiction'],
            'RES.F.has_voting_rights' => ['Con diritto di voto', 'With voting right', 'Mit Stimmrecht', 'Avec droit de vote'],
            'RES.F.balance' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'RES.V.ceased' => ['Cessato', 'Ceased', 'Ausgetreten', 'Radié'],
            'RES.V.settled' => ['In regola', 'Settled', 'Beglichen', 'À jour'],
            'RES.V.attention' => ['Da verificare', 'Needs attention', 'Zu prüfen', 'À vérifier'],
            'RES.V.overdue' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
            'RES.V.unrestricted' => ['Libero', 'Unrestricted', 'Frei', 'Libre'],
            'RES.V.temporarily_restricted' => ['Vincolato da terzi', 'Restricted by a third party', 'Von Dritten zweckgebunden', 'Affecté par un tiers'],
            'RES.V.board_designated' => ['Vincolato dagli organi', 'Designated by the board', 'Vom Vorstand gewidmet', 'Affecté par le comité'],
            'RES.V.inflow' => ['Assegnazione', 'Allocation', 'Zuweisung', 'Attribution'],
            'RES.V.outflow' => ['Utilizzo', 'Release', 'Verwendung', 'Utilisation'],
        ];
    }
}
