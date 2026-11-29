<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the notary offices vertical (Mod 361): the label of every enumeration value (NOTARY.V.<value>), of every tax and fee code
 * (NOTARY.TAX.<code>), of the Swiss cantons and the AML risk factors (NOTARY.AML.<reason>), and the API messages and error texts (NOTARY.MSG.<code>,
 * NOTARY.ERR.<code>, taken from lang/{locale}/notary_vertical.php). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text
 * de-CH and the French text fr-CH. Legal acronyms (MUI, SDI, PEC, AVS, UIF, MROS, SOS, APE, CDU, EGRID, ZEFIX, UID, TUI, QR-Bill, P/IVA, CF) stay
 * untranslated. Placeholders are written {name}. The interface texts of the screens are in NotaryUiFrontendTranslations.
 */
final class NotaryCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::values(), self::taxCodes(), self::cantons(), self::amlReasons());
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

        foreach (['messages' => 'NOTARY.MSG.', 'errors' => 'NOTARY.ERR.'] as $group => $prefix) {
            /** @var array<string, array<string, string>> $lang */
            $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/notary_vertical.php';

            foreach ($lang[$group] as $code => $text) {
                // The API texts use :name placeholders, the clients {name}.
                $resolved[$prefix.$code] = (string) preg_replace('/:([a-z_]+)/', '{$1}', $text);
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'NOTARY.V.IT' => ['Italia (notaio, L. 89/1913)', 'Italy (notary, L. 89/1913)', 'Italien (Notar, L. 89/1913)', 'Italie (notaire, L. 89/1913)'],
            'NOTARY.V.CH' => ['Svizzera (notaio dei cantoni latini)', 'Switzerland (Latin-canton notary)', 'Schweiz (Notar der lateinischen Kantone)', 'Suisse (notaire des cantons latins)'],
            'NOTARY.V.atti_tra_vivi' => ['Atti tra vivi', 'Acts inter vivos', 'Rechtsgeschäfte unter Lebenden', 'Actes entre vifs'],
            'NOTARY.V.ultima_volonta' => ['Atti di ultima volontà', 'Last wills', 'Letztwillige Verfügungen', 'Dernières volontés'],
            'NOTARY.V.protesti' => ['Protesti', 'Protests', 'Proteste', 'Protêts'],
            'NOTARY.V.buyer' => ['Acquirente', 'Buyer', 'Käufer', 'Acquéreur'],
            'NOTARY.V.seller' => ['Venditore', 'Seller', 'Verkäufer', 'Vendeur'],
            'NOTARY.V.borrower' => ['Mutuatario', 'Borrower', 'Darlehensnehmer', 'Emprunteur'],
            'NOTARY.V.bank_representative' => ['Rappresentante della banca', 'Bank representative', 'Vertreter der Bank', 'Représentant de la banque'],
            'NOTARY.V.shareholder' => ['Socio', 'Shareholder', 'Gesellschafter', 'Associé'],
            'NOTARY.V.testator' => ['Testatore', 'Testator', 'Erblasser', 'Testateur'],
            'NOTARY.V.witness' => ['Testimone', 'Witness', 'Zeuge', 'Témoin'],
            'NOTARY.V.comunione' => ['Comunione dei beni', 'Community of property', 'Gütergemeinschaft', 'Communauté de biens'],
            'NOTARY.V.separazione' => ['Separazione dei beni', 'Separation of property', 'Gütertrennung', 'Séparation de biens'],
            'NOTARY.V.not_applicable' => ['Non applicabile', 'Not applicable', 'Nicht anwendbar', 'Non applicable'],
            'NOTARY.V.real_estate' => ['Immobile', 'Real estate', 'Liegenschaft', 'Bien immobilier'],
            'NOTARY.V.company_share' => ['Quota societaria', 'Company share', 'Gesellschaftsanteil', 'Part sociale'],
            'NOTARY.V.visura_storica' => ['Visura storica catastale', 'Historical cadastral survey', 'Historischer Katasterauszug', 'Extrait cadastral historique'],
            'NOTARY.V.ispezione_ipotecaria_ventennale' => ['Ispezione ipotecaria ventennale', '20-year mortgage inspection', 'Hypothekarische Prüfung der letzten 20 Jahre', 'Inspection hypothécaire sur 20 ans'],
            'NOTARY.V.ape' => ['APE (Attestato di Prestazione Energetica)', 'APE (energy performance certificate)', 'APE (Energieausweis)', 'APE (certificat de performance énergétique)'],
            'NOTARY.V.cdu' => ['CDU (Certificato di Destinazione Urbanistica)', 'CDU (urban planning certificate)', 'CDU (Zonenplan-Bescheinigung)', 'CDU (certificat d’urbanisme)'],
            'NOTARY.V.payment_trace' => ['Tracciabilità del pagamento', 'Payment traceability', 'Rückverfolgbarkeit der Zahlung', 'Traçabilité du paiement'],
            'NOTARY.V.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'NOTARY.V.received' => ['Ricevuto', 'Received', 'Eingegangen', 'Reçu'],
            'NOTARY.V.verified' => ['Verificato', 'Verified', 'Geprüft', 'Vérifié'],
            'NOTARY.V.low' => ['Basso', 'Low', 'Niedrig', 'Faible'],
            'NOTARY.V.medium' => ['Medio', 'Medium', 'Mittel', 'Moyen'],
            'NOTARY.V.high' => ['Alto', 'High', 'Hoch', 'Élevé'],
            'NOTARY.V.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'NOTARY.V.completed' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'NOTARY.V.enhanced_required' => ['Verifica rafforzata richiesta', 'Enhanced due diligence required', 'Verstärkte Sorgfaltsprüfung erforderlich', 'Diligence renforcée requise'],
            'NOTARY.V.none' => ['Nessuna', 'None', 'Keine', 'Aucune'],
            'NOTARY.V.uif' => ['SOS all’UIF', 'SOS to the UIF', 'SOS an die UIF', 'SOS à l’UIF'],
            'NOTARY.V.mros' => ['Segnalazione al MROS', 'Report to MROS', 'Meldung an die MROS', 'Communication au MROS'],
            'NOTARY.V.client_deposit' => ['Versamento del cliente', 'Client deposit', 'Einzahlung des Kunden', 'Versement du client'],
            'NOTARY.V.mui_debit' => ['Addebito telematico MUI', 'MUI electronic debit', 'Elektronische MUI-Belastung', 'Débit électronique MUI'],
            'NOTARY.V.escrow_release' => ['Svincolo deposito prezzo', 'Price deposit release', 'Freigabe der Kaufpreishinterlegung', 'Libération du dépôt du prix'],
            'NOTARY.V.interest_accrual' => ['Interessi maturati', 'Accrued interest', 'Aufgelaufene Zinsen', 'Intérêts courus'],
            'NOTARY.V.interest_remittance' => ['Versamento interessi allo Stato', 'Interest remitted to the State', 'Zinsabführung an den Staat', 'Reversement des intérêts à l’État'],
            'NOTARY.V.fee_transfer' => ['Trasferimento competenze', 'Fee transfer', 'Honorarüberweisung', 'Virement des honoraires'],
            'NOTARY.V.tax_advance' => ['Anticipazioni tributi', 'Tax advances', 'Steuervorschüsse', 'Avances d’impôts'],
            'NOTARY.V.price_escrow' => ['Deposito prezzo', 'Price escrow', 'Kaufpreishinterlegung', 'Dépôt du prix'],
            'NOTARY.V.interest' => ['Interessi', 'Interest', 'Zinsen', 'Intérêts'],
            'NOTARY.V.fees' => ['Competenze e IVA', 'Fees and VAT', 'Honorare und MWST', 'Honoraires et TVA'],
            'NOTARY.V.dedicated_l147' => ['Conto dedicato L. 147/2013', 'Dedicated account L. 147/2013', 'Zweckgebundenes Konto L. 147/2013', 'Compte dédié L. 147/2013'],
            'NOTARY.V.klientengeld' => ['Klientengeldkonto', 'Client money account (Klientengeldkonto)', 'Klientengeldkonto', 'Compte de fonds de clients'],
            'NOTARY.V.ordinary' => ['Conto ordinario dello studio', 'Ordinary studio account', 'Ordentliches Kanzleikonto', 'Compte ordinaire de l’étude'],
            'NOTARY.V.in' => ['Entrata', 'Inflow', 'Eingang', 'Entrée'],
            'NOTARY.V.out' => ['Uscita', 'Outflow', 'Ausgang', 'Sortie'],
            'NOTARY.V.held' => ['Vincolato', 'Held', 'Gehalten', 'Bloqué'],
            'NOTARY.V.release_authorized' => ['Svincolo autorizzato', 'Release authorised', 'Freigabe bewilligt', 'Libération autorisée'],
            'NOTARY.V.released' => ['Svincolato', 'Released', 'Freigegeben', 'Libéré'],
            'NOTARY.V.prima_casa' => ['Prima casa (2 %)', 'First home (2 %)', 'Erstwohnung (2 %)', 'Première résidence (2 %)'],
            'NOTARY.V.seconda_casa' => ['Seconda casa (9 %)', 'Second home (9 %)', 'Zweitwohnung (9 %)', 'Seconde résidence (9 %)'],
            'NOTARY.V.agricultural_land' => ['Terreno agricolo (12 %)', 'Agricultural land (12 %)', 'Landwirtschaftsland (12 %)', 'Terrain agricole (12 %)'],
            'NOTARY.V.agricultural_land_other' => ['Terreno agricolo, altri acquirenti (15 %)', 'Agricultural land, other buyers (15 %)', 'Landwirtschaftsland, übrige Erwerber (15 %)', 'Terrain agricole, autres acquéreurs (15 %)'],
            'NOTARY.V.vat_sale' => ['Cessione soggetta a IVA (imposte fisse 200 €)', 'Sale subject to VAT (fixed taxes 200 €)', 'Mehrwertsteuerpflichtiger Verkauf (feste Steuern 200 €)', 'Vente soumise à la TVA (impôts fixes 200 €)'],
            'NOTARY.V.fixed_deed' => ['Atto con registro fisso 200 €', 'Deed with fixed registration 200 €', 'Urkunde mit fester Registrierung 200 €', 'Acte avec enregistrement fixe 200 €'],
            'NOTARY.V.fixed_deed_low' => ['Atto con registro fisso 50 €', 'Deed with fixed registration 50 €', 'Urkunde mit fester Registrierung 50 €', 'Acte avec enregistrement fixe 50 €'],
            'NOTARY.V.quote' => ['Preventivo', 'Quote', 'Offerte', 'Devis'],
            'NOTARY.V.invoice' => ['Parcella', 'Invoice', 'Rechnung', 'Facture'],
            'NOTARY.V.pending_generation' => ['Da generare', 'To be generated', 'Zu erzeugen', 'À générer'],
            'NOTARY.V.generated' => ['Generato', 'Generated', 'Erzeugt', 'Généré'],
            'NOTARY.V.transmitted' => ['Trasmesso', 'Transmitted', 'Übermittelt', 'Transmis'],
            'NOTARY.V.registered' => ['Registrato', 'Registered', 'Registriert', 'Enregistré'],
            'NOTARY.V.transcribed_clean' => ['Trascritto senza formalità pregiudizievoli', 'Transcribed free of prejudicial formalities', 'Eingetragen ohne nachteilige Formalitäten', 'Transcrit sans formalités préjudiciables'],
            'NOTARY.V.rejected' => ['Scartato', 'Rejected', 'Zurückgewiesen', 'Rejeté'],
            'NOTARY.V.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'NOTARY.V.due_diligence' => ['Istruttoria e adeguata verifica', 'Due diligence', 'Sorgfaltsprüfung', 'Instruction et diligence'],
            'NOTARY.V.ready_for_deed' => ['Pronto per l’atto', 'Ready for the deed', 'Beurkundungsreif', 'Prêt pour l’acte'],
            'NOTARY.V.stipulated' => ['Stipulato', 'Stipulated', 'Beurkundet', 'Signé'],
            'NOTARY.V.registered_mui' => ['Registrato (MUI)', 'Registered (MUI)', 'Registriert (MUI)', 'Enregistré (MUI)'],
            'NOTARY.V.transcribed' => ['Trascritto', 'Transcribed', 'Eingetragen', 'Transcrit'],
            'NOTARY.V.archived' => ['Archiviato', 'Archived', 'Archiviert', 'Archivé'],
            'NOTARY.V.real_estate_conveyance' => ['Trasferimento immobiliare', 'Real estate conveyance', 'Liegenschaftsübertragung', 'Transfert immobilier'],
            'NOTARY.V.mortgage_deed' => ['Mutuo ipotecario', 'Mortgage deed', 'Hypothekarurkunde', 'Acte hypothécaire'],
            'NOTARY.V.corporate_incorporation' => ['Costituzione di società', 'Company incorporation', 'Gesellschaftsgründung', 'Constitution de société'],
            'NOTARY.V.corporate_minutes' => ['Verbale societario', 'Corporate minutes', 'Gesellschaftsprotokoll', 'Procès-verbal de société'],
            'NOTARY.V.share_transfer' => ['Cessione di quote', 'Share transfer', 'Anteilsübertragung', 'Cession de parts'],
            'NOTARY.V.succession_will' => ['Testamento', 'Will', 'Testament', 'Testament'],
            'NOTARY.V.donation' => ['Donazione', 'Donation', 'Schenkung', 'Donation'],
            'NOTARY.V.division' => ['Divisione', 'Division', 'Teilung', 'Partage'],
            'NOTARY.V.protest' => ['Protesto', 'Protest', 'Protest', 'Protêt'],
            'NOTARY.V.assegno_circolare' => ['Assegno circolare', 'Cashier’s cheque', 'Bankcheck', 'Chèque de banque'],
            'NOTARY.V.bonifico' => ['Bonifico', 'Bank transfer', 'Banküberweisung', 'Virement bancaire'],
            'NOTARY.V.assegno_bancario' => ['Assegno bancario', 'Bank cheque', 'Bankscheck', 'Chèque bancaire'],
            'NOTARY.V.contanti' => ['Contanti', 'Cash', 'Bargeld', 'Espèces'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function taxCodes(): array
    {
        return [
            'NOTARY.TAX.registration_tax' => ['Imposta di registro', 'Registration tax', 'Registersteuer', 'Droit d’enregistrement'],
            'NOTARY.TAX.mortgage_tax' => ['Imposta ipotecaria', 'Mortgage tax', 'Hypothekarsteuer', 'Taxe hypothécaire'],
            'NOTARY.TAX.cadastral_tax' => ['Imposta catastale', 'Cadastral tax', 'Katastersteuer', 'Taxe cadastrale'],
            'NOTARY.TAX.stamp_duty' => ['Imposta di bollo', 'Stamp duty', 'Stempelsteuer', 'Droit de timbre'],
            'NOTARY.TAX.mortgage_fee' => ['Tassa ipotecaria', 'Mortgage fee', 'Hypothekargebühr', 'Émolument hypothécaire'],
            'NOTARY.TAX.substitute_tax' => ['Imposta sostitutiva sul mutuo', 'Substitute tax on the mortgage', 'Ersatzsteuer auf die Hypothek', 'Impôt de substitution sur l’hypothèque'],
            'NOTARY.TAX.first_home_credit' => ['Credito d’imposta riacquisto prima casa', 'First-home repurchase tax credit', 'Steuergutschrift für den Wiedererwerb der Erstwohnung', 'Crédit d’impôt pour le rachat de la première résidence'],
            'NOTARY.TAX.archive_tax' => ['Tassa di archivio (10 %)', 'Archive tax (10 %)', 'Archivgebühr (10 %)', 'Taxe d’archive (10 %)'],
            'NOTARY.TAX.land_registry_fee' => ['Tassa del registro fondiario', 'Land registry fee', 'Grundbuchgebühr', 'Émolument du registre foncier'],
            'NOTARY.TAX.transfer_duty' => ['Imposta cantonale di trasferimento', 'Cantonal transfer duty', 'Kantonale Handänderungssteuer', 'Droit de mutation cantonal'],
            'NOTARY.TAX.stamp_emolument' => ['Emolumento di bollo cantonale', 'Cantonal stamp emolument', 'Kantonale Stempelgebühr', 'Émolument de timbre cantonal'],
            'NOTARY.TAX.real_estate_gain_tax' => ['Imposta sugli utili immobiliari (TUI)', 'Real estate capital gains tax (TUI)', 'Grundstückgewinnsteuer (TUI)', 'Impôt sur les gains immobiliers (TUI)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cantons(): array
    {
        return [
            'NOTARY.V.TI' => ['Ticino', 'Ticino', 'Tessin', 'Tessin'],
            'NOTARY.V.GE' => ['Ginevra', 'Geneva', 'Genf', 'Genève'],
            'NOTARY.V.VD' => ['Vaud', 'Vaud', 'Waadt', 'Vaud'],
            'NOTARY.V.VS' => ['Vallese', 'Valais', 'Wallis', 'Valais'],
            'NOTARY.V.NE' => ['Neuchâtel', 'Neuchâtel', 'Neuenburg', 'Neuchâtel'],
            'NOTARY.V.BE' => ['Berna', 'Bern', 'Bern', 'Berne'],
            'NOTARY.V.BS' => ['Basilea Città', 'Basel-Stadt', 'Basel-Stadt', 'Bâle-Ville'],
            'NOTARY.V.FR' => ['Friburgo', 'Fribourg', 'Freiburg', 'Fribourg'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function amlReasons(): array
    {
        return [
            'NOTARY.AML.pep' => ['Persona politicamente esposta (PEP)', 'Politically exposed person (PEP)', 'Politisch exponierte Person (PEP)', 'Personne politiquement exposée (PEP)'],
            'NOTARY.AML.high_risk_country' => ['Paese ad alto rischio', 'High-risk country', 'Hochrisikoland', 'Pays à haut risque'],
            'NOTARY.AML.beneficial_owner_missing' => ['Titolare effettivo non identificato', 'Beneficial owner not identified', 'Wirtschaftlich Berechtigter nicht identifiziert', 'Bénéficiaire effectif non identifié'],
            'NOTARY.AML.cash_above_limit' => ['Contanti oltre il limite di legge', 'Cash above the legal limit', 'Bargeld über der gesetzlichen Grenze', 'Espèces au-delà de la limite légale'],
            'NOTARY.AML.cash_payment' => ['Pagamento in contanti', 'Cash payment', 'Barzahlung', 'Paiement en espèces'],
            'NOTARY.AML.complex_structure' => ['Struttura complessa', 'Complex structure', 'Komplexe Struktur', 'Structure complexe'],
            'NOTARY.AML.high_value' => ['Valore dell’atto elevato', 'High deed value', 'Hoher Urkundenwert', 'Valeur élevée de l’acte'],
            'NOTARY.AML.identity_not_verified' => ['Identità non verificata', 'Identity not verified', 'Identität nicht überprüft', 'Identité non vérifiée'],
        ];
    }
}
