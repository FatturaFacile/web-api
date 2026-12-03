<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the public administration invoicing, CIG / CUP traceability and NSO orders (Issue #285): API messages, blocking rules of the invoice
 * pre-flight, NSO order errors, enumeration labels and the UI of the customer form, the invoice form, the pre-send validation and the NSO orders screens.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and regulatory acronyms (SDI, PEC, IPA, CIG, CUP, NSO, FatturaPA, UBL, PEPPOL, SSN, AIC, CPV, P/IVA, CF) stay untranslated.
 * Placeholders are written {name}. Every key starts with "PA." (group PA of the translation store) except the navigation keys (NAV., PAGE_TITLE.).
 */
final class PublicAdministrationTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::messages(),
            self::invoiceErrors(),
            self::nsoErrors(),
            self::catalogs(),
            self::navigation(),
            self::contactUi(),
            self::invoiceUi(),
            self::validationUi(),
            self::nsoUi(),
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
    private static function messages(): array
    {
        return [
            'PA.MSG.loaded' => ['Dati caricati', 'Data loaded', 'Daten geladen', 'Données chargées'],
            'PA.MSG.listed' => ['Elenco caricato', 'List loaded', 'Liste geladen', 'Liste chargée'],
            'PA.MSG.ipa_checked' => ['Codice Univoco Ufficio verificato su IPA', 'Office code checked against IPA', 'Amtscode im IPA geprüft', 'Code bureau vérifié sur IPA'],
            'PA.MSG.ipa_imported' => ['Registro IPA importato', 'IPA registry imported', 'IPA-Register importiert', 'Registre IPA importé'],
            'PA.MSG.invoice_valid' => ['La fattura rispetta le regole PA e lo schema FatturaPA', 'The invoice meets the PA rules and the FatturaPA schema', 'Die Rechnung erfüllt die PA-Regeln und das FatturaPA-Schema', 'La facture respecte les règles PA et le schéma FatturaPA'],
            'PA.MSG.invoice_blocked' => ['La fattura non può essere inviata a SDI: correggi gli errori indicati', 'The invoice cannot be sent to SDI: fix the errors listed', 'Die Rechnung kann nicht an SDI gesendet werden: bitte die Fehler beheben', 'La facture ne peut pas être envoyée à SDI : corrigez les erreurs indiquées'],
            'PA.MSG.nso_imported' => ['Documento NSO acquisito', 'NSO document received', 'NSO-Dokument empfangen', 'Document NSO reçu'],
            'PA.MSG.nso_resolved' => ['Abbinamenti salvati', 'Matches saved', 'Zuordnungen gespeichert', 'Rapprochements enregistrés'],
            'PA.MSG.nso_responded' => ['Risposta all\'ordine registrata', 'Order response recorded', 'Bestellantwort erfasst', 'Réponse à la commande enregistrée'],
            'PA.MSG.nso_invoiced' => ['Fattura PA generata dall\'ordine NSO', 'PA invoice generated from the NSO order', 'PA-Rechnung aus der NSO-Bestellung erstellt', 'Facture PA générée à partir de la commande NSO'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function invoiceErrors(): array
    {
        return [
            'PA.ERR.ipa_code_missing' => ['Il cliente PA non ha il Codice Univoco Ufficio (6 caratteri) di IPA.', 'The public administration customer has no IPA office code (6 characters).', 'Der PA-Kunde hat keinen IPA-Amtscode (6 Zeichen).', 'Le client PA n\'a pas de code unique de bureau IPA (6 caractères).'],
            'PA.ERR.ipa_code_format' => ['Il Codice Univoco Ufficio «{code}» non è valido: servono 6 caratteri alfanumerici.', 'The office code "{code}" is not valid: 6 alphanumeric characters are required.', 'Der Amtscode «{code}» ist ungültig: 6 alphanumerische Zeichen sind erforderlich.', 'Le code bureau « {code} » n\'est pas valide : 6 caractères alphanumériques requis.'],
            'PA.ERR.ipa_not_found' => ['Il Codice Univoco Ufficio {code} non risulta nell\'indice IPA.', 'The office code {code} is not in the IPA registry.', 'Der Amtscode {code} ist im IPA-Register nicht vorhanden.', 'Le code bureau {code} ne figure pas dans le registre IPA.'],
            'PA.ERR.ipa_inactive' => ['L\'ufficio {code} non è attivo per la fatturazione elettronica su IPA.', 'The office {code} is not active for e-invoicing on IPA.', 'Das Amt {code} ist auf IPA für die E-Rechnung nicht aktiv.', 'Le bureau {code} n\'est pas actif pour la facturation électronique sur IPA.'],
            'PA.ERR.ipa_unavailable' => ['Il Codice Univoco Ufficio {code} non può essere verificato ora: il registro IPA non è raggiungibile e non è stato verificato di recente.', 'The office code {code} cannot be verified now: the IPA registry is unreachable and it was not verified recently.', 'Der Amtscode {code} kann derzeit nicht geprüft werden: Das IPA-Register ist nicht erreichbar und wurde nicht kürzlich geprüft.', 'Le code bureau {code} ne peut pas être vérifié : le registre IPA est injoignable et il n\'a pas été vérifié récemment.'],
            'PA.ERR.cig_missing' => ['Manca il CIG: indicalo in testata o su ogni riga, oppure registra un motivo di esclusione.', 'The CIG is missing: state it on the header or on every line, or record an exemption reason.', 'Der CIG fehlt: auf Kopf- oder jeder Positionsebene angeben oder einen Ausschlussgrund erfassen.', 'Le CIG est manquant : indiquez-le en en-tête ou sur chaque ligne, ou enregistrez un motif d\'exclusion.'],
            'PA.ERR.cup_missing' => ['Manca il CUP: indicalo in testata o su ogni riga, oppure registra un motivo di esclusione.', 'The CUP is missing: state it on the header or on every line, or record an exemption reason.', 'Der CUP fehlt: auf Kopf- oder jeder Positionsebene angeben oder einen Ausschlussgrund erfassen.', 'Le CUP est manquant : indiquez-le en en-tête ou sur chaque ligne, ou enregistrez un motif d\'exclusion.'],
            'PA.ERR.cig_invalid' => ['Il CIG «{code}» non è valido: servono 10 caratteri alfanumerici.', 'The CIG "{code}" is not valid: 10 alphanumeric characters are required.', 'Der CIG «{code}» ist ungültig: 10 alphanumerische Zeichen sind erforderlich.', 'Le CIG « {code} » n\'est pas valide : 10 caractères alphanumériques requis.'],
            'PA.ERR.cup_invalid' => ['Il CUP «{code}» non è valido: servono 15 caratteri alfanumerici che iniziano con una lettera.', 'The CUP "{code}" is not valid: 15 alphanumeric characters starting with a letter are required.', 'Der CUP «{code}» ist ungültig: 15 alphanumerische Zeichen, beginnend mit einem Buchstaben, sind erforderlich.', 'Le CUP « {code} » n\'est pas valide : 15 caractères alphanumériques commençant par une lettre requis.'],
            'PA.ERR.ipa_invalid' => ['Il Codice Univoco Ufficio «{code}» non è valido: servono 6 caratteri alfanumerici.', 'The office code "{code}" is not valid: 6 alphanumeric characters are required.', 'Der Amtscode «{code}» ist ungültig: 6 alphanumerische Zeichen sind erforderlich.', 'Le code bureau « {code} » n\'est pas valide : 6 caractères alphanumériques requis.'],
            'PA.ERR.nso_endpoint_invalid' => ['L\'endpoint NSO «{code}» non è valido: usa lo schema e l\'identificativo, ad esempio 0201:ABC123.', 'The NSO endpoint "{code}" is not valid: use the scheme and the identifier, for example 0201:ABC123.', 'Der NSO-Endpoint «{code}» ist ungültig: Schema und Kennung verwenden, z. B. 0201:ABC123.', 'Le endpoint NSO « {code} » n\'est pas valide : utilisez le schéma et l\'identifiant, par exemple 0201:ABC123.'],
            'PA.ERR.recipient_code_invalid' => ['Il codice destinatario «{code}» non è valido: 7 caratteri per i privati o 6 (Codice Univoco Ufficio IPA) per la PA.', 'The recipient code "{code}" is not valid: 7 characters for private recipients or 6 (IPA office code) for public administrations.', 'Der Empfängercode «{code}» ist ungültig: 7 Zeichen für Private oder 6 (IPA-Amtscode) für die öffentliche Verwaltung.', 'Le code destinataire « {code} » n\'est pas valide : 7 caractères pour les privés ou 6 (code bureau IPA) pour l\'administration publique.'],
            'PA.ERR.cig_exemption_invalid' => ['Il motivo di esclusione CIG indicato non è riconosciuto.', 'The CIG exemption reason is not recognised.', 'Der angegebene CIG-Ausschlussgrund ist unbekannt.', 'Le motif d\'exclusion CIG indiqué n\'est pas reconnu.'],
            'PA.ERR.split_payment_required' => ['La scissione dei pagamenti è obbligatoria per la vendita a una PA: attivala oppure indica il motivo di esclusione.', 'Split payment is mandatory for a sale to a public administration: enable it or state the exemption reason.', 'Das Split-Payment ist bei Verkäufen an die öffentliche Verwaltung Pflicht: aktivieren oder Ausnahmegrund angeben.', 'La scission des paiements est obligatoire pour une vente à une administration publique : activez-la ou indiquez le motif d\'exemption.'],
            'PA.ERR.nso_reference_missing' => ['Fattura verso un ente del SSN senza riferimento all\'ordine: collega l\'ordine NSO o indica gli estremi dell\'ordine.', 'Invoice to an SSN entity without an order reference: link the NSO order or state the order details.', 'Rechnung an eine SSN-Einrichtung ohne Bestellbezug: NSO-Bestellung verknüpfen oder Bestelldaten angeben.', 'Facture à un organisme du SSN sans référence de commande : liez la commande NSO ou indiquez les références de la commande.'],
            'PA.ERR.xml_incomplete' => ['Il file FatturaPA non può essere generato: {detail}', 'The FatturaPA file cannot be generated: {detail}', 'Die FatturaPA-Datei kann nicht erstellt werden: {detail}', 'Le fichier FatturaPA ne peut pas être généré : {detail}'],
            'PA.ERR.xsd_violation' => ['Schema FatturaPA non rispettato: {detail}', 'FatturaPA schema violation: {detail}', 'FatturaPA-Schema verletzt: {detail}', 'Schéma FatturaPA non respecté : {detail}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function nsoErrors(): array
    {
        return [
            'PA.NSO.ERR.unsupported_document' => ['Documento non supportato: sono accettati Order, OrderResponse, OrderChange e OrderCancellation UBL 2.1.', 'Unsupported document: UBL 2.1 Order, OrderResponse, OrderChange and OrderCancellation are accepted.', 'Nicht unterstütztes Dokument: UBL-2.1-Order, OrderResponse, OrderChange und OrderCancellation werden akzeptiert.', 'Document non pris en charge : UBL 2.1 Order, OrderResponse, OrderChange et OrderCancellation sont acceptés.'],
            'PA.NSO.ERR.order_id_missing' => ['Il documento non riporta l\'identificativo dell\'ordine (cbc:ID).', 'The document has no order identifier (cbc:ID).', 'Das Dokument enthält keine Bestellkennung (cbc:ID).', 'Le document ne porte pas l\'identifiant de la commande (cbc:ID).'],
            'PA.NSO.ERR.issue_date_invalid' => ['La data di emissione (cbc:IssueDate) manca o non è nel formato AAAA-MM-GG.', 'The issue date (cbc:IssueDate) is missing or not in the YYYY-MM-DD format.', 'Das Ausstellungsdatum (cbc:IssueDate) fehlt oder hat nicht das Format JJJJ-MM-TT.', 'La date d\'émission (cbc:IssueDate) est absente ou n\'est pas au format AAAA-MM-JJ.'],
            'PA.NSO.ERR.xml_invalid' => ['Il file non è un XML valido.', 'The file is not valid XML.', 'Die Datei ist kein gültiges XML.', 'Le fichier n\'est pas un XML valide.'],
            'PA.NSO.ERR.supplier_mismatch' => ['L\'ordine è indirizzato a un altro fornitore (P/IVA {vat}).', 'The order is addressed to another supplier (VAT {vat}).', 'Die Bestellung ist an einen anderen Lieferanten adressiert (USt-IdNr. {vat}).', 'La commande est adressée à un autre fournisseur (TVA {vat}).'],
            'PA.NSO.ERR.duplicate_order' => ['L\'ordine {order} è già stato ricevuto con un contenuto diverso.', 'The order {order} was already received with different content.', 'Die Bestellung {order} wurde bereits mit anderem Inhalt empfangen.', 'La commande {order} a déjà été reçue avec un contenu différent.'],
            'PA.NSO.ERR.original_not_found' => ['L\'ordine {order} a cui si riferisce il documento non è stato ricevuto.', 'The order {order} the document refers to was not received.', 'Die Bestellung {order}, auf die sich das Dokument bezieht, wurde nicht empfangen.', 'La commande {order} à laquelle le document se réfère n\'a pas été reçue.'],
            'PA.NSO.ERR.order_closed' => ['L\'ordine {order} è chiuso e non può più essere modificato.', 'The order {order} is closed and can no longer be changed.', 'Die Bestellung {order} ist abgeschlossen und kann nicht mehr geändert werden.', 'La commande {order} est clôturée et ne peut plus être modifiée.'],
            'PA.NSO.ERR.order_invoiced' => ['L\'ordine {order} è già fatturato e non può essere annullato.', 'The order {order} is already invoiced and cannot be cancelled.', 'Die Bestellung {order} ist bereits fakturiert und kann nicht storniert werden.', 'La commande {order} est déjà facturée et ne peut pas être annulée.'],
            'PA.NSO.ERR.invalid_transition' => ['La risposta «{action}» non è consentita per un ordine nello stato «{from}».', 'The response "{action}" is not allowed for an order in the status "{from}".', 'Die Antwort «{action}» ist für eine Bestellung im Status «{from}» nicht zulässig.', 'La réponse « {action} » n\'est pas autorisée pour une commande au statut « {from} ».'],
            'PA.NSO.ERR.change_without_lines' => ['Per modificare l\'ordine indica almeno una riga con quantità e prezzo confermati.', 'To change the order state at least one line with the confirmed quantity and price.', 'Zur Änderung der Bestellung mindestens eine Position mit bestätigter Menge und bestätigtem Preis angeben.', 'Pour modifier la commande, indiquez au moins une ligne avec la quantité et le prix confirmés.'],
            'PA.NSO.ERR.line_unknown' => ['La riga {line} non esiste nell\'ordine.', 'The line {line} is not in the order.', 'Die Position {line} ist nicht in der Bestellung enthalten.', 'La ligne {line} ne figure pas dans la commande.'],
            'PA.NSO.ERR.customer_unmatched' => ['Il cliente dell\'ordine non è ancora abbinato: scegli il cliente prima di creare l\'ordine di vendita.', 'The customer of the order is not matched yet: choose the customer before creating the sales order.', 'Der Kunde der Bestellung ist noch nicht zugeordnet: Kunde wählen, bevor der Verkaufsauftrag erstellt wird.', 'Le client de la commande n\'est pas encore rapproché : choisissez le client avant de créer la commande de vente.'],
            'PA.NSO.ERR.contact_unknown' => ['Il cliente scelto non esiste.', 'The chosen customer does not exist.', 'Der gewählte Kunde existiert nicht.', 'Le client choisi n\'existe pas.'],
            'PA.NSO.ERR.product_unknown' => ['Il prodotto scelto ({product}) non esiste.', 'The chosen product ({product}) does not exist.', 'Das gewählte Produkt ({product}) existiert nicht.', 'Le produit choisi ({product}) n\'existe pas.'],
            'PA.NSO.ERR.already_invoiced' => ['L\'ordine {order} è già stato fatturato.', 'The order {order} is already invoiced.', 'Die Bestellung {order} wurde bereits fakturiert.', 'La commande {order} est déjà facturée.'],
            'PA.NSO.ERR.not_accepted' => ['L\'ordine {order} deve essere accettato prima di generare la fattura.', 'The order {order} must be accepted before the invoice is generated.', 'Die Bestellung {order} muss akzeptiert sein, bevor die Rechnung erstellt wird.', 'La commande {order} doit être acceptée avant de générer la facture.'],
            'PA.NSO.ERR.no_sales_order' => ['L\'ordine non ha ancora un ordine di vendita: abbina cliente e prodotti.', 'The order has no sales order yet: match the customer and the products.', 'Die Bestellung hat noch keinen Verkaufsauftrag: Kunde und Produkte zuordnen.', 'La commande n\'a pas encore de commande de vente : rapprochez le client et les produits.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function catalogs(): array
    {
        return [
            'PA.CIG_EXEMPTION.in_house' => ['Affidamento in house', 'In-house award', 'In-House-Vergabe', 'Attribution in house'],
            'PA.CIG_EXEMPTION.inter_administration' => ['Accordo tra amministrazioni (art. 15 L. 241/1990)', 'Agreement between administrations (art. 15 L. 241/1990)', 'Vereinbarung zwischen Verwaltungen (Art. 15 G. 241/1990)', 'Accord entre administrations (art. 15 L. 241/1990)'],
            'PA.CIG_EXEMPTION.utility_supply' => ['Utenze e servizi di pubblica utilità', 'Utilities and public services', 'Versorgungs- und öffentliche Dienstleistungen', 'Services publics et fournitures'],
            'PA.CIG_EXEMPTION.petty_cash' => ['Spese economali', 'Petty cash expenses', 'Kleinkassenausgaben', 'Dépenses de caisse'],
            'PA.CIG_EXEMPTION.grants' => ['Contributi e sovvenzioni senza corrispettivo', 'Grants and contributions with no consideration', 'Beiträge und Zuschüsse ohne Gegenleistung', 'Subventions et contributions sans contrepartie'],
            'PA.CIG_EXEMPTION.taxes_and_fees' => ['Imposte, tasse e diritti', 'Taxes, duties and fees', 'Steuern, Abgaben und Gebühren', 'Impôts, taxes et droits'],
            'PA.CIG_EXEMPTION.personnel' => ['Retribuzioni e compensi al personale', 'Personnel remuneration', 'Personalvergütungen', 'Rémunérations du personnel'],
            'PA.CIG_EXEMPTION.other_statutory' => ['Altro caso escluso dalla normativa ANAC', 'Other case excluded by ANAC rules', 'Anderer von den ANAC-Regeln ausgeschlossener Fall', 'Autre cas exclu par les règles ANAC'],
            'PA.REFERENCE_BLOCK.order' => ['Ordine di acquisto (2.1.2)', 'Purchase order (2.1.2)', 'Bestellung (2.1.2)', 'Commande d\'achat (2.1.2)'],
            'PA.REFERENCE_BLOCK.contract' => ['Contratto (2.1.3)', 'Contract (2.1.3)', 'Vertrag (2.1.3)', 'Contrat (2.1.3)'],
            'PA.REFERENCE_BLOCK.convention' => ['Convenzione (2.1.4)', 'Agreement (2.1.4)', 'Konvention (2.1.4)', 'Convention (2.1.4)'],
            'PA.REFERENCE_BLOCK.receipt' => ['Ricezione (2.1.6)', 'Receipt (2.1.6)', 'Empfang (2.1.6)', 'Réception (2.1.6)'],
            'PA.SPLIT.REASON.not_public_administration' => ['Il cliente non è una pubblica amministrazione', 'The customer is not a public administration', 'Der Kunde ist keine öffentliche Verwaltung', 'Le client n\'est pas une administration publique'],
            'PA.SPLIT.REASON.reverse_charge' => ['Operazione in inversione contabile', 'Reverse charge operation', 'Umkehr der Steuerschuldnerschaft', 'Opération en autoliquidation'],
            'PA.SPLIT.REASON.no_vat' => ['Operazione senza IVA', 'Operation without VAT', 'Vorgang ohne MwSt.', 'Opération sans TVA'],
            'PA.SPLIT.REASON.withholding' => ['Compenso soggetto a ritenuta d\'acconto', 'Fee subject to withholding tax', 'Honorar mit Quellensteuerabzug', 'Honoraires soumis à retenue à la source'],
            'PA.SPLIT.REASON.registry_excluded' => ['Ufficio escluso dalla scissione dei pagamenti su IPA', 'Office excluded from split payment on IPA', 'Amt auf IPA vom Split-Payment ausgeschlossen', 'Bureau exclu de la scission des paiements sur IPA'],
            'PA.IPA.STATUS.verified' => ['Verificato su IPA', 'Verified on IPA', 'Auf IPA geprüft', 'Vérifié sur IPA'],
            'PA.IPA.STATUS.not_found' => ['Non presente su IPA', 'Not on IPA', 'Nicht auf IPA vorhanden', 'Absent d\'IPA'],
            'PA.IPA.STATUS.inactive' => ['Ufficio non attivo', 'Office not active', 'Amt nicht aktiv', 'Bureau inactif'],
            'PA.IPA.STATUS.unavailable' => ['Registro IPA non raggiungibile', 'IPA registry unreachable', 'IPA-Register nicht erreichbar', 'Registre IPA injoignable'],
            'PA.NSO.STATUS.received' => ['Ricevuto', 'Received', 'Empfangen', 'Reçu'],
            'PA.NSO.STATUS.accepted' => ['Accettato', 'Accepted', 'Akzeptiert', 'Accepté'],
            'PA.NSO.STATUS.rejected' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
            'PA.NSO.STATUS.modified' => ['Modificato', 'Modified', 'Geändert', 'Modifié'],
            'PA.NSO.STATUS.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'PA.NSO.STATUS.invoiced' => ['Fatturato', 'Invoiced', 'Fakturiert', 'Facturé'],
            'PA.NSO.CYCLE.simple' => ['Ordinazione semplice', 'Simple ordering', 'Einfache Bestellung', 'Commande simple'],
            'PA.NSO.CYCLE.complete' => ['Ordinazione completa', 'Complete ordering', 'Vollständige Bestellung', 'Commande complète'],
            'PA.NSO.CYCLE.pre_agreed' => ['Ordinazione pre-concordata', 'Pre-agreed ordering', 'Vorvereinbarte Bestellung', 'Commande préconvenue'],
            'PA.NSO.KIND.order' => ['Ordine', 'Order', 'Bestellung', 'Commande'],
            'PA.NSO.KIND.order_response' => ['Risposta all\'ordine', 'Order response', 'Bestellantwort', 'Réponse à la commande'],
            'PA.NSO.KIND.order_change' => ['Modifica ordine', 'Order change', 'Bestelländerung', 'Modification de commande'],
            'PA.NSO.KIND.order_cancellation' => ['Revoca ordine', 'Order cancellation', 'Bestellstornierung', 'Annulation de commande'],
            'PA.NSO.MATCH.matched' => ['Abbinato', 'Matched', 'Zugeordnet', 'Rapproché'],
            'PA.NSO.MATCH.partial' => ['Abbinato in parte', 'Partially matched', 'Teilweise zugeordnet', 'Partiellement rapproché'],
            'PA.NSO.MATCH.unmatched' => ['Da abbinare', 'To match', 'Zuzuordnen', 'À rapprocher'],
            'PA.NSO.ACTION.accept' => ['Accetta', 'Accept', 'Akzeptieren', 'Accepter'],
            'PA.NSO.ACTION.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'PA.NSO.ACTION.change' => ['Accetta con modifiche', 'Accept with changes', 'Mit Änderungen akzeptieren', 'Accepter avec modifications'],
            'PA.NSO.ACTION.cancel' => ['Annulla', 'Cancel', 'Stornieren', 'Annuler'],
            'PA.NSO.EVENT.received' => ['Ordine ricevuto', 'Order received', 'Bestellung empfangen', 'Commande reçue'],
            'PA.NSO.EVENT.matched' => ['Abbinamento automatico eseguito', 'Automatic match run', 'Automatische Zuordnung ausgeführt', 'Rapprochement automatique effectué'],
            'PA.NSO.EVENT.sales_order_created' => ['Ordine di vendita creato', 'Sales order created', 'Verkaufsauftrag erstellt', 'Commande de vente créée'],
            'PA.NSO.EVENT.sales_order_failed' => ['Creazione dell\'ordine di vendita non riuscita', 'Sales order creation failed', 'Erstellung des Verkaufsauftrags fehlgeschlagen', 'Échec de la création de la commande de vente'],
            'PA.NSO.EVENT.resolved' => ['Abbinamenti scelti dall\'utente', 'Matches chosen by the user', 'Vom Benutzer gewählte Zuordnungen', 'Rapprochements choisis par l\'utilisateur'],
            'PA.NSO.EVENT.responded' => ['Risposta inviata', 'Response sent', 'Antwort gesendet', 'Réponse envoyée'],
            'PA.NSO.EVENT.changed' => ['Modifica ricevuta dall\'ente', 'Change received from the entity', 'Änderung der Einrichtung empfangen', 'Modification reçue de l\'organisme'],
            'PA.NSO.EVENT.cancelled' => ['Revoca ricevuta dall\'ente', 'Cancellation received from the entity', 'Stornierung der Einrichtung empfangen', 'Annulation reçue de l\'organisme'],
            'PA.NSO.EVENT.response_received' => ['Risposta ricevuta', 'Response received', 'Antwort empfangen', 'Réponse reçue'],
            'PA.NSO.EVENT.invoiced' => ['Fattura generata', 'Invoice generated', 'Rechnung erstellt', 'Facture générée'],
            'PA.NSO.EVENT.sales_order_follow_failed' => ['L\'ordine di vendita non ha seguito la risposta', 'The sales order did not follow the response', 'Der Verkaufsauftrag ist der Antwort nicht gefolgt', 'La commande de vente n\'a pas suivi la réponse'],
            'PA.NSO.EVENT.sales_order_cancel_failed' => ['L\'ordine di vendita non è stato annullato', 'The sales order was not cancelled', 'Der Verkaufsauftrag wurde nicht storniert', 'La commande de vente n\'a pas été annulée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.PA_NSO_ORDERS' => ['Ordini NSO (sanità)', 'NSO orders (healthcare)', 'NSO-Bestellungen (Gesundheit)', 'Commandes NSO (santé)'],
            'PAGE_TITLE.PA_NSO_ORDERS' => ['Ordini NSO del Servizio Sanitario Nazionale', 'NSO orders of the National Health Service', 'NSO-Bestellungen des Nationalen Gesundheitsdienstes', 'Commandes NSO du Service de santé national'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function contactUi(): array
    {
        return [
            'PA.UI.contact.section' => ['Pubblica amministrazione', 'Public administration', 'Öffentliche Verwaltung', 'Administration publique'],
            'PA.UI.contact.is_public_administration' => ['Cliente pubblica amministrazione', 'Public administration customer', 'Kunde öffentliche Verwaltung', 'Client administration publique'],
            'PA.UI.contact.is_healthcare_entity' => ['Ente del Servizio Sanitario Nazionale (ordini NSO)', 'National Health Service entity (NSO orders)', 'Einrichtung des Nationalen Gesundheitsdienstes (NSO-Bestellungen)', 'Organisme du Service de santé national (commandes NSO)'],
            'PA.UI.contact.ipa_code' => ['Codice Univoco Ufficio (IPA)', 'IPA office code', 'IPA-Amtscode', 'Code unique du bureau (IPA)'],
            'PA.UI.contact.ipa_code_hint' => ['6 caratteri alfanumerici, dall\'Indice delle Pubbliche Amministrazioni', '6 alphanumeric characters from the Index of Public Administrations', '6 alphanumerische Zeichen aus dem Verzeichnis der öffentlichen Verwaltungen', '6 caractères alphanumériques de l\'Index des administrations publiques'],
            'PA.UI.contact.verify' => ['Verifica su IPA', 'Verify on IPA', 'Auf IPA prüfen', 'Vérifier sur IPA'],
            'PA.UI.contact.search_placeholder' => ['Cerca ufficio per codice o denominazione', 'Search an office by code or name', 'Amt nach Code oder Name suchen', 'Rechercher un bureau par code ou nom'],
            'PA.UI.contact.office_name' => ['Ufficio', 'Office', 'Amt', 'Bureau'],
            'PA.UI.contact.administration_name' => ['Amministrazione', 'Administration', 'Verwaltung', 'Administration'],
            'PA.UI.contact.verified_at' => ['Verificato il {date}', 'Verified on {date}', 'Geprüft am {date}', 'Vérifié le {date}'],
            'PA.UI.contact.not_verified' => ['Non ancora verificato', 'Not verified yet', 'Noch nicht geprüft', 'Pas encore vérifié'],
            'PA.UI.contact.nso_endpoint' => ['Endpoint NSO', 'NSO endpoint', 'NSO-Endpoint', 'Endpoint NSO'],
            'PA.UI.contact.nso_endpoint_hint' => ['Schema e identificativo PEPPOL, ad esempio 0201:ABC123', 'PEPPOL scheme and identifier, for example 0201:ABC123', 'PEPPOL-Schema und Kennung, z. B. 0201:ABC123', 'Schéma et identifiant PEPPOL, par exemple 0201:ABC123'],
            'PA.UI.contact.use_office' => ['Usa questo ufficio', 'Use this office', 'Dieses Amt verwenden', 'Utiliser ce bureau'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function invoiceUi(): array
    {
        return [
            'PA.UI.invoice.section' => ['Fatturazione verso la PA', 'Public administration invoicing', 'Rechnungsstellung an die öffentliche Verwaltung', 'Facturation à l\'administration publique'],
            'PA.UI.invoice.format_badge' => ['Formato FatturaPA {format}', 'FatturaPA format {format}', 'FatturaPA-Format {format}', 'Format FatturaPA {format}'],
            'PA.UI.invoice.cig' => ['CIG (Codice Identificativo Gara)', 'CIG (tender identification code)', 'CIG (Ausschreibungskennung)', 'CIG (code d\'identification de l\'appel d\'offres)'],
            'PA.UI.invoice.cup' => ['CUP (Codice Unico di Progetto)', 'CUP (unique project code)', 'CUP (eindeutiger Projektcode)', 'CUP (code unique de projet)'],
            'PA.UI.invoice.cig_hint' => ['10 caratteri alfanumerici, anche SmartCIG', '10 alphanumeric characters, SmartCIG included', '10 alphanumerische Zeichen, SmartCIG inbegriffen', '10 caractères alphanumériques, SmartCIG inclus'],
            'PA.UI.invoice.cup_hint' => ['15 caratteri alfanumerici, inizia con una lettera', '15 alphanumeric characters, starting with a letter', '15 alphanumerische Zeichen, beginnend mit einem Buchstaben', '15 caractères alphanumériques, commençant par une lettre'],
            'PA.UI.invoice.line_cig' => ['CIG riga', 'Line CIG', 'CIG der Position', 'CIG de la ligne'],
            'PA.UI.invoice.line_cup' => ['CUP riga', 'Line CUP', 'CUP der Position', 'CUP de la ligne'],
            'PA.UI.invoice.line_inherits' => ['Se vuoto usa il valore della testata', 'Header value when empty', 'Bei leerem Feld gilt der Kopfwert', 'Valeur de l\'en-tête si vide'],
            'PA.UI.invoice.cig_exemption' => ['Motivo di esclusione CIG', 'CIG exemption reason', 'CIG-Ausschlussgrund', 'Motif d\'exclusion CIG'],
            'PA.UI.invoice.cig_exemption_none' => ['Nessuna esclusione', 'No exemption', 'Kein Ausschluss', 'Aucune exclusion'],
            'PA.UI.invoice.reference_block' => ['Blocco di riferimento', 'Reference block', 'Referenzblock', 'Bloc de référence'],
            'PA.UI.invoice.reference_id' => ['Numero documento di riferimento', 'Reference document number', 'Nummer des Referenzdokuments', 'Numéro du document de référence'],
            'PA.UI.invoice.reference_date' => ['Data documento di riferimento', 'Reference document date', 'Datum des Referenzdokuments', 'Date du document de référence'],
            'PA.UI.invoice.nso_order' => ['Ordine NSO collegato', 'Linked NSO order', 'Verknüpfte NSO-Bestellung', 'Commande NSO liée'],
            'PA.UI.invoice.nso_badge' => ['Ordine NSO {order}', 'NSO order {order}', 'NSO-Bestellung {order}', 'Commande NSO {order}'],
            'PA.UI.invoice.nso_line' => ['Riga ordine NSO', 'NSO order line', 'NSO-Bestellposition', 'Ligne de commande NSO'],
            'PA.UI.invoice.nso_triplet' => ['Tripletta NSO', 'NSO triplet', 'NSO-Tripel', 'Triplet NSO'],
            'PA.UI.invoice.split_payment' => ['Scissione dei pagamenti (art. 17-ter DPR 633/72)', 'Split payment (art. 17-ter DPR 633/72)', 'Split-Payment (Art. 17-ter DPR 633/72)', 'Scission des paiements (art. 17-ter DPR 633/72)'],
            'PA.UI.invoice.split_auto' => ['Attivata automaticamente per la PA', 'Enabled automatically for the public administration', 'Für die öffentliche Verwaltung automatisch aktiviert', 'Activée automatiquement pour l\'administration publique'],
            'PA.UI.invoice.split_exemption' => ['Motivo di esclusione dalla scissione', 'Split payment exemption reason', 'Ausnahmegrund vom Split-Payment', 'Motif d\'exclusion de la scission'],
            'PA.UI.invoice.summary_title' => ['Riepilogo importi', 'Amounts summary', 'Betragsübersicht', 'Récapitulatif des montants'],
            'PA.UI.invoice.summary_total' => ['Totale documento (IVA inclusa)', 'Document total (VAT included)', 'Gesamtbetrag (inkl. MwSt.)', 'Total du document (TVA incluse)'],
            'PA.UI.invoice.summary_split_vat' => ['IVA in scissione dei pagamenti', 'VAT under split payment', 'MwSt. im Split-Payment', 'TVA en scission des paiements'],
            'PA.UI.invoice.summary_withholding' => ['Ritenuta d\'acconto', 'Withholding tax', 'Quellensteuer', 'Retenue à la source'],
            'PA.UI.invoice.summary_net_payable' => ['Netto a pagare', 'Net payable', 'Netto zu zahlen', 'Net à payer'],
            'PA.UI.invoice.check_before_send' => ['Controlla prima dell\'invio', 'Check before sending', 'Vor dem Versand prüfen', 'Contrôler avant l\'envoi'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function validationUi(): array
    {
        return [
            'PA.UI.validation.title' => ['Controllo pre-invio a SDI', 'Pre-send check for SDI', 'Prüfung vor dem Versand an SDI', 'Contrôle avant envoi à SDI'],
            'PA.UI.validation.running' => ['Controllo in corso…', 'Checking…', 'Prüfung läuft…', 'Contrôle en cours…'],
            'PA.UI.validation.valid' => ['Nessun errore: la fattura può essere inviata', 'No errors: the invoice can be sent', 'Keine Fehler: Die Rechnung kann gesendet werden', 'Aucune erreur : la facture peut être envoyée'],
            'PA.UI.validation.blocked' => ['{count} errori bloccanti', '{count} blocking errors', '{count} blockierende Fehler', '{count} erreurs bloquantes'],
            'PA.UI.validation.blocking_errors' => ['Errori bloccanti', 'Blocking errors', 'Blockierende Fehler', 'Erreurs bloquantes'],
            'PA.UI.validation.schema_errors' => ['Violazioni dello schema FatturaPA', 'FatturaPA schema violations', 'Verletzungen des FatturaPA-Schemas', 'Violations du schéma FatturaPA'],
            'PA.UI.validation.line' => ['Riga {line}', 'Line {line}', 'Position {line}', 'Ligne {line}'],
            'PA.UI.validation.not_pa' => ['Fattura verso un privato: nessuna regola PA da applicare', 'Invoice to a private party: no PA rule applies', 'Rechnung an eine Privatperson: keine PA-Regel anwendbar', 'Facture à un particulier : aucune règle PA à appliquer'],
            'PA.UI.validation.fix_field' => ['Vai al campo', 'Go to the field', 'Zum Feld', 'Aller au champ'],
            'PA.UI.validation.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'PA.UI.validation.recheck' => ['Ricontrolla', 'Check again', 'Erneut prüfen', 'Contrôler à nouveau'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function nsoUi(): array
    {
        return [
            'PA.UI.nso.title' => ['Ordini NSO', 'NSO orders', 'NSO-Bestellungen', 'Commandes NSO'],
            'PA.UI.nso.import' => ['Importa ordine UBL', 'Import UBL order', 'UBL-Bestellung importieren', 'Importer une commande UBL'],
            'PA.UI.nso.import_hint' => ['Incolla l\'XML UBL 2.1 oppure carica il file ricevuto dal NSO', 'Paste the UBL 2.1 XML or upload the file received from the NSO', 'UBL-2.1-XML einfügen oder die vom NSO erhaltene Datei hochladen', 'Collez le XML UBL 2.1 ou téléversez le fichier reçu du NSO'],
            'PA.UI.nso.import_xml' => ['XML UBL', 'UBL XML', 'UBL-XML', 'XML UBL'],
            'PA.UI.nso.import_file' => ['File XML', 'XML file', 'XML-Datei', 'Fichier XML'],
            'PA.UI.nso.import_cycle' => ['Ciclo ordini (se non indicato nel documento)', 'Ordering cycle (when the document does not state it)', 'Bestellzyklus (falls im Dokument nicht angegeben)', 'Cycle de commande (si le document ne l\'indique pas)'],
            'PA.UI.nso.search' => ['Cerca per ordine, ente, CIG, CUP', 'Search by order, entity, CIG, CUP', 'Nach Bestellung, Einrichtung, CIG, CUP suchen', 'Rechercher par commande, organisme, CIG, CUP'],
            'PA.UI.nso.filter_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'PA.UI.nso.filter_match' => ['Abbinamento', 'Match', 'Zuordnung', 'Rapprochement'],
            'PA.UI.nso.empty' => ['Nessun ordine NSO ricevuto', 'No NSO order received', 'Keine NSO-Bestellung empfangen', 'Aucune commande NSO reçue'],
            'PA.UI.nso.col_order' => ['Ordine', 'Order', 'Bestellung', 'Commande'],
            'PA.UI.nso.col_date' => ['Data', 'Date', 'Datum', 'Date'],
            'PA.UI.nso.col_buyer' => ['Ente', 'Entity', 'Einrichtung', 'Organisme'],
            'PA.UI.nso.col_cycle' => ['Ciclo', 'Cycle', 'Zyklus', 'Cycle'],
            'PA.UI.nso.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'PA.UI.nso.col_match' => ['Abbinamento', 'Match', 'Zuordnung', 'Rapprochement'],
            'PA.UI.nso.col_total' => ['Totale', 'Total', 'Total', 'Total'],
            'PA.UI.nso.col_lines' => ['Righe', 'Lines', 'Positionen', 'Lignes'],
            'PA.UI.nso.detail' => ['Dettaglio ordine', 'Order detail', 'Bestelldetails', 'Détail de la commande'],
            'PA.UI.nso.triplet' => ['Tripletta di identificazione NSO', 'NSO identification triplet', 'NSO-Identifikationstripel', 'Triplet d\'identification NSO'],
            'PA.UI.nso.endpoint' => ['Endpoint ente', 'Entity endpoint', 'Endpoint der Einrichtung', 'Endpoint de l\'organisme'],
            'PA.UI.nso.agreement_code' => ['Codice commessa / convenzione', 'Contract / agreement code', 'Auftrags-/Vereinbarungscode', 'Code marché / convention'],
            'PA.UI.nso.delivery' => ['Luogo di consegna', 'Delivery location', 'Lieferort', 'Lieu de livraison'],
            'PA.UI.nso.requested_delivery' => ['Consegna richiesta', 'Requested delivery', 'Gewünschte Lieferung', 'Livraison demandée'],
            'PA.UI.nso.note' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'PA.UI.nso.lines' => ['Righe d\'ordine', 'Order lines', 'Bestellpositionen', 'Lignes de commande'],
            'PA.UI.nso.line_id' => ['Riga', 'Line', 'Position', 'Ligne'],
            'PA.UI.nso.line_description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'PA.UI.nso.line_codes' => ['Codici (AIC, DM, CPV, GTIN)', 'Codes (AIC, DM, CPV, GTIN)', 'Codes (AIC, DM, CPV, GTIN)', 'Codes (AIC, DM, CPV, GTIN)'],
            'PA.UI.nso.line_quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'PA.UI.nso.line_price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'PA.UI.nso.line_vat' => ['IVA %', 'VAT %', 'MwSt. %', 'TVA %'],
            'PA.UI.nso.line_total' => ['Totale riga', 'Line total', 'Positionsbetrag', 'Total de la ligne'],
            'PA.UI.nso.line_product' => ['Prodotto abbinato', 'Matched product', 'Zugeordnetes Produkt', 'Produit rapproché'],
            'PA.UI.nso.matched_by' => ['Abbinato tramite {by}', 'Matched by {by}', 'Zugeordnet über {by}', 'Rapproché par {by}'],
            'PA.UI.nso.history' => ['Storico', 'History', 'Verlauf', 'Historique'],
            'PA.UI.nso.resolve_title' => ['Risolvi abbinamenti', 'Resolve matches', 'Zuordnungen klären', 'Résoudre les rapprochements'],
            'PA.UI.nso.resolve_customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'PA.UI.nso.resolve_product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'PA.UI.nso.resolve_save' => ['Salva abbinamenti', 'Save matches', 'Zuordnungen speichern', 'Enregistrer les rapprochements'],
            'PA.UI.nso.unmatched_customer' => ['Cliente non abbinato', 'Customer not matched', 'Kunde nicht zugeordnet', 'Client non rapproché'],
            'PA.UI.nso.unmatched_lines' => ['{count} righe senza prodotto', '{count} lines without a product', '{count} Positionen ohne Produkt', '{count} lignes sans produit'],
            'PA.UI.nso.sales_order' => ['Ordine di vendita', 'Sales order', 'Verkaufsauftrag', 'Commande de vente'],
            'PA.UI.nso.open_sales_order' => ['Apri ordine di vendita', 'Open sales order', 'Verkaufsauftrag öffnen', 'Ouvrir la commande de vente'],
            'PA.UI.nso.open_invoice' => ['Apri fattura', 'Open invoice', 'Rechnung öffnen', 'Ouvrir la facture'],
            'PA.UI.nso.respond_title' => ['Rispondi all\'ordine', 'Respond to the order', 'Auf die Bestellung antworten', 'Répondre à la commande'],
            'PA.UI.nso.respond_note' => ['Motivazione / note', 'Reason / notes', 'Begründung / Notizen', 'Motif / notes'],
            'PA.UI.nso.respond_confirm' => ['Invia risposta', 'Send response', 'Antwort senden', 'Envoyer la réponse'],
            'PA.UI.nso.respond_change_hint' => ['Indica quantità e prezzo confermati per le righe modificate', 'State the confirmed quantity and price of the lines you change', 'Bestätigte Menge und bestätigten Preis der geänderten Positionen angeben', 'Indiquez la quantité et le prix confirmés des lignes modifiées'],
            'PA.UI.nso.generate_invoice' => ['Genera fattura PA', 'Generate PA invoice', 'PA-Rechnung erstellen', 'Générer la facture PA'],
            'PA.UI.nso.generate_invoice_confirm' => ['Generare la fattura PA dall\'ordine {order}?', 'Generate the PA invoice from the order {order}?', 'PA-Rechnung aus der Bestellung {order} erstellen?', 'Générer la facture PA à partir de la commande {order} ?'],
            'PA.UI.nso.kpi_total' => ['Ordini ricevuti', 'Orders received', 'Empfangene Bestellungen', 'Commandes reçues'],
            'PA.UI.nso.kpi_unmatched' => ['Da abbinare', 'To match', 'Zuzuordnen', 'À rapprocher'],
            'PA.UI.nso.kpi_to_invoice' => ['Da fatturare', 'To invoice', 'Zu fakturieren', 'À facturer'],
            'PA.UI.nso.received_via' => ['Ricevuto tramite {via}', 'Received via {via}', 'Empfangen über {via}', 'Reçu via {via}'],
            'PA.UI.nso.via.manual_import' => ['importazione manuale', 'manual import', 'manuellen Import', 'import manuel'],
            'PA.UI.nso.via.webhook' => ['canale PEPPOL', 'PEPPOL channel', 'PEPPOL-Kanal', 'canal PEPPOL'],
            'PA.UI.nso.via.poll' => ['lettura periodica', 'periodic polling', 'periodische Abfrage', 'lecture périodique'],
        ];
    }
}
