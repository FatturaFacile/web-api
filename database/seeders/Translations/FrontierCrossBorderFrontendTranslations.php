<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the cross-border frontier worker screens IT-CH (issue #289): the fiscal profile in the employee file, the
 * teleworking threshold dashboard, the Art. 165 TUIR statement and simulator, the payslip breakdown, the salary certificate,
 * the presence attestation and the municipal compensation, plus the codes the API reports (eligibility issues, warnings, levels,
 * regimes, work locations, risks, Box 15 annotations). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT,
 * the German text de-CH and the French text fr-CH. Legal acronyms (AVS, LPP, IRPEF, TUIR, UID, ISTAT) stay untranslated.
 * Placeholders are written {name}.
 */
final class FrontierCrossBorderFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::screens(),
            self::fields(),
            self::art165(),
            self::documents(),
            self::codes(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.HR_FRONTIER_COMPLIANCE' => ['Frontalieri IT-CH', 'IT-CH frontier workers', 'Grenzgänger IT-CH', 'Frontaliers IT-CH'],
            'xborder.page.title' => ['Frontalieri Italia-Svizzera', 'Italy-Switzerland frontier workers', 'Grenzgänger Italien-Schweiz', 'Frontaliers Italie-Suisse'],
            'xborder.page.subtitle' => ['Telelavoro al 25%, prospetto Art. 165 TUIR, certificato di salario e ristorno ai comuni di frontiera.', 'Teleworking at 25%, Art. 165 TUIR statement, salary certificate and compensation to border municipalities.', 'Telearbeit bei 25 %, Aufstellung Art. 165 TUIR, Lohnausweis und Ausgleichszahlung an Grenzgemeinden.', 'Télétravail à 25 %, relevé art. 165 TUIR, certificat de salaire et compensation aux communes frontalières.'],
            'xborder.tabs.telework' => ['Telelavoro', 'Teleworking', 'Telearbeit', 'Télétravail'],
            'xborder.tabs.art165' => ['Art. 165 TUIR', 'Art. 165 TUIR', 'Art. 165 TUIR', 'Art. 165 TUIR'],
            'xborder.tabs.documents' => ['Documenti e ristorno', 'Documents and compensation', 'Dokumente und Ausgleich', 'Documents et compensation'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'xborder.kpi.total' => ['Frontalieri', 'Frontier workers', 'Grenzgänger', 'Frontaliers'],
            'xborder.kpi.old' => ['Vecchi frontalieri', 'Old frontier workers', 'Alte Grenzgänger', 'Anciens frontaliers'],
            'xborder.kpi.new' => ['Nuovi frontalieri', 'New frontier workers', 'Neue Grenzgänger', 'Nouveaux frontaliers'],
            'xborder.kpi.warning' => ['In zona di attenzione (≥ 20%)', 'In warning zone (≥ 20%)', 'In der Warnzone (≥ 20 %)', 'En zone d’alerte (≥ 20 %)'],
            'xborder.kpi.atRisk' => ['A rischio (≥ 23%)', 'At risk (≥ 23%)', 'Gefährdet (≥ 23 %)', 'À risque (≥ 23 %)'],
            'xborder.kpi.breached' => ['Soglia superata (≥ 25%)', 'Threshold breached (≥ 25%)', 'Schwelle überschritten (≥ 25 %)', 'Seuil dépassé (≥ 25 %)'],
            'xborder.col.employee' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Employé'],
            'xborder.col.regime' => ['Regime', 'Regime', 'Regime', 'Régime'],
            'xborder.col.allowedDays' => ['Giorni di telelavoro ammessi', 'Allowed remote days', 'Zulässige Homeoffice-Tage', 'Jours de télétravail autorisés'],
            'xborder.col.usedDays' => ['Giorni di telelavoro usati', 'Remote days used', 'Genutzte Homeoffice-Tage', 'Jours de télétravail utilisés'],
            'xborder.col.remainingDays' => ['Giorni residui', 'Remaining days', 'Verbleibende Tage', 'Jours restants'],
            'xborder.col.ratio' => ['Quota di telelavoro', 'Telework ratio', 'Telearbeitsanteil', 'Part de télétravail'],
            'xborder.col.projected' => ['Quota prevista a fine anno', 'Projected year-end ratio', 'Prognostizierter Anteil Jahresende', 'Part prévue en fin d’année'],
            'xborder.col.level' => ['Livello', 'Level', 'Stufe', 'Niveau'],
            'xborder.col.chDays' => ['Giorni in Svizzera', 'Days in Switzerland', 'Tage in der Schweiz', 'Jours en Suisse'],
            'xborder.telework.search' => ['Cerca dipendente', 'Search employee', 'Mitarbeitende suchen', 'Rechercher un employé'],
            'xborder.telework.allLevels' => ['Tutti i livelli', 'All levels', 'Alle Stufen', 'Tous les niveaux'],
            'xborder.telework.inspect' => ['Dettaglio', 'Details', 'Details', 'Détail'],
            'xborder.telework.breachAlert' => ['Soglia del 25% superata', '25% threshold breached', '25-%-Schwelle überschritten', 'Seuil de 25 % dépassé'],
            'xborder.telework.breachAlertHint' => ['Rischio di perdita dello statuto di frontaliere e di stabile organizzazione: verificare i dipendenti in rosso.', 'Risk of losing frontier worker status and of a permanent establishment: review the employees in red.', 'Risiko des Verlusts des Grenzgängerstatus und einer Betriebsstätte: rot markierte Mitarbeitende prüfen.', 'Risque de perte du statut de frontalier et d’établissement stable : vérifier les employés en rouge.'],
            'xborder.telework.sendNotice' => ['Invia avviso HR', 'Send HR notice', 'HR-Hinweis senden', 'Envoyer un avis RH'],
            'xborder.telework.noticeSent' => ['Avviso inviato', 'Notice sent', 'Hinweis gesendet', 'Avis envoyé'],
            'xborder.telework.validatorTitle' => ['Verifica preventiva giorni di smart working', 'Pre-approval check of remote days', 'Vorabprüfung von Homeoffice-Tagen', 'Vérification préalable des jours de télétravail'],
            'xborder.telework.validate' => ['Verifica', 'Check', 'Prüfen', 'Vérifier'],
            'xborder.telework.approved' => ['Richiesta compatibile con la soglia', 'Request within the threshold', 'Antrag innerhalb der Schwelle', 'Demande compatible avec le seuil'],
            'xborder.telework.notApproved' => ['Richiesta non approvabile', 'Request cannot be approved', 'Antrag nicht genehmigungsfähig', 'Demande non approuvable'],
            'xborder.telework.validationSummary' => ['{days} giorni richiesti: quota attuale {current}%, quota prevista {projected}%.', '{days} days requested: current ratio {current}%, projected ratio {projected}%.', '{days} Tage beantragt: aktueller Anteil {current} %, prognostizierter Anteil {projected} %.', '{days} jours demandés : part actuelle {current} %, part prévue {projected} %.'],
            'xborder.telework.logsTitle' => ['Registro giornaliero delle sedi di lavoro', 'Daily work location log', 'Tägliches Arbeitsort-Journal', 'Journal quotidien des lieux de travail'],
            'xborder.profile.tab' => ['Fiscalità frontaliere', 'Frontier tax profile', 'Grenzgänger-Steuerprofil', 'Profil fiscal frontalier'],
            'xborder.profile.title' => ['Profilo fiscale frontaliere IT-CH', 'IT-CH frontier tax profile', 'Steuerprofil Grenzgänger IT-CH', 'Profil fiscal frontalier IT-CH'],
            'xborder.profile.noRegime' => ['Regime non assegnato', 'No regime assigned', 'Kein Regime zugewiesen', 'Aucun régime attribué'],
            'xborder.profile.eligibilityTitle' => ['Verifica di idoneità: anomalie rilevate', 'Eligibility check: anomalies found', 'Eignungsprüfung: Auffälligkeiten', 'Contrôle d’éligibilité : anomalies détectées'],
            'xborder.profile.eligible' => ['I dati sono coerenti con il regime indicato.', 'The data is consistent with the stated regime.', 'Die Daten sind mit dem angegebenen Regime konsistent.', 'Les données sont cohérentes avec le régime indiqué.'],
            'xborder.profile.suggested' => ['Regime suggerito', 'Suggested regime', 'Vorgeschlagenes Regime', 'Régime suggéré'],
            'xborder.profile.save' => ['Salva profilo', 'Save profile', 'Profil speichern', 'Enregistrer le profil'],
            'xborder.profile.saved' => ['Profilo salvato', 'Profile saved', 'Profil gespeichert', 'Profil enregistré'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'xborder.field.year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'xborder.field.employee' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Employé'],
            'xborder.field.date' => ['Data', 'Date', 'Datum', 'Date'],
            'xborder.field.startDate' => ['Dal', 'From', 'Von', 'Du'],
            'xborder.field.endDate' => ['Al', 'To', 'Bis', 'Au'],
            'xborder.field.includeWeekends' => ['Includi i fine settimana', 'Include weekends', 'Wochenenden einschliessen', 'Inclure les week-ends'],
            'xborder.field.location' => ['Sede di lavoro', 'Work location', 'Arbeitsort', 'Lieu de travail'],
            'xborder.field.dayFraction' => ['Frazione di giornata', 'Day fraction', 'Tagesanteil', 'Fraction de journée'],
            'xborder.field.source' => ['Origine', 'Source', 'Quelle', 'Source'],
            'xborder.field.statusValidFrom' => ['Statuto valido dal', 'Status valid from', 'Status gültig ab', 'Statut valable dès'],
            'xborder.field.continuousSince' => ['Impiego continuativo dal', 'Continuous employment since', 'Ununterbrochene Beschäftigung seit', 'Emploi continu depuis'],
            'xborder.field.workCanton' => ['Cantone di lavoro', 'Canton of work', 'Arbeitskanton', 'Canton de travail'],
            'xborder.field.permit' => ['Permesso svizzero', 'Swiss permit', 'Schweizer Bewilligung', 'Permis suisse'],
            'xborder.field.municipality' => ['Comune di residenza', 'Municipality of residence', 'Wohngemeinde', 'Commune de résidence'],
            'xborder.field.istat' => ['Codice ISTAT', 'ISTAT code', 'ISTAT-Code', 'Code ISTAT'],
            'xborder.field.province' => ['Provincia', 'Province', 'Provinz', 'Province'],
            'xborder.field.returnsDaily' => ['Rientro giornaliero', 'Daily return', 'Tägliche Rückkehr', 'Retour quotidien'],
            'xborder.field.apply80' => ['Applica la quota dell’80%', 'Apply the 80% share', '80-%-Anteil anwenden', 'Appliquer la part de 80 %'],
            'xborder.field.exchangeRate' => ['Cambio CHF/EUR', 'CHF/EUR exchange rate', 'Wechselkurs CHF/EUR', 'Taux de change CHF/EUR'],
            'xborder.field.otherIncomeEur' => ['Altri redditi (EUR)', 'Other income (EUR)', 'Übrige Einkünfte (EUR)', 'Autres revenus (EUR)'],
            'xborder.field.grossIncomeChf' => ['Reddito lordo (CHF)', 'Gross income (CHF)', 'Bruttoeinkommen (CHF)', 'Revenu brut (CHF)'],
            'xborder.field.socialChf' => ['Contributi sociali (CHF)', 'Social contributions (CHF)', 'Sozialbeiträge (CHF)', 'Cotisations sociales (CHF)'],
            'xborder.field.swissTaxPaidChf' => ['Imposta alla fonte pagata (CHF)', 'Withholding tax paid (CHF)', 'Bezahlte Quellensteuer (CHF)', 'Impôt à la source payé (CHF)'],
            'xborder.field.payslip' => ['Cedolino', 'Payslip', 'Lohnabrechnung', 'Fiche de paie'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function art165(): array
    {
        return [
            'xborder.art165.statementTitle' => ['Prospetto annuale Art. 165 TUIR', 'Annual Art. 165 TUIR statement', 'Jahresaufstellung Art. 165 TUIR', 'Relevé annuel art. 165 TUIR'],
            'xborder.art165.calculate' => ['Calcola', 'Calculate', 'Berechnen', 'Calculer'],
            'xborder.art165.save' => ['Salva prospetto', 'Save statement', 'Aufstellung speichern', 'Enregistrer le relevé'],
            'xborder.art165.saved' => ['Prospetto salvato', 'Statement saved', 'Aufstellung gespeichert', 'Relevé enregistré'],
            'xborder.art165.pdf' => ['Scarica PDF', 'Download PDF', 'PDF herunterladen', 'Télécharger le PDF'],
            'xborder.art165.simulatorTitle' => ['Simulatore del credito d’imposta', 'Tax credit simulator', 'Steuergutschrift-Simulator', 'Simulateur du crédit d’impôt'],
            'xborder.art165.simulatorHint' => ['Stima l’IRPEF e il credito per le imposte pagate all’estero senza salvare nulla.', 'Estimates IRPEF and the foreign tax credit without saving anything.', 'Schätzt die IRPEF und die Anrechnung ausländischer Steuern, ohne etwas zu speichern.', 'Estime l’IRPEF et le crédit pour impôts étrangers sans rien enregistrer.'],
            'xborder.art165.simulate' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
            'xborder.art165.income' => ['Reddito transfrontaliero', 'Cross-border income', 'Grenzüberschreitendes Einkommen', 'Revenu transfrontalier'],
            'xborder.art165.grossChf' => ['Lordo (CHF)', 'Gross (CHF)', 'Brutto (CHF)', 'Brut (CHF)'],
            'xborder.art165.grossEur' => ['Lordo (EUR)', 'Gross (EUR)', 'Brutto (EUR)', 'Brut (EUR)'],
            'xborder.art165.socialChf' => ['Contributi sociali deducibili (CHF)', 'Deductible social contributions (CHF)', 'Abzugsfähige Sozialbeiträge (CHF)', 'Cotisations sociales déductibles (CHF)'],
            'xborder.art165.socialEur' => ['Contributi sociali deducibili (EUR)', 'Deductible social contributions (EUR)', 'Abzugsfähige Sozialbeiträge (EUR)', 'Cotisations sociales déductibles (EUR)'],
            'xborder.art165.exchangeRate' => ['Cambio applicato', 'Exchange rate applied', 'Angewandter Wechselkurs', 'Taux de change appliqué'],
            'xborder.art165.rateSource.request' => ['indicato nella richiesta', 'given in the request', 'in der Anfrage angegeben', 'indiqué dans la demande'],
            'xborder.art165.rateSource.parameters' => ['dai parametri legali', 'from the legal parameters', 'aus den gesetzlichen Parametern', 'des paramètres légaux'],
            'xborder.art165.franchigia' => ['Franchigia (EUR)', 'Tax-free allowance (EUR)', 'Freibetrag (EUR)', 'Franchise (EUR)'],
            'xborder.art165.taxableBase' => ['Base imponibile IRPEF (EUR)', 'IRPEF taxable base (EUR)', 'IRPEF-Bemessungsgrundlage (EUR)', 'Base imposable IRPEF (EUR)'],
            'xborder.art165.swissTax' => ['Imposta alla fonte svizzera', 'Swiss withholding tax', 'Schweizer Quellensteuer', 'Impôt à la source suisse'],
            'xborder.art165.theoretical100' => ['Imposta teorica al 100% (CHF)', 'Theoretical tax at 100% (CHF)', 'Theoretische Steuer zu 100 % (CHF)', 'Impôt théorique à 100 % (CHF)'],
            'xborder.art165.share' => ['Quota trattenuta', 'Share withheld', 'Einbehaltener Anteil', 'Part retenue'],
            'xborder.art165.paidChf' => ['Imposta pagata (CHF)', 'Tax paid (CHF)', 'Bezahlte Steuer (CHF)', 'Impôt payé (CHF)'],
            'xborder.art165.paidEur' => ['Imposta pagata (EUR)', 'Tax paid (EUR)', 'Bezahlte Steuer (EUR)', 'Impôt payé (EUR)'],
            'xborder.art165.irpef' => ['Calcolo IRPEF per scaglioni', 'IRPEF by brackets', 'IRPEF nach Stufen', 'IRPEF par tranches'],
            'xborder.art165.bracketFrom' => ['Da (EUR)', 'From (EUR)', 'Von (EUR)', 'De (EUR)'],
            'xborder.art165.bracketTo' => ['A (EUR)', 'To (EUR)', 'Bis (EUR)', 'À (EUR)'],
            'xborder.art165.bracketRate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'xborder.art165.bracketAmount' => ['Imposta (EUR)', 'Tax (EUR)', 'Steuer (EUR)', 'Impôt (EUR)'],
            'xborder.art165.result' => ['Credito e saldo', 'Credit and balance', 'Gutschrift und Saldo', 'Crédit et solde'],
            'xborder.art165.irpefDue' => ['IRPEF lorda (EUR)', 'Gross IRPEF (EUR)', 'Bruttosteuer IRPEF (EUR)', 'IRPEF brute (EUR)'],
            'xborder.art165.irpefAttributable' => ['IRPEF attribuibile al reddito estero (EUR)', 'IRPEF attributable to foreign income (EUR)', 'Auf ausländisches Einkommen entfallende IRPEF (EUR)', 'IRPEF attribuable au revenu étranger (EUR)'],
            'xborder.art165.credit' => ['Credito Art. 165 TUIR (EUR)', 'Art. 165 TUIR credit (EUR)', 'Gutschrift Art. 165 TUIR (EUR)', 'Crédit art. 165 TUIR (EUR)'],
            'xborder.art165.residual' => ['IRPEF residua dovuta in Italia (EUR)', 'Residual IRPEF due in Italy (EUR)', 'In Italien geschuldete Rest-IRPEF (EUR)', 'IRPEF résiduelle due en Italie (EUR)'],
            'xborder.art165.excess' => ['Credito eccedente (EUR)', 'Excess credit (EUR)', 'Überschüssige Gutschrift (EUR)', 'Crédit excédentaire (EUR)'],
            'xborder.art165.frozen' => ['Prospetto salvato e congelato', 'Statement saved and frozen', 'Aufstellung gespeichert und fixiert', 'Relevé enregistré et figé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function documents(): array
    {
        return [
            'xborder.breakdown.title' => ['Cedolino transfrontaliero', 'Cross-border payslip', 'Grenzüberschreitende Lohnabrechnung', 'Fiche de paie transfrontalière'],
            'xborder.breakdown.load' => ['Mostra dettaglio', 'Show breakdown', 'Details anzeigen', 'Afficher le détail'],
            'xborder.breakdown.grossChf' => ['Lordo (CHF)', 'Gross (CHF)', 'Brutto (CHF)', 'Brut (CHF)'],
            'xborder.breakdown.grossEur' => ['Lordo (EUR)', 'Gross (EUR)', 'Brutto (EUR)', 'Brut (EUR)'],
            'xborder.breakdown.avs' => ['AVS/AI/IPG', 'AVS/AI/APG', 'AHV/IV/EO', 'AVS/AI/APG'],
            'xborder.breakdown.alv' => ['AD', 'Unemployment insurance (AD)', 'ALV', 'AC'],
            'xborder.breakdown.nbu' => ['AINF', 'Non-occupational accident insurance (AINF)', 'NBU', 'AANP'],
            'xborder.breakdown.ijm' => ['IJM', 'Daily sickness benefit (IJM)', 'KTG', 'IJM'],
            'xborder.breakdown.bvg' => ['LPP / 2° pilastro', 'LPP / 2nd pillar', 'BVG / 2. Säule', 'LPP / 2e pilier'],
            'xborder.breakdown.socialTotal' => ['Totale trattenute sociali (CHF / EUR)', 'Total social deductions (CHF / EUR)', 'Total Sozialabzüge (CHF / EUR)', 'Total des déductions sociales (CHF / EUR)'],
            'xborder.breakdown.theoreticalTax' => ['Imposta alla fonte teorica al 100% (CHF)', 'Theoretical withholding tax at 100% (CHF)', 'Theoretische Quellensteuer zu 100 % (CHF)', 'Impôt à la source théorique à 100 % (CHF)'],
            'xborder.breakdown.withheldTax' => ['Imposta alla fonte trattenuta (CHF / EUR)', 'Withholding tax withheld (CHF / EUR)', 'Einbehaltene Quellensteuer (CHF / EUR)', 'Impôt à la source retenu (CHF / EUR)'],
            'xborder.breakdown.netChf' => ['Netto (CHF)', 'Net (CHF)', 'Netto (CHF)', 'Net (CHF)'],
            'xborder.breakdown.netEur' => ['Netto (EUR)', 'Net (EUR)', 'Netto (EUR)', 'Net (EUR)'],
            'xborder.docs.preview' => ['Anteprima dati', 'Preview data', 'Daten anzeigen', 'Aperçu des données'],
            'xborder.docs.downloadPdf' => ['Scarica PDF', 'Download PDF', 'PDF herunterladen', 'Télécharger le PDF'],
            'xborder.docs.exportCsv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'xborder.docs.certificateTitle' => ['Certificato di salario', 'Salary certificate', 'Lohnausweis', 'Certificat de salaire'],
            'xborder.docs.employer' => ['Datore di lavoro', 'Employer', 'Arbeitgeber', 'Employeur'],
            'xborder.docs.period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'xborder.docs.box15' => ['Osservazioni (casella 15)', 'Remarks (box 15)', 'Bemerkungen (Ziffer 15)', 'Observations (chiffre 15)'],
            'xborder.docs.attestationTitle' => ['Attestazione dei giorni di presenza e rientro', 'Presence and return attestation', 'Bescheinigung Anwesenheit und Rückkehr', 'Attestation de présence et de retour'],
            'xborder.docs.daysSwitzerland' => ['Giorni in Svizzera', 'Days in Switzerland', 'Tage in der Schweiz', 'Jours en Suisse'],
            'xborder.docs.remoteDaysItaly' => ['Giorni di telelavoro in Italia', 'Remote days in Italy', 'Homeoffice-Tage in Italien', 'Jours de télétravail en Italie'],
            'xborder.docs.businessTravelDays' => ['Giorni di trasferta', 'Business travel days', 'Geschäftsreisetage', 'Jours de déplacement professionnel'],
            'xborder.docs.leaveDays' => ['Giorni di ferie e assenze', 'Leave and holiday days', 'Ferien- und Absenztage', 'Jours de congé et d’absence'],
            'xborder.docs.dailyReturnDays' => ['Giorni con rientro giornaliero', 'Days with daily return', 'Tage mit täglicher Rückkehr', 'Jours avec retour quotidien'],
            'xborder.docs.nightsAway' => ['Notti fuori casa', 'Nights away from home', 'Auswärtige Übernachtungen', 'Nuits hors du domicile'],
            'xborder.docs.dailyReturnOk' => ['Il rientro giornaliero è rispettato.', 'The daily return requirement is met.', 'Die tägliche Rückkehr ist eingehalten.', 'Le retour quotidien est respecté.'],
            'xborder.docs.dailyReturnKo' => ['Il rientro giornaliero non è rispettato.', 'The daily return requirement is not met.', 'Die tägliche Rückkehr ist nicht eingehalten.', 'Le retour quotidien n’est pas respecté.'],
            'xborder.docs.municipalTitle' => ['Ristorno ai comuni di frontiera', 'Compensation to border municipalities', 'Ausgleichszahlung an Grenzgemeinden', 'Compensation aux communes frontalières'],
            'xborder.docs.workers' => ['Lavoratori', 'Workers', 'Arbeitnehmende', 'Travailleurs'],
            'xborder.docs.daysWorkedCh' => ['Giorni lavorati in CH', 'Days worked in CH', 'In der CH gearbeitete Tage', 'Jours travaillés en CH'],
            'xborder.docs.totals' => ['Totale', 'Total', 'Total', 'Total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function codes(): array
    {
        return [
            // Regimes
            'xborder.code.old' => ['Vecchio frontaliere', 'Old frontier worker', 'Alter Grenzgänger', 'Ancien frontalier'],
            'xborder.code.new' => ['Nuovo frontaliere', 'New frontier worker', 'Neuer Grenzgänger', 'Nouveau frontalier'],
            'xborder.code.not_covered' => ['Non frontaliere', 'Not a frontier worker', 'Kein Grenzgänger', 'Non frontalier'],
            // Levels
            'xborder.code.ok' => ['Nella norma', 'Within limits', 'Im Rahmen', 'Dans les limites'],
            'xborder.code.warning' => ['Attenzione', 'Warning', 'Warnung', 'Alerte'],
            'xborder.code.critical' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
            'xborder.code.breach' => ['Soglia superata', 'Breach', 'Schwelle überschritten', 'Seuil dépassé'],
            // Work locations
            'xborder.code.swiss_office' => ['Ufficio in Svizzera', 'Swiss office', 'Büro in der Schweiz', 'Bureau en Suisse'],
            'xborder.code.italy_remote' => ['Telelavoro dall’Italia', 'Remote work from Italy', 'Homeoffice in Italien', 'Télétravail depuis l’Italie'],
            'xborder.code.business_travel_ch' => ['Trasferta in Svizzera', 'Business travel in Switzerland', 'Geschäftsreise in der Schweiz', 'Déplacement professionnel en Suisse'],
            'xborder.code.business_travel_other' => ['Trasferta altrove', 'Business travel elsewhere', 'Geschäftsreise anderswo', 'Déplacement professionnel ailleurs'],
            'xborder.code.leave_holiday' => ['Ferie o assenza', 'Leave or holiday', 'Ferien oder Absenz', 'Congé ou absence'],
            // Eligibility issues
            'xborder.code.permit_not_g' => ['Il permesso non è di tipo G.', 'The permit is not a G permit.', 'Die Bewilligung ist keine G-Bewilligung.', 'Le permis n’est pas un permis G.'],
            'xborder.code.canton_not_border' => ['Il cantone di lavoro non è Ticino, Grigioni o Vallese.', 'The canton of work is not Ticino, Graubünden or Valais.', 'Der Arbeitskanton ist nicht Tessin, Graubünden oder Wallis.', 'Le canton de travail n’est ni le Tessin, ni les Grisons, ni le Valais.'],
            'xborder.code.municipality_outside_zone' => ['Il comune di residenza è oltre i 20 km dal confine.', 'The municipality of residence is beyond 20 km from the border.', 'Die Wohngemeinde liegt mehr als 20 km von der Grenze entfernt.', 'La commune de résidence est à plus de 20 km de la frontière.'],
            'xborder.code.municipality_unverified' => ['Il comune non è stato confrontato con l’elenco ufficiale dei comuni di frontiera.', 'The municipality was not checked against the official list of border municipalities.', 'Die Gemeinde wurde nicht mit der offiziellen Grenzgemeindeliste abgeglichen.', 'La commune n’a pas été comparée à la liste officielle des communes frontalières.'],
            'xborder.code.not_daily_return' => ['Manca il rientro giornaliero al domicilio.', 'The daily return home is missing.', 'Die tägliche Rückkehr nach Hause fehlt.', 'Le retour quotidien au domicile fait défaut.'],
            'xborder.code.nights_away_exceeded' => ['Superato il numero massimo di notti fuori casa.', 'The maximum number of nights away was exceeded.', 'Die maximale Anzahl auswärtiger Übernachtungen wurde überschritten.', 'Le nombre maximal de nuits hors du domicile a été dépassé.'],
            'xborder.code.status_date_missing' => ['Manca la data di inizio validità dello statuto.', 'The start date of the status is missing.', 'Das Startdatum des Status fehlt.', 'La date de début de validité du statut est manquante.'],
            'xborder.code.regime_mismatch' => ['Il regime indicato non corrisponde a quello dedotto dai dati.', 'The stated regime does not match the one derived from the data.', 'Das angegebene Regime stimmt nicht mit dem aus den Daten abgeleiteten überein.', 'Le régime indiqué ne correspond pas à celui déduit des données.'],
            'xborder.code.tariff_mismatch' => ['La tariffa dell’imposta alla fonte non è prevista per questo regime.', 'The withholding tax tariff is not provided for this regime.', 'Der Quellensteuertarif ist für dieses Regime nicht vorgesehen.', 'Le barème de l’impôt à la source n’est pas prévu pour ce régime.'],
            'xborder.code.residence_not_italy' => ['La residenza non è in Italia.', 'The residence is not in Italy.', 'Der Wohnsitz ist nicht in Italien.', 'La résidence n’est pas en Italie.'],
            'xborder.code.continuity_interrupted' => ['L’impiego in Ticino, Grigioni o Vallese è stato interrotto: il regime transitorio decade.', 'Employment in Ticino, Graubünden or Valais was interrupted: the transitional regime lapses.', 'Die Beschäftigung in Tessin, Graubünden oder Wallis wurde unterbrochen: das Übergangsregime entfällt.', 'L’emploi au Tessin, aux Grisons ou en Valais a été interrompu : le régime transitoire prend fin.'],
            'xborder.code.hired_after_transition' => ['Assunto dopo il 17 luglio 2023: si applica il nuovo regime.', 'Hired after 17 July 2023: the new regime applies.', 'Nach dem 17. Juli 2023 eingestellt: das neue Regime gilt.', 'Engagé après le 17 juillet 2023 : le nouveau régime s’applique.'],
            // Warnings
            'xborder.code.telework_over_threshold' => ['La quota di telelavoro supera la soglia del 25%.', 'The telework ratio exceeds the 25% threshold.', 'Der Telearbeitsanteil überschreitet die 25-%-Schwelle.', 'La part de télétravail dépasse le seuil de 25 %.'],
            'xborder.code.telework_near_threshold' => ['La quota di telelavoro si avvicina alla soglia del 25%.', 'The telework ratio is approaching the 25% threshold.', 'Der Telearbeitsanteil nähert sich der 25-%-Schwelle.', 'La part de télétravail approche du seuil de 25 %.'],
            'xborder.code.share_not_applied' => ['La quota svizzera dell’80 % non è stata applicata alla trattenuta del cedolino.', 'The 80 % Swiss share was not applied to the withholding tax of the payslip.', 'Der Schweizer Anteil von 80 % wurde auf die Quellensteuer der Lohnabrechnung nicht angewendet.', 'La part suisse de 80 % n’a pas été appliquée à l’impôt à la source du bulletin de paie.'],
            'xborder.code.exchange_rate_missing' => ['Cambio CHF/EUR mancante: indicarlo o configurare i parametri.', 'CHF/EUR exchange rate missing: enter it or configure the parameters.', 'Wechselkurs CHF/EUR fehlt: angeben oder Parameter konfigurieren.', 'Taux de change CHF/EUR manquant : l’indiquer ou configurer les paramètres.'],
            'xborder.code.regime_not_applicable' => ['Il prospetto Art. 165 TUIR riguarda solo i nuovi frontalieri.', 'The Art. 165 TUIR statement only applies to new frontier workers.', 'Die Aufstellung Art. 165 TUIR gilt nur für neue Grenzgänger.', 'Le relevé art. 165 TUIR ne concerne que les nouveaux frontaliers.'],
            'xborder.code.no_closed_payslips' => ['Nessun cedolino chiuso nell’anno.', 'No closed payslips in the year.', 'Keine abgeschlossenen Lohnabrechnungen im Jahr.', 'Aucune fiche de paie clôturée dans l’année.'],
            // Risks
            'xborder.code.frontier_status_loss' => ['Rischio di perdita dello statuto di frontaliere: tassazione italiana piena dal primo giorno.', 'Risk of losing frontier worker status: full Italian taxation from day one.', 'Risiko des Verlusts des Grenzgängerstatus: volle italienische Besteuerung ab dem ersten Tag.', 'Risque de perte du statut de frontalier : imposition italienne complète dès le premier jour.'],
            'xborder.code.permanent_establishment' => ['Rischio di stabile organizzazione personale per l’azienda.', 'Risk of a personal permanent establishment for the company.', 'Risiko einer personellen Betriebsstätte für das Unternehmen.', 'Risque d’établissement stable personnel pour l’entreprise.'],
            'xborder.code.social_security_coordination' => ['Rischio di coordinamento previdenziale AVS/INPS (Reg. UE 883/2004).', 'Risk in AVS/INPS social security coordination (EU Reg. 883/2004).', 'Risiko bei der Koordination der Sozialversicherung AHV/INPS (VO (EG) 883/2004).', 'Risque de coordination de la sécurité sociale AVS/INPS (règl. UE 883/2004).'],
            // Box 15 annotations
            'xborder.code.frontier_old_regime' => ['Lavoratore frontaliere, vecchio regime: imposizione esclusiva in Svizzera', 'Frontier worker, old regime: taxed exclusively in Switzerland', 'Grenzgänger, altes Regime: ausschliesslich in der Schweiz besteuert', 'Frontalier, ancien régime : imposé exclusivement en Suisse'],
            'xborder.code.frontier_new_regime' => ['Lavoratore frontaliere, nuovo regime: imposizione concorrente', 'Frontier worker, new regime: concurrent taxation', 'Grenzgänger, neues Regime: konkurrierende Besteuerung', 'Frontalier, nouveau régime : imposition concurrente'],
            'xborder.code.teleworking_ratio' => ['Quota di telelavoro in Italia', 'Telework ratio in Italy', 'Telearbeitsanteil in Italien', 'Part de télétravail en Italie'],
            'xborder.code.residence_municipality' => ['Comune di residenza', 'Municipality of residence', 'Wohngemeinde', 'Commune de résidence'],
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
