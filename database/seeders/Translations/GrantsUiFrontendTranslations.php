<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the grants and innovation module (Mod 385): navigation and page titles, the cruscotto finanza agevolata (KPI cards, five pillar traffic
 * light), the projects, the Transizione 5.0 simulator and dossier, the FatturaPA compliance inspector, the R&D and Innosuisse timesheet matrix and the OIC 16
 * and F24 schedule. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (CUP, GSE, ENEA, TEP, TFR, OIC 16, F24, FatturaPA, SDI, Innosuisse, SEFRI, Innolink) stay untranslated. Placeholders are written {name}.
 * The enumeration labels (GRANTS.V.*), the field names (GRANTS.FIELD.*), the API codes (GRANTS.MSG.* and GRANTS.ERR.*), the regularisation texts
 * (GRANTS.REG.*) and the pillar reasons (GRANTS.PILLAR.*) are in GrantsCatalogTranslations and are not repeated here.
 */
final class GrantsUiFrontendTranslations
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
            self::projects(),
            self::calculator(),
            self::dossier(),
            self::inspector(),
            self::timesheets(),
            self::schedule(),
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
            'NAV.GRANTS' => ['Finanza agevolata', 'Grants and tax credits', 'Förderungen und Steuergutschriften', 'Aides et crédits d\'impôt'],
            'NAV.GRANTS_DASHBOARD' => ['Cruscotto finanza agevolata', 'Subsidies dashboard', 'Förder-Cockpit', 'Tableau de bord des aides'],
            'NAV.GRANTS_PROJECTS' => ['Progetti agevolati', 'Subsidised projects', 'Geförderte Projekte', 'Projets subventionnés'],
            'NAV.GRANTS_DOSSIER' => ['Dossier Transizione 5.0', 'Transizione 5.0 dossier', 'Dossier Transizione 5.0', 'Dossier Transizione 5.0'],
            'NAV.GRANTS_SIMULATOR' => ['Simulatore Transizione 5.0', 'Transizione 5.0 simulator', 'Simulator Transizione 5.0', 'Simulateur Transizione 5.0'],
            'NAV.GRANTS_INSPECTOR' => ['Ispettore fatture FatturaPA', 'FatturaPA invoice inspector', 'FatturaPA-Rechnungsprüfung', 'Inspecteur de factures FatturaPA'],
            'NAV.GRANTS_TIMESHEETS' => ['Ore R&S e Innosuisse', 'R&D and Innosuisse hours', 'F&E- und Innosuisse-Stunden', 'Heures R&D et Innosuisse'],
            'NAV.GRANTS_SCHEDULE' => ['Piano OIC 16 e quote F24', 'OIC 16 and F24 schedule', 'Plan OIC 16 und F24-Quoten', 'Plan OIC 16 et quotes F24'],
            'PAGE_TITLE.GRANTS_DASHBOARD' => ['Cruscotto finanza agevolata', 'Subsidies dashboard', 'Förder-Cockpit', 'Tableau de bord des aides'],
            'PAGE_TITLE.GRANTS_PROJECTS' => ['Progetti agevolati', 'Subsidised projects', 'Geförderte Projekte', 'Projets subventionnés'],
            'PAGE_TITLE.GRANTS_DOSSIER' => ['Dossier Transizione 5.0', 'Transizione 5.0 dossier', 'Dossier Transizione 5.0', 'Dossier Transizione 5.0'],
            'PAGE_TITLE.GRANTS_SIMULATOR' => ['Simulatore Transizione 5.0', 'Transizione 5.0 simulator', 'Simulator Transizione 5.0', 'Simulateur Transizione 5.0'],
            'PAGE_TITLE.GRANTS_INSPECTOR' => ['Ispettore fatture FatturaPA', 'FatturaPA invoice inspector', 'FatturaPA-Rechnungsprüfung', 'Inspecteur de factures FatturaPA'],
            'PAGE_TITLE.GRANTS_TIMESHEETS' => ['Ore R&S e Innosuisse', 'R&D and Innosuisse hours', 'F&E- und Innosuisse-Stunden', 'Heures R&D et Innosuisse'],
            'PAGE_TITLE.GRANTS_SCHEDULE' => ['Piano OIC 16 e quote F24', 'OIC 16 and F24 schedule', 'Plan OIC 16 und F24-Quoten', 'Plan OIC 16 et quotes F24'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'GRANTS.FEEDBACK.unknown' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'],
            'GRANTS.ACTION.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'GRANTS.ACTION.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'GRANTS.ACTION.certify' => ['Certifica', 'Certify', 'Zertifizieren', 'Certifier'],
            'GRANTS.ACTION.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'GRANTS.ACTION.closeDossier' => ['Chiudi il dossier', 'Close the dossier', 'Dossier abschliessen', 'Clôturer le dossier'],
            'GRANTS.ACTION.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'GRANTS.ACTION.details' => ['Dettaglio', 'Details', 'Details', 'Détail'],
            'GRANTS.ACTION.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'GRANTS.ACTION.openDossier' => ['Dossier', 'Dossier', 'Dossier', 'Dossier'],
            'GRANTS.ACTION.openSchedule' => ['Piano OIC 16 / F24', 'OIC 16 / F24 schedule', 'Plan OIC 16 / F24', 'Plan OIC 16 / F24'],
            'GRANTS.ACTION.regularize' => ['Regolarizza', 'Regularise', 'Regularisieren', 'Régulariser'],
            'GRANTS.ACTION.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'GRANTS.ACTION.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'GRANTS.ACTION.submit' => ['Invia alle firme', 'Submit for signature', 'Zur Unterschrift einreichen', 'Soumettre à signature'],
            'GRANTS.COL.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'GRANTS.COL.clause' => ['Dicitura normativa', 'Statutory clause', 'Gesetzliche Klausel', 'Clause légale'],
            'GRANTS.COL.credit' => ['Credito', 'Credit', 'Kredit', 'Crédit'],
            'GRANTS.COL.date' => ['Data', 'Date', 'Datum', 'Date'],
            'GRANTS.COL.found' => ['Presente', 'Found', 'Vorhanden', 'Présent'],
            'GRANTS.COL.installment' => ['Quota n.', 'Quota no.', 'Quote Nr.', 'Quote n°'],
            'GRANTS.COL.investment' => ['Investimento', 'Investment', 'Investition', 'Investissement'],
            'GRANTS.COL.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'GRANTS.COL.missing' => ['Mancante', 'Missing', 'Fehlt', 'Manquant'],
            'GRANTS.COL.project' => ['Progetto', 'Project', 'Projekt', 'Projet'],
            'GRANTS.COL.quota' => ['Quota annua', 'Annual quota', 'Jahresquote', 'Quote annuelle'],
            'GRANTS.COL.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'GRANTS.COL.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'GRANTS.COL.year' => ['Anno', 'Year', 'Jahr', 'Année'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'GRANTS.DASH.subtitle' => ['Investimenti agevolati, crediti maturati, plafond F24 e semaforo dei cinque pilastri di conformità.', 'Subsidised investments, accrued credits, F24 ceiling and the traffic light of the five compliance pillars.', 'Geförderte Investitionen, aufgelaufene Kredite, F24-Plafond und Ampel der fünf Compliance-Säulen.', 'Investissements subventionnés, crédits acquis, plafond F24 et feu tricolore des cinq piliers de conformité.'],
            'GRANTS.DASH.pillarsTitle' => ['Semaforo dei 5 pilastri', 'Traffic light of the 5 pillars', 'Ampel der 5 Säulen', 'Feu tricolore des 5 piliers'],
            'GRANTS.DASH.pillars' => ['Pilastri', 'Pillars', 'Säulen', 'Piliers'],
            'GRANTS.DASH.noAssets' => ['Nessun bene agevolato: apri un dossier Transizione 5.0.', 'No subsidised asset: open a Transizione 5.0 dossier.', 'Kein gefördertes Anlagegut: Eröffnen Sie ein Dossier Transizione 5.0.', 'Aucun bien subventionné : ouvrez un dossier Transizione 5.0.'],
            'GRANTS.DASH.swissTitle' => ['Progetti svizzeri: contributo cash e in natura', 'Swiss projects: cash and in-kind contribution', 'Schweizer Projekte: Cash- und Eigenleistung', 'Projets suisses : contribution cash et en nature'],
            'GRANTS.DASH.noSwiss' => ['Nessun progetto Innosuisse o SEFRI.', 'No Innosuisse or SEFRI project.', 'Kein Innosuisse- oder SBFI-Projekt.', 'Aucun projet Innosuisse ou SEFRI.'],
            'GRANTS.KPI.investments' => ['Investimenti agevolati', 'Subsidised investments', 'Geförderte Investitionen', 'Investissements subventionnés'],
            'GRANTS.KPI.accruedCredits' => ['Crediti d\'imposta maturati', 'Accrued tax credits', 'Aufgelaufene Steuergutschriften', 'Crédits d\'impôt acquis'],
            'GRANTS.KPI.availableF24' => ['Plafond F24 disponibile', 'Available F24 ceiling', 'Verfügbares F24-Plafond', 'Plafond F24 disponible'],
            'GRANTS.KPI.lockedF24' => ['Bloccato', 'Locked', 'Gesperrt', 'Verrouillé'],
            'GRANTS.KPI.blockedAlerts' => ['Allarmi di conformità bloccanti', 'Blocking compliance alerts', 'Blockierende Compliance-Warnungen', 'Alertes de conformité bloquantes'],
            'GRANTS.KPI.openAnomalies' => ['Fatture da regolarizzare', 'Invoices to regularise', 'Zu regularisierende Rechnungen', 'Factures à régulariser'],
            'GRANTS.KPI.unverifiedHours' => ['Ore non verificate', 'Unverified hours', 'Nicht verifizierte Stunden', 'Heures non vérifiées'],
            'GRANTS.KPI.inKind' => ['Innosuisse: contributo in natura', 'Innosuisse: in-kind contribution', 'Innosuisse: Eigenleistung', 'Innosuisse : contribution en nature'],
            'GRANTS.KPI.cash' => ['Innosuisse: contributo cash ai partner', 'Innosuisse: cash contribution to partners', 'Innosuisse: Cash-Beitrag an Partner', 'Innosuisse : contribution cash aux partenaires'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function projects(): array
    {
        return [
            'GRANTS.PROJECTS.subtitle' => ['Transizione 5.0, Industria 4.0, credito R&S, Innosuisse, SEFRI / Horizon e contributi regionali con CUP.', 'Transizione 5.0, Industry 4.0, R&D credit, Innosuisse, SEFRI / Horizon and regional grants with CUP.', 'Transizione 5.0, Industrie 4.0, F&E-Kredit, Innosuisse, SBFI / Horizon und regionale Förderungen mit CUP.', 'Transizione 5.0, Industrie 4.0, crédit R&D, Innosuisse, SEFRI / Horizon et subventions régionales avec CUP.'],
            'GRANTS.PROJECTS.new' => ['Nuovo progetto agevolato', 'New subsidised project', 'Neues gefördertes Projekt', 'Nouveau projet subventionné'],
            'GRANTS.PROJECTS.edit' => ['Modifica progetto', 'Edit project', 'Projekt bearbeiten', 'Modifier le projet'],
            'GRANTS.PROJECTS.empty' => ['Nessun progetto agevolato.', 'No subsidised project.', 'Kein gefördertes Projekt.', 'Aucun projet subventionné.'],
            'GRANTS.PROJECTS.confirmDelete' => ['Eliminare il progetto?', 'Delete the project?', 'Projekt löschen?', 'Supprimer le projet ?'],
            'GRANTS.PROJECTS.cupRequired' => ['Il CUP è obbligatorio per questo tipo di progetto.', 'The CUP is mandatory for this project type.', 'Der CUP ist für diesen Projekttyp obligatorisch.', 'Le CUP est obligatoire pour ce type de projet.'],
            'GRANTS.PROJECTS.clauseHint' => ['Vuoto: si usa la dicitura normativa predefinita del tipo di progetto. Va riportata su ordini e fatture.', 'Empty: the default statutory clause of the project type is used. It must appear on orders and invoices.', 'Leer: Es wird die Standardklausel des Projekttyps verwendet. Sie muss auf Bestellungen und Rechnungen stehen.', 'Vide : la clause légale par défaut du type de projet est utilisée. Elle doit figurer sur les commandes et les factures.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function calculator(): array
    {
        return [
            'GRANTS.CALC.subtitle' => ['Calcola classe energetica e credito d\'imposta dell\'art. 38 D.L. 19/2024 prima di aprire il progetto.', 'Calculate the energy class and the tax credit of Art. 38 D.L. 19/2024 before opening the project.', 'Berechnen Sie Energieklasse und Steuergutschrift nach Art. 38 D.L. 19/2024, bevor Sie das Projekt eröffnen.', 'Calculez la classe énergétique et le crédit d\'impôt de l\'art. 38 D.L. 19/2024 avant d\'ouvrir le projet.'],
            'GRANTS.CALC.facilityHint' => ['Classe I da 3%, classe II oltre 6%, classe III oltre 10%.', 'Class I from 3%, class II above 6%, class III above 10%.', 'Klasse I ab 3%, Klasse II über 6%, Klasse III über 10%.', 'Classe I à partir de 3%, classe II au-delà de 6%, classe III au-delà de 10%.'],
            'GRANTS.CALC.processHint' => ['Classe I da 5%, classe II oltre 10%, classe III oltre 15%.', 'Class I from 5%, class II above 10%, class III above 15%.', 'Klasse I ab 5%, Klasse II über 10%, Klasse III über 15%.', 'Classe I à partir de 5%, classe II au-delà de 10%, classe III au-delà de 15%.'],
            'GRANTS.CALC.simulate' => ['Calcola', 'Calculate', 'Berechnen', 'Calculer'],
            'GRANTS.CALC.pvBonus' => ['Maggiorazione moduli FV', 'PV modules enhancement', 'Erhöhung PV-Module', 'Majoration des modules PV'],
            'GRANTS.CALC.basis' => ['Base agevolabile', 'Eligible basis', 'Förderfähige Basis', 'Base éligible'],
            'GRANTS.CALC.credit' => ['Credito d\'imposta', 'Tax credit', 'Steuergutschrift', 'Crédit d\'impôt'],
            'GRANTS.CALC.bracket' => ['Scaglione', 'Bracket', 'Stufe', 'Tranche'],
            'GRANTS.CALC.amountInBracket' => ['Importo nello scaglione', 'Amount in bracket', 'Betrag in der Stufe', 'Montant dans la tranche'],
            'GRANTS.CALC.rate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'GRANTS.CALC.bracketCredit' => ['Credito dello scaglione', 'Bracket credit', 'Kredit der Stufe', 'Crédit de la tranche'],
            'GRANTS.CALC.quotas' => ['Quote annuali in F24', 'Annual F24 quotas', 'Jährliche F24-Quoten', 'Quotes annuelles F24'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dossier(): array
    {
        return [
            'GRANTS.DOSSIER.subtitle' => ['Calcolatore, comunicazioni GSE, interconnessione, certificazione del revisore e chiusura del dossier.', 'Calculator, GSE communications, interconnection, auditor certification and closure of the dossier.', 'Rechner, GSE-Mitteilungen, Anbindung, Zertifizierung des Prüfers und Abschluss des Dossiers.', 'Calculateur, communications GSE, interconnexion, certification du réviseur et clôture du dossier.'],
            'GRANTS.DOSSIER.tabCalculator' => ['Calcolatore', 'Calculator', 'Rechner', 'Calculateur'],
            'GRANTS.DOSSIER.tabGse' => ['GSE e certificazione', 'GSE and certification', 'GSE und Zertifizierung', 'GSE et certification'],
            'GRANTS.DOSSIER.tabPillars' => ['Pilastri di conformità', 'Compliance pillars', 'Compliance-Säulen', 'Piliers de conformité'],
            'GRANTS.DOSSIER.exAnte' => ['Comunicazione ex-ante GSE', 'GSE ex-ante communication', 'GSE-Ex-ante-Mitteilung', 'Communication ex-ante GSE'],
            'GRANTS.DOSSIER.interconnection' => ['Consegna e interconnessione', 'Delivery and interconnection', 'Lieferung und Anbindung', 'Livraison et interconnexion'],
            'GRANTS.DOSSIER.exPost' => ['Comunicazione ex-post GSE', 'GSE ex-post communication', 'GSE-Ex-post-Mitteilung', 'Communication ex-post GSE'],
            'GRANTS.DOSSIER.auditor' => ['Certificazione del revisore', 'Auditor certification', 'Zertifizierung des Prüfers', 'Certification du réviseur'],
            'GRANTS.DOSSIER.confirmClose' => ['Chiudere il dossier? Non sarà più modificabile.', 'Close the dossier? It can no longer be changed.', 'Dossier abschliessen? Es kann danach nicht mehr geändert werden.', 'Clôturer le dossier ? Il ne pourra plus être modifié.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspector(): array
    {
        return [
            'GRANTS.INSPECTOR.subtitle' => ['Verifica CUP e dicitura normativa nelle fatture passive FatturaPA e regolarizza le anomalie.', 'Checks the CUP and the statutory clause in inbound FatturaPA invoices and regularises the anomalies.', 'Prüft CUP und gesetzliche Klausel in eingehenden FatturaPA-Rechnungen und regularisiert die Abweichungen.', 'Vérifie le CUP et la clause légale des factures FatturaPA reçues et régularise les anomalies.'],
            'GRANTS.INSPECTOR.openOnly' => ['Solo anomalie aperte', 'Open anomalies only', 'Nur offene Abweichungen', 'Anomalies ouvertes uniquement'],
            'GRANTS.INSPECTOR.openCount' => ['Anomalie aperte: {count}', 'Open anomalies: {count}', 'Offene Abweichungen: {count}', 'Anomalies ouvertes : {count}'],
            'GRANTS.INSPECTOR.scan' => ['Verifica una fattura', 'Check an invoice', 'Rechnung prüfen', 'Vérifier une facture'],
            'GRANTS.INSPECTOR.scanRun' => ['Verifica', 'Check', 'Prüfen', 'Vérifier'],
            'GRANTS.INSPECTOR.xmlFile' => ['File XML della fattura', 'Invoice XML file', 'XML-Datei der Rechnung', 'Fichier XML de la facture'],
            'GRANTS.INSPECTOR.empty' => ['Nessuna fattura verificata.', 'No invoice checked.', 'Keine Rechnung geprüft.', 'Aucune facture vérifiée.'],
            'GRANTS.INSPECTOR.detail' => ['Dettaglio della verifica', 'Check detail', 'Details der Prüfung', 'Détail du contrôle'],
            'GRANTS.INSPECTOR.expectedCup' => ['CUP atteso', 'Expected CUP', 'Erwarteter CUP', 'CUP attendu'],
            'GRANTS.INSPECTOR.expectedClause' => ['Dicitura attesa', 'Expected clause', 'Erwartete Klausel', 'Clause attendue'],
            'GRANTS.INSPECTOR.xmlField' => ['Nodo XML', 'XML node', 'XML-Knoten', 'Nœud XML'],
            'GRANTS.INSPECTOR.xmlValue' => ['Valore trovato', 'Value found', 'Gefundener Wert', 'Valeur trouvée'],
            'GRANTS.INSPECTOR.matched' => ['Corrispondenza', 'Match', 'Übereinstimmung', 'Correspondance'],
            'GRANTS.INSPECTOR.snippet' => ['Estratto XML', 'XML snippet', 'XML-Auszug', 'Extrait XML'],
            'GRANTS.INSPECTOR.checklist' => ['Checklist di regolarizzazione', 'Regularisation checklist', 'Checkliste der Regularisierung', 'Liste de contrôle de régularisation'],
            'GRANTS.INSPECTOR.regularizeTitle' => ['Regolarizzazione elettronica', 'Electronic regularisation', 'Elektronische Regularisierung', 'Régularisation électronique'],
            'GRANTS.INSPECTOR.generateDraft' => ['Genera bozza e checklist', 'Generate draft and checklist', 'Entwurf und Checkliste erstellen', 'Générer brouillon et liste'],
            'GRANTS.INSPECTOR.complete' => ['Documento emesso e registrato', 'Document issued and registered', 'Dokument ausgestellt und erfasst', 'Document émis et enregistré'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function timesheets(): array
    {
        return [
            'GRANTS.TS.subtitle' => ['Ore mensili con costo orario reale da paghe, tetto Innosuisse, blocco del doppio finanziamento e firma digitale doppia.', 'Monthly hours with the real hourly cost from payroll, the Innosuisse cap, the double funding block and the dual digital signature.', 'Monatsstunden mit realen Stundenkosten aus der Lohnbuchhaltung, Innosuisse-Obergrenze, Sperre gegen Doppelfinanzierung und doppelter digitaler Unterschrift.', 'Heures mensuelles avec le coût horaire réel de la paie, plafond Innosuisse, blocage du double financement et double signature numérique.'],
            'GRANTS.TS.addHours' => ['Registra ore', 'Book hours', 'Stunden erfassen', 'Enregistrer des heures'],
            'GRANTS.TS.empty' => ['Nessuna ora registrata nel mese.', 'No hours booked in the month.', 'Keine Stunden im Monat erfasst.', 'Aucune heure enregistrée dans le mois.'],
            'GRANTS.TS.blocked' => ['Ore non verificate: {count}', 'Unverified hours: {count}', 'Nicht verifizierte Stunden: {count}', 'Heures non vérifiées : {count}'],
            'GRANTS.TS.attendance' => ['Presenze su tutti i progetti', 'Attendance across all projects', 'Anwesenheit über alle Projekte', 'Présences sur tous les projets'],
            'GRANTS.TS.remaining' => ['residue', 'left', 'übrig', 'restantes'],
            'GRANTS.TS.notVerified' => ['Non verificato', 'Not verified', 'Nicht verifiziert', 'Non vérifié'],
            'GRANTS.TS.realCost' => ['Costo orario reale', 'Real hourly cost', 'Reale Stundenkosten', 'Coût horaire réel'],
            'GRANTS.TS.cap' => ['Tetto Innosuisse', 'Innosuisse cap', 'Innosuisse-Obergrenze', 'Plafond Innosuisse'],
            'GRANTS.TS.capApplied' => ['Tetto applicato', 'Cap applied', 'Obergrenze angewendet', 'Plafond appliqué'],
            'GRANTS.TS.appliedRate' => ['Tariffa applicata', 'Applied rate', 'Angewandter Satz', 'Taux appliqué'],
            'GRANTS.TS.eligibleCost' => ['Costo ammissibile', 'Eligible cost', 'Anrechenbare Kosten', 'Coût éligible'],
            'GRANTS.TS.total' => ['Totale costo ammissibile del mese', 'Total eligible cost of the month', 'Total anrechenbare Kosten des Monats', 'Total des coûts éligibles du mois'],
            'GRANTS.TS.confirmDelete' => ['Eliminare il foglio ore?', 'Delete the timesheet?', 'Stundenzettel löschen?', 'Supprimer la feuille d\'heures ?'],
            'GRANTS.TS.signResearcher' => ['Firma ricercatore', 'Researcher signature', 'Unterschrift Forschende', 'Signature du chercheur'],
            'GRANTS.TS.signPm' => ['Firma project manager', 'Project manager signature', 'Unterschrift Projektleitung', 'Signature du chef de projet'],
            'GRANTS.TS.workedHint' => ['Vuoto: si usano le presenze (LUL) del mese.', 'Empty: the attendance (LUL) of the month is used.', 'Leer: Es wird die Anwesenheit (LUL) des Monats verwendet.', 'Vide : les présences (LUL) du mois sont utilisées.'],
            'GRANTS.TS.payrollHint' => ['Vuoto: si usa il cedolino del mese (lordo e contributi).', 'Empty: the payslip of the month (gross and contributions) is used.', 'Leer: Es wird die Lohnabrechnung des Monats (Brutto und Beiträge) verwendet.', 'Vide : la fiche de paie du mois (brut et cotisations) est utilisée.'],
            'GRANTS.TS.swissTitle' => ['Tracciamento contributo cash e in natura', 'Cash and in-kind contribution tracker', 'Verfolgung von Cash- und Eigenleistung', 'Suivi des contributions cash et en nature'],
            'GRANTS.TS.balance' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'GRANTS.TS.noMilestones' => ['Nessuna milestone Innolink.', 'No Innolink milestone.', 'Kein Innolink-Meilenstein.', 'Aucun jalon Innolink.'],
            'GRANTS.TS.cashPaid' => ['Cash pagato', 'Cash paid', 'Cash bezahlt', 'Cash payé'],
            'GRANTS.TS.partnerPayments' => ['Pagamenti ai partner accademici', 'Payments to academic partners', 'Zahlungen an akademische Partner', 'Paiements aux partenaires académiques'],
            'GRANTS.TS.addPayment' => ['Registra pagamento', 'Record payment', 'Zahlung erfassen', 'Enregistrer un paiement'],
            'GRANTS.TS.noPayments' => ['Nessun pagamento registrato.', 'No payment recorded.', 'Keine Zahlung erfasst.', 'Aucun paiement enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function schedule(): array
    {
        return [
            'GRANTS.SCHEDULE.subtitle' => ['Ammortamento del bene e quota di contributo a conto economico (OIC 16, metodo indiretto), con le quote F24 sbloccabili.', 'Depreciation of the asset and the grant income released to profit and loss (OIC 16, indirect method), with the usable F24 quotas.', 'Abschreibung des Anlageguts und erfolgswirksam aufgelöster Beitrag (OIC 16, indirekte Methode) mit den nutzbaren F24-Quoten.', 'Amortissement du bien et part de subvention reprise en résultat (OIC 16, méthode indirecte), avec les quotes F24 utilisables.'],
            'GRANTS.SCHEDULE.sync' => ['Sincronizza con cespite e F24', 'Synchronise with asset and F24', 'Mit Anlagegut und F24 synchronisieren', 'Synchroniser avec l\'immobilisation et F24'],
            'GRANTS.SCHEDULE.oic16' => ['Risconto passivo OIC 16', 'OIC 16 deferred income', 'Passive Abgrenzung OIC 16', 'Produit constaté d\'avance OIC 16'],
            'GRANTS.SCHEDULE.noDeferred' => ['Nessun risconto: sincronizza il dossier.', 'No deferred income: synchronise the dossier.', 'Keine Abgrenzung: Synchronisieren Sie das Dossier.', 'Aucun produit constaté d\'avance : synchronisez le dossier.'],
            'GRANTS.SCHEDULE.depreciation' => ['Ammortamento', 'Depreciation', 'Abschreibung', 'Amortissement'],
            'GRANTS.SCHEDULE.rate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'GRANTS.SCHEDULE.released' => ['Contributo a conto economico', 'Grant income released', 'Aufgelöster Beitrag', 'Subvention reprise'],
            'GRANTS.SCHEDULE.balance' => ['Risconto residuo', 'Remaining deferral', 'Restliche Abgrenzung', 'Report restant'],
            'GRANTS.SCHEDULE.posted' => ['Contabilizzato', 'Posted', 'Gebucht', 'Comptabilisé'],
            'GRANTS.SCHEDULE.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'GRANTS.SCHEDULE.no' => ['No', 'No', 'Nein', 'Non'],
            'GRANTS.SCHEDULE.totalReleased' => ['Totale contributo rilasciato', 'Total grant income released', 'Total aufgelöster Beitrag', 'Total subvention reprise'],
            'GRANTS.SCHEDULE.f24' => ['Quote credito F24', 'F24 credit quotas', 'F24-Kreditquoten', 'Quotes de crédit F24'],
            'GRANTS.SCHEDULE.noQuotas' => ['Nessuna quota: sincronizza il dossier.', 'No quota: synchronise the dossier.', 'Keine Quote: Synchronisieren Sie das Dossier.', 'Aucune quote : synchronisez le dossier.'],
            'GRANTS.SCHEDULE.taxCode' => ['Codice tributo', 'Tax code', 'Steuercode', 'Code tributaire'],
            'GRANTS.SCHEDULE.used' => ['Compensato', 'Used', 'Verrechnet', 'Compensé'],
            'GRANTS.SCHEDULE.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'GRANTS.SCHEDULE.utilize' => ['Compensa in F24', 'Compensate in F24', 'In F24 verrechnen', 'Compenser en F24'],
            'GRANTS.SCHEDULE.lockHint' => ['Le quote restano bloccate finché non sono verificate l\'interconnessione, la comunicazione ex-post GSE e la certificazione del revisore.', 'The quotas stay locked until the interconnection, the GSE ex-post communication and the auditor certification are in place.', 'Die Quoten bleiben gesperrt, bis Anbindung, GSE-Ex-post-Mitteilung und Zertifizierung des Prüfers vorliegen.', 'Les quotes restent verrouillées tant que l\'interconnexion, la communication ex-post GSE et la certification du réviseur ne sont pas acquises.'],
        ];
    }
}
