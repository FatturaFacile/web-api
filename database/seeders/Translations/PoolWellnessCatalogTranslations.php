<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the swimming pools, wellness centers and water treatment vertical (Mod 362): the label of every enumeration value
 * (POOL.V.<value>), the measured parameters (POOL.PARAM.<key>), the chemicals (POOL.CHEM.<code>), the visit checklist steps (POOL.STEP.<code>), the
 * corrective actions (POOL.ACTION.<code>), the dosing instructions (POOL.DOSE.<target>), the campaign skip reasons (POOL.SKIP.<code>), the visit report
 * and register export labels (POOL.REPORT.*) and the API messages and error texts (POOL.MSG.<code>, POOL.ERR.<code>, taken from
 * lang/{locale}/pool_wellness.php). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French
 * text fr-CH. Legal and technical acronyms (UNI 10637, SIA 385/9, ASL, ATS, BAG, UFAEG, QR-Bill, FatturaPA, LSI, TAC, TH, ORP, pH) stay untranslated.
 * Placeholders are written {name}. The interface texts of the screens are in PoolWellnessUiFrontendTranslations.
 */
final class PoolWellnessCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::values(),
            self::parameters(),
            self::chemicals(),
            self::steps(),
            self::actions(),
            self::doses(),
            self::skips(),
            self::report(),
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

        $lang = require lang_path($locale.'/pool_wellness.php');

        foreach (['messages' => 'POOL.MSG.', 'errors' => 'POOL.ERR.'] as $group => $prefix) {
            foreach ($lang[$group] as $code => $text) {
                $resolved[$prefix.$code] = $text;
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        $v = static fn (string $it, string $en, string $de, string $fr): array => [$it, $en, $de, $fr];

        return [
            // Installation types
            'POOL.V.RESIDENTIAL_POOL' => $v('Piscina residenziale', 'Residential pool', 'Privatschwimmbad', 'Piscine résidentielle'),
            'POOL.V.CONDOMINIUM_POOL' => $v('Piscina condominiale / collettiva', 'Condominium / collective pool', 'Gemeinschaftsbad (Stockwerkeigentum)', 'Piscine de copropriété / collective'),
            'POOL.V.PUBLIC_HOTEL_POOL' => $v('Piscina di hotel, agriturismo o pubblica', 'Hotel, farm-stay or public pool', 'Hotel-, Agrotourismus- oder öffentliches Bad', 'Piscine d’hôtel, d’agritourisme ou publique'),
            'POOL.V.ORNAMENTAL_FOUNTAIN' => $v('Fontana ornamentale', 'Ornamental fountain', 'Zierbrunnen', 'Fontaine ornementale'),
            'POOL.V.SPA_WELLNESS' => $v('Centro benessere / SPA', 'Wellness center / SPA', 'Wellnesscenter / SPA', 'Centre de bien-être / SPA'),
            'POOL.V.WATER_TREATMENT_PLANT' => $v('Impianto di trattamento acque', 'Water treatment plant', 'Wasseraufbereitungsanlage', 'Installation de traitement de l’eau'),
            // Lining, circulation, filtration
            'POOL.V.REINFORCED_PVC' => $v('Liner in PVC armato', 'Reinforced PVC liner', 'Armierte PVC-Folie', 'Liner en PVC armé'),
            'POOL.V.TILES_MOSAIC' => $v('Piastrelle e mosaico', 'Tiles and mosaic', 'Fliesen und Mosaik', 'Carrelage et mosaïque'),
            'POOL.V.FIBERGLASS' => $v('Vetroresina', 'Fiberglass', 'Glasfaserkunststoff', 'Fibre de verre'),
            'POOL.V.PAINTED_CONCRETE' => $v('Calcestruzzo verniciato', 'Painted concrete', 'Lackierter Beton', 'Béton peint'),
            'POOL.V.STAINLESS_STEEL' => $v('Acciaio inox', 'Stainless steel', 'Edelstahl', 'Acier inoxydable'),
            'POOL.V.SKIMMER' => $v('Skimmer', 'Skimmer', 'Skimmer', 'Skimmer'),
            'POOL.V.INFINITY_OVERFLOW_WITH_BALANCE_TANK' => $v('Sfioro a bordo infinito con vasca di compenso', 'Infinity overflow with balance tank', 'Überlauf mit Ausgleichsbecken (Infinity)', 'Débordement à l’infini avec bac tampon'),
            'POOL.V.QUARTZ_SAND' => $v('Sabbia di quarzo', 'Quartz sand', 'Quarzsand', 'Sable de quartz'),
            'POOL.V.ACTIVATED_GLASS_AFM' => $v('Vetro attivato AFM', 'Activated glass AFM', 'Aktiviertes Glas AFM', 'Verre activé AFM'),
            'POOL.V.CARTRIDGE' => $v('Cartuccia', 'Cartridge', 'Patrone', 'Cartouche'),
            'POOL.V.DIATOMACEOUS_EARTH' => $v('Farina fossile (diatomee)', 'Diatomaceous earth', 'Kieselgur', 'Terre de diatomées'),
            // Disinfection
            'POOL.V.LIQUID_CHLORINE' => $v('Cloro liquido (ipoclorito)', 'Liquid chlorine (hypochlorite)', 'Flüssigchlor (Hypochlorit)', 'Chlore liquide (hypochlorite)'),
            'POOL.V.TRICHLOR_TABLETS' => $v('Pastiglie di tricloro', 'Trichlor tablets', 'Trichlor-Tabletten', 'Pastilles de trichlore'),
            'POOL.V.SALT_ELECTROLYSIS' => $v('Elettrolisi del sale', 'Salt electrolysis', 'Salzelektrolyse', 'Électrolyse au sel'),
            'POOL.V.ACTIVE_OXYGEN' => $v('Ossigeno attivo', 'Active oxygen', 'Aktivsauerstoff', 'Oxygène actif'),
            'POOL.V.UV_C_LAMP' => $v('Lampada UV-C', 'UV-C lamp', 'UV-C-Lampe', 'Lampe UV-C'),
            'POOL.V.OZONE' => $v('Ozono', 'Ozone', 'Ozon', 'Ozone'),
            'POOL.V.BROMINE' => $v('Bromo', 'Bromine', 'Brom', 'Brome'),
            // Standards
            'POOL.V.NONE_PRIVATE' => $v('Nessuna norma (uso privato)', 'No standard (private use)', 'Keine Norm (private Nutzung)', 'Aucune norme (usage privé)'),
            'POOL.V.UNI_10637_CLASS_A' => $v('UNI 10637 classe A', 'UNI 10637 class A', 'UNI 10637 Klasse A', 'UNI 10637 classe A'),
            'POOL.V.UNI_10637_CLASS_B' => $v('UNI 10637 classe B', 'UNI 10637 class B', 'UNI 10637 Klasse B', 'UNI 10637 classe B'),
            'POOL.V.UNI_10637_CLASS_C' => $v('UNI 10637 classe C', 'UNI 10637 class C', 'UNI 10637 Klasse C', 'UNI 10637 classe C'),
            'POOL.V.SIA_385_9' => $v('SIA 385/9 (Svizzera)', 'SIA 385/9 (Switzerland)', 'SIA 385/9 (Schweiz)', 'SIA 385/9 (Suisse)'),
            // Wellness and water treatment features
            'POOL.V.SAUNA' => $v('Sauna', 'Sauna', 'Sauna', 'Sauna'),
            'POOL.V.STEAM_ROOM' => $v('Bagno turco', 'Steam room', 'Dampfbad', 'Hammam'),
            'POOL.V.WHIRLPOOL' => $v('Idromassaggio', 'Whirlpool', 'Whirlpool', 'Bain à remous'),
            'POOL.V.WATER_SOFTENER' => $v('Addolcitore', 'Water softener', 'Enthärtungsanlage', 'Adoucisseur'),
            'POOL.V.REVERSE_OSMOSIS' => $v('Osmosi inversa', 'Reverse osmosis', 'Umkehrosmose', 'Osmose inverse'),
            'POOL.V.POTABILIZATION' => $v('Potabilizzazione', 'Potabilization', 'Trinkwasseraufbereitung', 'Potabilisation'),
            // Technical room assets
            'POOL.V.PUMP' => $v('Pompa', 'Pump', 'Pumpe', 'Pompe'),
            'POOL.V.DOSING_CONTROLLER' => $v('Centralina di dosaggio', 'Dosing controller', 'Dosiersteuerung', 'Régulateur de dosage'),
            'POOL.V.ELECTROLYSIS_CELL' => $v('Cella di elettrolisi', 'Electrolysis cell', 'Elektrolysezelle', 'Cellule d’électrolyse'),
            'POOL.V.UV_LAMP' => $v('Lampada UV', 'UV lamp', 'UV-Lampe', 'Lampe UV'),
            'POOL.V.HEAT_EXCHANGER' => $v('Scambiatore di calore', 'Heat exchanger', 'Wärmetauscher', 'Échangeur de chaleur'),
            'POOL.V.SENSOR' => $v('Sensore / sonda', 'Sensor / probe', 'Sensor / Sonde', 'Capteur / sonde'),
            'POOL.V.FILTER' => $v('Filtro', 'Filter', 'Filter', 'Filtre'),
            'POOL.V.HEAT_PUMP' => $v('Pompa di calore', 'Heat pump', 'Wärmepumpe', 'Pompe à chaleur'),
            'POOL.V.OTHER' => $v('Altro', 'Other', 'Andere', 'Autre'),
            // Contracts
            'POOL.V.FIXED_ALL_INCLUSIVE' => $v('Canone fisso tutto incluso (prodotti inclusi)', 'Fixed price all-inclusive (chemicals included)', 'Pauschalpreis alles inklusive (inkl. Chemikalien)', 'Forfait tout compris (produits inclus)'),
            'POOL.V.BASE_PLUS_USAGE' => $v('Canone base + prodotti a consumo', 'Base fee + pay-per-use chemicals', 'Grundgebühr + Chemikalien nach Verbrauch', 'Forfait de base + produits à la consommation'),
            'POOL.V.BASIC' => $v('Base', 'Basic', 'Basis', 'Basique'),
            'POOL.V.STANDARD' => $v('Standard', 'Standard', 'Standard', 'Standard'),
            'POOL.V.PREMIUM' => $v('Premium', 'Premium', 'Premium', 'Premium'),
            'POOL.V.DRAFT' => $v('Bozza', 'Draft', 'Entwurf', 'Brouillon'),
            'POOL.V.ACTIVE' => $v('Attivo', 'Active', 'Aktiv', 'Actif'),
            'POOL.V.EXPIRED' => $v('Scaduto', 'Expired', 'Abgelaufen', 'Expiré'),
            'POOL.V.CANCELLED' => $v('Annullato', 'Cancelled', 'Storniert', 'Annulé'),
            'POOL.V.WEEKLY' => $v('Settimanale', 'Weekly', 'Wöchentlich', 'Hebdomadaire'),
            'POOL.V.BIWEEKLY' => $v('Quindicinale', 'Biweekly', 'Zweiwöchentlich', 'Bimensuel'),
            // Visits and campaigns
            'POOL.V.OPENING' => $v('Apertura primaverile', 'Spring opening', 'Frühjahrsöffnung', 'Ouverture de printemps'),
            'POOL.V.WINTERIZING' => $v('Invernaggio autunnale', 'Autumn winterizing', 'Herbst-Einwinterung', 'Hivernage d’automne'),
            'POOL.V.SHOCK' => $v('Trattamento d’urto', 'Shock treatment', 'Stoßbehandlung', 'Traitement choc'),
            'POOL.V.EXTRA' => $v('Intervento extra', 'Extra visit', 'Zusatzeinsatz', 'Intervention supplémentaire'),
            'POOL.V.PLANNED' => $v('Pianificata', 'Planned', 'Geplant', 'Planifiée'),
            'POOL.V.COMPLETED' => $v('Completata', 'Completed', 'Abgeschlossen', 'Terminée'),
            'POOL.V.WEEKLY_ROUTE' => $v('Giro settimanale', 'Weekly route', 'Wochentour', 'Tournée hebdomadaire'),
            // Water balance and compliance
            'POOL.V.CORROSIVE' => $v('Corrosiva', 'Corrosive', 'Korrosiv', 'Corrosive'),
            'POOL.V.BALANCED' => $v('Equilibrata', 'Balanced', 'Ausgeglichen', 'Équilibrée'),
            'POOL.V.SCALE_FORMING' => $v('Incrostante', 'Scale-forming', 'Kalkabscheidend', 'Entartrante'),
            'POOL.V.COMPLIANT' => $v('Conforme', 'Compliant', 'Konform', 'Conforme'),
            'POOL.V.WARNING' => $v('Attenzione', 'Warning', 'Warnung', 'Avertissement'),
            'POOL.V.NON_COMPLIANT_CRITICAL' => $v('Non conforme — critico', 'Non-compliant — critical', 'Nicht konform — kritisch', 'Non conforme — critique'),
            // Readings and register
            'POOL.V.MANUAL' => $v('Inserimento manuale', 'Manual entry', 'Manuelle Eingabe', 'Saisie manuelle'),
            'POOL.V.PHOTOMETER' => $v('Fotometro digitale', 'Digital photometer', 'Digitales Photometer', 'Photomètre numérique'),
            'POOL.V.TELEMETRY' => $v('Telemetria della centralina', 'Controller telemetry', 'Telemetrie der Steuerung', 'Télémétrie du régulateur'),
            'POOL.V.WATER_TEST' => $v('Analisi dell’acqua', 'Water test', 'Wasseranalyse', 'Analyse de l’eau'),
            'POOL.V.FILTER_BACKWASH' => $v('Controlavaggio del filtro', 'Filter backwash', 'Filterrückspülung', 'Contre-lavage du filtre'),
            'POOL.V.WATER_MAKEUP' => $v('Reintegro acqua fresca', 'Fresh water make-up', 'Frischwassernachspeisung', 'Appoint d’eau fraîche'),
            'POOL.V.BALANCE_TANK_SANITIZATION' => $v('Sanificazione della vasca di compenso', 'Balance tank sanitization', 'Desinfektion des Ausgleichsbeckens', 'Désinfection du bac tampon'),
            'POOL.V.CORRECTIVE_ACTION' => $v('Azione correttiva', 'Corrective action', 'Korrekturmassnahme', 'Action corrective'),
            'POOL.V.INSPECTION' => $v('Ispezione', 'Inspection', 'Inspektion', 'Inspection'),
            // Dosing
            'POOL.V.PH_DOWN' => $v('Abbassare il pH', 'Lower pH', 'pH senken', 'Baisser le pH'),
            'POOL.V.PH_UP' => $v('Alzare il pH', 'Raise pH', 'pH anheben', 'Augmenter le pH'),
            'POOL.V.FREE_CHLORINE_UP' => $v('Alzare il cloro libero', 'Raise free chlorine', 'Freies Chlor anheben', 'Augmenter le chlore libre'),
            'POOL.V.SHOCK_CHLORINATION' => $v('Clorazione shock (breakpoint)', 'Shock chlorination (breakpoint)', 'Stosschlorung (Breakpoint)', 'Chloration choc (breakpoint)'),
            'POOL.V.TAC_UP' => $v('Alzare l’alcalinità (TAC)', 'Raise alkalinity (TAC)', 'Alkalinität (TAC) anheben', 'Augmenter l’alcalinité (TAC)'),
            'POOL.V.CALCIUM_UP' => $v('Alzare la durezza calcica (TH)', 'Raise calcium hardness (TH)', 'Calciumhärte (TH) anheben', 'Augmenter la dureté calcique (TH)'),
            'POOL.V.FLOCCULANT' => $v('Flocculante', 'Flocculant', 'Flockungsmittel', 'Floculant'),
            'POOL.V.ALGAECIDE' => $v('Alghicida', 'Algaecide', 'Algizid', 'Algicide'),
            'POOL.V.PER_DELTA' => $v('Per variazione del parametro', 'Per parameter change', 'Je Parameteränderung', 'Par variation du paramètre'),
            'POOL.V.ACTIVE_CONTENT' => $v('Sul principio attivo', 'On the active content', 'Auf den Wirkstoffgehalt', 'Sur la teneur en actif'),
            'POOL.V.FIXED' => $v('Dose fissa per m³', 'Fixed dose per m³', 'Feste Dosis pro m³', 'Dose fixe par m³'),
            // Photos, billing, invoice channels
            'POOL.V.BEFORE' => $v('Prima', 'Before', 'Vorher', 'Avant'),
            'POOL.V.AFTER' => $v('Dopo', 'After', 'Nachher', 'Après'),
            'POOL.V.INCLUDED' => $v('Incluso nel contratto', 'Included in the contract', 'Im Vertrag inbegriffen', 'Inclus dans le contrat'),
            'POOL.V.PENDING_INVOICE' => $v('Da fatturare', 'To be invoiced', 'Zu verrechnen', 'À facturer'),
            'POOL.V.INVOICED' => $v('Fatturato', 'Invoiced', 'Verrechnet', 'Facturé'),
            'POOL.V.FATTURAPA' => $v('FatturaPA (SDI)', 'FatturaPA (SDI)', 'FatturaPA (SDI)', 'FatturaPA (SDI)'),
            'POOL.V.QR_BILL' => $v('QR-Bill svizzera', 'Swiss QR-Bill', 'Schweizer QR-Rechnung', 'QR-facture suisse'),
            // Units shown beside amounts and readings
            'POOL.V.UNIT_G' => $v('g', 'g', 'g', 'g'),
            'POOL.V.UNIT_KG' => $v('kg', 'kg', 'kg', 'kg'),
            'POOL.V.UNIT_ML' => $v('ml', 'ml', 'ml', 'ml'),
            'POOL.V.UNIT_L' => $v('l', 'l', 'l', 'l'),
            'POOL.V.UNIT_PCS' => $v('pz', 'pcs', 'Stk', 'pce'),
            'POOL.V.G' => $v('Grammi (solido)', 'Grams (solid)', 'Gramm (fest)', 'Grammes (solide)'),
            'POOL.V.ML' => $v('Millilitri (liquido)', 'Milliliters (liquid)', 'Milliliter (flüssig)', 'Millilitres (liquide)'),
            'POOL.V.KG' => $v('Chilogrammi', 'Kilograms', 'Kilogramm', 'Kilogrammes'),
            'POOL.V.L' => $v('Litri', 'Liters', 'Liter', 'Litres'),
            'POOL.V.PCS' => $v('Pezzi', 'Pieces', 'Stück', 'Pièces'),
            'POOL.V.IT' => $v('Italia', 'Italy', 'Italien', 'Italie'),
            'POOL.V.CH' => $v('Svizzera', 'Switzerland', 'Schweiz', 'Suisse'),
            'POOL.V.CRITICAL' => $v('Critico', 'Critical', 'Kritisch', 'Critique'),
            'POOL.V.CHEMISTRY_LOG' => $v('Registro analisi', 'Chemistry log', 'Analyseprotokoll', 'Registre d’analyses'),
            'POOL.V.ENTRY' => $v('Registrazione manuale', 'Manual entry', 'Manueller Eintrag', 'Saisie manuelle'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function parameters(): array
    {
        return [
            'POOL.PARAM.ph' => ['pH', 'pH', 'pH', 'pH'],
            'POOL.PARAM.free_chlorine_mg_l' => ['Cloro libero', 'Free chlorine', 'Freies Chlor', 'Chlore libre'],
            'POOL.PARAM.total_chlorine_mg_l' => ['Cloro totale', 'Total chlorine', 'Gesamtchlor', 'Chlore total'],
            'POOL.PARAM.combined_chlorine_mg_l' => ['Cloro combinato', 'Combined chlorine', 'Gebundenes Chlor', 'Chlore combiné'],
            'POOL.PARAM.cyanuric_acid_mg_l' => ['Acido cianurico', 'Cyanuric acid', 'Cyanursäure', 'Acide cyanurique'],
            'POOL.PARAM.total_alkalinity_tac_mg_l' => ['Alcalinità totale (TAC)', 'Total alkalinity (TAC)', 'Gesamtalkalinität (TAC)', 'Alcalinité totale (TAC)'],
            'POOL.PARAM.calcium_hardness_th_mg_l' => ['Durezza calcica (TH)', 'Calcium hardness (TH)', 'Calciumhärte (TH)', 'Dureté calcique (TH)'],
            'POOL.PARAM.redox_potential_mv' => ['Potenziale redox (ORP)', 'Redox potential (ORP)', 'Redoxpotenzial (ORP)', 'Potentiel redox (ORP)'],
            'POOL.PARAM.salinity_g_l' => ['Salinità', 'Salinity', 'Salzgehalt', 'Salinité'],
            'POOL.PARAM.tds_mg_l' => ['Solidi disciolti (TDS)', 'Total dissolved solids (TDS)', 'Gelöste Feststoffe (TDS)', 'Solides dissous (TDS)'],
            'POOL.PARAM.water_temperature_celsius' => ['Temperatura dell’acqua', 'Water temperature', 'Wassertemperatur', 'Température de l’eau'],
            'POOL.PARAM.ambient_temperature_celsius' => ['Temperatura ambiente', 'Ambient temperature', 'Umgebungstemperatur', 'Température ambiante'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function chemicals(): array
    {
        return [
            'POOL.CHEM.PH_MINUS_GRANULES' => ['pH Minus granulare (bisolfato di sodio)', 'pH Minus granules (sodium bisulfate)', 'pH-Minus Granulat (Natriumbisulfat)', 'pH Moins granulé (bisulfate de sodium)'],
            'POOL.CHEM.PH_MINUS_LIQUID_ACID' => ['pH Minus liquido (acido solforico)', 'pH Minus liquid (sulfuric acid)', 'pH-Minus flüssig (Schwefelsäure)', 'pH Moins liquide (acide sulfurique)'],
            'POOL.CHEM.PH_PLUS' => ['pH Plus (carbonato di sodio)', 'pH Plus (sodium carbonate)', 'pH-Plus (Natriumcarbonat)', 'pH Plus (carbonate de sodium)'],
            'POOL.CHEM.SODIUM_HYPOCHLORITE_12' => ['Ipoclorito di sodio 12%', 'Sodium hypochlorite 12%', 'Natriumhypochlorit 12%', 'Hypochlorite de sodium 12 %'],
            'POOL.CHEM.SODIUM_HYPOCHLORITE_14' => ['Ipoclorito di sodio 14%', 'Sodium hypochlorite 14%', 'Natriumhypochlorit 14%', 'Hypochlorite de sodium 14 %'],
            'POOL.CHEM.CALCIUM_HYPOCHLORITE_70' => ['Ipoclorito di calcio 70%', 'Calcium hypochlorite 70%', 'Calciumhypochlorit 70%', 'Hypochlorite de calcium 70 %'],
            'POOL.CHEM.DICHLOR' => ['Dicloro (dicloroisocianurato)', 'Dichlor (dichloroisocyanurate)', 'Dichlor (Dichlorisocyanurat)', 'Dichlore (dichloroisocyanurate)'],
            'POOL.CHEM.TRICHLOR' => ['Tricloro (acido tricloroisocianurico)', 'Trichlor (trichloroisocyanuric acid)', 'Trichlor (Trichlorisocyanursäure)', 'Trichlore (acide trichloroisocyanurique)'],
            'POOL.CHEM.SODIUM_BICARBONATE' => ['Bicarbonato di sodio (TAC+)', 'Sodium bicarbonate (TAC+)', 'Natriumbicarbonat (TAC+)', 'Bicarbonate de sodium (TAC+)'],
            'POOL.CHEM.CALCIUM_CHLORIDE' => ['Cloruro di calcio (TH+)', 'Calcium chloride (TH+)', 'Calciumchlorid (TH+)', 'Chlorure de calcium (TH+)'],
            'POOL.CHEM.FLOCCULANT' => ['Flocculante', 'Flocculant', 'Flockungsmittel', 'Floculant'],
            'POOL.CHEM.ALGAECIDE' => ['Alghicida', 'Algaecide', 'Algizid', 'Algicide'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function steps(): array
    {
        return [
            'POOL.STEP.COVER_REMOVAL' => ['Rimozione del telo di copertura invernale', 'Remove the winter cover', 'Winterabdeckung entfernen', 'Retirer la bâche d’hiver'],
            'POOL.STEP.PUMP_CONTROLLER_REASSEMBLY' => ['Rimontaggio di pompa e centralina', 'Reassemble pump and controller', 'Pumpe und Steuerung wieder montieren', 'Remonter la pompe et le régulateur'],
            'POOL.STEP.FILTER_BACKWASH' => ['Controlavaggio del filtro', 'Backwash the filter', 'Filter rückspülen', 'Contre-laver le filtre'],
            'POOL.STEP.BALANCE_TANK_CLEANING' => ['Pulizia della vasca di compenso', 'Clean the balance tank', 'Ausgleichsbecken reinigen', 'Nettoyer le bac tampon'],
            'POOL.STEP.BOTTOM_VACUUMING' => ['Aspirazione del fondo', 'Vacuum the bottom', 'Boden absaugen', 'Aspirer le fond'],
            'POOL.STEP.WATERLINE_BRUSHING' => ['Spazzolatura della linea d’acqua', 'Brush the waterline', 'Wasserlinie bürsten', 'Brosser la ligne d’eau'],
            'POOL.STEP.CHEMICAL_DOSING' => ['Dosaggio dei prodotti chimici', 'Dose the chemicals', 'Chemikalien dosieren', 'Doser les produits chimiques'],
            'POOL.STEP.WATER_TESTING' => ['Analisi dell’acqua', 'Test the water', 'Wasser analysieren', 'Analyser l’eau'],
            'POOL.STEP.COVER_INSTALLATION' => ['Posa del telo di copertura invernale', 'Install the winter cover', 'Winterabdeckung montieren', 'Poser la bâche d’hiver'],
            'POOL.STEP.LINES_DRAINAGE' => ['Svuotamento delle tubazioni', 'Drain the lines', 'Leitungen entleeren', 'Vidanger les canalisations'],
            'POOL.STEP.EQUIPMENT_CONSERVATION' => ['Conservazione di pompe, cella e sonde', 'Store pumps, cell and probes', 'Pumpen, Zelle und Sonden einlagern', 'Conserver les pompes, la cellule et les sondes'],
            'POOL.STEP.FILTER_MEDIA_CHECK' => ['Controllo del mezzo filtrante', 'Check the filter media', 'Filtermaterial prüfen', 'Contrôler le média filtrant'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'POOL.ACTION.BREAKPOINT_CHLORINATION' => ['Clorazione shock al breakpoint: cloro combinato {combined} mg/L, portare il cloro libero ad almeno {target_free} mg/L.', 'Breakpoint shock chlorination: combined chlorine {combined} mg/L, raise free chlorine to at least {target_free} mg/L.', 'Stosschlorung am Breakpoint: gebundenes Chlor {combined} mg/L, freies Chlor auf mindestens {target_free} mg/L anheben.', 'Chloration choc au breakpoint : chlore combiné {combined} mg/L, porter le chlore libre à au moins {target_free} mg/L.'],
            'POOL.ACTION.PARTIAL_WATER_DILUTION' => ['Acido cianurico {cyanuric_acid} mg/L (limite {limit}): sostituire circa il {percent}% dell’acqua con acqua di rete.', 'Cyanuric acid {cyanuric_acid} mg/L (limit {limit}): replace about {percent}% of the water with fresh water.', 'Cyanursäure {cyanuric_acid} mg/L (Grenzwert {limit}): etwa {percent}% des Wassers durch Frischwasser ersetzen.', 'Acide cyanurique {cyanuric_acid} mg/L (limite {limit}) : remplacer environ {percent} % de l’eau par de l’eau fraîche.'],
            'POOL.ACTION.ADJUST_PH_DOWN' => ['pH {ph} troppo alto: abbassarlo verso {target} con pH Minus.', 'pH {ph} too high: lower it towards {target} with pH Minus.', 'pH {ph} zu hoch: mit pH-Minus Richtung {target} senken.', 'pH {ph} trop élevé : le baisser vers {target} avec du pH Moins.'],
            'POOL.ACTION.ADJUST_PH_UP' => ['pH {ph} troppo basso: alzarlo verso {target} con pH Plus.', 'pH {ph} too low: raise it towards {target} with pH Plus.', 'pH {ph} zu tief: mit pH-Plus Richtung {target} anheben.', 'pH {ph} trop bas : l’augmenter vers {target} avec du pH Plus.'],
            'POOL.ACTION.RAISE_FREE_CHLORINE' => ['Cloro libero {free_chlorine} mg/L troppo basso: portarlo a circa {target} mg/L.', 'Free chlorine {free_chlorine} mg/L too low: raise it to about {target} mg/L.', 'Freies Chlor {free_chlorine} mg/L zu tief: auf etwa {target} mg/L anheben.', 'Chlore libre {free_chlorine} mg/L trop bas : le porter à environ {target} mg/L.'],
            'POOL.ACTION.WAIT_FREE_CHLORINE_DROP' => ['Cloro libero {free_chlorine} mg/L sopra il limite di {max} mg/L: sospendere la clorazione e attendere che scenda.', 'Free chlorine {free_chlorine} mg/L above the limit of {max} mg/L: stop chlorinating and wait for it to drop.', 'Freies Chlor {free_chlorine} mg/L über dem Grenzwert von {max} mg/L: Chlorung stoppen und Absinken abwarten.', 'Chlore libre {free_chlorine} mg/L au-dessus de la limite de {max} mg/L : arrêter la chloration et attendre la baisse.'],
            'POOL.ACTION.RAISE_TAC' => ['Alcalinità {tac} mg/L troppo bassa: portarla a circa {target} mg/L con bicarbonato di sodio.', 'Alkalinity {tac} mg/L too low: raise it to about {target} mg/L with sodium bicarbonate.', 'Alkalinität {tac} mg/L zu tief: mit Natriumbicarbonat auf etwa {target} mg/L anheben.', 'Alcalinité {tac} mg/L trop basse : la porter à environ {target} mg/L avec du bicarbonate de sodium.'],
            'POOL.ACTION.RAISE_CALCIUM' => ['Durezza calcica {calcium} mg/L troppo bassa: portarla a circa {target} mg/L con cloruro di calcio.', 'Calcium hardness {calcium} mg/L too low: raise it to about {target} mg/L with calcium chloride.', 'Calciumhärte {calcium} mg/L zu tief: mit Calciumchlorid auf etwa {target} mg/L anheben.', 'Dureté calcique {calcium} mg/L trop basse : la porter à environ {target} mg/L avec du chlorure de calcium.'],
            'POOL.ACTION.DILUTE_FOR_CALCIUM' => ['Durezza calcica {calcium} mg/L sopra il limite di {max} mg/L: diluire con acqua a bassa durezza.', 'Calcium hardness {calcium} mg/L above the limit of {max} mg/L: dilute with low-hardness water.', 'Calciumhärte {calcium} mg/L über dem Grenzwert von {max} mg/L: mit weichem Wasser verdünnen.', 'Dureté calcique {calcium} mg/L au-dessus de la limite de {max} mg/L : diluer avec de l’eau peu dure.'],
            'POOL.ACTION.CHECK_REDOX_PROBE' => ['Redox {redox} mV sotto il minimo di {min} mV: tarare o sostituire la sonda e verificare il disinfettante.', 'Redox {redox} mV below the minimum of {min} mV: calibrate or replace the probe and check the disinfectant.', 'Redox {redox} mV unter dem Minimum von {min} mV: Sonde kalibrieren oder ersetzen und Desinfektionsmittel prüfen.', 'Redox {redox} mV sous le minimum de {min} mV : étalonner ou remplacer la sonde et vérifier le désinfectant.'],
            'POOL.ACTION.CLOSE_TO_BATHERS' => ['Parametri critici: chiudere la vasca ai bagnanti fino al ripristino dei valori e registrare l’intervento.', 'Critical parameters: close the pool to bathers until the values are restored and record the intervention.', 'Kritische Parameter: Becken für Badegäste sperren, bis die Werte wiederhergestellt sind, und den Einsatz protokollieren.', 'Paramètres critiques : fermer le bassin aux baigneurs jusqu’au rétablissement des valeurs et consigner l’intervention.'],
            'POOL.ACTION.CORROSIVE_WATER_ADJUST' => ['Acqua corrosiva (LSI negativo): aumentare alcalinità, durezza calcica o pH per proteggere rivestimento e impianti.', 'Corrosive water (negative LSI): raise alkalinity, calcium hardness or pH to protect the lining and the equipment.', 'Korrosives Wasser (negativer LSI): Alkalinität, Calciumhärte oder pH anheben, um Auskleidung und Technik zu schützen.', 'Eau corrosive (LSI négatif) : augmenter l’alcalinité, la dureté calcique ou le pH pour protéger le revêtement et les équipements.'],
            'POOL.ACTION.SCALE_WATER_ADJUST' => ['Acqua incrostante (LSI positivo): abbassare pH o alcalinità, o diluire, per evitare depositi di calcare.', 'Scale-forming water (positive LSI): lower pH or alkalinity, or dilute, to prevent scale deposits.', 'Kalkabscheidendes Wasser (positiver LSI): pH oder Alkalinität senken oder verdünnen, um Kalkablagerungen zu vermeiden.', 'Eau entartrante (LSI positif) : baisser le pH ou l’alcalinité, ou diluer, pour éviter les dépôts de calcaire.'],
            'POOL.ACTION.CHECK_SALINITY' => ['Salinità {salinity} g/L fuori intervallo: correggere il sale e controllare la cella di elettrolisi.', 'Salinity {salinity} g/L out of range: correct the salt and check the electrolysis cell.', 'Salzgehalt {salinity} g/L ausserhalb des Bereichs: Salz korrigieren und Elektrolysezelle prüfen.', 'Salinité {salinity} g/L hors plage : corriger le sel et contrôler la cellule d’électrolyse.'],
            'POOL.ACTION.CHECK_TEMPERATURE' => ['Temperatura {temperature} °C sopra il limite di {max} °C: verificare termostato e pompa di calore.', 'Temperature {temperature} °C above the limit of {max} °C: check the thermostat and the heat pump.', 'Temperatur {temperature} °C über dem Grenzwert von {max} °C: Thermostat und Wärmepumpe prüfen.', 'Température {temperature} °C au-dessus de la limite de {max} °C : vérifier le thermostat et la pompe à chaleur.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function doses(): array
    {
        return [
            'POOL.DOSE.PH_DOWN' => ['Aggiungere {amount} {unit} di {product} per abbassare il pH da {from} a {to} su {volume} m³.', 'Add {amount} {unit} of {product} to lower pH from {from} to {to} for {volume} m³.', '{amount} {unit} {product} zugeben, um den pH von {from} auf {to} zu senken ({volume} m³).', 'Ajouter {amount} {unit} de {product} pour baisser le pH de {from} à {to} sur {volume} m³.'],
            'POOL.DOSE.PH_UP' => ['Aggiungere {amount} {unit} di {product} per alzare il pH da {from} a {to} su {volume} m³.', 'Add {amount} {unit} of {product} to raise pH from {from} to {to} for {volume} m³.', '{amount} {unit} {product} zugeben, um den pH von {from} auf {to} anzuheben ({volume} m³).', 'Ajouter {amount} {unit} de {product} pour augmenter le pH de {from} à {to} sur {volume} m³.'],
            'POOL.DOSE.FREE_CHLORINE_UP' => ['Aggiungere {amount} {unit} di {product} per portare il cloro libero da {from} a {to} mg/L su {volume} m³.', 'Add {amount} {unit} of {product} to raise free chlorine from {from} to {to} mg/L for {volume} m³.', '{amount} {unit} {product} zugeben, um das freie Chlor von {from} auf {to} mg/L anzuheben ({volume} m³).', 'Ajouter {amount} {unit} de {product} pour porter le chlore libre de {from} à {to} mg/L sur {volume} m³.'],
            'POOL.DOSE.SHOCK_CHLORINATION' => ['Clorazione shock: aggiungere {amount} {unit} di {product} per portare il cloro libero da {from} a {to} mg/L su {volume} m³.', 'Shock chlorination: add {amount} {unit} of {product} to raise free chlorine from {from} to {to} mg/L for {volume} m³.', 'Stosschlorung: {amount} {unit} {product} zugeben, um das freie Chlor von {from} auf {to} mg/L anzuheben ({volume} m³).', 'Chloration choc : ajouter {amount} {unit} de {product} pour porter le chlore libre de {from} à {to} mg/L sur {volume} m³.'],
            'POOL.DOSE.TAC_UP' => ['Aggiungere {amount} {unit} di {product} per alzare l’alcalinità da {from} a {to} mg/L su {volume} m³.', 'Add {amount} {unit} of {product} to raise alkalinity from {from} to {to} mg/L for {volume} m³.', '{amount} {unit} {product} zugeben, um die Alkalinität von {from} auf {to} mg/L anzuheben ({volume} m³).', 'Ajouter {amount} {unit} de {product} pour augmenter l’alcalinité de {from} à {to} mg/L sur {volume} m³.'],
            'POOL.DOSE.CALCIUM_UP' => ['Aggiungere {amount} {unit} di {product} per alzare la durezza calcica da {from} a {to} mg/L su {volume} m³.', 'Add {amount} {unit} of {product} to raise calcium hardness from {from} to {to} mg/L for {volume} m³.', '{amount} {unit} {product} zugeben, um die Calciumhärte von {from} auf {to} mg/L anzuheben ({volume} m³).', 'Ajouter {amount} {unit} de {product} pour augmenter la dureté calcique de {from} à {to} mg/L sur {volume} m³.'],
            'POOL.DOSE.FLOCCULANT' => ['Aggiungere {amount} {unit} di {product} per chiarificare l’acqua ({volume} m³).', 'Add {amount} {unit} of {product} to clarify the water ({volume} m³).', '{amount} {unit} {product} zur Klärung des Wassers zugeben ({volume} m³).', 'Ajouter {amount} {unit} de {product} pour clarifier l’eau ({volume} m³).'],
            'POOL.DOSE.ALGAECIDE' => ['Aggiungere {amount} {unit} di {product} come trattamento anti-alghe ({volume} m³).', 'Add {amount} {unit} of {product} as an anti-algae treatment ({volume} m³).', '{amount} {unit} {product} als Algenbehandlung zugeben ({volume} m³).', 'Ajouter {amount} {unit} de {product} comme traitement anti-algues ({volume} m³).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function skips(): array
    {
        return [
            'POOL.SKIP.NO_ACTIVE_CONTRACT' => ['Nessun contratto attivo nel periodo', 'No active contract in the period', 'Kein aktiver Vertrag im Zeitraum', 'Aucun contrat actif sur la période'],
            'POOL.SKIP.ALREADY_SCHEDULED' => ['Intervento già pianificato', 'Visit already scheduled', 'Einsatz bereits geplant', 'Intervention déjà planifiée'],
            'POOL.SKIP.CONTRACT_EXCLUDES_VISIT' => ['Il contratto non prevede questo intervento', 'The contract does not include this visit', 'Der Vertrag enthält diesen Einsatz nicht', 'Le contrat ne prévoit pas cette intervention'],
            'POOL.SKIP.WINDOW_TOO_SHORT' => ['Periodo troppo breve per la capacità giornaliera', 'Window too short for the daily capacity', 'Zeitraum zu kurz für die Tageskapazität', 'Période trop courte pour la capacité journalière'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function report(): array
    {
        return [
            'POOL.REPORT.TITLE' => ['Rapporto di intervento', 'Visit report', 'Einsatzbericht', 'Rapport d’intervention'],
            'POOL.REPORT.LSI' => ['Indice di Langelier (LSI)', 'Langelier index (LSI)', 'Langelier-Index (LSI)', 'Indice de Langelier (LSI)'],
            'POOL.REPORT.COMPLIANCE' => ['Conformità normativa', 'Regulatory compliance', 'Normenkonformität', 'Conformité réglementaire'],
            'POOL.REPORT.CUSTOMER' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'POOL.REPORT.TECHNICIAN' => ['Tecnico', 'Technician', 'Techniker', 'Technicien'],
            'POOL.REPORT.DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'POOL.REPORT.READINGS' => ['Valori misurati', 'Measured values', 'Messwerte', 'Valeurs mesurées'],
            'POOL.REPORT.PARAMETER' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'POOL.REPORT.VALUE' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'POOL.REPORT.STATUS' => ['Esito', 'Status', 'Status', 'Statut'],
            'POOL.REPORT.CORRECTIVE_ACTIONS' => ['Azioni correttive', 'Corrective actions', 'Korrekturmassnahmen', 'Actions correctives'],
            'POOL.REPORT.CHEMICALS' => ['Prodotti aggiunti', 'Chemicals added', 'Zugegebene Produkte', 'Produits ajoutés'],
            'POOL.REPORT.TASKS' => ['Operazioni eseguite', 'Tasks performed', 'Ausgeführte Arbeiten', 'Opérations effectuées'],
            'POOL.REPORT.NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'POOL.REPORT.RECORDED_AT' => ['Data e ora', 'Date and time', 'Datum und Uhrzeit', 'Date et heure'],
            'POOL.REPORT.INSTALLATION' => ['Impianto', 'Installation', 'Anlage', 'Installation'],
            'POOL.REPORT.ENTRY_TYPE' => ['Tipo di registrazione', 'Entry type', 'Eintragstyp', 'Type de saisie'],
            'POOL.REPORT.LSI_STATE' => ['Equilibrio dell’acqua (LSI)', 'Water balance (LSI)', 'Wassergleichgewicht (LSI)', 'Équilibre de l’eau (LSI)'],
            'POOL.REPORT.OUT_OF_SPEC' => ['Parametri fuori norma', 'Out-of-spec parameters', 'Parameter ausserhalb der Norm', 'Paramètres hors norme'],
            'POOL.REPORT.QUANTITY_M3' => ['Quantità (m³)', 'Quantity (m³)', 'Menge (m³)', 'Quantité (m³)'],
            'POOL.REPORT.OPERATOR' => ['Operatore', 'Operator', 'Bediener', 'Opérateur'],
        ];
    }
}
