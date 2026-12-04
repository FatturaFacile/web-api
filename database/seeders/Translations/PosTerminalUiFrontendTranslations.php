<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the omnichannel POS terminal (Mod 085): navigation and page titles, the terminal (shift gate, product grid, cart,
 * customers, split payments, receipt, parked carts, cash drawer, X report, blind Z closure), the customer-facing screen, the sync
 * indicator and the management pages (terminals and Z report history).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (SDI, PEC, AVS, QR-Bill, IBAN, P/IVA, CF, TWINT, MWST, UID) stay untranslated. Placeholders are
 * written {name}. The enumeration labels are the POSTERMINAL.V.* keys; the texts of the API come from lang/*\/pos_terminal.php.
 */
final class PosTerminalUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::values(),
            self::gate(),
            self::grid(),
            self::cart(),
            self::customer(),
            self::payment(),
            self::receipt(),
            self::parking(),
            self::drawer(),
            self::reports(),
            self::closing(),
            self::display(),
            self::sync(),
            self::management(),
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
            'NAV.POS_TERMINAL' => ['Terminale POS', 'POS terminal', 'Kassenterminal', 'Terminal de caisse'],
            'NAV.POS_TERMINALS' => ['Terminali e impostazioni POS', 'POS terminals and settings', 'Terminals und Einstellungen', 'Terminaux et paramètres'],
            'NAV.POS_Z_REPORTS' => ['Storico chiusure Z', 'Z report history', 'Z-Bericht-Verlauf', 'Historique des rapports Z'],
            'PAGE_TITLE.POS_TERMINAL' => ['Terminale POS omnicanale', 'Omnichannel POS terminal', 'Omnichannel-Kassenterminal', 'Terminal de caisse omnicanal'],
            'PAGE_TITLE.POS_CUSTOMER_DISPLAY' => ['Display cliente', 'Customer display', 'Kundendisplay', 'Écran client'],
            'PAGE_TITLE.POS_TERMINALS' => ['Terminali POS', 'POS terminals', 'Kassenterminals', 'Terminaux de caisse'],
            'PAGE_TITLE.POS_Z_REPORTS' => ['Storico chiusure Z', 'Z report history', 'Z-Bericht-Verlauf', 'Historique des rapports Z'],
        ];
    }

    /**
     * Labels of the enumeration values (POSTERMINAL.V.<enum>.<value>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'POSTERMINAL.V.tender_type.cash' => ['Contanti', 'Cash', 'Bargeld', 'Espèces'],
            'POSTERMINAL.V.tender_type.card_eft' => ['Carta / EFT', 'Card / EFT', 'Karte / EFT', 'Carte / EFT'],
            'POSTERMINAL.V.tender_type.twint' => ['TWINT', 'TWINT', 'TWINT', 'TWINT'],
            'POSTERMINAL.V.tender_type.gift_card' => ['Carta regalo', 'Gift card', 'Geschenkkarte', 'Carte cadeau'],
            'POSTERMINAL.V.tender_type.loyalty_points' => ['Punti fedeltà', 'Loyalty points', 'Treuepunkte', 'Points de fidélité'],
            'POSTERMINAL.V.tender_type.customer_account' => ['Conto cliente', 'Customer account', 'Kundenkonto', 'Compte client'],
            'POSTERMINAL.V.document_type.receipt' => ['Scontrino', 'Receipt', 'Kassenbon', 'Ticket de caisse'],
            'POSTERMINAL.V.document_type.fattura_pa' => ['Fattura elettronica', 'Electronic invoice', 'Elektronische Rechnung', 'Facture électronique'],
            'POSTERMINAL.V.document_type.swiss_qr_bill' => ['Fattura QR-Bill', 'QR-Bill invoice', 'QR-Rechnung', 'Facture QR-Bill'],
            'POSTERMINAL.V.document_type.documento_commerciale' => ['Documento commerciale', 'Commercial document', 'Handelsdokument', 'Document commercial'],
            'POSTERMINAL.V.cash_movement_type.cash_in' => ['Versamento in cassa', 'Cash in', 'Einlage', 'Entrée de caisse'],
            'POSTERMINAL.V.cash_movement_type.cash_out' => ['Prelievo dalla cassa', 'Cash out', 'Entnahme', 'Sortie de caisse'],
            'POSTERMINAL.V.cash_movement_type.safe_drop' => ['Versamento in cassaforte', 'Safe drop', 'Tresoreinlage', 'Dépôt au coffre'],
            'POSTERMINAL.V.connection.online' => ['Online', 'Online', 'Online', 'En ligne'],
            'POSTERMINAL.V.connection.offline' => ['Offline', 'Offline', 'Offline', 'Hors ligne'],
            'POSTERMINAL.V.connection.syncing' => ['Sincronizzazione', 'Syncing', 'Synchronisierung', 'Synchronisation'],
            'POSTERMINAL.V.issue.conflict' => ['Conflitto', 'Conflict', 'Konflikt', 'Conflit'],
            'POSTERMINAL.V.issue.failed' => ['Invio non riuscito', 'Sync failed', 'Übertragung fehlgeschlagen', 'Échec de l’envoi'],
            'POSTERMINAL.V.conflict.insufficient_stock' => ['Giacenza insufficiente', 'Insufficient stock', 'Ungenügender Bestand', 'Stock insuffisant'],
            'POSTERMINAL.V.conflict.serial_unavailable' => ['Seriale non disponibile', 'Serial number unavailable', 'Seriennummer nicht verfügbar', 'Numéro de série indisponible'],
            'POSTERMINAL.V.conflict.gift_card_balance' => ['Saldo carta regalo insufficiente', 'Insufficient gift card balance', 'Geschenkkartenguthaben ungenügend', 'Solde de carte cadeau insuffisant'],
            'POSTERMINAL.V.variance.balanced' => ['Cassa in pari', 'Balanced', 'Ausgeglichen', 'Équilibrée'],
            'POSTERMINAL.V.variance.over' => ['Eccedenza', 'Over', 'Überschuss', 'Excédent'],
            'POSTERMINAL.V.variance.short' => ['Ammanco', 'Short', 'Fehlbetrag', 'Manquant'],
            'POSTERMINAL.V.rounding_mode.none' => ['Nessun arrotondamento', 'No rounding', 'Keine Rundung', 'Aucun arrondi'],
            'POSTERMINAL.V.rounding_mode.chf_005' => ['0.05 CHF (contanti)', '0.05 CHF (cash)', '0.05 CHF (Bargeld)', '0.05 CHF (espèces)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function gate(): array
    {
        return [
            'POSTERMINAL.UI.header.title' => ['Terminale POS', 'POS terminal', 'Kassenterminal', 'Terminal de caisse'],
            'POSTERMINAL.UI.header.customerDisplay' => ['Display cliente', 'Customer display', 'Kundendisplay', 'Écran client'],
            'POSTERMINAL.UI.header.drawer' => ['Cassetto', 'Drawer', 'Kassenschublade', 'Tiroir-caisse'],
            'POSTERMINAL.UI.header.xReport' => ['Rapporto X', 'X report', 'X-Bericht', 'Rapport X'],
            'POSTERMINAL.UI.header.parked' => ['In sospeso', 'Parked', 'Geparkt', 'En attente'],
            'POSTERMINAL.UI.header.closeShift' => ['Chiudi turno', 'Close shift', 'Schicht schliessen', 'Clôturer le poste'],
            'POSTERMINAL.UI.header.exit' => ['Esci dal POS', 'Exit POS', 'Kasse verlassen', 'Quitter la caisse'],
            'POSTERMINAL.UI.numpad.label' => ['Tastierino numerico', 'Numeric keypad', 'Zahlenblock', 'Pavé numérique'],
            'POSTERMINAL.UI.numpad.backspace' => ['Cancella ultima cifra', 'Delete last digit', 'Letzte Ziffer löschen', 'Effacer le dernier chiffre'],
            'POSTERMINAL.UI.numpad.clear' => ['Azzera', 'Clear', 'Löschen', 'Effacer'],
            'POSTERMINAL.UI.numpad.ok' => ['OK', 'OK', 'OK', 'OK'],
            'POSTERMINAL.UI.gate.chooseTerminal' => ['Scegli il terminale', 'Choose a terminal', 'Terminal wählen', 'Choisir un terminal'],
            'POSTERMINAL.UI.gate.cachedTerminals' => ['Terminali caricati dalla memoria del dispositivo: server non raggiungibile.', 'Terminals loaded from this device: the server cannot be reached.', 'Terminals vom Gerät geladen: Server nicht erreichbar.', 'Terminaux chargés depuis l’appareil : serveur injoignable.'],
            'POSTERMINAL.UI.gate.noTerminals' => ['Nessun terminale attivo disponibile.', 'No active terminal available.', 'Kein aktives Terminal verfügbar.', 'Aucun terminal actif disponible.'],
            'POSTERMINAL.UI.gate.shiftOpen' => ['Turno aperto', 'Shift open', 'Schicht offen', 'Poste ouvert'],
            'POSTERMINAL.UI.gate.openShiftTitle' => ['Apertura turno', 'Open shift', 'Schicht eröffnen', 'Ouverture du poste'],
            'POSTERMINAL.UI.gate.openingFloat' => ['Fondo cassa iniziale', 'Opening cash float', 'Anfangsbestand der Kasse', 'Fonds de caisse initial'],
            'POSTERMINAL.UI.gate.openShift' => ['Apri turno', 'Open shift', 'Schicht eröffnen', 'Ouvrir le poste'],
            'POSTERMINAL.UI.gate.changeTerminal' => ['Cambia terminale', 'Change terminal', 'Terminal wechseln', 'Changer de terminal'],
            'POSTERMINAL.UI.gate.refreshCatalog' => ['Aggiorna catalogo', 'Refresh catalog', 'Katalog aktualisieren', 'Actualiser le catalogue'],
            'POSTERMINAL.UI.gate.needsOnline' => ['Per aprire un turno serve la connessione. Un turno già aperto può essere ripreso anche offline.', 'A connection is required to open a shift. A shift that is already open can be resumed offline.', 'Zum Eröffnen einer Schicht ist eine Verbindung nötig. Eine bereits offene Schicht kann auch offline fortgesetzt werden.', 'Une connexion est nécessaire pour ouvrir un poste. Un poste déjà ouvert peut être repris hors ligne.'],
            'POSTERMINAL.UI.gate.noCatalog' => ['Nessun catalogo disponibile su questo dispositivo: collegati almeno una volta per scaricarlo.', 'No catalog is available on this device: connect at least once to download it.', 'Auf diesem Gerät ist kein Katalog vorhanden: Verbinden Sie sich mindestens einmal, um ihn zu laden.', 'Aucun catalogue n’est disponible sur cet appareil : connectez-vous au moins une fois pour le télécharger.'],
            'POSTERMINAL.UI.gate.openFailed' => ['Impossibile aprire il turno.', 'The shift could not be opened.', 'Die Schicht konnte nicht eröffnet werden.', 'Impossible d’ouvrir le poste.'],
            'POSTERMINAL.UI.gate.catalogRefreshed' => ['Catalogo aggiornato.', 'Catalog refreshed.', 'Katalog aktualisiert.', 'Catalogue actualisé.'],
            'POSTERMINAL.UI.gate.catalogFailed' => ['Impossibile aggiornare il catalogo.', 'The catalog could not be refreshed.', 'Der Katalog konnte nicht aktualisiert werden.', 'Impossible d’actualiser le catalogue.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function grid(): array
    {
        return [
            'POSTERMINAL.UI.grid.search' => ['Cerca o scansiona', 'Search or scan', 'Suchen oder scannen', 'Rechercher ou scanner'],
            'POSTERMINAL.UI.grid.searchPlaceholder' => ['Codice a barre, SKU o nome (F2)', 'Barcode, SKU or name (F2)', 'Barcode, SKU oder Name (F2)', 'Code-barres, SKU ou nom (F2)'],
            'POSTERMINAL.UI.grid.categories' => ['Categorie', 'Categories', 'Kategorien', 'Catégories'],
            'POSTERMINAL.UI.grid.allCategories' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'POSTERMINAL.UI.grid.empty' => ['Nessun prodotto trovato.', 'No product found.', 'Kein Artikel gefunden.', 'Aucun article trouvé.'],
            'POSTERMINAL.UI.grid.outOfStock' => ['Esaurito', 'Out of stock', 'Nicht an Lager', 'Rupture de stock'],
            'POSTERMINAL.UI.grid.stock' => ['Disp. {qty}', 'Stock {qty}', 'Bestand {qty}', 'Stock {qty}'],
            'POSTERMINAL.UI.grid.notFound' => ['Prodotto non trovato nel catalogo.', 'Product not found in the catalog.', 'Artikel im Katalog nicht gefunden.', 'Article introuvable dans le catalogue.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cart(): array
    {
        return [
            'POSTERMINAL.UI.cart.noCustomer' => ['Cliente (F4)', 'Customer (F4)', 'Kunde (F4)', 'Client (F4)'],
            'POSTERMINAL.UI.cart.offlineCustomer' => ['Da sincronizzare', 'Not synced yet', 'Noch nicht synchronisiert', 'Pas encore synchronisé'],
            'POSTERMINAL.UI.cart.removeCustomer' => ['Rimuovi cliente', 'Remove customer', 'Kunde entfernen', 'Retirer le client'],
            'POSTERMINAL.UI.cart.label' => ['Tavolo / nota', 'Table / note', 'Tisch / Notiz', 'Table / note'],
            'POSTERMINAL.UI.cart.documentType' => ['Tipo di documento', 'Document type', 'Belegart', 'Type de document'],
            'POSTERMINAL.UI.cart.empty' => ['Il carrello è vuoto. Scansiona o seleziona un prodotto.', 'The cart is empty. Scan or pick a product.', 'Der Warenkorb ist leer. Artikel scannen oder wählen.', 'Le panier est vide. Scannez ou choisissez un article.'],
            'POSTERMINAL.UI.cart.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'POSTERMINAL.UI.cart.priceOverridden' => ['Prezzo modificato', 'Price changed', 'Preis geändert', 'Prix modifié'],
            'POSTERMINAL.UI.cart.remove' => ['Rimuovi riga', 'Remove line', 'Zeile entfernen', 'Retirer la ligne'],
            'POSTERMINAL.UI.cart.field.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'POSTERMINAL.UI.cart.field.discount' => ['Sconto %', 'Discount %', 'Rabatt %', 'Remise %'],
            'POSTERMINAL.UI.cart.field.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'POSTERMINAL.UI.cart.resetPrice' => ['Ripristina prezzo', 'Reset price', 'Preis zurücksetzen', 'Rétablir le prix'],
            'POSTERMINAL.UI.cart.apply' => ['Applica', 'Apply', 'Übernehmen', 'Appliquer'],
            'POSTERMINAL.UI.cart.subtotal' => ['Imponibile', 'Subtotal', 'Zwischensumme', 'Sous-total'],
            'POSTERMINAL.UI.cart.vat' => ['IVA {rate}%', 'VAT {rate}%', 'MWST {rate}%', 'TVA {rate}%'],
            'POSTERMINAL.UI.cart.total' => ['Totale', 'Total', 'Total', 'Total'],
            'POSTERMINAL.UI.cart.rounding' => ['Arrotondamento 0.05', '0.05 rounding', 'Rundung 0.05', 'Arrondi 0.05'],
            'POSTERMINAL.UI.cart.toPay' => ['Da pagare', 'To pay', 'Zu bezahlen', 'À payer'],
            'POSTERMINAL.UI.cart.park' => ['Sospendi (F8)', 'Park (F8)', 'Parken (F8)', 'Mettre en attente (F8)'],
            'POSTERMINAL.UI.cart.clear' => ['Svuota', 'Clear', 'Leeren', 'Vider'],
            'POSTERMINAL.UI.cart.quickCash' => ['Contanti rapidi (F12)', 'Quick cash (F12)', 'Schnell bar (F12)', 'Espèces rapides (F12)'],
            'POSTERMINAL.UI.cart.pay' => ['Paga (F9)', 'Pay (F9)', 'Bezahlen (F9)', 'Payer (F9)'],
            'POSTERMINAL.UI.issue.customer_required' => ['Per questo documento serve un cliente.', 'This document needs a customer.', 'Für diesen Beleg ist ein Kunde nötig.', 'Ce document nécessite un client.'],
            'POSTERMINAL.UI.issue.fiscal_id_required' => ['Il cliente deve avere P/IVA o CF.', 'The customer needs a P/IVA or CF.', 'Der Kunde braucht eine P/IVA oder CF.', 'Le client doit avoir une P/IVA ou un CF.'],
            'POSTERMINAL.UI.issue.sdi_or_pec_required' => ['Il cliente deve avere un codice SDI o una PEC.', 'The customer needs an SDI code or a PEC.', 'Der Kunde braucht einen SDI-Code oder eine PEC.', 'Le client doit avoir un code SDI ou une PEC.'],
            'POSTERMINAL.UI.issue.address_required' => ['Il cliente deve avere un indirizzo.', 'The customer needs an address.', 'Der Kunde braucht eine Adresse.', 'Le client doit avoir une adresse.'],
            'POSTERMINAL.UI.issue.uid_required' => ['Il cliente deve avere il numero UID/MWST.', 'The customer needs a UID/MWST number.', 'Der Kunde braucht eine UID/MWST-Nummer.', 'Le client doit avoir un numéro IDE/TVA.'],
            'POSTERMINAL.UI.lot.titleLot' => ['Scegli il lotto', 'Choose the lot', 'Charge wählen', 'Choisir le lot'],
            'POSTERMINAL.UI.lot.titleSerial' => ['Scegli il numero di serie', 'Choose the serial number', 'Seriennummer wählen', 'Choisir le numéro de série'],
            'POSTERMINAL.UI.lot.searchSerial' => ['Cerca numero di serie', 'Search serial number', 'Seriennummer suchen', 'Rechercher un numéro de série'],
            'POSTERMINAL.UI.lot.expires' => ['Scade il', 'Expires', 'Läuft ab am', 'Expire le'],
            'POSTERMINAL.UI.lot.available' => ['{qty} disponibili', '{qty} available', '{qty} verfügbar', '{qty} disponibles'],
            'POSTERMINAL.UI.lot.none' => ['Nessun lotto o seriale disponibile.', 'No lot or serial number available.', 'Keine Charge oder Seriennummer verfügbar.', 'Aucun lot ni numéro de série disponible.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function customer(): array
    {
        return [
            'POSTERMINAL.UI.customer.title' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'POSTERMINAL.UI.customer.search' => ['Cerca per nome, P/IVA, CF o e-mail', 'Search by name, P/IVA, CF or e-mail', 'Suche nach Name, P/IVA, CF oder E-Mail', 'Rechercher par nom, P/IVA, CF ou e-mail'],
            'POSTERMINAL.UI.customer.noResults' => ['Nessun cliente trovato.', 'No customer found.', 'Kein Kunde gefunden.', 'Aucun client trouvé.'],
            'POSTERMINAL.UI.customer.new' => ['Nuovo cliente', 'New customer', 'Neuer Kunde', 'Nouveau client'],
            'POSTERMINAL.UI.customer.company' => ['Azienda', 'Company', 'Firma', 'Entreprise'],
            'POSTERMINAL.UI.customer.person' => ['Persona', 'Person', 'Person', 'Personne'],
            'POSTERMINAL.UI.customer.companyName' => ['Ragione sociale', 'Company name', 'Firmenname', 'Raison sociale'],
            'POSTERMINAL.UI.customer.firstName' => ['Nome', 'First name', 'Vorname', 'Prénom'],
            'POSTERMINAL.UI.customer.lastName' => ['Cognome', 'Last name', 'Nachname', 'Nom'],
            'POSTERMINAL.UI.customer.vatNumber' => ['P/IVA', 'P/IVA', 'P/IVA', 'P/IVA'],
            'POSTERMINAL.UI.customer.fiscalCode' => ['CF', 'CF', 'CF', 'CF'],
            'POSTERMINAL.UI.customer.sdiCode' => ['Codice SDI', 'SDI code', 'SDI-Code', 'Code SDI'],
            'POSTERMINAL.UI.customer.pec' => ['PEC', 'PEC', 'PEC', 'PEC'],
            'POSTERMINAL.UI.customer.uidNumber' => ['UID / MWST', 'UID / MWST', 'UID / MWST', 'UID / MWST'],
            'POSTERMINAL.UI.customer.address' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'POSTERMINAL.UI.customer.email' => ['E-mail', 'E-mail', 'E-Mail', 'E-mail'],
            'POSTERMINAL.UI.customer.offlineNote' => ['Sei offline: il cliente viene salvato su questo dispositivo e creato sul server alla sincronizzazione.', 'You are offline: the customer is saved on this device and created on the server when it syncs.', 'Sie sind offline: Der Kunde wird auf dem Gerät gespeichert und bei der Synchronisierung auf dem Server angelegt.', 'Vous êtes hors ligne : le client est enregistré sur l’appareil et créé sur le serveur à la synchronisation.'],
            'POSTERMINAL.UI.customer.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'POSTERMINAL.UI.customer.save' => ['Salva e seleziona', 'Save and select', 'Speichern und wählen', 'Enregistrer et sélectionner'],
            'POSTERMINAL.UI.customer.saveFailed' => ['Impossibile salvare il cliente.', 'The customer could not be saved.', 'Der Kunde konnte nicht gespeichert werden.', 'Impossible d’enregistrer le client.'],
            'POSTERMINAL.UI.customer.err.name' => ['Indica il nome o la ragione sociale.', 'Enter the name or company name.', 'Name oder Firmenname angeben.', 'Indiquez le nom ou la raison sociale.'],
            'POSTERMINAL.UI.customer.err.vat' => ['P/IVA non valida (11 cifre).', 'Invalid P/IVA (11 digits).', 'Ungültige P/IVA (11 Ziffern).', 'P/IVA invalide (11 chiffres).'],
            'POSTERMINAL.UI.customer.err.fiscal_code' => ['CF non valido.', 'Invalid CF.', 'Ungültiger CF.', 'CF invalide.'],
            'POSTERMINAL.UI.customer.err.fiscal_id_required' => ['Indica P/IVA o CF.', 'Enter a P/IVA or CF.', 'P/IVA oder CF angeben.', 'Indiquez une P/IVA ou un CF.'],
            'POSTERMINAL.UI.customer.err.sdi' => ['Il codice SDI ha 7 caratteri.', 'The SDI code has 7 characters.', 'Der SDI-Code hat 7 Zeichen.', 'Le code SDI comporte 7 caractères.'],
            'POSTERMINAL.UI.customer.err.pec' => ['PEC non valida.', 'Invalid PEC.', 'Ungültige PEC.', 'PEC invalide.'],
            'POSTERMINAL.UI.customer.err.uid' => ['Numero UID/MWST non valido (CHE-123.456.789).', 'Invalid UID/MWST number (CHE-123.456.789).', 'Ungültige UID/MWST-Nummer (CHE-123.456.789).', 'Numéro IDE/TVA invalide (CHE-123.456.789).'],
            'POSTERMINAL.UI.customer.err.address' => ['Indica l’indirizzo.', 'Enter the address.', 'Adresse angeben.', 'Indiquez l’adresse.'],
            'POSTERMINAL.UI.customer.err.email' => ['E-mail non valida.', 'Invalid e-mail.', 'Ungültige E-Mail-Adresse.', 'Adresse e-mail invalide.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function payment(): array
    {
        return [
            'POSTERMINAL.UI.pay.title' => ['Pagamento', 'Payment', 'Zahlung', 'Paiement'],
            'POSTERMINAL.UI.pay.total' => ['Totale', 'Total', 'Total', 'Total'],
            'POSTERMINAL.UI.pay.rounding' => ['Arrotondamento contanti', 'Cash rounding', 'Bargeldrundung', 'Arrondi des espèces'],
            'POSTERMINAL.UI.pay.paid' => ['Pagato', 'Paid', 'Bezahlt', 'Payé'],
            'POSTERMINAL.UI.pay.remaining' => ['Resto da pagare', 'Remaining', 'Restbetrag', 'Reste à payer'],
            'POSTERMINAL.UI.pay.change' => ['Resto', 'Change', 'Rückgeld', 'Monnaie à rendre'],
            'POSTERMINAL.UI.pay.removeTender' => ['Rimuovi pagamento', 'Remove tender', 'Zahlung entfernen', 'Retirer le paiement'],
            'POSTERMINAL.UI.pay.unverified' => ['Da verificare', 'Unverified', 'Ungeprüft', 'Non vérifié'],
            'POSTERMINAL.UI.pay.overpaid' => ['I pagamenti non in contanti superano l’importo dovuto.', 'Non-cash tenders exceed the amount due.', 'Unbare Zahlungen übersteigen den Betrag.', 'Les paiements non espèces dépassent le montant dû.'],
            'POSTERMINAL.UI.pay.giftUnverifiedWarning' => ['Carta regalo non verificata: il saldo sarà controllato dal server alla sincronizzazione.', 'Gift card not verified: the server checks the balance when the sale is synced.', 'Geschenkkarte nicht geprüft: Der Server prüft das Guthaben bei der Synchronisierung.', 'Carte cadeau non vérifiée : le serveur contrôlera le solde à la synchronisation.'],
            'POSTERMINAL.UI.pay.confirm' => ['Conferma pagamento', 'Confirm payment', 'Zahlung bestätigen', 'Confirmer le paiement'],
            'POSTERMINAL.UI.pay.giftCode' => ['Codice carta regalo', 'Gift card code', 'Geschenkkartencode', 'Code de la carte cadeau'],
            'POSTERMINAL.UI.pay.lookup' => ['Verifica', 'Look up', 'Prüfen', 'Vérifier'],
            'POSTERMINAL.UI.pay.giftBalance' => ['Saldo:', 'Balance:', 'Guthaben:', 'Solde :'],
            'POSTERMINAL.UI.pay.giftOffline' => ['Sei offline: il codice viene accettato e validato dal server alla sincronizzazione.', 'You are offline: the code is accepted and validated by the server when it syncs.', 'Sie sind offline: Der Code wird akzeptiert und bei der Synchronisierung vom Server geprüft.', 'Vous êtes hors ligne : le code est accepté et validé par le serveur à la synchronisation.'],
            'POSTERMINAL.UI.pay.giftInactive' => ['La carta regalo non è attiva.', 'The gift card is not active.', 'Die Geschenkkarte ist nicht aktiv.', 'La carte cadeau n’est pas active.'],
            'POSTERMINAL.UI.pay.giftUnknown' => ['Carta regalo non trovata.', 'Gift card not found.', 'Geschenkkarte nicht gefunden.', 'Carte cadeau introuvable.'],
            'POSTERMINAL.UI.pay.loyaltyPoints' => ['{points} punti disponibili', '{points} points available', '{points} Punkte verfügbar', '{points} points disponibles'],
            'POSTERMINAL.UI.pay.enterPoints' => ['Digita i punti da riscattare.', 'Type the points to redeem.', 'Einzulösende Punkte eingeben.', 'Saisissez les points à utiliser.'],
            'POSTERMINAL.UI.pay.loyaltyUnavailable' => ['Punti fedeltà non disponibili per questo cliente.', 'Loyalty points are not available for this customer.', 'Treuepunkte sind für diesen Kunden nicht verfügbar.', 'Points de fidélité indisponibles pour ce client.'],
            'POSTERMINAL.UI.pay.reference' => ['Riferimento transazione (opzionale)', 'Transaction reference (optional)', 'Transaktionsreferenz (optional)', 'Référence de transaction (facultatif)'],
            'POSTERMINAL.UI.pay.fillRemaining' => ['Inserisci il resto', 'Fill the remaining amount', 'Restbetrag einsetzen', 'Saisir le reste'],
            'POSTERMINAL.UI.pay.addTender' => ['Aggiungi pagamento', 'Add tender', 'Zahlung hinzufügen', 'Ajouter le paiement'],
            'POSTERMINAL.UI.pay.failed' => ['Impossibile completare la vendita.', 'The sale could not be completed.', 'Der Verkauf konnte nicht abgeschlossen werden.', 'Impossible de finaliser la vente.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function receipt(): array
    {
        return [
            'POSTERMINAL.UI.receipt.title' => ['Vendita completata', 'Sale completed', 'Verkauf abgeschlossen', 'Vente terminée'],
            'POSTERMINAL.UI.receipt.change' => ['Resto', 'Change', 'Rückgeld', 'Monnaie'],
            'POSTERMINAL.UI.receipt.queued' => ['Vendita salvata offline: verrà inviata al server alla prossima connessione. Questa è la ricevuta locale.', 'Sale saved offline: it is sent to the server when the connection returns. This is the local receipt.', 'Verkauf offline gespeichert: Er wird bei der nächsten Verbindung an den Server gesendet. Dies ist der lokale Beleg.', 'Vente enregistrée hors ligne : elle sera envoyée au serveur au retour de la connexion. Ceci est le ticket local.'],
            'POSTERMINAL.UI.receipt.localRef' => ['Rif. locale', 'Local ref.', 'Lokale Ref.', 'Réf. locale'],
            'POSTERMINAL.UI.receipt.invoice' => ['Documento', 'Document', 'Beleg', 'Document'],
            'POSTERMINAL.UI.receipt.qrBill' => ['Apri la fattura con QR-Bill', 'Open the QR-Bill invoice', 'QR-Rechnung öffnen', 'Ouvrir la facture QR-Bill'],
            'POSTERMINAL.UI.receipt.print' => ['Stampa', 'Print', 'Drucken', 'Imprimer'],
            'POSTERMINAL.UI.receipt.newSale' => ['Nuova vendita', 'New sale', 'Neuer Verkauf', 'Nouvelle vente'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function parking(): array
    {
        return [
            'POSTERMINAL.UI.park.title' => ['Tavolo / nota', 'Table / note', 'Tisch / Notiz', 'Table / note'],
            'POSTERMINAL.UI.park.table' => ['Tavolo o cliente', 'Table or customer', 'Tisch oder Kunde', 'Table ou client'],
            'POSTERMINAL.UI.park.note' => ['Nota', 'Note', 'Notiz', 'Note'],
            'POSTERMINAL.UI.park.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'POSTERMINAL.UI.park.confirm' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'POSTERMINAL.UI.park.done' => ['Carrello sospeso.', 'Cart parked.', 'Warenkorb geparkt.', 'Panier mis en attente.'],
            'POSTERMINAL.UI.parked.title' => ['Carrelli sospesi', 'Parked carts', 'Geparkte Warenkörbe', 'Paniers en attente'],
            'POSTERMINAL.UI.parked.items' => ['righe', 'lines', 'Zeilen', 'lignes'],
            'POSTERMINAL.UI.parked.localOnly' => ['Solo su questo dispositivo', 'Only on this device', 'Nur auf diesem Gerät', 'Uniquement sur cet appareil'],
            'POSTERMINAL.UI.parked.resume' => ['Riprendi', 'Resume', 'Fortsetzen', 'Reprendre'],
            'POSTERMINAL.UI.parked.discard' => ['Scarta', 'Discard', 'Verwerfen', 'Supprimer'],
            'POSTERMINAL.UI.parked.discardConfirm' => ['Scartare questo carrello?', 'Discard this cart?', 'Diesen Warenkorb verwerfen?', 'Supprimer ce panier ?'],
            'POSTERMINAL.UI.parked.empty' => ['Nessun carrello sospeso.', 'No parked cart.', 'Kein geparkter Warenkorb.', 'Aucun panier en attente.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function drawer(): array
    {
        return [
            'POSTERMINAL.UI.drawer.title' => ['Cassetto contanti', 'Cash drawer', 'Kassenschublade', 'Tiroir-caisse'],
            'POSTERMINAL.UI.drawer.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'POSTERMINAL.UI.drawer.record' => ['Registra movimento', 'Record movement', 'Bewegung erfassen', 'Enregistrer le mouvement'],
            'POSTERMINAL.UI.drawer.history' => ['Ultimi movimenti', 'Recent movements', 'Letzte Bewegungen', 'Derniers mouvements'],
            'POSTERMINAL.UI.drawer.noMovements' => ['Nessun movimento in questo turno.', 'No movement in this shift.', 'Keine Bewegung in dieser Schicht.', 'Aucun mouvement dans ce poste.'],
            'POSTERMINAL.UI.drawer.pendingSync' => ['In attesa di invio', 'Waiting to sync', 'Wartet auf Übertragung', 'En attente d’envoi'],
            'POSTERMINAL.UI.drawer.recorded' => ['Movimento registrato.', 'Movement recorded.', 'Bewegung erfasst.', 'Mouvement enregistré.'],
            'POSTERMINAL.UI.drawer.failed' => ['Impossibile registrare il movimento.', 'The movement could not be recorded.', 'Die Bewegung konnte nicht erfasst werden.', 'Impossible d’enregistrer le mouvement.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reports(): array
    {
        return [
            'POSTERMINAL.UI.xreport.title' => ['Rapporto X (turno in corso)', 'X report (current shift)', 'X-Bericht (laufende Schicht)', 'Rapport X (poste en cours)'],
            'POSTERMINAL.UI.xreport.localNotice' => ['Rapporto locale approssimato: calcolato dalle vendite registrate su questo dispositivo perché il server non è raggiungibile.', 'Approximate local report: computed from the sales recorded on this device because the server cannot be reached.', 'Näherungsweiser lokaler Bericht: aus den auf diesem Gerät erfassten Verkäufen berechnet, da der Server nicht erreichbar ist.', 'Rapport local approximatif : calculé à partir des ventes enregistrées sur cet appareil car le serveur est injoignable.'],
            'POSTERMINAL.UI.xreport.generatedAt' => ['Generato il', 'Generated at', 'Erstellt am', 'Généré le'],
            'POSTERMINAL.UI.xreport.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'POSTERMINAL.UI.report.orders' => ['Vendite', 'Orders', 'Verkäufe', 'Ventes'],
            'POSTERMINAL.UI.report.net' => ['Imponibile', 'Net', 'Netto', 'Net'],
            'POSTERMINAL.UI.report.vat' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'POSTERMINAL.UI.report.rounding' => ['Arrotondamenti', 'Rounding', 'Rundungen', 'Arrondis'],
            'POSTERMINAL.UI.report.gross' => ['Totale lordo', 'Gross total', 'Bruttototal', 'Total brut'],
            'POSTERMINAL.UI.report.byTender' => ['Per mezzo di pagamento', 'By tender', 'Nach Zahlungsart', 'Par moyen de paiement'],
            'POSTERMINAL.UI.report.noSales' => ['Nessuna vendita.', 'No sales.', 'Keine Verkäufe.', 'Aucune vente.'],
            'POSTERMINAL.UI.report.vatBreakdown' => ['Riepilogo IVA', 'VAT breakdown', 'MWST-Übersicht', 'Récapitulatif TVA'],
            'POSTERMINAL.UI.report.rate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'POSTERMINAL.UI.report.cash' => ['Contanti', 'Cash', 'Bargeld', 'Espèces'],
            'POSTERMINAL.UI.report.cash_opening_cash_float' => ['Fondo cassa iniziale', 'Opening float', 'Anfangsbestand', 'Fonds de caisse initial'],
            'POSTERMINAL.UI.report.cash_cash_sales' => ['Vendite in contanti', 'Cash sales', 'Barverkäufe', 'Ventes en espèces'],
            'POSTERMINAL.UI.report.cash_cash_in' => ['Versamenti', 'Cash in', 'Einlagen', 'Entrées'],
            'POSTERMINAL.UI.report.cash_cash_out' => ['Prelievi', 'Cash out', 'Entnahmen', 'Sorties'],
            'POSTERMINAL.UI.report.cash_safe_drops' => ['Versamenti in cassaforte', 'Safe drops', 'Tresoreinlagen', 'Dépôts au coffre'],
            'POSTERMINAL.UI.report.cash_expected_closing_cash' => ['Contanti attesi', 'Expected cash', 'Erwartetes Bargeld', 'Espèces attendues'],
            'POSTERMINAL.UI.report.cash_counted_closing_cash' => ['Contanti contati', 'Counted cash', 'Gezähltes Bargeld', 'Espèces comptées'],
            'POSTERMINAL.UI.report.cash_cash_difference_amount' => ['Differenza di cassa', 'Cash variance', 'Kassendifferenz', 'Écart de caisse'],
            'POSTERMINAL.UI.report.print' => ['Stampa', 'Print', 'Drucken', 'Imprimer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function closing(): array
    {
        return [
            'POSTERMINAL.UI.closing.title' => ['Chiusura Z del turno', 'Z closure of the shift', 'Z-Abschluss der Schicht', 'Clôture Z du poste'],
            'POSTERMINAL.UI.closing.intro' => ['La chiusura blocca nuove vendite, conta il cassetto alla cieca e registra il turno in contabilità.', 'Closing blocks new sales, counts the drawer blind and posts the shift to the ledger.', 'Der Abschluss sperrt neue Verkäufe, zählt die Kasse blind und bucht die Schicht in die Buchhaltung.', 'La clôture bloque les nouvelles ventes, compte le tiroir à l’aveugle et comptabilise le poste.'],
            'POSTERMINAL.UI.closing.syncPending' => ['{count} operazioni non ancora inviate al server: sincronizza prima di chiudere.', '{count} operations not yet sent to the server: sync before closing.', '{count} Vorgänge noch nicht an den Server gesendet: vor dem Abschluss synchronisieren.', '{count} opérations pas encore envoyées au serveur : synchronisez avant de clôturer.'],
            'POSTERMINAL.UI.closing.begin' => ['Avvia la chiusura', 'Start closing', 'Abschluss starten', 'Démarrer la clôture'],
            'POSTERMINAL.UI.closing.beginFailed' => ['Impossibile avviare la chiusura.', 'Closing could not be started.', 'Der Abschluss konnte nicht gestartet werden.', 'Impossible de démarrer la clôture.'],
            'POSTERMINAL.UI.closing.blindNotice' => ['Chiusura alla cieca: l’importo atteso resta nascosto fino all’invio del conteggio.', 'Blind closure: the expected amount stays hidden until the count is submitted.', 'Blinder Abschluss: Der erwartete Betrag bleibt bis zur Übermittlung der Zählung verborgen.', 'Clôture à l’aveugle : le montant attendu reste masqué jusqu’à l’envoi du comptage.'],
            'POSTERMINAL.UI.closing.countDenominations' => ['Conta banconote e monete', 'Count notes and coins', 'Noten und Münzen zählen', 'Compter billets et pièces'],
            'POSTERMINAL.UI.closing.typeTotal' => ['Digita il totale', 'Type the total', 'Total eingeben', 'Saisir le total'],
            'POSTERMINAL.UI.closing.decrease' => ['Diminuisci', 'Decrease', 'Verringern', 'Diminuer'],
            'POSTERMINAL.UI.closing.increase' => ['Aumenta', 'Increase', 'Erhöhen', 'Augmenter'],
            'POSTERMINAL.UI.closing.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'POSTERMINAL.UI.closing.review' => ['Controlla il conteggio', 'Review the count', 'Zählung prüfen', 'Vérifier le comptage'],
            'POSTERMINAL.UI.closing.reviewIntro' => ['Contanti contati. Confermando, il turno viene chiuso e non è più modificabile.', 'Counted cash. Once confirmed, the shift is closed and can no longer be changed.', 'Gezähltes Bargeld. Nach der Bestätigung ist die Schicht geschlossen und nicht mehr änderbar.', 'Espèces comptées. Une fois confirmé, le poste est clôturé et ne peut plus être modifié.'],
            'POSTERMINAL.UI.closing.recount' => ['Riconta', 'Recount', 'Neu zählen', 'Recompter'],
            'POSTERMINAL.UI.closing.submit' => ['Chiudi turno e registra', 'Close shift and post', 'Schicht schliessen und buchen', 'Clôturer et comptabiliser'],
            'POSTERMINAL.UI.closing.closeFailed' => ['Impossibile chiudere il turno.', 'The shift could not be closed.', 'Die Schicht konnte nicht geschlossen werden.', 'Impossible de clôturer le poste.'],
            'POSTERMINAL.UI.closing.variance' => ['Differenza di cassa', 'Cash variance', 'Kassendifferenz', 'Écart de caisse'],
            'POSTERMINAL.UI.closing.expected' => ['Atteso', 'Expected', 'Erwartet', 'Attendu'],
            'POSTERMINAL.UI.closing.counted' => ['Contato', 'Counted', 'Gezählt', 'Compté'],
            'POSTERMINAL.UI.closing.posted' => ['Turno registrato in contabilità generale', 'Shift posted to the general ledger', 'Schicht in die Hauptbuchhaltung gebucht', 'Poste comptabilisé en comptabilité générale'],
            'POSTERMINAL.UI.closing.zReport' => ['Rapporto Z', 'Z report', 'Z-Bericht', 'Rapport Z'],
            'POSTERMINAL.UI.closing.done' => ['Fine', 'Done', 'Fertig', 'Terminer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function display(): array
    {
        return [
            'POSTERMINAL.UI.display.welcome' => ['Benvenuto', 'Welcome', 'Willkommen', 'Bienvenue'],
            'POSTERMINAL.UI.display.yourOrder' => ['Il suo ordine', 'Your order', 'Ihre Bestellung', 'Votre commande'],
            'POSTERMINAL.UI.display.discount' => ['Sconto', 'Discount', 'Rabatt', 'Remise'],
            'POSTERMINAL.UI.display.vat' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'POSTERMINAL.UI.display.total' => ['Totale', 'Total', 'Total', 'Total'],
            'POSTERMINAL.UI.display.toPay' => ['Da pagare', 'Amount due', 'Zu bezahlen', 'À payer'],
            'POSTERMINAL.UI.display.pay.cash' => ['Pagamento in contanti alla cassa', 'Please pay cash at the till', 'Bitte bar an der Kasse bezahlen', 'Veuillez payer en espèces à la caisse'],
            'POSTERMINAL.UI.display.pay.card_eft' => ['Segua le istruzioni sul terminale di pagamento', 'Please follow the instructions on the card terminal', 'Bitte folgen Sie den Anweisungen am Kartenterminal', 'Veuillez suivre les instructions du terminal de paiement'],
            'POSTERMINAL.UI.display.pay.twint' => ['Scansioni il codice con l’app TWINT', 'Scan the code with the TWINT app', 'Scannen Sie den Code mit der TWINT-App', 'Scannez le code avec l’app TWINT'],
            'POSTERMINAL.UI.display.pay.gift_card' => ['Pagamento con carta regalo', 'Paying with a gift card', 'Zahlung mit Geschenkkarte', 'Paiement par carte cadeau'],
            'POSTERMINAL.UI.display.pay.loyalty_points' => ['Pagamento con punti fedeltà', 'Paying with loyalty points', 'Zahlung mit Treuepunkten', 'Paiement par points de fidélité'],
            'POSTERMINAL.UI.display.pay.customer_account' => ['Addebito sul conto cliente', 'Charged to your account', 'Belastung auf Ihr Konto', 'Débit sur votre compte client'],
            'POSTERMINAL.UI.display.pay.qr_bill' => ['Scansioni il QR-Bill con la sua app bancaria', 'Scan the QR-Bill with your banking app', 'Scannen Sie die QR-Rechnung mit Ihrer Banking-App', 'Scannez la QR-Bill avec votre application bancaire'],
            'POSTERMINAL.UI.display.thanks' => ['Grazie e a presto!', 'Thank you, see you soon!', 'Vielen Dank und bis bald!', 'Merci et à bientôt !'],
            'POSTERMINAL.UI.display.change' => ['Il suo resto', 'Your change', 'Ihr Rückgeld', 'Votre monnaie'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sync(): array
    {
        return [
            'POSTERMINAL.UI.sync.title' => ['Stato della sincronizzazione', 'Sync status', 'Synchronisierungsstatus', 'État de la synchronisation'],
            'POSTERMINAL.UI.sync.syncNow' => ['Sincronizza ora', 'Sync now', 'Jetzt synchronisieren', 'Synchroniser maintenant'],
            'POSTERMINAL.UI.sync.pending' => ['{count} operazioni in coda', '{count} operations queued', '{count} Vorgänge in der Warteschlange', '{count} opérations en file d’attente'],
            'POSTERMINAL.UI.sync.lastSynced' => ['Ultima sincronizzazione:', 'Last synced:', 'Zuletzt synchronisiert:', 'Dernière synchronisation :'],
            'POSTERMINAL.UI.sync.issues' => ['Segnalazioni', 'Issues', 'Meldungen', 'Signalements'],
            'POSTERMINAL.UI.sync.noIssues' => ['Nessuna segnalazione.', 'No issues.', 'Keine Meldungen.', 'Aucun signalement.'],
            'POSTERMINAL.UI.sync.noDetails' => ['Nessun dettaglio disponibile.', 'No details available.', 'Keine Details verfügbar.', 'Aucun détail disponible.'],
            'POSTERMINAL.UI.sync.dismiss' => ['Nascondi segnalazione', 'Dismiss issue', 'Meldung ausblenden', 'Masquer le signalement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function management(): array
    {
        return [
            'POSTERMINAL.UI.terminals.title' => ['Terminali POS', 'POS terminals', 'Kassenterminals', 'Terminaux de caisse'],
            'POSTERMINAL.UI.terminals.subtitle' => ['Terminali, giurisdizione, scorciatoie e arrotondamenti', 'Terminals, jurisdiction, shortcuts and rounding', 'Terminals, Rechtsraum, Tastenkürzel und Rundung', 'Terminaux, juridiction, raccourcis et arrondis'],
            'POSTERMINAL.UI.terminals.new' => ['Nuovo terminale', 'New terminal', 'Neues Terminal', 'Nouveau terminal'],
            'POSTERMINAL.UI.terminals.openPos' => ['Apri il POS', 'Open the POS', 'Kasse öffnen', 'Ouvrir la caisse'],
            'POSTERMINAL.UI.terminals.zReports' => ['Storico chiusure Z', 'Z report history', 'Z-Bericht-Verlauf', 'Historique des rapports Z'],
            'POSTERMINAL.UI.terminals.code' => ['Codice', 'Code', 'Code', 'Code'],
            'POSTERMINAL.UI.terminals.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'POSTERMINAL.UI.terminals.jurisdiction' => ['Giurisdizione', 'Jurisdiction', 'Rechtsraum', 'Juridiction'],
            'POSTERMINAL.UI.terminals.offline' => ['Modalità offline', 'Offline mode', 'Offline-Modus', 'Mode hors ligne'],
            'POSTERMINAL.UI.terminals.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'POSTERMINAL.UI.terminals.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'POSTERMINAL.UI.terminals.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'POSTERMINAL.UI.terminals.no' => ['No', 'No', 'Nein', 'Non'],
            'POSTERMINAL.UI.terminals.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'POSTERMINAL.UI.terminals.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'POSTERMINAL.UI.terminals.edit' => ['Modifica terminale', 'Edit terminal', 'Terminal bearbeiten', 'Modifier le terminal'],
            'POSTERMINAL.UI.terminals.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'POSTERMINAL.UI.terminals.deleteConfirm' => ['Eliminare questo terminale?', 'Delete this terminal?', 'Dieses Terminal löschen?', 'Supprimer ce terminal ?'],
            'POSTERMINAL.UI.terminals.deleted' => ['Terminale eliminato.', 'Terminal deleted.', 'Terminal gelöscht.', 'Terminal supprimé.'],
            'POSTERMINAL.UI.terminals.deleteFailed' => ['Impossibile eliminare il terminale.', 'The terminal could not be deleted.', 'Das Terminal konnte nicht gelöscht werden.', 'Impossible de supprimer le terminal.'],
            'POSTERMINAL.UI.terminals.loadFailed' => ['Impossibile caricare i terminali.', 'The terminals could not be loaded.', 'Die Terminals konnten nicht geladen werden.', 'Impossible de charger les terminaux.'],
            'POSTERMINAL.UI.terminals.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'POSTERMINAL.UI.terminals.priceList' => ['Listino predefinito', 'Default price list', 'Standardpreisliste', 'Liste de prix par défaut'],
            'POSTERMINAL.UI.terminals.fiscalDevice' => ['ID dispositivo fiscale', 'Fiscal device ID', 'ID des Fiskalgeräts', 'ID de l’appareil fiscal'],
            'POSTERMINAL.UI.terminals.legalEntity' => ['ID entità legale', 'Legal entity ID', 'ID der Rechtseinheit', 'ID de l’entité juridique'],
            'POSTERMINAL.UI.terminals.shortcuts' => ['Scorciatoie da tastiera', 'Keyboard shortcuts', 'Tastenkürzel', 'Raccourcis clavier'],
            'POSTERMINAL.UI.terminals.shortcut_search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'POSTERMINAL.UI.terminals.shortcut_customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'POSTERMINAL.UI.terminals.shortcut_park' => ['Sospendi', 'Park', 'Parken', 'Mettre en attente'],
            'POSTERMINAL.UI.terminals.shortcut_split_payment' => ['Pagamento diviso', 'Split payment', 'Geteilte Zahlung', 'Paiement fractionné'],
            'POSTERMINAL.UI.terminals.shortcut_quick_cash' => ['Contanti rapidi', 'Quick cash', 'Schnell bar', 'Espèces rapides'],
            'POSTERMINAL.UI.terminals.shortcut_cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'POSTERMINAL.UI.terminals.settings' => ['Impostazioni', 'Settings', 'Einstellungen', 'Paramètres'],
            'POSTERMINAL.UI.terminals.rounding' => ['Arrotondamento contanti', 'Cash rounding', 'Bargeldrundung', 'Arrondi des espèces'],
            'POSTERMINAL.UI.terminals.loyaltyValue' => ['Valore di un punto fedeltà', 'Value of a loyalty point', 'Wert eines Treuepunkts', 'Valeur d’un point de fidélité'],
            'POSTERMINAL.UI.terminals.denominations' => ['Tagli di banconote e monete', 'Note and coin denominations', 'Noten- und Münzstückelung', 'Coupures de billets et pièces'],
            'POSTERMINAL.UI.terminals.denominationsHint' => ['Separati da virgola, es. 100.00, 50.00, 0.05', 'Comma separated, e.g. 100.00, 50.00, 0.05', 'Durch Komma getrennt, z. B. 100.00, 50.00, 0.05', 'Séparées par une virgule, p. ex. 100.00, 50.00, 0.05'],
            'POSTERMINAL.UI.terminals.receiptFooter' => ['Piè di pagina dello scontrino', 'Receipt footer', 'Fusszeile des Belegs', 'Pied de page du ticket'],
            'POSTERMINAL.UI.terminals.showVat' => ['Mostra il riepilogo IVA sullo scontrino', 'Show the VAT breakdown on the receipt', 'MWST-Übersicht auf dem Beleg anzeigen', 'Afficher le récapitulatif TVA sur le ticket'],
            'POSTERMINAL.UI.terminals.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'POSTERMINAL.UI.terminals.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'POSTERMINAL.UI.terminals.saved' => ['Terminale salvato.', 'Terminal saved.', 'Terminal gespeichert.', 'Terminal enregistré.'],
            'POSTERMINAL.UI.terminals.saveFailed' => ['Impossibile salvare il terminale.', 'The terminal could not be saved.', 'Das Terminal konnte nicht gespeichert werden.', 'Impossible d’enregistrer le terminal.'],
            'POSTERMINAL.UI.zreports.title' => ['Storico chiusure Z', 'Z report history', 'Z-Bericht-Verlauf', 'Historique des rapports Z'],
            'POSTERMINAL.UI.zreports.subtitle' => ['Rapporti Z dei turni chiusi e registrazione contabile', 'Z reports of closed shifts and their ledger posting', 'Z-Berichte geschlossener Schichten und ihre Buchung', 'Rapports Z des postes clôturés et leur comptabilisation'],
            'POSTERMINAL.UI.zreports.terminal' => ['Terminale', 'Terminal', 'Terminal', 'Terminal'],
            'POSTERMINAL.UI.zreports.terminals' => ['Terminali POS', 'POS terminals', 'Kassenterminals', 'Terminaux de caisse'],
            'POSTERMINAL.UI.zreports.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'POSTERMINAL.UI.zreports.generatedAt' => ['Generato il', 'Generated at', 'Erstellt am', 'Généré le'],
            'POSTERMINAL.UI.zreports.variance' => ['Differenza di cassa', 'Cash variance', 'Kassendifferenz', 'Écart de caisse'],
            'POSTERMINAL.UI.zreports.ledger' => ['Contabilizzato', 'Posted', 'Gebucht', 'Comptabilisé'],
            'POSTERMINAL.UI.zreports.detail' => ['Dettaglio', 'Detail', 'Details', 'Détail'],
            'POSTERMINAL.UI.zreports.journalEntry' => ['Registrazione contabile', 'Journal entry', 'Buchungssatz', 'Écriture comptable'],
            'POSTERMINAL.UI.zreports.loadFailed' => ['Impossibile caricare i rapporti Z.', 'The Z reports could not be loaded.', 'Die Z-Berichte konnten nicht geladen werden.', 'Impossible de charger les rapports Z.'],
        ];
    }
}
