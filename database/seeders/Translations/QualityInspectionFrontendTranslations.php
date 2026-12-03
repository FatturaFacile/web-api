<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Navigation, page titles, enumeration labels, API error codes and the EN 10204 certificate texts of the quality inspection module (Mod 066,
 * Issue #200): control plans, inspections, SPC, NCR, 8D / CAPA and cost of poor quality. The screens' own labels live in
 * QualityInspectionUiFrontendTranslations (no key overlap).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (AQL, SPC, NCR, 8D, CAPA, COPQ, EN 10204, ISO) stay untranslated.
 */
final class QualityInspectionFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::enumerations(),
            self::disciplines(),
            self::errors(),
            self::certificate(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.QI_CONTROL_PLANS' => ['Piani di controllo', 'Control plans', 'Prüfpläne', 'Plans de contrôle'],
            'NAV.QI_INSPECTIONS' => ['Collaudi e misurazioni', 'Inspections and measurements', 'Prüfungen und Messungen', 'Contrôles et mesures'],
            'NAV.QI_SPC_CHARTS' => ['Carte di controllo SPC', 'SPC control charts', 'SPC-Regelkarten', 'Cartes de contrôle SPC'],
            'NAV.QI_NCR_BOARD' => ['Non conformità (NCR)', 'Non-conformances (NCR)', 'Abweichungen (NCR)', 'Non-conformités (NCR)'],
            'NAV.QI_EIGHT_D' => ['8D / CAPA', '8D / CAPA', '8D / CAPA', '8D / CAPA'],
            'NAV.QI_COPQ' => ['Costo della non qualità (COPQ)', 'Cost of poor quality (COPQ)', 'Qualitätskosten (COPQ)', 'Coût de la non-qualité (COPQ)'],
            'PAGE_TITLE.QI_CONTROL_PLANS' => ['Piani di controllo qualità: fasi, campionamento e parametri', 'Quality control plans: stages, sampling and parameters', 'Qualitäts-Prüfpläne: Stufen, Stichproben und Parameter', 'Plans de contrôle qualité : étapes, échantillonnage et paramètres'],
            'PAGE_TITLE.QI_INSPECTIONS' => ['Collaudi: coda, misurazioni e certificati EN 10204', 'Inspections: queue, measurements and EN 10204 certificates', 'Prüfungen: Warteschlange, Messungen und EN-10204-Zeugnisse', 'Contrôles : file, mesures et certificats EN 10204'],
            'PAGE_TITLE.QI_SPC_CHARTS' => ['Controllo statistico di processo: carte X-barra / R, Cp e Cpk', 'Statistical process control: X-bar / R charts, Cp and Cpk', 'Statistische Prozesskontrolle: X-quer/R-Karten, Cp und Cpk', 'Maîtrise statistique des procédés : cartes X-barre / R, Cp et Cpk'],
            'PAGE_TITLE.QI_NCR_BOARD' => ['Rapporti di non conformità: quarantena, disposizione e costi', 'Non-conformance reports: quarantine, disposition and costs', 'Abweichungsberichte: Quarantäne, Verfügung und Kosten', 'Rapports de non-conformité : quarantaine, décision et coûts'],
            'PAGE_TITLE.QI_EIGHT_D' => ['Investigazioni 8D / CAPA: da D1 a D8', '8D / CAPA investigations: D1 to D8', '8D- / CAPA-Untersuchungen: D1 bis D8', 'Enquêtes 8D / CAPA : de D1 à D8'],
            'PAGE_TITLE.QI_COPQ' => ['Costo della non qualità: indicatori e analisi', 'Cost of poor quality: indicators and analysis', 'Qualitätskosten: Kennzahlen und Analyse', 'Coût de la non-qualité : indicateurs et analyse'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'QI.V.inbound_goods_receipt' => ['Ricevimento merci', 'Goods receipt', 'Wareneingang', 'Réception des marchandises'],
            'QI.V.in_process_routing_operation' => ['In processo (operazione di ciclo)', 'In process (routing operation)', 'In Bearbeitung (Arbeitsgang)', 'En cours (opération de gamme)'],
            'QI.V.final_production_output' => ['Produzione finale', 'Final production output', 'Fertigungsendprüfung', 'Production finale'],
            'QI.V.pre_shipment' => ['Pre-spedizione', 'Pre-shipment', 'Vor dem Versand', 'Avant expédition'],
            'QI.V.every_unit' => ['100 % delle unità', '100 % of the units', '100 % der Einheiten', '100 % des unités'],
            'QI.V.periodic_every_n' => ['Periodico: una unità ogni N', 'Periodic: one unit every N', 'Periodisch: jede N-te Einheit', 'Périodique : une unité sur N'],
            'QI.V.iso2859_aql' => ['ISO 2859-1 (livello AQL)', 'ISO 2859-1 (AQL level)', 'ISO 2859-1 (AQL-Stufe)', 'ISO 2859-1 (niveau AQL)'],
            'QI.V.pass_fail_visual' => ['Controllo visivo conforme / non conforme', 'Visual pass / fail', 'Sichtprüfung i. O. / n. i. O.', 'Contrôle visuel conforme / non conforme'],
            'QI.V.quantitative_measurement' => ['Misura quantitativa', 'Quantitative measurement', 'Quantitative Messung', 'Mesure quantitative'],
            'QI.V.photo_evidence' => ['Prova fotografica', 'Photo evidence', 'Fotonachweis', 'Preuve photographique'],
            'QI.V.document_upload' => ['Caricamento documento', 'Document upload', 'Dokument hochladen', 'Dépôt de document'],
            'QI.V.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'QI.V.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'QI.V.completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'QI.V.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'QI.V.pass' => ['Conforme', 'Pass', 'Bestanden', 'Conforme'],
            'QI.V.conditional_pass' => ['Conforme con deroga', 'Conditional pass (concession)', 'Bedingt bestanden (Sonderfreigabe)', 'Conforme avec dérogation'],
            'QI.V.fail' => ['Non conforme', 'Fail', 'Nicht bestanden', 'Non conforme'],
            'QI.V.supplier_defect' => ['Difetto del fornitore', 'Supplier defect', 'Lieferantenfehler', 'Défaut fournisseur'],
            'QI.V.internal_production' => ['Produzione interna', 'Internal production', 'Interne Fertigung', 'Production interne'],
            'QI.V.customer_complaint' => ['Reclamo cliente / reso (RMA)', 'Customer complaint / RMA', 'Kundenreklamation / RMA', 'Réclamation client / RMA'],
            'QI.V.minor' => ['Minore', 'Minor', 'Gering', 'Mineure'],
            'QI.V.major' => ['Maggiore', 'Major', 'Wesentlich', 'Majeure'],
            'QI.V.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'QI.V.use_as_is' => ['Utilizzo in deroga', 'Use as is (concession)', 'Verwendung wie besehen (Sonderfreigabe)', 'Utilisation en l’état (dérogation)'],
            'QI.V.rework' => ['Rilavorazione', 'Rework', 'Nacharbeit', 'Retouche'],
            'QI.V.scrap' => ['Rottamazione', 'Scrap', 'Verschrottung', 'Rebut'],
            'QI.V.return_to_vendor' => ['Reso al fornitore', 'Return to vendor', 'Rückgabe an den Lieferanten', 'Retour au fournisseur'],
            'QI.V.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'QI.V.dispositioned' => ['Disposizione eseguita', 'Dispositioned', 'Verfügung ausgeführt', 'Décision exécutée'],
            'QI.V.closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clôturé'],
            'QI.V.containment' => ['Contenimento (D3)', 'Containment (D3)', 'Sofortmassnahme (D3)', 'Confinement (D3)'],
            'QI.V.corrective' => ['Correttiva (D5)', 'Corrective (D5)', 'Korrekturmassnahme (D5)', 'Corrective (D5)'],
            'QI.V.preventive' => ['Preventiva (D7)', 'Preventive (D7)', 'Vorbeugemassnahme (D7)', 'Préventive (D7)'],
            'QI.V.man' => ['Uomo', 'Man', 'Mensch', 'Main-d’œuvre'],
            'QI.V.machine' => ['Macchina', 'Machine', 'Maschine', 'Machine'],
            'QI.V.material' => ['Materiale', 'Material', 'Material', 'Matière'],
            'QI.V.method' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'QI.V.measurement' => ['Misura', 'Measurement', 'Messung', 'Mesure'],
            'QI.V.mother_nature' => ['Ambiente', 'Mother nature (environment)', 'Mitwelt (Umgebung)', 'Milieu'],
            'QI.V.effective' => ['Efficace', 'Effective', 'Wirksam', 'Efficace'],
            'QI.V.not_effective' => ['Non efficace', 'Not effective', 'Nicht wirksam', 'Non efficace'],
            'QI.CERT_TYPE.21' => ['EN 10204 2.1 – dichiarazione di conformità', 'EN 10204 2.1 – declaration of compliance with the order', 'EN 10204 2.1 – Werksbescheinigung', 'EN 10204 2.1 – déclaration de conformité à la commande'],
            'QI.CERT_TYPE.31' => ['EN 10204 3.1 – certificato di collaudo', 'EN 10204 3.1 – inspection certificate', 'EN 10204 3.1 – Abnahmeprüfzeugnis (Werkszeugnis)', 'EN 10204 3.1 – certificat de réception'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function disciplines(): array
    {
        return [
            'QI.DISCIPLINE.d1' => ['D1 Team', 'D1 Team', 'D1 Team', 'D1 Équipe'],
            'QI.DISCIPLINE.d2' => ['D2 Descrizione del problema', 'D2 Problem description', 'D2 Problembeschreibung', 'D2 Description du problème'],
            'QI.DISCIPLINE.d3' => ['D3 Contenimento', 'D3 Containment', 'D3 Sofortmassnahmen', 'D3 Confinement'],
            'QI.DISCIPLINE.d4' => ['D4 Causa radice', 'D4 Root cause', 'D4 Ursachenanalyse', 'D4 Cause racine'],
            'QI.DISCIPLINE.d5' => ['D5 Azioni correttive', 'D5 Corrective actions', 'D5 Korrekturmassnahmen', 'D5 Actions correctives'],
            'QI.DISCIPLINE.d6' => ['D6 Implementazione e validazione', 'D6 Implementation and validation', 'D6 Umsetzung und Validierung', 'D6 Mise en œuvre et validation'],
            'QI.DISCIPLINE.d7' => ['D7 Azioni preventive', 'D7 Preventive actions', 'D7 Vorbeugemassnahmen', 'D7 Actions préventives'],
            'QI.DISCIPLINE.d8' => ['D8 Verifica di efficacia', 'D8 Effectiveness verification', 'D8 Wirksamkeitsprüfung', 'D8 Vérification de l’efficacité'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'QI.ERR.aql_invalid' => ['L’AQL non appartiene alla serie della norma.', 'The AQL is not in the standard series.', 'Der AQL gehört nicht zur Normreihe.', 'L’AQL ne fait pas partie de la série de la norme.'],
            'QI.ERR.certificate_type_invalid' => ['Tipo di certificato non valido: usare 2.1 o 3.1.', 'Invalid certificate type: use 2.1 or 3.1.', 'Ungültiger Zeugnistyp: 2.1 oder 3.1 verwenden.', 'Type de certificat invalide : utiliser 2.1 ou 3.1.'],
            'QI.ERR.concession_notes_required' => ['La deroga richiede una motivazione.', 'A concession needs a reason.', 'Eine Sonderfreigabe braucht eine Begründung.', 'Une dérogation exige un motif.'],
            'QI.ERR.critical_ncr_requires_closed_8d' => ['Una NCR critica si chiude solo con un’investigazione 8D chiusa.', 'A critical NCR can only be closed with a closed 8D investigation.', 'Eine kritische NCR lässt sich nur mit einer abgeschlossenen 8D-Untersuchung schliessen.', 'Une NCR critique ne se clôture qu’avec une enquête 8D clôturée.'],
            'QI.ERR.discipline_incomplete' => ['La disciplina corrente non è completa: compilare i contenuti richiesti prima di avanzare.', 'The current discipline is incomplete: fill in the required content before moving on.', 'Die aktuelle Disziplin ist unvollständig: erforderliche Inhalte vor dem Weitergehen erfassen.', 'La discipline en cours est incomplète : renseigner le contenu requis avant de poursuivre.'],
            'QI.ERR.disposition_required' => ['Scegliere una disposizione.', 'Choose a disposition.', 'Eine Verfügung wählen.', 'Choisir une décision.'],
            'QI.ERR.eight_d_closed' => ['L’investigazione 8D è chiusa.', 'The 8D investigation is closed.', 'Die 8D-Untersuchung ist abgeschlossen.', 'L’enquête 8D est clôturée.'],
            'QI.ERR.evidence_file_required' => ['Caricare la foto o il documento richiesto.', 'Upload the required photo or document.', 'Das geforderte Foto oder Dokument hochladen.', 'Téléverser la photo ou le document requis.'],
            'QI.ERR.inspection_closed' => ['Il collaudo è già concluso o annullato.', 'The inspection is already completed or cancelled.', 'Die Prüfung ist bereits abgeschlossen oder storniert.', 'Le contrôle est déjà terminé ou annulé.'],
            'QI.ERR.inspection_not_released' => ['Il certificato richiede un collaudo concluso e conforme (anche con deroga).', 'A certificate needs a completed inspection that passed (also by concession).', 'Ein Zeugnis setzt eine abgeschlossene, bestandene Prüfung voraus (auch mit Sonderfreigabe).', 'Le certificat exige un contrôle terminé et conforme (aussi par dérogation).'],
            'QI.ERR.measured_value_required' => ['Inserire il valore misurato.', 'Enter the measured value.', 'Den Messwert eingeben.', 'Saisir la valeur mesurée.'],
            'QI.ERR.measurements_incomplete' => ['Mancano le misure di alcuni parametri.', 'Some parameters have no measurement yet.', 'Für einige Parameter fehlen Messungen.', 'Certains paramètres n’ont pas encore de mesure.'],
            'QI.ERR.ncr_already_dispositioned' => ['La NCR ha già una disposizione.', 'The NCR already has a disposition.', 'Die NCR hat bereits eine Verfügung.', 'La NCR a déjà une décision.'],
            'QI.ERR.ncr_closed' => ['La NCR è chiusa e non si modifica.', 'The NCR is closed and cannot be changed.', 'Die NCR ist geschlossen und nicht mehr änderbar.', 'La NCR est clôturée et non modifiable.'],
            'QI.ERR.ncr_not_dispositioned' => ['Eseguire prima la disposizione della NCR.', 'Execute the disposition of the NCR first.', 'Zuerst die Verfügung der NCR ausführen.', 'Exécuter d’abord la décision de la NCR.'],
            'QI.ERR.ncr_not_found' => ['NCR non trovata.', 'NCR not found.', 'NCR nicht gefunden.', 'NCR introuvable.'],
            'QI.ERR.ncr_required' => ['Collegare almeno una NCR.', 'Link at least one NCR.', 'Mindestens eine NCR verknüpfen.', 'Lier au moins une NCR.'],
            'QI.ERR.not_in_d8' => ['La verifica di efficacia è possibile solo in D8.', 'The effectiveness verification is only possible in D8.', 'Die Wirksamkeitsprüfung ist nur in D8 möglich.', 'La vérification de l’efficacité n’est possible qu’en D8.'],
            'QI.ERR.only_failed_can_be_conceded' => ['Solo un collaudo non conforme può essere accettato in deroga.', 'Only a failed inspection can be conceded.', 'Nur eine nicht bestandene Prüfung kann sonderfreigegeben werden.', 'Seul un contrôle non conforme peut faire l’objet d’une dérogation.'],
            'QI.ERR.operation_unknown' => ['Operazione 8D non riconosciuta.', 'Unknown 8D operation.', 'Unbekannte 8D-Operation.', 'Opération 8D inconnue.'],
            'QI.ERR.parameter_not_in_plan' => ['Il parametro non appartiene al piano del collaudo.', 'The parameter does not belong to the plan of the inspection.', 'Der Parameter gehört nicht zum Plan der Prüfung.', 'Le paramètre n’appartient pas au plan du contrôle.'],
            'QI.ERR.parameter_not_quantitative' => ['Il parametro non è quantitativo.', 'The parameter is not quantitative.', 'Der Parameter ist nicht quantitativ.', 'Le paramètre n’est pas quantitatif.'],
            'QI.ERR.parameter_takes_no_file' => ['Il parametro non accetta file.', 'The parameter does not take a file.', 'Der Parameter nimmt keine Datei an.', 'Le paramètre n’accepte pas de fichier.'],
            'QI.ERR.pass_fail_required' => ['Indicare conforme o non conforme.', 'Indicate pass or fail.', 'Bestanden oder nicht bestanden angeben.', 'Indiquer conforme ou non conforme.'],
            'QI.ERR.plan_code_taken' => ['Esiste già un piano con questo codice.', 'A plan with this code already exists.', 'Ein Plan mit diesem Code existiert bereits.', 'Un plan avec ce code existe déjà.'],
            'QI.ERR.plan_in_use' => ['Il piano è già stato usato in collaudi: creare una nuova versione.', 'The plan was already used in inspections: create a new version.', 'Der Plan wurde bereits in Prüfungen verwendet: neue Version erstellen.', 'Le plan a déjà servi à des contrôles : créer une nouvelle version.'],
            'QI.ERR.plan_inactive' => ['Il piano non è attivo.', 'The plan is not active.', 'Der Plan ist nicht aktiv.', 'Le plan n’est pas actif.'],
            'QI.ERR.plan_parameters_locked' => ['I parametri non si modificano dopo l’uso: creare una nuova versione.', 'The parameters cannot change after use: create a new version.', 'Die Parameter sind nach der Verwendung gesperrt: neue Version erstellen.', 'Les paramètres ne changent plus après usage : créer une nouvelle version.'],
            'QI.ERR.plan_scope_required' => ['Indicare un prodotto o una categoria di prodotto.', 'Provide a product or a product category.', 'Ein Produkt oder eine Produktkategorie angeben.', 'Indiquer un produit ou une catégorie de produits.'],
            'QI.ERR.rework_item_not_manufactured' => ['Il prodotto non è un articolo di produzione: impossibile creare l’ordine di rilavorazione.', 'The product is not a manufactured item: no rework order can be created.', 'Das Produkt ist kein Fertigungsartikel: es kann kein Nacharbeitsauftrag erstellt werden.', 'Le produit n’est pas un article fabriqué : impossible de créer un ordre de retouche.'],
            'QI.ERR.rework_product_missing' => ['La NCR non ha un prodotto: impossibile creare l’ordine di rilavorazione.', 'The NCR has no product: no rework order can be created.', 'Die NCR hat kein Produkt: es kann kein Nacharbeitsauftrag erstellt werden.', 'La NCR n’a pas de produit : impossible de créer un ordre de retouche.'],
            'QI.ERR.sample_index_out_of_range' => ['L’indice del campione supera la dimensione del campione.', 'The sample index exceeds the sample size.', 'Der Stichprobenindex übersteigt den Stichprobenumfang.', 'L’indice d’échantillon dépasse la taille de l’échantillon.'],
            'QI.ERR.sampling_every_n_required' => ['Indicare N per il campionamento periodico.', 'Provide N for the periodic sampling.', 'N für die periodische Stichprobe angeben.', 'Indiquer N pour l’échantillonnage périodique.'],
            'QI.ERR.scrap_stock_unresolved' => ['Lotto o ubicazione non determinabili: impossibile registrare la rottamazione a magazzino.', 'Lot or location cannot be determined: the scrap write-off cannot be posted.', 'Charge oder Lagerort nicht bestimmbar: die Verschrottungsbuchung ist nicht möglich.', 'Lot ou emplacement indéterminable : la mise au rebut ne peut pas être comptabilisée.'],
            'QI.ERR.shipment_blocked_by_inspection' => ['La spedizione è bloccata da un collaudo pre-spedizione aperto o non conforme.', 'The shipment is blocked by an open or failed pre-shipment inspection.', 'Der Versand ist durch eine offene oder nicht bestandene Vorversandprüfung blockiert.', 'L’expédition est bloquée par un contrôle avant expédition ouvert ou non conforme.'],
            'QI.ERR.supplier_return_source_missing' => ['Il collaudo non deriva da un ricevimento merci: impossibile generare il reso al fornitore.', 'The inspection does not come from a goods receipt: no supplier return can be generated.', 'Die Prüfung stammt nicht aus einem Wareneingang: es kann keine Lieferantenretoure erzeugt werden.', 'Le contrôle ne provient pas d’une réception : impossible de générer le retour fournisseur.'],
            'QI.ERR.tolerance_limits_inverted' => ['Il limite inferiore supera il limite superiore.', 'The lower limit is above the upper limit.', 'Die Untergrenze liegt über der Obergrenze.', 'La limite inférieure dépasse la limite supérieure.'],
            'QI.ERR.use_verify_for_d8' => ['D8 si chiude con la verifica di efficacia.', 'D8 is closed with the effectiveness verification.', 'D8 wird mit der Wirksamkeitsprüfung abgeschlossen.', 'D8 se clôture par la vérification de l’efficacité.'],
            'QI.ERR.verification_outcome_required' => ['Indicare l’esito della verifica.', 'Provide the outcome of the verification.', 'Das Ergebnis der Prüfung angeben.', 'Indiquer le résultat de la vérification.'],
        ];
    }

    /**
     * Texts of the EN 10204 certificate PDF (rendered by the API in the language asked).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function certificate(): array
    {
        return [
            'QI.PDF.TITLE_21' => ['Dichiarazione di conformità', 'Declaration of compliance with the order', 'Werksbescheinigung', 'Déclaration de conformité à la commande'],
            'QI.PDF.TITLE_31' => ['Certificato di collaudo', 'Inspection certificate', 'Abnahmeprüfzeugnis (Werkszeugnis)', 'Certificat de réception'],
            'QI.PDF.NUMBER' => ['N.', 'No.', 'Nr.', 'N°'],
            'QI.PDF.DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'QI.PDF.COMPANY' => ['Produttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'QI.PDF.INSPECTION' => ['Collaudo', 'Inspection', 'Prüfung', 'Contrôle'],
            'QI.PDF.PRODUCT' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'QI.PDF.LOT' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'QI.PDF.QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'QI.PDF.SOURCE' => ['Documento di origine', 'Source document', 'Ursprungsdokument', 'Document d’origine'],
            'QI.PDF.STATEMENT' => ['Dichiarazione', 'Statement', 'Erklärung', 'Déclaration'],
            'QI.PDF.STATEMENT_21' => ['Si dichiara che i prodotti forniti sono conformi alle condizioni dell’ordine; non sono riportati risultati di prova (EN 10204, tipo 2.1).', 'We declare that the products supplied comply with the terms of the order; no test results are reported (EN 10204, type 2.1).', 'Wir erklären, dass die gelieferten Erzeugnisse den Vereinbarungen der Bestellung entsprechen; Prüfergebnisse werden nicht angegeben (EN 10204, Typ 2.1).', 'Nous déclarons que les produits livrés sont conformes aux conditions de la commande ; aucun résultat d’essai n’est indiqué (EN 10204, type 2.1).'],
            'QI.PDF.STATEMENT_31' => ['Si certifica che i prodotti forniti sono conformi alle condizioni dell’ordine; i risultati dei controlli sul lotto sono riportati qui sotto e sono stati convalidati dal rappresentante autorizzato del controllo qualità, indipendente dalla produzione (EN 10204, tipo 3.1).', 'We certify that the products supplied comply with the terms of the order; the results of the inspection of the lot are reported below and were validated by the authorised quality representative, independent of production (EN 10204, type 3.1).', 'Wir bescheinigen, dass die gelieferten Erzeugnisse den Vereinbarungen der Bestellung entsprechen; die Ergebnisse der Chargenprüfung sind unten aufgeführt und vom autorisierten, von der Fertigung unabhängigen Qualitätsbeauftragten bestätigt (EN 10204, Typ 3.1).', 'Nous certifions que les produits livrés sont conformes aux conditions de la commande ; les résultats du contrôle du lot sont indiqués ci-dessous et ont été validés par le représentant qualité autorisé, indépendant de la production (EN 10204, type 3.1).'],
            'QI.PDF.RESULTS' => ['Risultati del controllo', 'Inspection results', 'Prüfergebnisse', 'Résultats du contrôle'],
            'QI.PDF.PARAMETER' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'QI.PDF.NOMINAL' => ['Nominale', 'Nominal', 'Nennwert', 'Nominal'],
            'QI.PDF.LSL' => ['Limite inf.', 'Lower limit', 'Untergrenze', 'Limite inf.'],
            'QI.PDF.USL' => ['Limite sup.', 'Upper limit', 'Obergrenze', 'Limite sup.'],
            'QI.PDF.UNIT' => ['UM', 'Unit', 'Einheit', 'Unité'],
            'QI.PDF.SAMPLES' => ['Campioni', 'Samples', 'Proben', 'Échantillons'],
            'QI.PDF.MIN' => ['Min', 'Min', 'Min', 'Min'],
            'QI.PDF.MEAN' => ['Media', 'Mean', 'Mittelwert', 'Moyenne'],
            'QI.PDF.MAX' => ['Max', 'Max', 'Max', 'Max'],
            'QI.PDF.RESULT' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'QI.PDF.PASS' => ['Conforme', 'Pass', 'i. O.', 'Conforme'],
            'QI.PDF.FAIL' => ['Non conforme', 'Fail', 'n. i. O.', 'Non conforme'],
            'QI.PDF.CONCESSION' => ['Deroga concessa', 'Concession granted', 'Sonderfreigabe erteilt', 'Dérogation accordée'],
            'QI.PDF.INSPECTOR' => ['Collaudatore', 'Inspector', 'Prüfer', 'Contrôleur'],
            'QI.PDF.SIGNATURE' => ['Firma del rappresentante autorizzato', 'Signature of the authorised representative', 'Unterschrift des Bevollmächtigten', 'Signature du représentant autorisé'],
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
