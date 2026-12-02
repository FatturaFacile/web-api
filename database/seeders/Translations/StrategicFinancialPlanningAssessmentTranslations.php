<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Texts of the covenant and statutory early warning checks of the strategic financial planning module (Mod 228): title, legal
 * basis, calculation note (bank and auditor cell comments of the Excel model) and the remediation guidance of the amber and red
 * traffic lights, plus the labels of the Excel and PDF exports. Merged into StrategicFinancialPlanningFrontendTranslations.
 */
final class StrategicFinancialPlanningAssessmentTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        $out = [];

        foreach (self::assessments() as $code => $texts) {
            foreach ($texts as $part => $tuple) {
                $out["sfp.assess.{$code}.{$part}"] = $tuple;
            }
        }

        return array_merge($out, self::exports());
    }

    /**
     * @return array<string, array<string, array{0: string, 1: string, 2: string, 3: string}>>
     */
    private static function assessments(): array
    {
        return [
            'dscr_6m' => [
                'title' => ['DSCR a 6 mesi', '6 month DSCR', 'DSCR 6 Monate', 'DSCR 6 mois'],
                'legal' => ['Covenant bancario sul servizio del debito dei prossimi 6 mesi.', 'Bank covenant on the debt service of the next 6 months.', 'Bank-Covenant auf den Schuldendienst der nächsten 6 Monate.', 'Covenant bancaire sur le service de la dette des 6 prochains mois.'],
                'note' => ['Flusso di cassa operativo al netto delle imposte (prima del servizio del debito) diviso rate capitale e interessi dei 6 mesi successivi.', 'Operating cash flow net of taxes (before debt service) divided by principal repayments and interest of the next 6 months.', 'Operativer Geldfluss nach Steuern (vor Schuldendienst) geteilt durch Kapitalrückzahlungen und Zinsen der nächsten 6 Monate.', 'Flux de trésorerie d’exploitation après impôts (avant service de la dette) divisé par le capital remboursé et les intérêts des 6 mois suivants.'],
                'remedy_amber' => ['Rinegozia le scadenze con la banca prima che il covenant scenda sotto soglia e rafforza l’incasso dei crediti.', 'Renegotiate maturities with the bank before the covenant falls below the threshold and speed up collections.', 'Fälligkeiten vor einer Unterschreitung mit der Bank neu verhandeln und das Inkasso beschleunigen.', 'Renégociez les échéances avec la banque avant le franchissement du seuil et accélérez les encaissements.'],
                'remedy_red' => ['Chiedi subito un waiver o una moratoria alla banca, sospendi gli investimenti non essenziali e prepara un piano di rientro.', 'Ask the bank for a waiver or a standstill now, suspend non-essential capex and prepare a recovery plan.', 'Umgehend Waiver oder Stillhalteabkommen bei der Bank beantragen, nicht notwendige Investitionen stoppen und einen Sanierungsplan erstellen.', 'Demandez sans délai un waiver ou un moratoire à la banque, suspendez les investissements non essentiels et préparez un plan de redressement.'],
            ],
            'dscr_12m' => [
                'title' => ['DSCR a 12 mesi', '12 month DSCR', 'DSCR 12 Monate', 'DSCR 12 mois'],
                'legal' => ['Covenant bancario sul servizio del debito dei prossimi 12 mesi.', 'Bank covenant on the debt service of the next 12 months.', 'Bank-Covenant auf den Schuldendienst der nächsten 12 Monate.', 'Covenant bancaire sur le service de la dette des 12 prochains mois.'],
                'note' => ['Flusso di cassa operativo al netto delle imposte diviso rate capitale e interessi dei 12 mesi successivi.', 'Operating cash flow net of taxes divided by principal repayments and interest of the next 12 months.', 'Operativer Geldfluss nach Steuern geteilt durch Kapitalrückzahlungen und Zinsen der nächsten 12 Monate.', 'Flux de trésorerie d’exploitation après impôts divisé par le capital remboursé et les intérêts des 12 mois suivants.'],
                'remedy_amber' => ['Valuta l’allungamento della durata dei finanziamenti e un piano di contenimento dei costi.', 'Consider lengthening the loan terms and a cost containment plan.', 'Verlängerung der Kreditlaufzeiten und ein Kostensenkungsprogramm prüfen.', 'Étudiez l’allongement de la durée des financements et un plan de maîtrise des coûts.'],
                'remedy_red' => ['Avvia la ristrutturazione del debito con le banche e valuta un aumento di capitale o finanziamenti soci.', 'Start restructuring the debt with the banks and consider a capital increase or shareholder loans.', 'Schuldenrestrukturierung mit den Banken einleiten und eine Kapitalerhöhung oder Gesellschafterdarlehen prüfen.', 'Engagez la restructuration de la dette avec les banques et envisagez une augmentation de capital ou des prêts d’associés.'],
            ],
            'pfn_ebitda' => [
                'title' => ['PFN / EBITDA', 'PFN / EBITDA', 'PFN / EBITDA', 'PFN / EBITDA'],
                'legal' => ['Covenant di leva finanziaria.', 'Leverage covenant.', 'Verschuldungs-Covenant.', 'Covenant de levier financier.'],
                'note' => ['Posizione finanziaria netta (debiti finanziari + scoperto − cassa) divisa per l’EBITDA annualizzato degli ultimi 12 mesi di piano.', 'Net financial position (financial debt + overdraft − cash) divided by the annualised EBITDA of the last 12 plan months.', 'Nettofinanzposition (Finanzschulden + Kontokorrent − Liquidität) geteilt durch das annualisierte EBITDA der letzten 12 Planmonate.', 'Position financière nette (dettes financières + découvert − trésorerie) divisée par l’EBITDA annualisé des 12 derniers mois du plan.'],
                'remedy_amber' => ['Riduci l’indebitamento con i flussi liberi o rinvia investimenti finanziati a debito.', 'Reduce debt with free cash flow or postpone debt-financed investments.', 'Verschuldung mit freiem Cashflow abbauen oder fremdfinanzierte Investitionen verschieben.', 'Réduisez la dette avec le flux de trésorerie libre ou reportez les investissements financés par la dette.'],
                'remedy_red' => ['Concorda con la banca un reset del covenant e un piano di deleveraging con cessione di attivi non strategici.', 'Agree a covenant reset with the bank and a deleveraging plan including the sale of non-core assets.', 'Mit der Bank einen Covenant-Reset und einen Entschuldungsplan inklusive Verkauf nicht strategischer Aktiven vereinbaren.', 'Convenez avec la banque d’un reset du covenant et d’un plan de désendettement incluant la cession d’actifs non stratégiques.'],
            ],
            'pfn_equity' => [
                'title' => ['PFN / Patrimonio netto', 'PFN / Equity', 'PFN / Eigenkapital', 'PFN / Fonds propres'],
                'legal' => ['Covenant di indebitamento sul patrimonio netto.', 'Gearing covenant on equity.', 'Gearing-Covenant auf das Eigenkapital.', 'Covenant d’endettement sur les fonds propres.'],
                'note' => ['Posizione finanziaria netta divisa per il patrimonio netto di fine mese.', 'Net financial position divided by the month-end equity.', 'Nettofinanzposition geteilt durch das Eigenkapital am Monatsende.', 'Position financière nette divisée par les fonds propres de fin de mois.'],
                'remedy_amber' => ['Trattieni gli utili sospendendo i dividendi e valuta il rafforzamento patrimoniale.', 'Retain profits by suspending dividends and consider strengthening equity.', 'Gewinne durch Aussetzen der Dividenden thesaurieren und eine Stärkung des Eigenkapitals prüfen.', 'Conservez les bénéfices en suspendant les dividendes et envisagez de renforcer les fonds propres.'],
                'remedy_red' => ['Ricapitalizza la società o converti finanziamenti soci in capitale.', 'Recapitalise the company or convert shareholder loans into equity.', 'Gesellschaft rekapitalisieren oder Gesellschafterdarlehen in Eigenkapital umwandeln.', 'Recapitalisez la société ou convertissez les prêts d’associés en capital.'],
            ],
            'min_liquidity' => [
                'title' => ['Liquidità disponibile minima', 'Minimum available liquidity', 'Minimale verfügbare Liquidität', 'Liquidité disponible minimale'],
                'legal' => ['Covenant di liquidità minima.', 'Minimum liquidity covenant.', 'Mindestliquiditäts-Covenant.', 'Covenant de liquidité minimale.'],
                'note' => ['Cassa più fido residuo (fido concesso − scoperto utilizzato) a fine mese.', 'Cash plus undrawn credit (credit limit − drawn overdraft) at month end.', 'Kasse plus freie Kreditlimite (Limite − beanspruchtes Kontokorrent) am Monatsende.', 'Trésorerie plus crédit non utilisé (limite − découvert utilisé) en fin de mois.'],
                'remedy_amber' => ['Costituisci una riserva di cassa e anticipa gli incassi (anticipo fatture, factoring).', 'Build a cash reserve and bring collections forward (invoice advance, factoring).', 'Liquiditätsreserve aufbauen und Zahlungseingänge vorziehen (Rechnungsvorschuss, Factoring).', 'Constituez une réserve de trésorerie et avancez les encaissements (avance sur factures, affacturage).'],
                'remedy_red' => ['Attiva subito nuove linee di credito o finanziamenti soci e rinvia i pagamenti non critici.', 'Activate new credit lines or shareholder funding now and defer non-critical payments.', 'Umgehend neue Kreditlinien oder Gesellschafterfinanzierung aktivieren und unkritische Zahlungen aufschieben.', 'Activez sans délai de nouvelles lignes de crédit ou un financement d’associés et différez les paiements non critiques.'],
            ],
            'it_dscr_6m' => [
                'title' => ['DSCR prospettico a 6 mesi (CCII)', '6 month forward DSCR (CCII)', 'Prospektiver DSCR 6 Monate (CCII)', 'DSCR prospectif à 6 mois (CCII)'],
                'legal' => ['Art. 2086 c.c. e artt. 3 e 13 D.Lgs. 14/2019: il DSCR prospettico a 6 mesi inferiore a 1 segnala l’insostenibilità dei debiti.', 'Art. 2086 c.c. and arts. 3 and 13 D.Lgs. 14/2019: a 6 month forward DSCR below 1 signals unsustainable debts.', 'Art. 2086 c.c. und Art. 3 und 13 D.Lgs. 14/2019: ein prospektiver DSCR unter 1 über 6 Monate zeigt untragbare Schulden an.', 'Art. 2086 c.c. et art. 3 et 13 D.Lgs. 14/2019 : un DSCR prospectif à 6 mois inférieur à 1 signale l’insoutenabilité des dettes.'],
                'note' => ['Flussi di cassa al servizio del debito dei prossimi 6 mesi divisi per il debito da rimborsare nello stesso periodo; soglia 1,0.', 'Cash flows available for debt service in the next 6 months divided by the debt to be repaid in the same period; threshold 1.0.', 'Für den Schuldendienst verfügbare Geldflüsse der nächsten 6 Monate geteilt durch die im gleichen Zeitraum fällige Schuld; Schwelle 1,0.', 'Flux de trésorerie disponibles pour le service de la dette des 6 prochains mois divisés par la dette à rembourser sur la même période ; seuil 1,0.'],
                'remedy_amber' => ['Monitora mensilmente il DSCR e documenta le misure correttive nei verbali degli organi di controllo.', 'Monitor the DSCR monthly and document the corrective measures in the minutes of the supervisory bodies.', 'DSCR monatlich überwachen und die Korrekturmassnahmen in den Protokollen der Kontrollorgane dokumentieren.', 'Suivez le DSCR chaque mois et documentez les mesures correctives dans les procès-verbaux des organes de contrôle.'],
                'remedy_red' => ['Gli amministratori devono attivarsi senza indugio: adotta uno strumento di regolazione della crisi, informa il collegio sindacale e valuta la composizione negoziata (D.Lgs. 14/2019).', 'Directors must act without delay: adopt a crisis resolution tool, inform the board of auditors and consider the negotiated settlement procedure (D.Lgs. 14/2019).', 'Die Geschäftsführung muss unverzüglich handeln: ein Krisenbewältigungsinstrument wählen, das Collegio Sindacale informieren und die verhandelte Lösung prüfen (D.Lgs. 14/2019).', 'Les administrateurs doivent agir sans délai : adopter un outil de gestion de la crise, informer le collège syndical et envisager la composition négociée (D.Lgs. 14/2019).'],
            ],
            'it_dscr_12m' => [
                'title' => ['DSCR prospettico a 12 mesi (CCII)', '12 month forward DSCR (CCII)', 'Prospektiver DSCR 12 Monate (CCII)', 'DSCR prospectif à 12 mois (CCII)'],
                'legal' => ['Art. 2086 c.c. e D.Lgs. 14/2019: verifica della continuità aziendale sui 12 mesi successivi.', 'Art. 2086 c.c. and D.Lgs. 14/2019: going concern check on the following 12 months.', 'Art. 2086 c.c. und D.Lgs. 14/2019: Prüfung der Unternehmensfortführung über die folgenden 12 Monate.', 'Art. 2086 c.c. et D.Lgs. 14/2019 : vérification de la continuité d’exploitation sur les 12 mois suivants.'],
                'note' => ['Flussi di cassa al servizio del debito dei prossimi 12 mesi divisi per il debito in scadenza nello stesso periodo; soglia 1,0.', 'Cash flows available for debt service in the next 12 months divided by the debt due in the same period; threshold 1.0.', 'Für den Schuldendienst verfügbare Geldflüsse der nächsten 12 Monate geteilt durch die im gleichen Zeitraum fällige Schuld; Schwelle 1,0.', 'Flux de trésorerie disponibles pour le service de la dette des 12 prochains mois divisés par la dette échue sur la même période ; seuil 1,0.'],
                'remedy_amber' => ['Aggiorna il piano di continuità aziendale e condividilo con il revisore.', 'Update the going concern plan and share it with the auditor.', 'Fortführungsplan aktualisieren und mit der Revisionsstelle teilen.', 'Mettez à jour le plan de continuité d’exploitation et partagez-le avec le réviseur.'],
                'remedy_red' => ['La continuità aziendale non è dimostrata: rivedi il piano industriale, individua nuove risorse finanziarie e coinvolgi l’organo di controllo.', 'Going concern is not demonstrated: revise the business plan, identify new funding and involve the supervisory body.', 'Die Unternehmensfortführung ist nicht belegt: Businessplan überarbeiten, neue Finanzmittel erschliessen und das Kontrollorgan einbeziehen.', 'La continuité d’exploitation n’est pas démontrée : révisez le plan d’affaires, identifiez de nouveaux financements et impliquez l’organe de contrôle.'],
            ],
            'it_art_2446' => [
                'title' => ['Riduzione del capitale oltre un terzo', 'Capital reduced by more than one third', 'Kapitalverlust von mehr als einem Drittel', 'Capital réduit de plus d’un tiers'],
                'legal' => ['Art. 2446 c.c. (S.p.A.) e art. 2482-bis c.c. (S.r.l.): perdite superiori a un terzo del capitale.', 'Art. 2446 c.c. (S.p.A.) and art. 2482-bis c.c. (S.r.l.): losses above one third of the share capital.', 'Art. 2446 c.c. (S.p.A.) und Art. 2482-bis c.c. (S.r.l.): Verluste von mehr als einem Drittel des Kapitals.', 'Art. 2446 c.c. (S.p.A.) et art. 2482-bis c.c. (S.r.l.) : pertes supérieures à un tiers du capital.'],
                'note' => ['Patrimonio netto di fine mese diviso per il capitale sociale; sotto 2/3 la perdita supera un terzo del capitale.', 'Month-end equity divided by the share capital; below 2/3 the loss exceeds one third of the capital.', 'Eigenkapital am Monatsende geteilt durch das Kapital; unter 2/3 übersteigt der Verlust ein Drittel des Kapitals.', 'Fonds propres de fin de mois divisés par le capital ; sous 2/3 la perte dépasse un tiers du capital.'],
                'remedy_amber' => ['Gli amministratori devono convocare senza indugio l’assemblea per i provvedimenti: riduzione del capitale o ricapitalizzazione.', 'Directors must call the shareholders’ meeting without delay for measures: capital reduction or recapitalisation.', 'Die Verwaltung muss unverzüglich die Versammlung zur Beschlussfassung einberufen: Kapitalherabsetzung oder Rekapitalisierung.', 'Les administrateurs doivent convoquer sans délai l’assemblée pour décider : réduction du capital ou recapitalisation.'],
                'remedy_red' => ['Gli amministratori devono convocare senza indugio l’assemblea per i provvedimenti: riduzione del capitale o ricapitalizzazione.', 'Directors must call the shareholders’ meeting without delay for measures: capital reduction or recapitalisation.', 'Die Verwaltung muss unverzüglich die Versammlung zur Beschlussfassung einberufen: Kapitalherabsetzung oder Rekapitalisierung.', 'Les administrateurs doivent convoquer sans délai l’assemblée pour décider : réduction du capital ou recapitalisation.'],
            ],
            'it_art_2447' => [
                'title' => ['Capitale sotto il minimo legale', 'Capital below the legal minimum', 'Kapital unter dem gesetzlichen Minimum', 'Capital inférieur au minimum légal'],
                'legal' => ['Art. 2447 c.c. (S.p.A.) e art. 2482-ter c.c. (S.r.l.): capitale ridotto sotto il minimo legale, scioglimento se non si ricapitalizza.', 'Art. 2447 c.c. (S.p.A.) and art. 2482-ter c.c. (S.r.l.): capital below the legal minimum, dissolution unless recapitalised.', 'Art. 2447 c.c. (S.p.A.) und Art. 2482-ter c.c. (S.r.l.): Kapital unter dem gesetzlichen Minimum, Auflösung ohne Rekapitalisierung.', 'Art. 2447 c.c. (S.p.A.) et art. 2482-ter c.c. (S.r.l.) : capital inférieur au minimum légal, dissolution sans recapitalisation.'],
                'note' => ['Patrimonio netto di fine mese diviso per il capitale minimo legale; sotto 1 scatta l’obbligo di ricapitalizzare o trasformare.', 'Month-end equity divided by the legal minimum capital; below 1 the duty to recapitalise or convert applies.', 'Eigenkapital am Monatsende geteilt durch das gesetzliche Mindestkapital; unter 1 besteht die Pflicht zur Rekapitalisierung oder Umwandlung.', 'Fonds propres de fin de mois divisés par le capital minimum légal ; sous 1 l’obligation de recapitaliser ou de transformer s’applique.'],
                'remedy_amber' => ['Avvicinamento al capitale minimo: prepara una delibera di ricapitalizzazione.', 'Approaching the minimum capital: prepare a recapitalisation resolution.', 'Annäherung an das Mindestkapital: Beschluss zur Rekapitalisierung vorbereiten.', 'Approche du capital minimum : préparez une décision de recapitalisation.'],
                'remedy_red' => ['Ricapitalizza o trasforma la società senza indugio, altrimenti scatta lo scioglimento (art. 2484 c.c.).', 'Recapitalise or convert the company without delay, otherwise dissolution follows (art. 2484 c.c.).', 'Gesellschaft unverzüglich rekapitalisieren oder umwandeln, andernfalls folgt die Auflösung (Art. 2484 c.c.).', 'Recapitalisez ou transformez la société sans délai, sinon la dissolution s’ensuit (art. 2484 c.c.).'],
            ],
            'it_fiscal_debt' => [
                'title' => ['Debiti fiscali e previdenziali scaduti', 'Overdue tax and social security debt', 'Überfällige Steuer- und Sozialversicherungsschulden', 'Dettes fiscales et sociales échues'],
                'legal' => ['Art. 25-novies D.Lgs. 14/2019: segnalazione obbligatoria dei debiti verso erario e INPS scaduti.', 'Art. 25-novies D.Lgs. 14/2019: mandatory reporting of overdue tax and INPS debts.', 'Art. 25-novies D.Lgs. 14/2019: Meldepflicht für überfällige Schulden gegenüber Fiskus und INPS.', 'Art. 25-novies D.Lgs. 14/2019 : signalement obligatoire des dettes fiscales et INPS échues.'],
                'note' => ['Debiti fiscali e previdenziali scaduti diviso per il totale dei debiti di partenza; oltre il 5% è un indicatore critico.', 'Overdue tax and social security debt divided by the opening total liabilities; above 5% is a critical indicator.', 'Überfällige Steuer- und Sozialschulden geteilt durch die gesamten Anfangsschulden; über 5 % ist ein kritischer Indikator.', 'Dettes fiscales et sociales échues divisées par le total des dettes d’ouverture ; au-delà de 5 % c’est un indicateur critique.'],
                'remedy_amber' => ['Regolarizza o rateizza i debiti scaduti con l’Agenzia delle Entrate e l’INPS.', 'Settle or reschedule the overdue debts with the tax agency and INPS.', 'Überfällige Schulden bei Steuerbehörde und INPS begleichen oder in Raten ordnen.', 'Régularisez ou échelonnez les dettes échues auprès de l’administration fiscale et de l’INPS.'],
                'remedy_red' => ['Il superamento della soglia obbliga gli organi di controllo e i creditori pubblici qualificati a segnalare: regolarizza subito o richiedi la composizione negoziata.', 'Exceeding the threshold obliges the supervisory bodies and qualified public creditors to report: settle now or request the negotiated settlement.', 'Die Überschreitung der Schwelle verpflichtet Kontrollorgane und qualifizierte öffentliche Gläubiger zur Meldung: sofort begleichen oder die verhandelte Lösung beantragen.', 'Le dépassement du seuil oblige les organes de contrôle et les créanciers publics qualifiés à signaler : régularisez immédiatement ou demandez la composition négociée.'],
            ],
            'ch_art_725_liquidity' => [
                'title' => ['Liquidità a 12 mesi (insolvenza imminente)', '12 month liquidity (imminent insolvency)', 'Liquidität über 12 Monate (drohende Zahlungsunfähigkeit)', 'Liquidité à 12 mois (insolvabilité imminente)'],
                'legal' => ['Art. 725 CO: il consiglio di amministrazione deve adottare misure se la società rischia l’insolvenza; il piano di liquidità copre almeno 12 mesi.', 'Art. 725 CO: the board must take measures if the company is at risk of insolvency; the liquidity plan covers at least 12 months.', 'Art. 725 OR: der Verwaltungsrat muss bei drohender Zahlungsunfähigkeit Massnahmen ergreifen; der Liquiditätsplan umfasst mindestens 12 Monate.', 'Art. 725 CO : le conseil d’administration doit prendre des mesures en cas d’insolvabilité imminente ; le plan de liquidité couvre au moins 12 mois.'],
                'note' => ['Liquidità disponibile (cassa + fido residuo) di ciascuno dei prossimi 12 mesi; sotto zero la società non è in grado di pagare, sotto la riserva minima scatta il preallarme.', 'Available liquidity (cash + undrawn credit) of each of the next 12 months; below zero the company cannot pay, below the minimum buffer the early warning applies.', 'Verfügbare Liquidität (Kasse + freie Limite) jedes der nächsten 12 Monate; unter null kann die Gesellschaft nicht zahlen, unter der Mindestreserve gilt die Vorwarnung.', 'Liquidité disponible (caisse + crédit non utilisé) de chacun des 12 prochains mois ; sous zéro la société ne peut pas payer, sous la réserve minimale la préalerte s’applique.'],
                'remedy_amber' => ['Il consiglio di amministrazione deve monitorare la liquidità ogni mese e predisporre misure di finanziamento.', 'The board must monitor liquidity monthly and prepare financing measures.', 'Der Verwaltungsrat muss die Liquidität monatlich überwachen und Finanzierungsmassnahmen vorbereiten.', 'Le conseil d’administration doit suivre la liquidité chaque mois et préparer des mesures de financement.'],
                'remedy_red' => ['Il consiglio di amministrazione deve adottare senza indugio misure per garantire la solvibilità (finanziamenti, risanamento) e, se necessario, chiedere una moratoria concordataria.', 'The board must take measures without delay to secure solvency (financing, restructuring) and, if needed, request a composition stay.', 'Der Verwaltungsrat muss unverzüglich Massnahmen zur Sicherung der Zahlungsfähigkeit ergreifen (Finanzierung, Sanierung) und nötigenfalls einen Nachlassstundung beantragen.', 'Le conseil d’administration doit prendre sans délai des mesures pour garantir la solvabilité (financement, assainissement) et, si nécessaire, demander un sursis concordataire.'],
            ],
            'ch_art_725a' => [
                'title' => ['Perdita di capitale', 'Capital loss', 'Kapitalverlust', 'Perte de capital'],
                'legal' => ['Art. 725a CO: l’attivo meno i debiti non copre più la metà del capitale sociale e delle riserve legali.', 'Art. 725a CO: assets minus liabilities no longer cover half of the share capital and the statutory reserves.', 'Art. 725a OR: Aktiven abzüglich Verbindlichkeiten decken nicht mehr die Hälfte des Aktienkapitals und der gesetzlichen Reserven.', 'Art. 725a CO : l’actif moins les dettes ne couvre plus la moitié du capital et des réserves légales.'],
                'note' => ['Patrimonio netto di fine mese diviso per (capitale sociale + riserve legali); sotto 0,5 si è in perdita di capitale.', 'Month-end equity divided by (share capital + legal reserves); below 0.5 a capital loss exists.', 'Eigenkapital am Monatsende geteilt durch (Aktienkapital + gesetzliche Reserven); unter 0,5 liegt ein Kapitalverlust vor.', 'Fonds propres de fin de mois divisés par (capital + réserves légales) ; sous 0,5 il y a perte de capital.'],
                'remedy_amber' => ['Preallarme: il patrimonio netto si avvicina alla metà del capitale; predisponi misure di risanamento.', 'Early warning: equity is approaching half of the capital; prepare restructuring measures.', 'Vorwarnung: Das Eigenkapital nähert sich der Hälfte des Kapitals; Sanierungsmassnahmen vorbereiten.', 'Préalerte : les fonds propres approchent la moitié du capital ; préparez des mesures d’assainissement.'],
                'remedy_red' => ['Il consiglio di amministrazione deve adottare misure di risanamento e convocare l’assemblea generale entro 4 mesi (Art. 725a CO).', 'The board must adopt restructuring measures and call the general meeting within 4 months (Art. 725a CO).', 'Der Verwaltungsrat muss Sanierungsmassnahmen ergreifen und die Generalversammlung innert 4 Monaten einberufen (Art. 725a OR).', 'Le conseil d’administration doit adopter des mesures d’assainissement et convoquer l’assemblée générale dans les 4 mois (art. 725a CO).'],
            ],
            'ch_art_725b' => [
                'title' => ['Sovraindebitamento', 'Over-indebtedness', 'Überschuldung', 'Surendettement'],
                'legal' => ['Art. 725b CO: l’attivo non copre più i debiti; senza risanamento il giudice dichiara il fallimento.', 'Art. 725b CO: assets no longer cover liabilities; without restructuring the court declares bankruptcy.', 'Art. 725b OR: die Aktiven decken die Verbindlichkeiten nicht mehr; ohne Sanierung eröffnet das Gericht den Konkurs.', 'Art. 725b CO : l’actif ne couvre plus les dettes ; sans assainissement le juge prononce la faillite.'],
                'note' => ['Patrimonio netto di fine mese diviso per il totale attivo; negativo = attivo inferiore ai debiti.', 'Month-end equity divided by total assets; negative = assets below liabilities.', 'Eigenkapital am Monatsende geteilt durch die Bilanzsumme; negativ = Aktiven unter den Verbindlichkeiten.', 'Fonds propres de fin de mois divisés par le total de l’actif ; négatif = actif inférieur aux dettes.'],
                'remedy_amber' => ['Preallarme: il patrimonio netto è inferiore al 10% dell’attivo; rafforza il capitale proprio.', 'Early warning: equity is below 10% of total assets; strengthen equity.', 'Vorwarnung: Das Eigenkapital liegt unter 10 % der Bilanzsumme; Eigenkapital stärken.', 'Préalerte : les fonds propres sont inférieurs à 10 % du total de l’actif ; renforcez les fonds propres.'],
                'remedy_red' => ['Il consiglio di amministrazione deve far allestire un bilancio intermedio a valori di liquidazione e, in caso di sovraindebitamento, avvisare il giudice salvo postergazione dei crediti o risanamento (Art. 725b CO).', 'The board must have an interim balance sheet at liquidation values prepared and, in case of over-indebtedness, notify the court unless claims are subordinated or the company is restructured (Art. 725b CO).', 'Der Verwaltungsrat muss eine Zwischenbilanz zu Veräusserungswerten erstellen lassen und bei Überschuldung das Gericht benachrichtigen, ausser bei Rangrücktritt oder Sanierung (Art. 725b OR).', 'Le conseil d’administration doit faire établir un bilan intermédiaire aux valeurs de liquidation et, en cas de surendettement, aviser le juge sauf postposition des créances ou assainissement (art. 725b CO).'],
            ],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function exports(): array
    {
        $texts = [
            'title' => ['Modello finanziario pluriennale', 'Multi-year financial model', 'Mehrjähriges Finanzmodell', 'Modèle financier pluriannuel'],
            'board_pack' => ['Board Pack — pianificazione finanziaria', 'Board Pack — financial planning', 'Board Pack — Finanzplanung', 'Board Pack — planification financière'],
            'generated_on' => ['Generato il', 'Generated on', 'Erstellt am', 'Généré le'],
            'plan' => ['Piano', 'Plan', 'Plan', 'Plan'],
            'scenario' => ['Scenario', 'Scenario', 'Szenario', 'Scénario'],
            'jurisdiction' => ['Regime', 'Regime', 'Rechtsordnung', 'Référentiel'],
            'currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'horizon' => ['Orizzonte (mesi)', 'Horizon (months)', 'Horizont (Monate)', 'Horizon (mois)'],
            'sheet.summary' => ['Sintesi e covenant', 'Summary and covenants', 'Zusammenfassung und Covenants', 'Synthèse et covenants'],
            'sheet.assumptions' => ['Ipotesi e driver', 'Assumptions and drivers', 'Annahmen und Treiber', 'Hypothèses et drivers'],
            'sheet.income' => ['Conto economico', 'Income statement', 'Erfolgsrechnung', 'Compte de résultat'],
            'sheet.balance' => ['Stato patrimoniale', 'Balance sheet', 'Bilanz', 'Bilan'],
            'sheet.cashflow' => ['Rendiconto finanziario', 'Cash flow statement', 'Geldflussrechnung', 'Tableau de flux'],
            'sheet.debt' => ['Debito, capex e DSCR', 'Debt, capex and DSCR', 'Schulden, Capex und DSCR', 'Dette, capex et DSCR'],
            'scenario_comparison' => ['Confronto tra scenari', 'Scenario comparison', 'Szenarienvergleich', 'Comparaison des scénarios'],
            'annual_summary' => ['Sintesi annuale dei tre prospetti', 'Annual summary of the three statements', 'Jahresübersicht der drei Abschlüsse', 'Synthèse annuelle des trois états'],
            'covenant_matrix' => ['Matrice dei semafori covenant', 'Covenant traffic light matrix', 'Covenant-Ampelmatrix', 'Matrice des feux de signalisation des covenants'],
            'check' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'status' => ['Stato', 'Status', 'Status', 'Statut'],
            'threshold' => ['Soglia', 'Threshold', 'Schwellenwert', 'Seuil'],
            'worst_value' => ['Valore peggiore', 'Worst value', 'Schlechtester Wert', 'Pire valeur'],
            'first_breach' => ['Primo mese di violazione', 'First breach month', 'Erster Verletzungsmonat', 'Premier mois de violation'],
            'total' => ['Totale', 'Total', 'Total', 'Total'],
            'dscr_6m_row' => ['DSCR a 6 mesi (flusso operativo / servizio del debito)', '6 month DSCR (operating cash flow / debt service)', 'DSCR 6 Monate (operativer Geldfluss / Schuldendienst)', 'DSCR 6 mois (flux d’exploitation / service de la dette)'],
            'dscr_12m_row' => ['DSCR a 12 mesi (flusso operativo / servizio del debito)', '12 month DSCR (operating cash flow / debt service)', 'DSCR 12 Monate (operativer Geldfluss / Schuldendienst)', 'DSCR 12 mois (flux d’exploitation / service de la dette)'],
            'note.balance_check' => ['Controllo di quadratura: totale attivo meno totale passivo e patrimonio netto; deve essere 0,00 in ogni mese.', 'Balance check: total assets less total liabilities and equity; it must be 0.00 in every month.', 'Bilanzkontrolle: Total Aktiven minus Total Passiven; muss in jedem Monat 0,00 sein.', 'Contrôle d’équilibre : total de l’actif moins total du passif et des fonds propres ; il doit être 0,00 chaque mois.'],
            'note.ebitda' => ['EBITDA = ricavi − costo del venduto − costi del personale − altri costi operativi.', 'EBITDA = revenue − cost of goods sold − personnel costs − other operating expenses.', 'EBITDA = Umsatz − Warenaufwand − Personalaufwand − übriger Betriebsaufwand.', 'EBITDA = chiffre d’affaires − coût des marchandises vendues − charges de personnel − autres charges d’exploitation.'],
            'note.ocf' => ['Il flusso operativo parte dall’utile, riaggiunge ammortamenti, accantonamenti e oneri finanziari netti e rettifica le variazioni di circolante, IVA e debiti tributari.', 'Operating cash flow starts from net income, adds back depreciation, provisions and net interest and adjusts for changes in working capital, VAT and tax payables.', 'Der operative Geldfluss geht vom Ergebnis aus, addiert Abschreibungen, Rückstellungen und Nettozinsen und berücksichtigt Veränderungen von Umlaufvermögen, MWST und Steuerschulden.', 'Le flux d’exploitation part du résultat, réintègre amortissements, provisions et charges financières nettes et corrige les variations du fonds de roulement, de la TVA et des dettes fiscales.'],
            'note.closing_cash' => ['Liquidità netta = cassa meno scoperto; il costo dello scoperto dipende dal saldo medio ed è risolto con un’iterazione a punto fisso (tolleranza 0,01).', 'Net cash = cash less overdraft; overdraft interest depends on the average balance and is solved by a fixed point iteration (tolerance 0.01).', 'Nettoliquidität = Kasse minus Kontokorrent; die Kontokorrentzinsen hängen vom Durchschnittssaldo ab und werden per Fixpunktiteration gelöst (Toleranz 0,01).', 'Trésorerie nette = caisse moins découvert ; les intérêts du découvert dépendent du solde moyen et sont résolus par itération à point fixe (tolérance 0,01).'],
            'note.debt_service' => ['Servizio del debito = quota capitale + interessi (finanziamenti e scoperto) del mese.', 'Debt service = principal repayments + interest (facilities and overdraft) of the month.', 'Schuldendienst = Kapitalrückzahlungen + Zinsen (Kredite und Kontokorrent) des Monats.', 'Service de la dette = capital remboursé + intérêts (financements et découvert) du mois.'],
        ];

        $out = [];

        foreach ($texts as $key => $tuple) {
            $out["sfp.export.{$key}"] = $tuple;
        }

        return $out;
    }
}
