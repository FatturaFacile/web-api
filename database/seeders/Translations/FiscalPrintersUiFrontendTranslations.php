<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the fiscal printers module (Mod 086): navigation and page titles, the devices page with its drawer (Italian RT, Swiss till,
 * EFT/POS terminal), the POS fiscal checkout (lottery code, 5-Rappen rounding, MWST breakdown, terminal and TWINT payment), the receipts
 * list with void / return, and the daily Z closures ledger.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and fiscal acronyms (RT, AdE, SDI, MWST, UID, AVS, IVA, ESC/POS, ep2, TWINT, Z) stay untranslated.
 * Placeholders are written {name}. The enumeration labels are the `FISCAL_PRINTERS.V.*` entries, the VAT department labels `FISCAL_PRINTERS.VAT.*`.
 */
final class FiscalPrintersUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::buttons(),
            self::fields(),
            self::enumerations(),
            self::devices(),
            self::checkout(),
            self::receiptsAndClosures(),
            self::messages(),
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
            'NAV.FISCAL_PRINTERS' => ['Stampanti fiscali', 'Fiscal printers', 'Fiskaldrucker', 'Imprimantes fiscales'],
            'NAV.FISCAL_PRINTERS_DEVICES' => ['Dispositivi fiscali e POS', 'Fiscal and EFT/POS devices', 'Fiskal- und EFT/POS-Geräte', 'Appareils fiscaux et TPE'],
            'NAV.FISCAL_PRINTERS_RECEIPTS' => ['Scontrini fiscali', 'Fiscal receipts', 'Fiskalbelege', 'Tickets fiscaux'],
            'NAV.FISCAL_PRINTERS_CLOSURES' => ['Chiusure Z e corrispettivi', 'Z closures and corrispettivi', 'Z-Abschlüsse und Tagesumsätze', 'Clôtures Z et recettes journalières'],
            'PAGE_TITLE.FISCAL_PRINTERS_DEVICES' => ['Stampanti fiscali e terminali EFT/POS', 'Fiscal printers and EFT/POS terminals', 'Fiskaldrucker und EFT/POS-Terminals', 'Imprimantes fiscales et terminaux TPE'],
            'PAGE_TITLE.FISCAL_PRINTERS_RECEIPTS' => ['Scontrini fiscali emessi', 'Issued fiscal receipts', 'Ausgestellte Fiskalbelege', 'Tickets fiscaux émis'],
            'PAGE_TITLE.FISCAL_PRINTERS_CLOSURES' => ['Chiusure Z e corrispettivi giornalieri', 'Z closures and daily corrispettivi', 'Z-Abschlüsse und tägliche Umsätze', 'Clôtures Z et recettes journalières'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function buttons(): array
    {
        return [
            'FISCAL_PRINTERS.BTN.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'FISCAL_PRINTERS.BTN.cancel_payment' => ['Annulla il pagamento', 'Cancel the payment', 'Zahlung abbrechen', 'Annuler le paiement'],
            'FISCAL_PRINTERS.BTN.check_status' => ['Verifica stato', 'Check status', 'Status prüfen', 'Vérifier l’état'],
            'FISCAL_PRINTERS.BTN.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'FISCAL_PRINTERS.BTN.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'FISCAL_PRINTERS.BTN.download_xml' => ['Scarica XML Z', 'Download Z-report XML', 'Z-Bericht-XML herunterladen', 'Télécharger le XML Z'],
            'FISCAL_PRINTERS.BTN.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'FISCAL_PRINTERS.BTN.emit_receipt' => ['Emetti scontrino fiscale', 'Emit fiscal receipt', 'Fiskalbeleg ausstellen', 'Émettre le ticket fiscal'],
            'FISCAL_PRINTERS.BTN.fiscal_receipt' => ['Scontrino fiscale', 'Fiscal receipt', 'Fiskalbeleg', 'Ticket fiscal'],
            'FISCAL_PRINTERS.BTN.inspect' => ['Ispeziona', 'Inspect', 'Prüfen', 'Inspecter'],
            'FISCAL_PRINTERS.BTN.retry_transmission' => ['Riprova trasmissione AdE', 'Retry AdE transmission', 'AdE-Übermittlung wiederholen', 'Réessayer la transmission AdE'],
            'FISCAL_PRINTERS.BTN.return' => ['Reso', 'Return', 'Rückgabe', 'Retour'],
            'FISCAL_PRINTERS.BTN.run' => ['Esegui', 'Run', 'Ausführen', 'Exécuter'],
            'FISCAL_PRINTERS.BTN.run_z_closure' => ['Esegui chiusura Z giornaliera', 'Run daily Z closure', 'Täglichen Z-Abschluss ausführen', 'Exécuter la clôture Z journalière'],
            'FISCAL_PRINTERS.BTN.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'FISCAL_PRINTERS.BTN.send_to_terminal' => ['Invia al terminale', 'Send to terminal', 'An Terminal senden', 'Envoyer au terminal'],
            'FISCAL_PRINTERS.BTN.test_connection' => ['Prova connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'FISCAL_PRINTERS.BTN.void' => ['Annullo', 'Void', 'Storno', 'Annulation'],
            'FISCAL_PRINTERS.BTN.z_closure' => ['Chiusura Z', 'Z closure', 'Z-Abschluss', 'Clôture Z'],
            'FISCAL_PRINTERS.CONFIRM.delete' => ['Eliminare questo dispositivo?', 'Delete this device?', 'Dieses Gerät löschen?', 'Supprimer cet appareil ?'],
            'FISCAL_PRINTERS.CONFIRM.z_closure' => ['Eseguire ora la chiusura Z del dispositivo?', 'Run the Z closure of the device now?', 'Z-Abschluss des Geräts jetzt ausführen?', 'Exécuter maintenant la clôture Z de l’appareil ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'FISCAL_PRINTERS.F.accounting' => ['Contabilità', 'Accounting', 'Buchhaltung', 'Comptabilité'],
            'FISCAL_PRINTERS.F.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'FISCAL_PRINTERS.F.ade_base_url' => ['URL base AdE Cloud', 'AdE Cloud base URL', 'AdE-Cloud-Basis-URL', 'URL de base AdE Cloud'],
            'FISCAL_PRINTERS.F.ade_client_id' => ['Client ID AdE', 'AdE client ID', 'AdE-Client-ID', 'Client ID AdE'],
            'FISCAL_PRINTERS.F.ade_client_secret' => ['Client secret AdE', 'AdE client secret', 'AdE-Client-Secret', 'Secret client AdE'],
            'FISCAL_PRINTERS.F.ade_transmission_id' => ['ID trasmissione AdE', 'AdE transmission ID', 'AdE-Übermittlungs-ID', 'ID de transmission AdE'],
            'FISCAL_PRINTERS.F.cash_amount' => ['Contanti', 'Cash', 'Bargeld', 'Espèces'],
            'FISCAL_PRINTERS.F.cash_rounding_delta' => ['Arrotondamento contanti', 'Cash rounding', 'Barrundung', 'Arrondi espèces'],
            'FISCAL_PRINTERS.F.closure_date' => ['Data chiusura', 'Closure date', 'Abschlussdatum', 'Date de clôture'],
            'FISCAL_PRINTERS.F.country_code' => ['Paese', 'Country', 'Land', 'Pays'],
            'FISCAL_PRINTERS.F.customer_tax_id' => ['Codice fiscale / P.IVA cliente', 'Customer tax ID (CF / P.IVA)', 'Steuernummer des Kunden (CF / P.IVA)', 'Numéro fiscal du client (CF / P.IVA)'],
            'FISCAL_PRINTERS.F.device' => ['Dispositivo', 'Device', 'Gerät', 'Appareil'],
            'FISCAL_PRINTERS.F.document_type' => ['Tipo documento', 'Document type', 'Belegart', 'Type de document'],
            'FISCAL_PRINTERS.F.driver_protocol' => ['Protocollo driver', 'Driver protocol', 'Treiberprotokoll', 'Protocole du pilote'],
            'FISCAL_PRINTERS.F.electronic_amount' => ['Pagamento elettronico', 'Electronic payment', 'Elektronische Zahlung', 'Paiement électronique'],
            'FISCAL_PRINTERS.F.emitted_at' => ['Emesso il', 'Emitted at', 'Ausgestellt am', 'Émis le'],
            'FISCAL_PRINTERS.F.endpoint' => ['Indirizzo e porta', 'Address and port', 'Adresse und Port', 'Adresse et port'],
            'FISCAL_PRINTERS.F.ip_address_or_serial_port' => ['Indirizzo IP o porta seriale', 'IP address or serial port', 'IP-Adresse oder serielle Schnittstelle', 'Adresse IP ou port série'],
            'FISCAL_PRINTERS.F.last_z_closure_at' => ['Ultima chiusura Z', 'Last Z closure', 'Letzter Z-Abschluss', 'Dernière clôture Z'],
            'FISCAL_PRINTERS.F.lottery_code' => ['Codice lotteria degli scontrini', 'Receipt lottery code', 'Kassenbon-Lotteriecode', 'Code loterie des tickets'],
            'FISCAL_PRINTERS.F.matricola_rt' => ['Matricola RT', 'RT serial number (matricola)', 'RT-Seriennummer (Matricola)', 'Numéro de série RT (matricola)'],
            'FISCAL_PRINTERS.F.merchant_id' => ['ID esercente', 'Merchant ID', 'Händler-ID', 'ID commerçant'],
            'FISCAL_PRINTERS.F.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'FISCAL_PRINTERS.F.original_emission_date' => ['Data emissione originale', 'Original emission date', 'Ausstellungsdatum des Originals', 'Date d’émission d’origine'],
            'FISCAL_PRINTERS.F.original_matricola_rt' => ['Matricola RT originale', 'Original RT serial number', 'RT-Seriennummer des Originals', 'Numéro de série RT d’origine'],
            'FISCAL_PRINTERS.F.original_receipt_number' => ['Numero documento originale', 'Original receipt number', 'Belegnummer des Originals', 'Numéro du ticket d’origine'],
            'FISCAL_PRINTERS.F.original_z_closure_number' => ['Numero chiusura Z originale', 'Original Z closure number', 'Z-Abschlussnummer des Originals', 'Numéro de clôture Z d’origine'],
            'FISCAL_PRINTERS.F.port' => ['Porta', 'Port', 'Port', 'Port'],
            'FISCAL_PRINTERS.F.pos_terminal_id' => ['Terminale POS', 'POS terminal', 'POS-Terminal', 'Terminal de caisse'],
            'FISCAL_PRINTERS.F.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'FISCAL_PRINTERS.F.receipt_progressive_number' => ['Numero progressivo', 'Progressive number', 'Laufnummer', 'Numéro progressif'],
            'FISCAL_PRINTERS.F.receipts_count' => ['Scontrini (annulli / resi)', 'Receipts (voids / returns)', 'Belege (Stornos / Rückgaben)', 'Tickets (annulations / retours)'],
            'FISCAL_PRINTERS.F.rejection_reason' => ['Motivo del rifiuto', 'Rejection reason', 'Ablehnungsgrund', 'Motif du rejet'],
            'FISCAL_PRINTERS.F.status' => ['Stato', 'Status', 'Status', 'État'],
            'FISCAL_PRINTERS.F.store_warehouse_id' => ['Punto vendita / magazzino', 'Store / warehouse', 'Filiale / Lager', 'Magasin / entrepôt'],
            'FISCAL_PRINTERS.F.terminal_host' => ['Host del terminale', 'Terminal host', 'Terminal-Host', 'Hôte du terminal'],
            'FISCAL_PRINTERS.F.terminal_id' => ['ID terminale', 'Terminal ID', 'Terminal-ID', 'ID du terminal'],
            'FISCAL_PRINTERS.F.terminal_port' => ['Porta del terminale', 'Terminal port', 'Terminal-Port', 'Port du terminal'],
            'FISCAL_PRINTERS.F.terminal_provider' => ['Circuito / provider', 'Provider', 'Anbieter', 'Fournisseur'],
            'FISCAL_PRINTERS.F.timeout_ms' => ['Timeout (ms)', 'Timeout (ms)', 'Timeout (ms)', 'Délai d’attente (ms)'],
            'FISCAL_PRINTERS.F.total_amount' => ['Totale', 'Total', 'Total', 'Total'],
            'FISCAL_PRINTERS.F.total_cash' => ['Totale contanti', 'Total cash', 'Total Bargeld', 'Total espèces'],
            'FISCAL_PRINTERS.F.total_electronic' => ['Totale elettronico', 'Total electronic', 'Total elektronisch', 'Total électronique'],
            'FISCAL_PRINTERS.F.transmission_status' => ['Stato trasmissione', 'Transmission status', 'Übermittlungsstatus', 'État de la transmission'],
            'FISCAL_PRINTERS.F.uid_mwst' => ['UID-MWST', 'UID-MWST', 'UID-MWST', 'UID-TVA'],
            'FISCAL_PRINTERS.F.webhook_secret' => ['Segreto webhook', 'Webhook secret', 'Webhook-Secret', 'Secret du webhook'],
            'FISCAL_PRINTERS.F.z_closure_number' => ['Numero chiusura Z', 'Z closure number', 'Z-Abschlussnummer', 'Numéro de clôture Z'],
            'FISCAL_PRINTERS.F.z_report_number' => ['Rapporto Z n.', 'Z report no.', 'Z-Bericht Nr.', 'Rapport Z n°'],
            'FISCAL_PRINTERS.FILTER.from' => ['Dal', 'From', 'Von', 'Du'],
            'FISCAL_PRINTERS.FILTER.search' => ['Cerca per nome o matricola', 'Search by name or serial number', 'Nach Name oder Seriennummer suchen', 'Rechercher par nom ou numéro de série'],
            'FISCAL_PRINTERS.FILTER.to' => ['Al', 'To', 'Bis', 'Au'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'FISCAL_PRINTERS.V.IT' => ['Italia (IT)', 'Italy (IT)', 'Italien (IT)', 'Italie (IT)'],
            'FISCAL_PRINTERS.V.CH' => ['Svizzera (CH)', 'Switzerland (CH)', 'Schweiz (CH)', 'Suisse (CH)'],
            'FISCAL_PRINTERS.V.EpsonFiscalXml' => ['Epson FP-81 II / FP-90 III (XML LAN)', 'Epson FP-81 II / FP-90 III (LAN XML)', 'Epson FP-81 II / FP-90 III (LAN-XML)', 'Epson FP-81 II / FP-90 III (XML LAN)'],
            'FISCAL_PRINTERS.V.CustomProtocol' => ['Custom K3 / Big Plus', 'Custom K3 / Big Plus', 'Custom K3 / Big Plus', 'Custom K3 / Big Plus'],
            'FISCAL_PRINTERS.V.RchProtocol' => ['RCH / Olivetti / Ditron', 'RCH / Olivetti / Ditron', 'RCH / Olivetti / Ditron', 'RCH / Olivetti / Ditron'],
            'FISCAL_PRINTERS.V.AdeCloudDocumentoCommerciale' => ['AdE Cloud Documento Commerciale Online', 'AdE Cloud online commercial document', 'AdE-Cloud Online-Handelsdokument', 'AdE Cloud document commercial en ligne'],
            'FISCAL_PRINTERS.V.SwissEscPos' => ['Kassenbon svizzero ESC/POS', 'Swiss Kassenbon ESC/POS', 'Schweizer Kassenbon ESC/POS', 'Ticket de caisse suisse ESC/POS'],
            'FISCAL_PRINTERS.V.Online' => ['Online', 'Online', 'Online', 'En ligne'],
            'FISCAL_PRINTERS.V.Offline' => ['Offline', 'Offline', 'Offline', 'Hors ligne'],
            'FISCAL_PRINTERS.V.PaperOut' => ['Carta esaurita', 'Paper out', 'Papier leer', 'Plus de papier'],
            'FISCAL_PRINTERS.V.FiscalMemoryNearFull' => ['Memoria fiscale quasi piena', 'Fiscal memory nearly full', 'Fiskalspeicher fast voll', 'Mémoire fiscale presque pleine'],
            'FISCAL_PRINTERS.V.ZClosureRequired' => ['Chiusura Z necessaria', 'Z closure required', 'Z-Abschluss erforderlich', 'Clôture Z requise'],
            'FISCAL_PRINTERS.V.Error' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'FISCAL_PRINTERS.V.SaleReceipt' => ['Scontrino di vendita', 'Sale receipt', 'Verkaufsbeleg', 'Ticket de vente'],
            'FISCAL_PRINTERS.V.VoidReceipt' => ['Annullo', 'Void receipt', 'Stornobeleg', 'Annulation'],
            'FISCAL_PRINTERS.V.ReturnReceipt' => ['Reso', 'Return receipt', 'Rückgabebeleg', 'Retour'],
            'FISCAL_PRINTERS.V.Pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'FISCAL_PRINTERS.V.Sent' => ['Inviato', 'Sent', 'Gesendet', 'Envoyé'],
            'FISCAL_PRINTERS.V.Simulated' => ['Simulato', 'Simulated', 'Simuliert', 'Simulé'],
            'FISCAL_PRINTERS.V.Failed' => ['Fallito', 'Failed', 'Fehlgeschlagen', 'Échoué'],
            'FISCAL_PRINTERS.V.Transmitted' => ['Trasmesso', 'Transmitted', 'Übermittelt', 'Transmis'],
            'FISCAL_PRINTERS.V.Accepted' => ['Accettato', 'Accepted', 'Akzeptiert', 'Accepté'],
            'FISCAL_PRINTERS.V.Rejected' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'FISCAL_PRINTERS.V.WorldlineEp2' => ['Worldline (ep2)', 'Worldline (ep2)', 'Worldline (ep2)', 'Worldline (ep2)'],
            'FISCAL_PRINTERS.V.SixEp2' => ['SIX (ep2)', 'SIX (ep2)', 'SIX (ep2)', 'SIX (ep2)'],
            'FISCAL_PRINTERS.V.PostFinance' => ['PostFinance', 'PostFinance', 'PostFinance', 'PostFinance'],
            'FISCAL_PRINTERS.V.Nexi' => ['Nexi', 'Nexi', 'Nexi', 'Nexi'],
            'FISCAL_PRINTERS.V.SumUp' => ['SumUp', 'SumUp', 'SumUp', 'SumUp'],
            'FISCAL_PRINTERS.V.StripeTerminal' => ['Stripe Terminal', 'Stripe Terminal', 'Stripe Terminal', 'Stripe Terminal'],
            'FISCAL_PRINTERS.V.TwintQr' => ['TWINT (codice QR)', 'TWINT (QR code)', 'TWINT (QR-Code)', 'TWINT (code QR)'],
            'FISCAL_PRINTERS.V.Initiated' => ['Avviata', 'Initiated', 'Gestartet', 'Initiée'],
            'FISCAL_PRINTERS.V.AwaitingCustomer' => ['In attesa della carta o del cliente…', 'Awaiting card or customer…', 'Warten auf Karte oder Kunde…', 'En attente de la carte ou du client…'],
            'FISCAL_PRINTERS.V.Approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'FISCAL_PRINTERS.V.Declined' => ['Rifiutata', 'Declined', 'Abgelehnt', 'Refusée'],
            'FISCAL_PRINTERS.V.Cancelled' => ['Annullata', 'Cancelled', 'Abgebrochen', 'Annulée'],
            'FISCAL_PRINTERS.V.Timeout' => ['Tempo scaduto', 'Timed out', 'Zeitüberschreitung', 'Délai dépassé'],
            'FISCAL_PRINTERS.V.network' => ['Rete', 'Network', 'Netzwerk', 'Réseau'],
            'FISCAL_PRINTERS.V.bridge' => ['Bridge locale', 'Local bridge', 'Lokale Bridge', 'Pont local'],
            'FISCAL_PRINTERS.V.simulated' => ['Simulato', 'Simulated', 'Simuliert', 'Simulé'],
            'FISCAL_PRINTERS.V.format_xml' => ['XML', 'XML', 'XML', 'XML'],
            'FISCAL_PRINTERS.V.format_json' => ['JSON', 'JSON', 'JSON', 'JSON'],
            'FISCAL_PRINTERS.V.format_escpos_base64' => ['ESC/POS (base64)', 'ESC/POS (base64)', 'ESC/POS (base64)', 'ESC/POS (base64)'],
            'FISCAL_PRINTERS.VAT.22' => ['Reparto IVA 22%', 'VAT department 22%', 'MWST-Abteilung 22 %', 'Rayon TVA 22 %'],
            'FISCAL_PRINTERS.VAT.10' => ['Reparto IVA 10%', 'VAT department 10%', 'MWST-Abteilung 10 %', 'Rayon TVA 10 %'],
            'FISCAL_PRINTERS.VAT.5' => ['Reparto IVA 5%', 'VAT department 5%', 'MWST-Abteilung 5 %', 'Rayon TVA 5 %'],
            'FISCAL_PRINTERS.VAT.4' => ['Reparto IVA 4%', 'VAT department 4%', 'MWST-Abteilung 4 %', 'Rayon TVA 4 %'],
            'FISCAL_PRINTERS.VAT.N1' => ['N1 – Escluse art. 15', 'N1 – Excluded art. 15', 'N1 – Ausgeschlossen Art. 15', 'N1 – Exclues art. 15'],
            'FISCAL_PRINTERS.VAT.N2' => ['N2 – Non soggette', 'N2 – Not subject to VAT', 'N2 – Nicht steuerbar', 'N2 – Non soumises'],
            'FISCAL_PRINTERS.VAT.N3' => ['N3 – Non imponibili', 'N3 – Non-taxable', 'N3 – Nicht steuerpflichtig', 'N3 – Non imposables'],
            'FISCAL_PRINTERS.VAT.N4' => ['N4 – Esenti', 'N4 – Exempt', 'N4 – Befreit', 'N4 – Exonérées'],
            'FISCAL_PRINTERS.VAT.N5' => ['N5 – Regime del margine', 'N5 – Margin scheme', 'N5 – Margenbesteuerung', 'N5 – Régime de la marge'],
            'FISCAL_PRINTERS.VAT.N6' => ['N6 – Inversione contabile', 'N6 – Reverse charge', 'N6 – Reverse Charge', 'N6 – Autoliquidation'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function devices(): array
    {
        return [
            'FISCAL_PRINTERS.DEVICE.ade_credentials' => ['Credenziali AdE Cloud', 'AdE Cloud credentials', 'AdE-Cloud-Zugangsdaten', 'Identifiants AdE Cloud'],
            'FISCAL_PRINTERS.DEVICE.ade_hint' => ['Servono solo per il protocollo AdE Cloud Documento Commerciale Online.', 'Needed only for the AdE Cloud online commercial document protocol.', 'Nur für das Protokoll AdE-Cloud Online-Handelsdokument erforderlich.', 'Nécessaires uniquement pour le protocole AdE Cloud document commercial en ligne.'],
            'FISCAL_PRINTERS.DEVICE.create' => ['Nuovo dispositivo', 'New device', 'Neues Gerät', 'Nouvel appareil'],
            'FISCAL_PRINTERS.DEVICE.credentials_kept' => ['Le credenziali salvate restano invariate se lasci i campi vuoti.', 'The stored credentials stay unchanged when you leave the fields empty.', 'Die gespeicherten Zugangsdaten bleiben unverändert, wenn die Felder leer bleiben.', 'Les identifiants enregistrés restent inchangés si vous laissez les champs vides.'],
            'FISCAL_PRINTERS.DEVICE.department' => ['Reparto RT', 'RT department', 'RT-Abteilung', 'Rayon RT'],
            'FISCAL_PRINTERS.DEVICE.edit' => ['Modifica dispositivo', 'Edit device', 'Gerät bearbeiten', 'Modifier l’appareil'],
            'FISCAL_PRINTERS.DEVICE.empty' => ['Nessun dispositivo configurato.', 'No device configured.', 'Kein Gerät konfiguriert.', 'Aucun appareil configuré.'],
            'FISCAL_PRINTERS.DEVICE.rounding_hint' => ['L’arrotondamento a 0,05 CHF vale solo per la quota in contanti; carta e TWINT restano esatti al centesimo.', 'The CHF 0.05 rounding applies to the cash portion only; card and TWINT amounts stay exact to 0.01.', 'Die Rundung auf CHF 0.05 gilt nur für den Barbetrag; Karte und TWINT bleiben auf 0.01 genau.', 'L’arrondi à 0,05 CHF ne vaut que pour la part en espèces ; carte et TWINT restent exacts au centime.'],
            'FISCAL_PRINTERS.DEVICE.rounding_preview' => ['Anteprima arrotondamento 5 centesimi', '5-Rappen rounding preview', 'Vorschau der 5-Rappen-Rundung', 'Aperçu de l’arrondi à 5 centimes'],
            'FISCAL_PRINTERS.DEVICE.rounding_sample' => ['Importo in contanti di prova', 'Sample cash amount', 'Beispiel-Barbetrag', 'Montant espèces d’essai'],
            'FISCAL_PRINTERS.DEVICE.status_report' => ['Stato del dispositivo', 'Device status', 'Gerätestatus', 'État de l’appareil'],
            'FISCAL_PRINTERS.DEVICE.terminal_config' => ['Terminale di pagamento EFT/POS', 'EFT/POS payment terminal', 'EFT/POS-Zahlungsterminal', 'Terminal de paiement TPE'],
            'FISCAL_PRINTERS.DEVICE.vat_key' => ['Aliquota / natura', 'Rate / nature', 'Satz / Art', 'Taux / nature'],
            'FISCAL_PRINTERS.DEVICE.vat_mapping' => ['Reparti IVA', 'VAT departments', 'MWST-Abteilungen', 'Rayons TVA'],
            'FISCAL_PRINTERS.DEVICE.vat_mapping_hint' => ['Associa ogni aliquota e natura IVA al reparto programmato sul registratore telematico. I numeri devono essere diversi.', 'Map every VAT rate and nature to the department programmed on the telematic register. The numbers must be different.', 'Ordnen Sie jedem MWST-Satz und jeder Art die im Registrierkassensystem programmierte Abteilung zu. Die Nummern müssen verschieden sein.', 'Associez chaque taux et nature de TVA au rayon programmé sur le registre télématique. Les numéros doivent être différents.'],
            'FISCAL_PRINTERS.STATUS.checked_at' => ['Verificato il', 'Checked at', 'Geprüft am', 'Vérifié le'],
            'FISCAL_PRINTERS.STATUS.firmware' => ['Firmware', 'Firmware', 'Firmware', 'Micrologiciel'],
            'FISCAL_PRINTERS.STATUS.memory' => ['Memoria fiscale utilizzata', 'Fiscal memory used', 'Belegter Fiskalspeicher', 'Mémoire fiscale utilisée'],
            'FISCAL_PRINTERS.STATUS.no' => ['No', 'No', 'Nein', 'Non'],
            'FISCAL_PRINTERS.STATUS.paper' => ['Carta', 'Paper', 'Papier', 'Papier'],
            'FISCAL_PRINTERS.STATUS.paper_ok' => ['Presente', 'Available', 'Vorhanden', 'Disponible'],
            'FISCAL_PRINTERS.STATUS.paper_out' => ['Esaurita', 'Out of paper', 'Leer', 'Épuisé'],
            'FISCAL_PRINTERS.STATUS.pending_dates' => ['Chiusure Z in sospeso', 'Pending Z closures', 'Ausstehende Z-Abschlüsse', 'Clôtures Z en attente'],
            'FISCAL_PRINTERS.STATUS.transport' => ['Trasporto', 'Transport', 'Übertragung', 'Transport'],
            'FISCAL_PRINTERS.STATUS.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'FISCAL_PRINTERS.STATUS.z_required' => ['Chiusura Z necessaria', 'Z closure required', 'Z-Abschluss erforderlich', 'Clôture Z requise'],
            'FISCAL_PRINTERS.ERR.address_required' => ['Indica l’indirizzo IP o la porta seriale.', 'Enter the IP address or the serial port.', 'IP-Adresse oder serielle Schnittstelle angeben.', 'Indiquez l’adresse IP ou le port série.'],
            'FISCAL_PRINTERS.ERR.mapping_invalid' => ['I reparti IVA devono essere numeri diversi da 1 a 99.', 'The VAT departments must be different numbers from 1 to 99.', 'Die MWST-Abteilungen müssen verschiedene Nummern von 1 bis 99 sein.', 'Les rayons TVA doivent être des numéros différents de 1 à 99.'],
            'FISCAL_PRINTERS.ERR.matricola_required' => ['La matricola RT è obbligatoria per le stampanti fiscali italiane.', 'The RT serial number is required for Italian fiscal printers.', 'Die RT-Seriennummer ist für italienische Fiskaldrucker erforderlich.', 'Le numéro de série RT est obligatoire pour les imprimantes fiscales italiennes.'],
            'FISCAL_PRINTERS.ERR.name_required' => ['Il nome è obbligatorio.', 'The name is required.', 'Der Name ist erforderlich.', 'Le nom est obligatoire.'],
            'FISCAL_PRINTERS.ERR.terminal_incomplete' => ['Indica l’ID o l’host del terminale di pagamento.', 'Enter the ID or the host of the payment terminal.', 'Terminal-ID oder Host des Zahlungsterminals angeben.', 'Indiquez l’ID ou l’hôte du terminal de paiement.'],
            'FISCAL_PRINTERS.ERR.uid_invalid' => ['UID-MWST non valido (formato CHE-123.456.789 MWST con cifra di controllo corretta).', 'Invalid UID-MWST (format CHE-123.456.789 MWST with a correct check digit).', 'Ungültige UID-MWST (Format CHE-123.456.789 MWST mit korrekter Prüfziffer).', 'UID-TVA invalide (format CHE-123.456.789 TVA avec chiffre de contrôle correct).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function checkout(): array
    {
        return [
            'FISCAL_PRINTERS.CHECKOUT.cash_tag' => ['Contanti', 'Cash', 'Bargeld', 'Espèces'],
            'FISCAL_PRINTERS.CHECKOUT.electronic_exact' => ['Elettronico (esatto)', 'Electronic (exact)', 'Elektronisch (exakt)', 'Électronique (exact)'],
            'FISCAL_PRINTERS.CHECKOUT.electronic_tag' => ['Pagamento elettronico', 'Electronic payment', 'Elektronische Zahlung', 'Paiement électronique'],
            'FISCAL_PRINTERS.CHECKOUT.emitted' => ['Scontrino fiscale emesso', 'Fiscal receipt emitted', 'Fiskalbeleg ausgestellt', 'Ticket fiscal émis'],
            'FISCAL_PRINTERS.CHECKOUT.exact_cash' => ['Contanti esatti', 'Exact cash', 'Exakter Barbetrag', 'Espèces exactes'],
            'FISCAL_PRINTERS.CHECKOUT.lottery_barcode' => ['Codice a barre lotteria', 'Lottery barcode', 'Lotterie-Barcode', 'Code-barres loterie'],
            'FISCAL_PRINTERS.CHECKOUT.lottery_ok' => ['Codice lotteria valido.', 'Valid lottery code.', 'Gültiger Lotteriecode.', 'Code loterie valide.'],
            'FISCAL_PRINTERS.CHECKOUT.lottery_placeholder' => ['8 caratteri, scansiona o incolla', '8 characters, scan or paste', '8 Zeichen, scannen oder einfügen', '8 caractères, scanner ou coller'],
            'FISCAL_PRINTERS.CHECKOUT.no_device' => ['Nessun dispositivo fiscale configurato.', 'No fiscal device is configured.', 'Es ist kein Fiskalgerät konfiguriert.', 'Aucun appareil fiscal n’est configuré.'],
            'FISCAL_PRINTERS.CHECKOUT.preview_title' => ['Anteprima dello scontrino', 'Receipt preview', 'Belegvorschau', 'Aperçu du ticket'],
            'FISCAL_PRINTERS.CHECKOUT.rounded_cash' => ['Contanti arrotondati', 'Rounded cash', 'Gerundeter Barbetrag', 'Espèces arrondies'],
            'FISCAL_PRINTERS.CHECKOUT.rounding_delta' => ['Arrotondamento', 'Rounding adjustment', 'Rundungsdifferenz', 'Écart d’arrondi'],
            'FISCAL_PRINTERS.CHECKOUT.rounding_title' => ['Arrotondamento 5 centesimi (CHF 0.05)', '5-Rappen rounding (CHF 0.05)', '5-Rappen-Rundung (CHF 0.05)', 'Arrondi à 5 centimes (CHF 0.05)'],
            'FISCAL_PRINTERS.CHECKOUT.scan_twint' => ['Scansiona il codice con l’app TWINT', 'Scan the code with the TWINT app', 'Code mit der TWINT-App scannen', 'Scannez le code avec l’app TWINT'],
            'FISCAL_PRINTERS.CHECKOUT.subtotal' => ['Totale esatto', 'Exact subtotal', 'Exakter Zwischenbetrag', 'Sous-total exact'],
            'FISCAL_PRINTERS.CHECKOUT.terminal_title' => ['Pagamento sul terminale EFT/POS', 'EFT/POS terminal payment', 'Zahlung am EFT/POS-Terminal', 'Paiement sur le terminal TPE'],
            'FISCAL_PRINTERS.CHECKOUT.title' => ['Cassa fiscale', 'Fiscal checkout', 'Fiskalkasse', 'Caisse fiscale'],
            'FISCAL_PRINTERS.ERR.lottery_invalid' => ['Il codice lotteria deve avere 8 caratteri maiuscoli o cifre.', 'The lottery code must have 8 uppercase letters or digits.', 'Der Lotteriecode muss aus 8 Grossbuchstaben oder Ziffern bestehen.', 'Le code loterie doit comporter 8 majuscules ou chiffres.'],
            'FISCAL_PRINTERS.ERR.lottery_needs_electronic' => ['La lotteria richiede un pagamento elettronico.', 'The lottery requires an electronic payment.', 'Die Lotterie erfordert eine elektronische Zahlung.', 'La loterie exige un paiement électronique.'],
            'FISCAL_PRINTERS.ERR.tax_id_invalid' => ['Codice fiscale (16 caratteri) o partita IVA (11 cifre) non valido.', 'Invalid codice fiscale (16 characters) or P.IVA (11 digits).', 'Ungültiger Codice fiscale (16 Zeichen) oder P.IVA (11 Ziffern).', 'Codice fiscale (16 caractères) ou P.IVA (11 chiffres) invalide.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function receiptsAndClosures(): array
    {
        return [
            'FISCAL_PRINTERS.CLOSURE.empty' => ['Nessuna chiusura nel periodo.', 'No closure in the period.', 'Kein Abschluss im Zeitraum.', 'Aucune clôture sur la période.'],
            'FISCAL_PRINTERS.CLOSURE.run_hint' => ['Esegue la chiusura Z del dispositivo, registra i corrispettivi e la prima nota.', 'Runs the Z closure of the device and posts the corrispettivi register and the journal entry.', 'Führt den Z-Abschluss des Geräts aus und bucht Tagesumsatzregister und Journalbuchung.', 'Exécute la clôture Z de l’appareil et enregistre le registre des recettes et l’écriture comptable.'],
            'FISCAL_PRINTERS.KPI.pending_transmissions' => ['Trasmissioni AdE in sospeso', 'Pending AdE transmissions', 'Ausstehende AdE-Übermittlungen', 'Transmissions AdE en attente'],
            'FISCAL_PRINTERS.KPI.total_cash' => ['Totale contanti', 'Total cash', 'Total Bargeld', 'Total espèces'],
            'FISCAL_PRINTERS.KPI.total_electronic' => ['Totale elettronico', 'Total electronic', 'Total elektronisch', 'Total électronique'],
            'FISCAL_PRINTERS.KPI.total_vat' => ['IVA totale', 'Total VAT', 'Total MWST', 'TVA totale'],
            'FISCAL_PRINTERS.LINK.journal' => ['Prima nota', 'Journal entry', 'Journalbuchung', 'Écriture comptable'],
            'FISCAL_PRINTERS.LINK.register' => ['Registro corrispettivi', 'Corrispettivi register', 'Tagesumsatzregister', 'Registre des recettes'],
            'FISCAL_PRINTERS.RECEIPT.empty' => ['Nessuno scontrino trovato.', 'No receipt found.', 'Kein Beleg gefunden.', 'Aucun ticket trouvé.'],
            'FISCAL_PRINTERS.RECEIPT.inspector' => ['Ispezione dello scontrino', 'Receipt inspector', 'Belegprüfung', 'Inspection du ticket'],
            'FISCAL_PRINTERS.RECEIPT.voided' => ['Annullato', 'Voided', 'Storniert', 'Annulé'],
            'FISCAL_PRINTERS.REVERSAL.reference_hint' => ['Il documento riporta i dati dello scontrino originale: matricola RT, data, numero di chiusura Z e numero documento.', 'The document carries the data of the original receipt: RT serial number, date, Z closure number and receipt number.', 'Das Dokument enthält die Daten des Originalbelegs: RT-Seriennummer, Datum, Z-Abschlussnummer und Belegnummer.', 'Le document reprend les données du ticket d’origine : numéro de série RT, date, numéro de clôture Z et numéro de ticket.'],
            'FISCAL_PRINTERS.REVERSAL.return_title' => ['Reso (documento commerciale di reso)', 'Return (return commercial document)', 'Rückgabe (Rückgabe-Handelsdokument)', 'Retour (document commercial de retour)'],
            'FISCAL_PRINTERS.REVERSAL.void_title' => ['Annullo dello scontrino', 'Void the receipt', 'Beleg stornieren', 'Annuler le ticket'],
            'FISCAL_PRINTERS.INSPECTOR.empty' => ['Nessun dato.', 'No data.', 'Keine Daten.', 'Aucune donnée.'],
            'FISCAL_PRINTERS.INSPECTOR.format' => ['Formato', 'Format', 'Format', 'Format'],
            'FISCAL_PRINTERS.INSPECTOR.request' => ['Richiesta al dispositivo', 'Request to the device', 'Anfrage an das Gerät', 'Requête à l’appareil'],
            'FISCAL_PRINTERS.INSPECTOR.response' => ['Risposta del dispositivo', 'Device response', 'Antwort des Geräts', 'Réponse de l’appareil'],
            'FISCAL_PRINTERS.VATTABLE.department' => ['Reparto', 'Department', 'Abteilung', 'Rayon'],
            'FISCAL_PRINTERS.VATTABLE.gross' => ['Lordo', 'Gross', 'Brutto', 'Brut'],
            'FISCAL_PRINTERS.VATTABLE.net' => ['Netto', 'Net', 'Netto', 'Net'],
            'FISCAL_PRINTERS.VATTABLE.rate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'FISCAL_PRINTERS.VATTABLE.total' => ['Totale', 'Total', 'Total', 'Total'],
            'FISCAL_PRINTERS.VATTABLE.vat' => ['IVA / MWST', 'VAT / MWST', 'MWST', 'TVA'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'FISCAL_PRINTERS.MSG.connection_failed' => ['Dispositivo non raggiungibile.', 'Device not reachable.', 'Gerät nicht erreichbar.', 'Appareil injoignable.'],
            'FISCAL_PRINTERS.MSG.connection_ok' => ['Dispositivo raggiungibile.', 'Device reachable.', 'Gerät erreichbar.', 'Appareil joignable.'],
            'FISCAL_PRINTERS.MSG.device_deleted' => ['Dispositivo eliminato.', 'Device deleted.', 'Gerät gelöscht.', 'Appareil supprimé.'],
            'FISCAL_PRINTERS.MSG.device_saved' => ['Dispositivo salvato.', 'Device saved.', 'Gerät gespeichert.', 'Appareil enregistré.'],
            'FISCAL_PRINTERS.MSG.receipt_emitted' => ['Scontrino fiscale emesso.', 'Fiscal receipt emitted.', 'Fiskalbeleg ausgestellt.', 'Ticket fiscal émis.'],
            'FISCAL_PRINTERS.MSG.receipt_returned' => ['Reso registrato.', 'Return recorded.', 'Rückgabe erfasst.', 'Retour enregistré.'],
            'FISCAL_PRINTERS.MSG.receipt_voided' => ['Scontrino annullato.', 'Receipt voided.', 'Beleg storniert.', 'Ticket annulé.'],
            'FISCAL_PRINTERS.MSG.transmission_retried' => ['Trasmissione ripetuta.', 'Transmission retried.', 'Übermittlung wiederholt.', 'Transmission relancée.'],
            'FISCAL_PRINTERS.MSG.z_closure_done' => ['Chiusura Z eseguita.', 'Z closure completed.', 'Z-Abschluss ausgeführt.', 'Clôture Z effectuée.'],
        ];
    }
}
